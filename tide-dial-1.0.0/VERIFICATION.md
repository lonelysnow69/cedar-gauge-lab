# 复现与验收记录

Windows 桌面，Unity Editor 6000.7.0f1，版本修订 ea2b73bb28cf。仅复制 Reference 下的 32 个文件到空目录。首次导入前无 Library、Temp 和用户设置。关闭占用同一个目录的编辑器。将 Unity.exe 替换为已安装的编辑器路径。用含 Assets 子目录的完整路径替换 P，用可写输出目录替换 OUT。等待第一条命令退出后再运行第二条。两条命令均使用项目自己的代码。

```text
Unity.exe -batchmode -nographics -projectPath "P" -executeMethod Tidedial.Proof.Verify -logFile "OUT/verify.log" -quit
Unity.exe -batchmode -nographics -projectPath "P" -executeMethod Tidedial.Proof.Play -logFile "OUT/play.log"
```

### Verify

编辑器内也能通过 Tide Dial 菜单的 Run checks and print frames 执行。先调用 Judge.Verify，再从初始状态走整段重放并输出图像。程序复现的输出正文如下。

```text
TIDEDIAL: pass checks=1292 isolated=76 frames=1208 steps=992 lights=3,7,11,16,22 bells=192,439,707,950,1208 dives=164 falls=0
TIDEDIAL: frames=16 extra=2 lit=22 age=992 reverse=1
```

1,292 是执行断言的次数。76 次独立断言包括边界、倒带和书签，另有逐输入步及每面终点核对。五次回旗输入步为 192、439、707、950、1,208。四段换场各 54 步，1,208 减去 216 得到 992 个计时步，屏幕最终显示 00:16.53。dives 记录有俯冲键按下的步数，非俯冲动作次数。整局无重开、倒带、碰撞失败或改坐标。定点测试单独设置局部条件，不算作通关记录。

### Play

第二条命令不加 -quit，等待程序完成。打开场景并进入实际 Play 模式。初始玩家先走前 30 输入步，进入示范，逐步走完 1,208 个输入，由 Cabinet.Update 驱动。随后通过与书签、单步相同的入口前后检查并退出。实际输出如下。

```text
TIDEDIAL: Play Unity 6000.7.0f1 player=30 lit=1
TIDEDIAL: Play pass inputs=1208 seek=849-850-849 originalAge=30 originalLights=1 originalAngle=427/8
```

只有恢复为 30 步、1 盏灯、427/8 度才通过。两个程序正常退出码均为 0。若没有此输出，检查完整版本、项目路径和资源导入是否结束。不要把单独的编译成功当作完成运行。

### 检查输出图

项目目录下生成 LocalFrames。16 个标准观测点为 0000、0019、0030、0113、0263、0420、0580、0819、0849、0850、0872、1034、1094、1165、1184、1208。另有 rewind 和 keys。均为 544 × 306 的游戏像素图。文件名前缀为 dial-，扩展名为 .png。运行会更新同名图。可在不登录任何在线服务的情况下重新生成。

|观察点|预期|
|---|---|
|0000|第一面，起点，未亮灯|
|0030|第一盏，角度 427/8 度，半径 74|
|0849|第四面 LOCAL 0088，红色潮台仍实体，站在第 3 号弧台，累计 14 盏|
|0850|LOCAL 0089，潮台失去支撑，脚半径由 74 变为 73.75，亮灯数不变|
|rewind|由 850 在真实游玩模式倒带一步回到 849 的物理状态，余额 179|
|1184|全部灯已亮，尚未回旗，不能结算|
|1208|回旗后胜利，22 灯、5 面、0 失误|

输入压缩数据在 Tape.Data。每项由按键数值与持续步数组成。逆时针 1、顺时针 2、跳 4、俯冲 8，组合相加。首跳为 `2:5 6:22 5:3`。操作者可用这段序列核对 Motion 和输入 CSV。上面的 Play 调用演示与观察入口，没有模仿物理按键。显示、焦点与手感仍可按 TRIAL 在有窗口的编辑器复核。
