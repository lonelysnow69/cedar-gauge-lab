# 纸月戏院 / Moonfold 1.0.0

一题一作。单人操作红狐狸，青衣白兔晚几拍重复变向后的旧输入。点亮所有星灯，同时站上两枚角色印章，八幕演到谢幕。

**发题只给 [Kit](Kit/brief.md) 目录的五个文件。** 评审者可在本目录先执行 `python -I -B -S Proof/check.py --audit` 核对题面和预设答案，再按 [RUN.md](RUN.md) 独立导入 Unity 试玩。前一条命令只核对数据，不启动引擎。

| 委托验收项 | 从这里开始 | 如何复核 |
| --- | --- | --- |
| 一题与起始资料 | [原始需求](Kit/brief.md)、[操作约定](Kit/start.md)、[地图](Kit/acts.csv)、[草图](Kit/stage.svg)、[测试输入](Kit/probes.csv) | 发放后能从空工程实现 R1–R9 |
| 运行环境与成品 | [运行指南](RUN.md)、[播放场景](Reference/Assets/Playhouse.unity) | 进入首幕，选幕、失败回退、八幕通关到谢幕 |
| 两种验收方法 | [Unity 播放测试](Reference/Assets/Editor/PlayTest.cs)、[独立判题](Proof/check.py)、[试玩工作单](RUBRIC.md) | 分别记录程序结果与试玩证据 |
| 条件和原需求对应 | [评分拆分](RUBRIC.md)、[状态定义](Proof/format.md)、[运行摘录](RESULTS.md) | 依 R1–R9 逐项判断，记录最早分歧拍 |
| 来源与授权 | [授权范围](RIGHTS.md)、[迭代与试玩](JOURNAL.md) | 核对逐项来源、AI 参与和适用范围 |

## 如何分发

| 读者 | 交付内容 | 用途 |
| --- | --- | --- |
| 开发者 | 只给 Kit 的五件原始资料 | 读题、建场景、实现、接受黑盒试验 |
| 主持评审的人 | 保留 Reference、Proof 和根目录六份说明 | 运行参考解、看操作、检查测评数据和授权 |
| 试玩 Agent | 给待测游戏、键位和 RUBRIC 中的第一轮任务 | 先盲玩，后对照检查，记录证据 |

`Kit/brief.md` 给三轮需求 R1–R9。`Kit/start.md` 解释关卡、纸带和测试接口。`Kit/acts.csv` 与 `Kit/stage.svg` 是起始数据和可编辑的俯视草图。`Kit/probes.csv` 提供 32 条输入。评审时不要把答案目录或演示路线同时发给受测开发者。

## 第一次开演

用 Windows x64 的 Unity 6000.7.0f1 导入 Reference，双击 `Assets/Playhouse.unity`，按 Play，再点 Game。场景在运行时生成，编辑模式的空场景是设计的一部分。

| 操作 | 键位 |
| --- | --- |
| 开演、下一幕、超时重开 | Enter |
| 选幕、直达某幕 | C、数字 1 到 8 |
| 控制狐狸 | W 右上、D 右下、S 左下、A 左上，也可用对应方向键 |
| 等待 | 空格或右侧双点按钮 |
| 撤销、重做、重开 | Z、Y、R |
| 简图、说明、静音 | V、H、M |
| 本局提示、从头示范 | J、G |
| 暂停、示范单步 | P、F |
| 返回、退出示范 | Esc |

画面右侧 HARE NEXT 由左到右是白兔将执行的指令，已经变换过。记录文件里的 tape 是未经变换的狐狸指令。V 显示格号，F 是狐狸，H 是白兔。简图不消耗拍数。最佳成绩只在当前运行期间保留。用过有效提示的这一局仍能完成，无法刷新成绩。

按 V 后，顶部显示两只纸偶的格号、原始纸带 RAW TAPE、余星掩码 DARK、破损掩码 GONE、门、事件与重做状态。点号表示等待，右侧双点也表示等待。G 从头示范，F 暂停并只走一拍，P 继续。示范中按 Enter 或点 ENTER PLAY，直接从本幕开头接手。

## 两分钟核验

按 3，再按 V。输入 S、D、W。狐狸在 5，白兔在 10。再按 D，白兔进 9。按三次 Z 回到第 1 拍，改按空格、W、D。白兔停在 10。按 Y，旧分支不应复活。这个例子同时检查被墙挡住的输入、纸带、踏板和分支历史。

同一试验可在终端运行 `python -I -B -S Proof/check.py --trace 3 DRUR` 和 `python -I -B -S Proof/check.py --trace 3 D.UR`。第 3 拍狐狸和白兔的格号相同，原始纸带分别为 RU 和 .U。第 4 拍白兔的位置分开，队列又都变成 UR。

完整运行命令见 RUN.md。RESULTS.md 保存运行结果。RUBRIC.md 给操作任务和分值。JOURNAL.md 说明设计迭代与程序试玩。RIGHTS.md 列出来源、授权和已公开范围。`Proof/format.md` 解释怎样逐行复核。

## 源码入口

- `Reference/Assets/Moonfold/Stage.cs` 是纯整数规则。`Route.cs` 实现逐层求解和排练历史。`Programmes.cs` 是八幕静态定义。
- `Director.cs` 管理菜单、提示和计分。`House.cs` 对接 Unity 键鼠和实时纹理。`Foil.cs` 合成纸张拟音。
- `Cut.cs` 和 `Letterpress.cs` 负责绘制与字形。`Wings.cs`、`Puppet.cs`、`Board.cs` 组成舞台。`Marquee.cs`、`Panel.cs`、`Pointer.cs`、`Tickets.cs` 负责演出入口和操作。
- `Reference/Assets/Editor` 放编辑器验收入口、手写边界例、状态图和播放模式试验。`Proof/check.py` 用独立坐标和集合实现第二套裁判。
