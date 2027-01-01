# 复现与按键

## 环境

Windows 11 x64。实测 Unity Editor 6000.7.0f1，修订 ea2b73bb28cf，默认 2D 输入与内置渲染，使用旧 Input Manager 的按键接口。包依赖只含内置 audio、imageconversion、imgui 各 1.0.0。实测 CPython 3.14.5 x64，标准库，复算脚本按 3.10 及以上语法写成。无需运行中联网或下载素材。需先按许可安装并激活 Unity。第一次导入让编辑器建立自己的 Library。使用全新目录，以便区分原始文件和导入产物。

## 交互路径

Unity Hub 中 Add project from disk 指向 `Reference`，用上述版本打开。打开 `Assets/Customs.unity`，按 Play，点击 Game。建议 16:9、1536×864 或更大。空场景是有意的，运行初始化方法创建镜头、监听器与像素画布。切换窗口会暂停，按 P 恢复。点选场景 Scene 不会直接控制游戏。

| 场合 | 控制 |
|---|---|
| 标题 | Enter 战役，1–5 单关，T 示范，Tab 时间实验，H 帮助，Esc 退出当前层。|
| 实战 | WASD 开艇，鼠标指向，左键连发。方向键同时瞄准与连发。按住 J 锁定最近敌人开火，掩体仍会挡住。右键或 K 召回。空格冲刺，P 暂停，R 重开本关。|
| 读界面 | 金色圆表示在库。右尖括号是飞出，加号是停驻，左尖括号是回程。半速 L，音效 U，几何框 B。虚线会在射击前冻结。粉线指向保护主机的继电器。|
| 结算 | 胜利 Enter 下一关，战役结束 Enter 新战役。败北或超时 Enter 本关重试。练习结算 Enter 仍为该关。R 直接重试，V 复盘。|
| 回放 | T 看本关无伤示范，1–5 换关，G 切换普通与无伤。V 从当前局最后一刻开始。P 播放或暂停，A/D 或左右逐刻，J/K 前后事件。非终局 Enter 接手，P 解除暂停。取用示例会进入练习，个人录像接手保留原模式。Esc 不接手直接返回。|
| 实验 | 左右改召回时刻，上下改上行前等待，参数改变自动定位到最近接触。A/D 看前后刻，C 定位最近，R 回到默认，Tab 退出。黄色圆是将装甲半径加上轮半径后的接触边界，标点是轨迹最近处。|

## 批处理

先关闭打开同一工程的编辑器。PowerShell 工作目录设为本包根，即能看到 Reference、Kit 和 Proof 的目录。把 `$unity` 设为本机 Unity.exe 的完整路径，下例假设可在 PATH 找到它。先运行 Verify，再运行 Play。Play 自行在进入真实播放模式后退出，不要追加 `-quit`。输出日志各自写入工作目录。

```powershell
$unity = (Get-Command Unity.exe -ErrorAction Stop).Source
$p = (Resolve-Path -LiteralPath .\Reference).Path
$log = Join-Path (Get-Location).Path 'verify.log'
$play = Join-Path (Get-Location).Path 'play.log'
Start-Process -FilePath $unity -WindowStyle Hidden -Wait -PassThru -ArgumentList "-batchmode -nographics -projectPath `"$p`" -executeMethod Coilwake.Rigger.Verify -quit -logFile `"$log`"" | Select-Object ExitCode
Start-Process -FilePath $unity -WindowStyle Hidden -Wait -PassThru -ArgumentList "-batchmode -nographics -projectPath `"$p`" -executeMethod Coilwake.Rigger.Play -logFile `"$play`"" | Select-Object ExitCode
Select-String -LiteralPath $log,$play -Pattern 'COILWAKE:'
python -I -B -S Proof/verify.py "$p"
```

全部成功须两个 ExitCode 为 0 且日志含 RESULTS 中的终局行，Python 退出 0。GUI 也可从 Coilwake 菜单执行 Run acceptance。此菜单只做 Verify。

### 文件与对照

- Verify 生成 `Reference/LocalProof/flight.tsv`（输入、逐刻状态）、`marks.csv`（事件）、`arrival.csv`（终局）、`recall.csv`（参数扫描）。`Reference/LocalFrames` 中生成 70 张画面。第二次运行会刷新同名的验收产物。
- `python -I -B -S Proof/verify.py` 不带工程路径时，只根据题目素材与输入段复算，不会声称已观察 Unity。
- 带路径时逐项读回。定点数状态与事件必须精确相同。PNG 字节基准用于给定编辑器版本。其他系统的图像编码差异需另查，不能仅凭近似图判断规则通过。
- 失败定位可复制 LocalProof 到另一目录的 LocalProof 子文件夹，在副本的 flight.tsv 找开头三列为 1、5、518 的记录。第五列首组中第五个整数是艇体，改 6 为 5。将复算命令的路径改成副本的父工程目录，应先在该行退出 1。原始工程不动。

### 记录格式

plan 以 run、yard 分组，run=0 普通，run=1 无伤。段长 duration，运动 (dx,dy)，focus 从 1 起且为上一刻可见目标位置，0 表示不改瞄准。目标位置减去按移动方向推算的无阻挡普通走后位置得到相对瞄准，实战直接输入这个向量。bits 的 1/2/4/8 分别开火、召回、冲刺、辅助瞄准。结算后剩余指令忽略。marks 中槽和敌人从 0 起，无对象为 −1。flight 第五列以竖线分组，首组艇和全局，接着三个轮组、按编号排列的敌方组，末组是有序敌弹。完整字段顺序见 verify.py 的 World.state、Gun.state 与独立的 C# FreightLog.Snapshot。
