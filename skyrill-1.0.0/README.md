# SKYRILL / 风脉井

一题完整的 Unity 困难平台跳跃游戏开发任务。维修员要穿过四座竖井，装回 12 枚铆钉，让塔顶的风炉复燃。题面、初始素材和评分表可以单独交给开发者，`Reference/` 是可运行的参考答案。

## 从哪读起

1. `design/brief.md` 给原始需求、三轮演进和收集判据。
2. `design/start.md`、`design/first-shaft.csv`、`design/layout.svg` 是输入包。含物理约束、第一室坐标、风格与叙事草图。草图虚线表示动线，不代表物理曲线。
3. `Reference/` 包含 Assets、Packages 与 ProjectSettings。`RUBRIC.md` 是可单独使用的试玩任务和计分方法。
4. `VALIDATION.md` 说明重放、单元边界和实际验证结果。`HISTORY.md` 记录开发与修订。`ORIGIN.md` 说明来源和授权。

## 打开游戏

在干净的本地文件夹解压，保留所有子目录和 .meta 文件。使用有正常授权的 **Unity Editor 6000.7.0f1**，测试平台为 Windows 桌面。用 Unity Hub 添加 `Reference` 目录，等待首次导入完成，双击 `Assets/Quarry.unity`，打开 Game 视图并按 Play。推荐 16∶9 且不低于 800 × 450。点一下 Game 视图让键盘获得焦点。

场景以空场起步。进入 Play 后 `Station.Launch` 自动生成相机与游戏根节点。画面通过 400 × 225 像素色板上传，居中等比显示。图形和字母都以 C# 原生绘制。只依赖当前版本随编辑器附带的 Image Conversion、IMGUI、JSON Serialize 三个内置模块。默认输入后端为 Input Manager，项目在初始化后的默认值下通过验证。若迁入别的工程，需保留 Input Manager 或 Both。无需下载字体、模型、音乐或联网服务。Unity 编辑器本身的安装和授权独立于游戏。

## 先看一遍

按 T 看一条从全新局开始的 997 帧通关录像式重放。画面下方显示示范的左右、跳跃和 X 输入。再次按 T 可以随时退出，回到之前的游戏进度。演示没有传送或跳关，和玩家共用同一套运动及碰撞逻辑。演示模式只有 T 切出，试玩前请确认底部没有 DEMO。

|键|效果|
|---|---|
|A、D 或左右方向键|加速、转向，松开制动|
|空格、W 或上方向键|跳。长按更高，落地前可预输入|
|下或 S 加跳|从起点以外的平台向下穿过|
|X|琥珀与青蓝切换。相位色块下有 10 步冷却条|
|P 或 Esc|暂停与操作提示。若编辑器拦截 Esc，用 P|
|R|本室重来，清除本室铆钉与旗，保留本次游戏的总耗时与失误|
|Enter|通关后重新开始|

踏实后站到铆钉下。每室收齐三枚，终端灯变绿，走到门内才会换室。虚线平台不承重，黄色横纹与青色竖纹对应不同相位。白旗首次落脚后变绿，复活从该点开始。已点亮的铆钉不丢失。若错过前半段的铆钉，可向下穿回或按 R 重来。碎裂台的橙条表示剩余时间。红色喷气会致命，黄色闪烁只预警。第三室和第四室的安全窗口不同。

## 验收入口

编辑器菜单 `Skyrill / Verify route and draw checkpoints` 会执行边界测试与完整通关，输出控制台摘要，在项目下生成 `ProofLocal` 文件夹，存放 9 张 400 × 225 的 PNG。只需运行测试程序即可得到这些图，无须下载外部佐证。命令行步骤与结果见 `VALIDATION.md`。

`Reference/Assets/Skyrill/` 中的 `Plans.cs` 负责关卡数据，`Sim.cs` 是固定步长规则，`Tour.cs` 存按键序列，`Station.cs` 接入 Unity 输入、计时和贴图。`Press.cs`、`Backdrop.cs`、`Machinery.cs`、`Plate.cs` 绘制像素画面。`Checks.cs` 执行验收。编辑器专用脚本在 `Reference/Assets/Editor/`，不进入玩家程序。

本题不含 Unity 软件、外部插件、运行缓存、预编译可执行文件、联网排行榜或移动端控制。音轨为静音。全部玩法在一个本地会话内进行，退出 Play 会从头开始。
