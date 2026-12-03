# -*- coding: utf-8 -*-
"""生成《melo melo》简历条目 docx，版式对齐参考图（星火纪元条目）。"""

from docx import Document
from docx.enum.text import WD_ALIGN_PARAGRAPH, WD_TAB_ALIGNMENT
from docx.oxml.ns import qn
from docx.shared import Cm, Pt, RGBColor

OUT = r"D:\Study\ComputerScience\Projects\Unity\Projects\tgj-2026\docs\resume\melo-melo-resume.docx"

CN_FONT = "微软雅黑"
EN_FONT = "Segoe UI"
BODY_COLOR = RGBColor(0x26, 0x26, 0x26)
META_COLOR = RGBColor(0x66, 0x66, 0x66)
LINK_COLOR = RGBColor(0x99, 0x99, 0x99)

CONTENT_WIDTH = Cm(16.6)

BULLETS = [
    (
        "3C 与角色控制",
        "CharacterController 实现相机相对的移动、重力跳跃与朝向插值；第三人称相机使用 Cinemachine 3 的 OrbitalFollow，"
        "接入灵敏度、Y 轴反转与俯仰限幅；Input System 拆分 Player/Dialogue/Performance 三套 Action Map，"
        "由 InputModeController 互斥切换，暂停、对话、演奏时统一挂起移动与交互；眼镜状态驱动 FOV 与轨道半径插值，把叙事状态转成镜头语言。",
    ),
    (
        "小型架构",
        "GameRoot 按 Order 初始化资源、输入、本地化、音频、场景流、UI 六个服务，ServiceRegistry 以接口注入，Gameplay 只依赖接口；"
        "移动、相机、交互、对话、能量等逻辑写成纯 C# 类，MonoBehaviour 仅作组装根与引擎事件入口；"
        "配置与数值走 ScriptableObject，逻辑可脱离场景验证。",
    ),
    (
        "交互与解谜",
        "IInteractable + InteractionOption 支持单物体多选项（滚轮切换、上下文注入、条件拒绝与反馈），每 0.1s 球体检测最近可交互物；"
        "实现能量拾取与消耗、双能量装置驱动的升降台（差值映射高度、移动时锁定装置、载人同步位移）、"
        "喇叭链路（步进旋转对准、LineRenderer 光束连通、逐级通电、前置谜题串接）、传送点与门；"
        "NPC 对话由自定义文本脚本解析，台词与提示走本地化 key。",
    ),
    (
        "声波与演奏",
        "迷宫内可发射带冷却的声波脉冲，触发扫描特效与音效作为探索反馈；"
        "演奏模式接收 A/S/D 音符输入，与 NPC 给出的旋律序列逐音比对，错音立即退出，完成即推进剧情。",
    ),
    (
        "渲染与迷宫",
        "基于 URP 17 Render Graph 完成两个全屏 ScriptableRendererFeature 与 Blit Pass："
        "迷宫黑暗遮罩按阈值/软度/亮度压暗画面、收缩可视范围，声波扫描以玩家为原点、采样深度纹理做环形扩散与染色，"
        "两者均处理相机过滤、临时纹理与回拷；配合 URP 灯光、黄昏天空盒与后处理完成两章关卡的暗环境可读性。",
    ),
    (
        "流程与体验",
        "检查点按关卡顺序解锁，坠落死亡后淡出、传送、淡入重生；"
        "UI 四层（Screen/Panel/Popup/Overlay）栈式管理，覆盖开始、暂停、设置、多语言、结局与制作名单；"
        "脚步、拾取、解谜音效接入混音总线，区域环境音随场景切换。",
    ),
    (
        "资源与构建",
        "YooAsset 地址化资源服务（句柄、引用计数、编辑器模拟与离线模式），Collector 按分组生成地址；出 Windows 包用于 Jam 提交。",
    ),
]


def set_run_font(run, size_pt, bold=False, color=BODY_COLOR, east_asia=CN_FONT, ascii_font=EN_FONT):
    run.font.name = ascii_font
    run.font.size = Pt(size_pt)
    run.font.bold = bold
    run.font.color.rgb = color
    rpr = run._element.get_or_add_rPr()
    rfonts = rpr.find(qn("w:rFonts"))
    if rfonts is None:
        rfonts = rpr.makeelement(qn("w:rFonts"), {})
        rpr.append(rfonts)
    rfonts.set(qn("w:ascii"), ascii_font)
    rfonts.set(qn("w:hAnsi"), ascii_font)
    rfonts.set(qn("w:eastAsia"), east_asia)
    rfonts.set(qn("w:cs"), ascii_font)


def tight(paragraph, before=0, after=0, line=1.0):
    pf = paragraph.paragraph_format
    pf.space_before = Pt(before)
    pf.space_after = Pt(after)
    pf.line_spacing = line


def right_tab(paragraph):
    paragraph.paragraph_format.tab_stops.add_tab_stop(
        CONTENT_WIDTH, WD_TAB_ALIGNMENT.RIGHT
    )


def build():
    doc = Document()

    section = doc.sections[0]
    section.page_width = Cm(21)
    section.page_height = Cm(29.7)
    section.top_margin = Cm(2.0)
    section.bottom_margin = Cm(2.0)
    section.left_margin = Cm(2.2)
    section.right_margin = Cm(2.2)
    section.header_distance = Cm(1.2)
    section.footer_distance = Cm(1.2)

    normal = doc.styles["Normal"]
    normal.font.name = EN_FONT
    normal.font.size = Pt(9.5)
    normal.font.color.rgb = BODY_COLOR
    normal.element.rPr.rFonts.set(qn("w:eastAsia"), CN_FONT)

    # 标题行：项目名 + 时间
    p = doc.add_paragraph()
    tight(p, after=2, line=1.0)
    right_tab(p)
    set_run_font(p.add_run("《melo melo》3D 迷宫解谜冒险（Game Jam 项目）"), 12.5, bold=True)
    p.add_run("\t")
    set_run_font(p.add_run("2026-10 — 2026-11"), 9, color=META_COLOR)

    # 角色行 + 链接占位
    p = doc.add_paragraph()
    tight(p, after=3, line=1.0)
    right_tab(p)
    set_run_font(p.add_run("程序（5 人团队，负责客户端与玩法开发）"), 9.5, color=RGBColor(0x33, 0x33, 0x33))
    p.add_run("\t")
    set_run_font(p.add_run("作品链接：待补充"), 9, color=LINK_COLOR)

    # 技术栈
    p = doc.add_paragraph()
    tight(p, after=4, line=1.0)
    set_run_font(p.add_run("技术栈："), 9.5, bold=True)
    set_run_font(
        p.add_run("Unity 6000.3（URP 17 · Render Graph）、Cinemachine 3、Input System、YooAsset、uGUI/TMP、C#"),
        9.5,
    )

    # 要点
    for label, body in BULLETS:
        p = doc.add_paragraph()
        pf = p.paragraph_format
        pf.left_indent = Cm(0.45)
        pf.first_line_indent = Cm(-0.45)
        pf.space_before = Pt(0)
        pf.space_after = Pt(2.5)
        pf.line_spacing = 1.2
        p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
        p.paragraph_format.tab_stops.add_tab_stop(Cm(0.45), WD_TAB_ALIGNMENT.LEFT)

        set_run_font(p.add_run("•\t"), 9.5, color=RGBColor(0x33, 0x33, 0x33))
        set_run_font(p.add_run(label + "："), 9.5, bold=True)
        set_run_font(p.add_run(body), 9.5)

    doc.save(OUT)
    return OUT


if __name__ == "__main__":
    print(build())
