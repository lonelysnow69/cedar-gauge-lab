# 风脉井 · SKYRILL 1.0.1

一道 Unity 困难平台跳跃开发题。穿越四座竖井，每室找齐三枚铆钉。最后一室须先向右登高，再转身折返，落上正确的高台才能点燃风炉。

|谁来用|下载哪一份|第一步|
|---|---|---|
|受测开发者|[仅题面与起始素材 · 5,427 字节](SKYRILL-1.0.1-Starter.zip)|先读 design/brief.md，再看约束、坐标表与 SVG 草图。请仅分发这个压缩包|
|验收者|[完整工程、验收导航与回放 · 2,910,856 字节](SKYRILL-1.0.1-Review.zip)|完整解压，双击“验收导航.html”。本地可核对 41 份核心文件，查看图像，导出核对表|
|查看源码|[本版目录](../SKYRILL-1.0.1/)|[场景和控制](../SKYRILL-1.0.1/README.md) · [可执行复测](../SKYRILL-1.0.1/VALIDATION.md) · [Agent 试玩评分卡](../SKYRILL-1.0.1/RUBRIC.md)|

在 GitHub 文件预览页用 **Download raw file** 下载。解压到可写位置后再启动。打开已有 Unity 工程时，选择本版目录下的 Reference。完整包已经包含题面和全部参考材料。不要把验收包或此页发给受测开发者。

## 这次改了什么

第三室踩碎踏板后若触刺，首版会在复活时提前恢复踏板。现在人物复活后，踏板要等到碎裂满 120 步才可站立。用完整包的“逐步回放.html”切到“踏板恢复”，查看第 698、761、762 步。每步可核对原版和本版的支撑状态。另加了失败原因、回旗提示和示范暂停、单步操作。题面、首条按键路线和评分权重均保持不变。

|第 698 步，已回旗台，踏板还需 64 步|第 762 步，踏板恢复承重|
|---|---|
|![角色已复活，右上方踏板仍处于恢复期](frames/fracture-698.png)|![同一位置的琥珀踏板重新出现](frames/fracture-762.png)|

## 怎样复测

Windows 11 x64，已授权的 Unity Editor 6000.7.0f1。只使用随附的 Image Conversion、IMGUI、JSON Serialize 模块。启动后打开 **Skyrill → Open Quarry scene**，按 Play 并点 Game。A、D 移动，空格长短跳，X 换相，P 暂停，R 重开本室。T 进出示范，示范中 P 暂停后按一次 N 只进一个输入步。退出 Play 后，点 **Skyrill → Verify all three routes**。

|初始画面|零失误路线第 997 步|
|---|---|
|![首室起点和键位说明](frames/screen-000.png)|![四室十二枚，零失误](frames/screen-997.png)|

在解压目录中打开新的 PowerShell 7 终端。无编辑器时可用第一行只跑 C# 规则。后两行使用本机编辑器完整复测。

```powershell
.\ReviewKit\Run-Checks.ps1 -LogicOnly
$Unity = Read-Host 'Unity.exe path'
.\ReviewKit\Run-Checks.ps1 -Unity $Unity
```

本地验证得到 1,053 次基础断言、三条完整通关路线、3,639 个逐步输入、32 张关键帧。Verify 与 Play 退出码均为 0。[原始结果摘录](../SKYRILL-1.0.1/ReviewKit/evidence/RESULTS.txt) · [踏板对照表](../SKYRILL-1.0.1/ReviewKit/evidence/comparison.csv) · [开发及试玩记录](../SKYRILL-1.0.1/HISTORY.md) · [题面与工程许可](../SKYRILL-1.0.1/ORIGIN.md) · [补充材料来源](../SKYRILL-1.0.1/ReviewKit/SOURCES.md)

## 文件核对

```text
SHA-256
3c35325b2a2d68852b3663218f2ab08d792ebdf287c84495a4c4622582a12ee8  SKYRILL-1.0.1-Starter.zip
f05c5f8ad7db67f9b7d63541aac770b128b586d6cc018ee870e88e3451b9d8d1  SKYRILL-1.0.1-Review.zip
```

[完整文件清单](../SKYRILL-1.0.1/SHA256SUMS.txt) · [四份原始素材](../SKYRILL-1.0.1/design/) · [Unity 源工程](../SKYRILL-1.0.1/Reference/)
