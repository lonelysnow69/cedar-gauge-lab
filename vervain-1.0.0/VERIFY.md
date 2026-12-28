# 复现与测试记录

本次环境为 Windows，Unity Editor 6000.7.0f1，Python 3.14.5，参考工程 Vervain 1.0.0。使用独立源项目和只含清单中 34 个工程文件的第二次导入。无 Library、机器配置、旧图像或临时文件依赖。以下记录只摘取测试标识行，避免泄露本机路径及授权信息。

## 无引擎时

在包含 Inputs、Reference 和 Evidence 的目录运行下列命令，用标准库核算给定动作。它仅读取本地两份输入，生成所有候选后才打开观测表。不同字段或行数不符会抛出异常并给出位置。

```text
python -I -B -S Evidence/verify_windows.py
```

本次输出节选如下。

```text
grove 6 leg 2 passes 3 release 29,56,57
grove 6 leg 3 passes 14 release 24,25,26,27,28,29,30,31,32,35,36,37,38,39
MATCH 1134 rows 15876 fields 347 complete 787 failed 92645 ticks
```

sweep.csv 每行一组固定手势与释放偏移。前五列为园、段、偏移、是否完成、错误原因。ticks 是停止刻，pollen_tick 是首次取得时刻，catch_tick 是挂上时刻，0 为没有。pulls 与 trims 为受力和主动收线的次数。最后四列为脚底水平、脚底高度、横向速度与竖直速度，均用子单位。着陆时速度归零。

## Unity 验证

将 PowerShell 的 $Unity 设为自己已安装的 Unity.exe 完整路径。关闭使用同一工程的编辑器，先执行 Verify，再执行 Play。两次执行分别指定不同日志。第二条让 Play 完成观察后自行退出，不加 -quit。

```powershell
$Project = (Resolve-Path -LiteralPath 'Reference').Path
$LogA = Join-Path (Get-Location).Path 'verify.log'
$LogB = Join-Path (Get-Location).Path 'play.log'
$A = '-batchmode -nographics -projectPath "' + $Project + '" -executeMethod Vervain.Trials.Verify -logFile "' + $LogA + '" -quit'
$B = '-batchmode -nographics -projectPath "' + $Project + '" -executeMethod Vervain.Trials.Play -logFile "' + $LogB + '"'
$Check = Start-Process -FilePath $Unity -ArgumentList $A -WindowStyle Hidden -PassThru -Wait
$Check.ExitCode
Select-String -LiteralPath $LogA -Pattern 'VERVAIN:'
$Run = Start-Process -FilePath $Unity -ArgumentList $B -WindowStyle Hidden -PassThru -Wait
$Run.ExitCode
Select-String -LiteralPath $LogB -Pattern 'VERVAIN:'
```

本次干净项目目录的实际标记行与进程退出码如下。

```text
0
VERVAIN: assertions=354662 polls=2135 sim=1539 planted=347 missed=787 traced=92645 viable=29,56,57
VERVAIN: plates=30 grove=6 leg=2 first=10 last=72
0
VERVAIN: focus loss=paused return=paused resume=manual tick=37
VERVAIN: play started 6000.7.0f1 saved=37 pollen=1
VERVAIN: play pass polls=2135 seeds=18 d57=6127 d29=6494 d30=water72 guide=42 restored=37
```

第一个进程运行 354,662 次布尔断言，含 92,645 个模拟刻的多项逐刻检查，不能将断言数视作独立试玩人数。每段活动刻合计 1,539，加 18 次段首确认和 17 次各 34 刻的停留，合计 2,135 个输入。标准通关使用真实状态机输入。孤立边界测试会明确构造局部状态。

第二个进程打开实际场景进 Play。在普通控制器先走 38 个按键采样到第 37 刻，用 Unity 的 SendMessage 分别触发失焦和回焦回调。两次都尝试推进，检查角色仍停在第 37 刻、花粉保留且须手动恢复。这项测试验证控制器回调，不涉及操作系统窗口切换。恢复后进入演示，由正常 Update 循环运行全程。在演示中打开第六园第二段，先后检查 57、29、30 三次结果，重放到 42。关掉手册后回到示范第 1,908 个采样，再退出示范，原局仍在第 37 刻且已获花粉。没有把预设输入当成真人操作。

## 画面

Verify 通过绘制游戏实际使用的像素缓冲生成 LocalFrames 目录，含 30 张 600×360 原生 PNG。首份与干净项目的 30 对图片逐字节一致。跨系统如编码不同，应核对画面读数。vine-1445.png 为第五园第一段收线，vine-6029.png、vine-6030.png、vine-6056.png 为第六园第二段的不同候选。vine-wrong.png、vine-easy.png 为首段相邻的两个偏移。图片由命令重建，不要求访问外部图床。

|园|三段有效松手偏移的个数|基准示范开始采样|
|---|---|---|
|1|35、35、35|1、101、201|
|2|29、21、23|301、395、513|
|3|24、10、10|614、714、847|
|4|20、17、16|966、1115、1230|
|5|19、12、14|1391、1524、1640|
|6|10、3、14|1792、1908、2059|

对于 d=29，横坐标为 6494 个子单位，落在 [6032,6672] 的闭区间内。d=30 飞过花朵，终止横坐标为 7386 个子单位。手册测试每个候选均独立重开，不继承前一个试验的速度与姿态。
