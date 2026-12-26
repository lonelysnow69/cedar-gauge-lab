# 风脉井 1.0.1 · 复测与失败判据

## 不运行任何外部脚本

在 Windows 上用已授权的 Unity Editor 6000.7.0f1（ea2b73bb28cf）打开 Reference。等待导入完成，退出 Play 后用 **Skyrill → Verify all three routes**。若 Console 不显示最终的 SUITE PASS，先检索第一条 SKYRILL CHECK 或 REVIEW FAIL。32 个画面输出到工程下的 ProofLocal（9 个）和 ExtraProof（23 个），三份 CSV 也在 ExtraProof。选做的 **Export full replay data** 在 ReplayLocal 生成三份 RGB 增量数据。

双击 Assets/Quarry.unity，进入 Play，点 Game。按 T 启动内置示范，P 暂停，按一次 N 应只前进一个 INPUT。过场不增加 TICK。再按 P 继续，最终 12/12、FALLS 0、TICK 901。按 T 返回原局。手动试玩请按 [RUBRIC.md](RUBRIC.md) 另行评分。

## 在空目录自动复测

在 Windows 上新开 PowerShell 7 终端，当前目录为完整解压后包含 Reference 和 ReviewKit 的文件夹。下列三个入口按需要选用。第三个入口在本机临时目录只复制 32 份工程输入。脚本不下载工具、不改执行策略，不操作打开的工程。每次编译规则请用新开的 PowerShell 7 进程。

```powershell
.\ReviewKit\Run-Checks.ps1 -CheckFilesOnly
.\ReviewKit\Run-Checks.ps1 -LogicOnly
$Unity = Read-Host 'Unity.exe path'
.\ReviewKit\Run-Checks.ps1 -Unity $Unity
```

提示输入路径时粘贴本机 Unity.exe 的完整路径，无需补引号。第一条核对题面、工程和文档 41 个 SHA-256。第二条用 Add-Type 在内存中编译纯 C# 规则及测试，按键复算三条路线，输出 CSV 并与随包记录逐字节比对。第三条验证实际工程导入、规则、像素、CSV 和 Play。菜单内复测不需要 PowerShell。免 Unity 的规则检查不覆盖键盘焦点、实际窗口和图像。

若要直接运行 Unity 批处理，关闭占用该工程的编辑器，把 P 替换为 Reference 的绝对路径，L 替换为已存在的可写目录，首项换成本机编辑器路径。两条分开执行，Play 会自行退出。

```text
Unity.exe -batchmode -nographics -projectPath "P" -executeMethod Skyrill.PostCheck.Verify -logFile "L/Verify.log" -quit
Unity.exe -batchmode -nographics -projectPath "P" -executeMethod Skyrill.PostCheck.Play -logFile "L/Play.log"
```

两个退出码均应为 0。Verify 运行 1,053 次基础断言（包含 47 次定点断言），再进行独立边界检查和三次整局输入重放。Play 进入真实场景的更新循环，使用和 T 相同的示范入口。必须同时看到 `SUITE PASS 1.0.1 routes=3 inputs=3639 frames=32` 和 `PLAY PASS demo=997 userTicks=0 falls=0`，实际输出见 [RESULTS.txt](ReviewKit/evidence/RESULTS.txt)。

## 逐步证据

|路线及 CSV|输入步|四门累计计时|结果与重点|
|---|---:|---|---|
|[零失误](ReviewKit/evidence/baseline.csv)|997|200、399、596、901|12 枚、0 失误。第 53 步在 (127.4375,161) 收到首枚。输入步 821、850、943 依次为 10、11、12 枚|
|[旗台复活](ReviewKit/evidence/recovery.csv)|1,446|318、593、817、1165|12 枚、2 失误。第 367 步触刺，395 回旗台且保留两枚。第 589、590 步在第二室手动重开，4 枚变 3 枚|
|[踏板恢复](ReviewKit/evidence/fracture.csv)|1,196|200、399、795、1100|12 枚、1 失误。第 613 步落在脆板，642 碎裂，698 回旗台，761 仍不可站，762 恢复，812 再次落脚|

复算第三条路线只需取 Tour.Demo 的前 613 步，随后松开所有键 149 步，再按第 564 至 997 步的原输入。所有序号从 1 起算。两版使用相同按键的[踏板状态对照](ReviewKit/evidence/comparison.csv)列出第 613 至 812 步。第 698 至 761 步共 64 步的支撑差异，可在[回放](逐步回放.html#fracture-698)直接查看。早期版本的复活清空了踏板状态，本版仅在开局、进新室或按 R 重开本室时清空。

三份表每行对应一次 Run.Step 调用。keys_mask 按位相加，1 左、2 右、4 跳、8 换相、16 下、32 重开、64 暂停、128 新局。clock 为总计时，room_tick 为本室计时。过场、暂停及手动重置所在步不计时。platform 为从 0 开始的平台索引，−1 代表无支撑。fragile_age 的 1 至 29 可承重，30 至 149 破碎，0 未触发或已重置。fragile_solid 同时考虑相位，−1 表示本室没有脆板。loss 表示当前失败原因。三次终局后均另测 Enter 重开。

## 边界和偏差定位

- R2、R4 检查离台宽限 6 步、预输入 7 步、长短跳 69/23 像素、禁止二连跳、侧面擦过不上吸、换相间隔 9 步与 10 步的边界。
- R3 检查 72 个铆钉边界和 192 个门禁组合。已站到对应实体平台，距铆钉中心严格小于 11 像素才计数。门要求本室三枚、站在门台、距离至多 14 像素。
- R5–R7 实测活动台周期 192 步，20 步带动 10 像素。检查两室喷气共 288 个相位、四处旗标、复活过程和 181 步暂停。窗口矩形计算覆盖 320×180、800×600、1920×1080、1080×1920、2560×1080 和 1365×767。5、24、30、60、90、120、144、240 为注入播放控制器的模拟刷新率，并非硬件性能跑分。
- R8 边界测试会刻意设置初始状态。三条整局均从 new Run() 仅输入按键，不改坐标或跳关。32 张图里 31 张为对应路线关键帧，held-53 为冻结示范并单步到 53 的界面。记录核验见 [frames.sha256](ReviewKit/evidence/frames.sha256)。
- 出现命令失败、预期记录缺失或数值不同，请记下首个差异、Unity 版本、输入步、房间、操作、期望值及实际值。排除改动文件、错误版本、游戏窗口失焦和键盘模式后，在新目录重试。不要把原始系统日志或授权数据作为游戏语料。

**判定**　按 R1–R9 逐行评分，至少 90 分且 R1、R3、R6、R8 全部通过。画面与键盘由验收者在 Game 视图判断。五项交付材料独立检查。
