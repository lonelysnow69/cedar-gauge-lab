# 复验记录

Windows x64，Unity 6000.7.0f1 (ea2b73bb28cf)，CPython 3.14.5。只复制 50 个参考工程文件到未导入的 Confirm。未带 Library、日志、编辑器缓存或之前生成的图片。下列为实际执行的命令入口与日志摘录。用 P 表示该副本绝对路径，OUT 表示项目外可写目录。Unity.exe 换成已安装的编辑器程序。直接复跑交付目录时用 Reference 代替 Confirm。路径含空格要保留引号。

```text
Unity.exe -batchmode -nographics -projectPath "P" -executeMethod Moonfold.Checks.Verify -logFile "OUT/confirm-verify.log" -quit
MOONFOLD: verify on 6000.7.0f1
MOONFOLD: print OK
MOONFOLD: Verify OK checks=1927470 goldSteps=95 depths=95 edges=451885 conflicts=17023 walk=9600 forks=1252
Exiting batchmode successfully now!
```

Verify 退出 0。checks 是断言执行次数。同一条性质可在很多状态下验证。edges 枚举每幕初见深度严格小于金标的所有状态的五个方向或等待操作，含撞墙及无位移，共 90,377 个起始状态。conflicts 是其中同格或互换受阻的数量。walk 是另外 9600 条界面历史输入。

```text
Unity.exe -batchmode -nographics -projectPath "P" -executeMethod Moonfold.Checks.Play -logFile "OUT/confirm-play.log"
MOONFOLD: demo to live, focus after win, plan inspection and act 7 round trip OK
MOONFOLD: Unity 6000.7.0f1 pointers=260 gate=9 vs 10 rollback, pause, audio switch, demo, retry OK
MOONFOLD: 1 URUU 1,3,0,0,0
MOONFOLD: 2 URDLDD 18,17,2,0,0
MOONFOLD: 3 DRURRDLD 16,13,13,0,0
MOONFOLD: 4 UDLLUURRRD 16,18,2,0,3
MOONFOLD: 5 DUL.DLRUULULRD 25,29,11,0,1
MOONFOLD: 6 UUDRDRRURLDLLUURD 25,9,11,0,3
MOONFOLD: 7 RULUUURRRURLDDRD 29,26,57,0,3
MOONFOLD: 8 RDRRDDRRDRDUUULUDUUR 19,9,25,0,5
MOONFOLD: Play OK 8 gold, 95 cues, 32 clicks, 63 keys, 203 frames
```

Play 退出 0。末尾五个数是狐狸格号、白兔格号、原始纸带五进制编码、余星掩码、破损掩码。32 次点击和 63 次按键指程序按指针坐标或 KeyCode 走与实际交互相同的映射和输入入口。203 是本次播放中向运行纹理提交画面的次数。260 个坐标检查来自 20 种宽高组合中的五个指令、七个底栏按钮和一个外部点。

```text
python -I -B -S Proof/check.py Confirm --prints
1 URUU gold=4 paths=8 edges=100
2 URDLDD gold=6 paths=1 edges=2330
3 DRURRDLD gold=8 paths=1 edges=4505
4 UDLLUURRRD gold=10 paths=9 edges=20775
5 DUL.DLRUULULRD gold=14 paths=1 edges=123710
6 UUDRDRRURLDLLUURD gold=17 paths=3 edges=102630
7 RULUUURRRURLDDRD gold=16 paths=1 edges=118725
8 RDRRDDRRDRDUUULUDUUR gold=20 paths=9 edges=79110
OK steps=95 depths=95 edges=451885 conflicts=17023 walk=9600 forks=1252
OK probes=32
OK reference prints=24
```

Python 退出 0。两次独立工程运行的四个 CSV、24 个 PNG 和 24 个 JPG 均逐字节比较一致。PNG 用于版内复现，JPG 便于预览。输入差异另做反例，在独立副本把第三幕第 4 拍的白兔格号由 9 写成 10，其余保持不变。检查器的实际错误行如下。

```text
FAIL steps.csv line 15 hare: got '10', expected 9
```

原始文件保持不动。探针适配器另从 Stage.cs 与 Route.cs 编译，运行命令见 RUN。对导出的 32 行执行 --grade 实得 `OK probes=32`。第三幕 625 个四拍前缀逐一对照局部样例，白兔最终在 9 号格的只有 DRUU、DRUR、DRUD、DRUL、DRU.。

## 补充试验

按 RUN.md 的适配器命令生成答卷。两组输入都取种子 8233。下面是运行判题器的实际输出。64 条用于快速试验，4096 条涵盖每幕 512 组操作，操作串长度范围为 1 至 90。以相同编号对应 C# 与 Python 两种实现，比较每例的十个结果字段。

```text
python -I -B -S Proof/check.py --grade reply.csv --cases hidden.csv
OK probes=64
python -I -B -S Proof/check.py --grade stress-out.csv --cases stress.csv
OK probes=4096
python -I -B -S Proof/check.py --grade mutant.csv
FAIL mutant.csv line 15 T14 hare: got '10', expected 9
```

第三条故意把原答卷 T14 的 hare 写成 10，检查器按要求非零退出。另将 32 行倒序并加上 UTF-8 BOM，按编号核对仍通过。共测了 16 份坏答卷，包括十项状态分别写错、缺行、重复、替换编号、多列、多行和空行，均拒绝。

第七幕检查命令为 `python -I -B -S Proof/check.py --trace 7 'RULUUURR<>'`。截取实际输出的表头和最后三行。

```text
op,key,beat,fox,hare,tape,dark,gone,opened,win,out,redo,flags
8,R,8,15,19,URR,7,1,0,0,0,0,640
9,<,7,14,13,UUR,7,0,1,0,0,1,1088
10,>,8,15,19,URR,7,1,0,0,0,0,640
```

播放模式下在第八拍点 V 切简图，核对 `fold-1708.png` 顶栏。再撤销、重做，程序断言两只纸偶、队列、踏板、撕裂与重做状态。屏幕操作与命令行判题使用不同实现。
