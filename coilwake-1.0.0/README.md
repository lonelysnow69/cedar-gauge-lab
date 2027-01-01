# 回磁列港　Coilwake 1.0.0

三枚磁轮，五座空中货场。向右打空弹仓，向上开，再召回。装甲只在回程受伤，艇身走得太远，同一枚磁轮也会从装甲上方擦过。

## 三十秒看懂

在 Unity 中导入 `Reference`，打开 `Assets/Customs.unity`。按 Play，点击 Game 视图。按 Tab 查看实验，青色落点正好在黄色圆内。按一次右箭头，只让召回晚一刻，落点越过圆周。再按一次上箭头，把上行也推迟一刻，命中恢复。这个实验和五关实战经过同一个 `Mast.Tick`。

| 你要做什么 | 入口 |
|---|---|
| 发给开发者 | 单独分发 [Kit](Kit/start.md)，内有 [原始委托](Kit/brief.md)、场地、敌人数据和可改绘的 SVG。|
| 亲自玩 | [复现与按键](RUN.md)。Enter 战役，1–5 单关。第一关瞄准最右侧金色装甲，按住左键等三轮到右墙，再按右键。|
| 看专家操作 | T 再按 5。无伤路线先破坏两台继电器。第 462 刻一枚轮横切四发。用 P 暂停，J 和 K 跳事件，A 和 D 逐刻观察。|
| 验收 | [评分表](RUBRIC.md) 对应 A–J。运行 Verify 与 Play，再用 [独立复算](Proof/verify.py) 对比。|
| 审阅证据 | [实测](RESULTS.md) · [设计迭代](JOURNAL.md) · [来源与权利](RIGHTS.md) |

## 读源码

- `Reference/Assets/Coilwake/Cargo.cs` 定义五张地图和整数几何。`Mast.cs` 处理移动、瞄准、起落、弹道、同刻冲突及计分。
- `Route.cs` 定义两套实战控制。`Reel.cs` 管理回放、接手、关卡结算和最近点检查，`Gauge.cs` 给实验输入。
- `Helm.cs` 接收键鼠和渲染，`Air.cs` 生成六个短音效。Press、Fleet、Platform、Panel、Poster 与 Records 从程序绘制屏幕。
- `Assets/Editor` 内的 Exam、FreightLog、Confirm、Render 与 Trial 负责规则断言、轨迹输出、截图和编辑器实战。Launch 保留场景生成入口。包内已含场景。
- `Proof/plan.csv` 给操作段，`arrival.csv` 给十场终局，`edges.csv` 给十三组临界例，`frames.csv` 给 70 帧的核对清单。测试按需在工程内生成原始记录和画面。
