# 冷启动与验收

实测 Windows x64，Unity Editor 6000.7.0f1，旧 Input Manager，CPython 3.14.5。建议使用相同版本。需要可运行的已激活编辑器。工程只声明内置 audio、imageconversion 和 imgui 三模块，不需要商城资源、可选渲染管线、云端密钥或外接手柄。没有随包分发 Unity 或 Python。

## 手玩

将项目复制到新目录，不要让另一个编辑器同时打开它。在 Unity Hub 添加 Reference。等首次导入完成，打开 `Assets/Playhouse.unity`，按 Play 并聚焦 Game。场景无预置对象。`House.Raise` 在场景载入后生成相机和操作台。正常主界面有红色幕布、两只纸偶和 ENTER PLAY。以 1280 × 800 设计坐标等比显示，边栏留白。按键见 README。若手动改成只启用 Input System，需恢复旧输入管理器并按编辑器提示重启。

## 复验参考工程

关掉打开该工程的编辑器。在 Windows PowerShell 把当前目录切到含 Reference 与 Proof 的作品根目录。将 unity 变量指向已安装的编辑器。日志文件名供选择，另一次重跑可改名。

```powershell
$unity = 'Unity.exe'
$project = (Resolve-Path -LiteralPath 'Reference').Path
$log1 = Join-Path (Get-Location).Path 'verify.log'
$log2 = Join-Path (Get-Location).Path 'play.log'
$arg1 = '-batchmode -nographics -projectPath "' + $project + '" -executeMethod Moonfold.Checks.Verify -logFile "' + $log1 + '" -quit'
$arg2 = '-batchmode -nographics -projectPath "' + $project + '" -executeMethod Moonfold.Checks.Play -logFile "' + $log2 + '"'
foreach ($arguments in @($arg1,$arg2)) {
    $job = Start-Process -FilePath $unity -ArgumentList $arguments -PassThru -Wait -WindowStyle Hidden
    if ($job.ExitCode -ne 0) { throw "Unity exited $($job.ExitCode)" }
}
Select-String -LiteralPath $log1,$log2 -Pattern 'MOONFOLD:'
python -I -B -S Proof/check.py Reference --prints
```

Verify 在编辑模式执行，再生成 LocalChecks 与 LocalFrames。Play 真正进入编辑器播放模式，驱动与正常交互共用的 House 入口。它在试验完成后主动退出，不能额外给 Play 加 `-quit`。两条命令串行运行。若不需要渲染摘要复验，只要检查行为，可去掉 Python 最后的 `--prints`。可另用 `Moonfold.Checks.Build` 作为八幕最短路线快检，与 Verify 一样带 `-quit`，这个入口不生成安装包。

## 单测答卷接口

如果答题者提供了 `Kit/start.md` 所述格式的 32 条最终状态，例如 `answers.csv`，可只运行这一条。无须给对方参考工程。

```text
python -I -B -S Proof/check.py --grade answers.csv
```

另附 `Proof/Probe.cs`，演示怎样用同一套 C# 规则输出。设 M 是编辑器 Data 下的 MonoBleedingEdge 绝对目录。使用 PowerShell 7，以 UTF-8 保存结果，不要用旧版 PowerShell 的 UTF-16 重定向写 CSV。

```powershell
$mono = Join-Path $M 'bin/mono.exe'
$csc = Join-Path $M 'lib/mono/4.5/csc.exe'
$s = 'Reference/Assets/Moonfold'
& $mono $csc -nologo -optimize+ -langversion:9 -out:Probe.exe "$s/Stage.cs" "$s/Route.cs" Proof/Probe.cs
& $mono Probe.exe Kit | Set-Content -LiteralPath answers.csv -Encoding utf8NoBOM
python -I -B -S Proof/check.py --grade answers.csv
& $mono Probe.exe Kit --cube | Set-Content -LiteralPath cube.csv -Encoding utf8NoBOM
```

最后一条枚举第三幕开头全部 625 种四拍输入。投标单页仅用于直观对照，工程和测试不读取网页。判断参考版通过要同时看退出码、日志中的成功行、Python 复算和试玩。设备音效、实体按键及缩放后的阅读体验仍需手玩。

## 无需启动编辑器即可核对的数据

只用 Python 标准库运行以下三条命令。第一条读取包内评测表，逐层重算关卡状态、最短路线、路径数、逐拍结果和预设探针。第二、三条逐拍输出实例。引号内的 `<` 和 `>` 分别是撤销和重做，必须原样传入。

```powershell
python -I -B -S Proof/check.py --audit
python -I -B -S Proof/check.py --trace 3 DRUR
python -I -B -S Proof/check.py --trace 7 'RULUUURR<>'
```

若答卷与参考解不一致，先用 `--trace` 找到最早不同的一行。再看 [事件位表](Proof/format.md) 区分动作受阻、过门和掉纸。只检查了数据时，验收单的“Unity 冷启动”和“实际可玩”两栏留空。

## 在未见过的输入上验收

固定题面下，评测者自行换一个 0 至 4294967295 之间的整数，记录这个数并保留输入文件。下面给出可完全复跑的样例。在上节已编译适配器的 PowerShell 7 环境中执行。第一组生成 64 条短样本，第二组生成 4096 条长短混合操作。两组都只输出输入。

```powershell
python -I -B -S Proof/check.py --make 8233 | Set-Content -LiteralPath hidden.csv -Encoding utf8NoBOM
& $mono Probe.exe Kit --cases hidden.csv | Set-Content -LiteralPath reply.csv -Encoding utf8NoBOM
python -I -B -S Proof/check.py --grade reply.csv --cases hidden.csv
python -I -B -S Proof/check.py --stress 8233 | Set-Content -LiteralPath stress.csv -Encoding utf8NoBOM
& $mono Probe.exe Kit --cases stress.csv | Set-Content -LiteralPath stress-out.csv -Encoding utf8NoBOM
python -I -B -S Proof/check.py --grade stress-out.csv --cases stress.csv
```

测其他实现时，跳过示例中两条调用 Probe 的命令。请受测实现独立读取输入并提交结果，按实际文件名执行判题。不要从参考适配器复制结果。评审者应在本机保留参考工程、判题器和分值细目。不同答卷使用同一份输入。若要比较不同环境，直接复用保留的 CSV。每个进程都应检查退出码。
