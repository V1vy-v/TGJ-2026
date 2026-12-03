// 若隐若现的飘带材质：URP 无光照、透明加色，UV 流动 + 明暗脉动 + 边缘/首尾淡出。
// 适合 TrailRenderer / 条带 Mesh，用来提示喇叭的朝向。
Shader "TGJ/Ribbon Hint"
{
    Properties
    {
        [MainTexture] _BaseMap ("Ribbon Texture", 2D) = "white" {}
        [MainColor] _BaseColor ("Tint", Color) = (0.35, 0.85, 1, 1)
        _Alpha ("Alpha", Range(0, 1)) = 0.6
        _FlowSpeed ("Flow Speed", Float) = 0.6
        _FlowTiling ("Flow Tiling", Float) = 2
        _PulseSpeed ("Pulse Speed", Float) = 1.5
        _PulseMin ("Pulse Min", Range(0, 1)) = 0.15
        _PulseMax ("Pulse Max", Range(0, 1)) = 1
        _NoiseStrength ("Noise Strength", Range(0, 1)) = 0.4
        _EdgeFade ("Edge Fade", Range(0.01, 0.5)) = 0.3
        _EndFade ("End Fade", Range(0.01, 0.5)) = 0.1
        [Toggle(_VERTEX_COLOR)] _VertexColor ("Use Vertex Color", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
        }

        Pass
        {
            Name "Unlit"
            Tags { "LightMode" = "UniversalForward" }

            Blend SrcAlpha One
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma shader_feature_local_fragment _VERTEX_COLOR

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4 _BaseColor;
                float _Alpha;
                float _FlowSpeed;
                float _FlowTiling;
                float _PulseSpeed;
                float _PulseMin;
                float _PulseMax;
                float _NoiseStrength;
                float _EdgeFade;
                float _EndFade;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
                output.color = input.color;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float time = _Time.y;
                float2 uv = input.uv;

                // 沿长度方向滚动，形成"流过去"的感觉。
                float2 flowUv = float2(uv.x, uv.y * _FlowTiling + time * _FlowSpeed);
                half4 tex = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, flowUv);

                // 横向（宽度）淡出，避免硬边。
                half side = smoothstep(0.0, _EdgeFade, uv.x) *
                            smoothstep(1.0, 1.0 - _EdgeFade, uv.x);

                // 首尾淡出。
                half ends = smoothstep(0.0, _EndFade, uv.y) *
                            smoothstep(1.0, 1.0 - _EndFade, uv.y);

                // 明暗脉动 + 一点噪声，做出"若隐若现"。
                half pulse = lerp(_PulseMin, _PulseMax, 0.5 + 0.5 * sin(time * _PulseSpeed + uv.y * 6.28318));
                half noise = 0.5 + 0.5 * sin(uv.y * 23.0 + time * 0.9) * sin(uv.x * 11.0 - time * 0.6);
                pulse *= lerp(1.0, noise, _NoiseStrength);

                half alpha = tex.a * _BaseColor.a * _Alpha * side * ends * pulse;

                #ifdef _VERTEX_COLOR
                    alpha *= input.color.a;
                #endif

                half3 color = tex.rgb * _BaseColor.rgb;

                #ifdef _VERTEX_COLOR
                    color *= input.color.rgb;
                #endif

                return half4(color, alpha);
            }
            ENDHLSL
        }
    }

    Fallback Off
}
