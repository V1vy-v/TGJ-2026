using System.Collections.Generic;
using System.Globalization;
using UnityEditor;
using UnityEngine;

/// <summary>
/// 导入营地资源时，删掉 Unreal 的 UCX_ 碰撞外壳，并在模型根节点补一个按包围盒定好尺寸的 BoxCollider。
/// 导入阶段网格数据不可读，所以包围盒先算一次存进 importer.userData，再触发一次重导入把尺寸写进 Collider。
/// 只对路径包含 GanzSe_Camping_Props 的模型生效。
/// </summary>
public sealed class CampingPropsImportPostprocessor : AssetPostprocessor
{
    private const string BoundsKey = "box:";

    private static readonly HashSet<string> Pending = new HashSet<string>();
    private static readonly Vector3[] Corners =
    {
        new Vector3(-1, -1, -1), new Vector3(-1, -1, 1), new Vector3(-1, 1, -1), new Vector3(-1, 1, 1),
        new Vector3(1, -1, -1), new Vector3(1, -1, 1), new Vector3(1, 1, -1), new Vector3(1, 1, 1),
    };

    private void OnPostprocessModel(GameObject root)
    {
        if (!IsTarget(assetPath)) return;

        var hulls = new List<Transform>();
        CollectHulls(root.transform, hulls);
        if (hulls.Count > 0)
        {
            foreach (var hull in hulls)
            {
                Object.DestroyImmediate(hull.gameObject);
            }
        }

        var collider = root.GetComponent<BoxCollider>();
        if (collider == null) collider = root.AddComponent<BoxCollider>();

        var importer = (ModelImporter)assetImporter;
        if (TryParseBounds(importer.userData, out var center, out var size))
        {
            collider.center = center;
            collider.size = size;
        }
    }

    private static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets,
        string[] movedAssets, string[] movedFromAssetPaths, bool didDomainReload)
    {
        foreach (var path in importedAssets)
        {
            if (!IsTarget(path)) continue;

            var importer = AssetImporter.GetAtPath(path) as ModelImporter;
            if (importer == null) continue;
            if (importer.userData.StartsWith(BoundsKey)) continue;
            if (!Pending.Add(path)) continue;

            var capturedPath = path;
            EditorApplication.delayCall += () => BakeBounds(capturedPath);
        }
    }

    private static void BakeBounds(string path)
    {
        try
        {
            var root = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            var importer = AssetImporter.GetAtPath(path) as ModelImporter;
            if (root == null || importer == null) return;

            var bounds = new Bounds();
            var hasBounds = false;
            var rootWorldToLocal = root.transform.worldToLocalMatrix;

            foreach (var filter in root.GetComponentsInChildren<MeshFilter>(true))
            {
                if (filter.sharedMesh == null) continue;
                var meshBounds = filter.sharedMesh.bounds;
                var localToRoot = rootWorldToLocal * filter.transform.localToWorldMatrix;

                foreach (var corner in Corners)
                {
                    var point = localToRoot.MultiplyPoint3x4(meshBounds.center + Vector3.Scale(meshBounds.extents, corner));
                    if (!hasBounds)
                    {
                        bounds = new Bounds(point, Vector3.zero);
                        hasBounds = true;
                    }
                    else
                    {
                        bounds.Encapsulate(point);
                    }
                }
            }

            if (!hasBounds) return;

            importer.userData = BoundsKey + string.Join(";",
                bounds.center.x.ToString("R", CultureInfo.InvariantCulture),
                bounds.center.y.ToString("R", CultureInfo.InvariantCulture),
                bounds.center.z.ToString("R", CultureInfo.InvariantCulture),
                bounds.size.x.ToString("R", CultureInfo.InvariantCulture),
                bounds.size.y.ToString("R", CultureInfo.InvariantCulture),
                bounds.size.z.ToString("R", CultureInfo.InvariantCulture));
            importer.SaveAndReimport();
        }
        finally
        {
            Pending.Remove(path);
        }
    }

    private static bool TryParseBounds(string userData, out Vector3 center, out Vector3 size)
    {
        center = Vector3.zero;
        size = Vector3.zero;
        if (string.IsNullOrEmpty(userData) || !userData.StartsWith(BoundsKey)) return false;

        var parts = userData.Substring(BoundsKey.Length).Split(';');
        if (parts.Length != 6) return false;

        center = new Vector3(
            float.Parse(parts[0], CultureInfo.InvariantCulture),
            float.Parse(parts[1], CultureInfo.InvariantCulture),
            float.Parse(parts[2], CultureInfo.InvariantCulture));
        size = new Vector3(
            float.Parse(parts[3], CultureInfo.InvariantCulture),
            float.Parse(parts[4], CultureInfo.InvariantCulture),
            float.Parse(parts[5], CultureInfo.InvariantCulture));
        return true;
    }

    private static bool IsTarget(string path)
    {
        return path.Replace('\\', '/').Contains("/GanzSe_Camping_Props/");
    }

    private static void CollectHulls(Transform parent, List<Transform> hulls)
    {
        foreach (Transform child in parent)
        {
            if (child.name.StartsWith("UCX_"))
            {
                hulls.Add(child);
                continue;
            }

            CollectHulls(child, hulls);
        }
    }
}
