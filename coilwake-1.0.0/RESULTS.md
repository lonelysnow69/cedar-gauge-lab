# 执行证据　Coilwake 1.0.0

从 46 份白名单源文件建新目录。保留场景、元数据、编辑器版本和三个内置模块清单，不带工作缓存。按 RUN 的两个入口各跑一遍，以新目录作为工程参数。测试命令退出均为 0。编辑器接受输入，试验驱动在 Play Mode 中每次更新最多调用 12 次正式游戏的逻辑入口并取样渲染，时间以 60 Hz 规则刻计。没有模拟操作系统鼠标点击，也不据此推断帧率或真人手感。

## 编辑器日志摘录

```text
COILWAKE: editor 6000.7.0f1 geometry, flight, replay assertions 597527
COILWAKE: six cues in range, ten flights, 2013 recall trials
COILWAKE: printed 70 frames
COILWAKE: Play active 6000.7.0f1 screen 768x432
COILWAKE: yard 1 ticks 202 hull 6 cuts 1 score 1754
COILWAKE: yard 2 ticks 421 hull 6 cuts 2 score 1934
COILWAKE: yard 3 ticks 380 hull 6 cuts 4 score 2450
COILWAKE: yard 4 ticks 658 hull 6 cuts 0 score 2171
COILWAKE: yard 5 ticks 690 hull 6 cuts 11 score 2920
COILWAKE: Play OK five yards, 2351 ticks, 11229 points, all hull intact
```

断言数包含向量、圆角相切的批量遍历和 100 组固定种子控制试验，并非独立关卡数。定点冲突试验有意在隔离对象上设置初始几何，十段通关只由正常控制驱动。

## 独立复算输出

```text
OK flights=10 ticks=4970 events=1494 comparedFields=547418
OK recall=2013 armor(0,2,4,6)=891,330,165,627
OK frames=70 size=768x432 byte-identical to tested Unity build
```

在副本仅更改一格艇体。标准输出先于终局检查报出下行，退出 1。

```text
FAIL run=1 yard=5 tick=518 group=1 field=5 expected=6 got=5
```

## 为什么一刻会改变结果

第一关装甲中心 (597,218)，半径 15。轮半径 8。比较中心距平方与 23²=529。向右连续发射，随后从第 22 刻起向上走。

| 召回 | 检查刻 | 轮从哪到哪 | 最近子步 | 最近点 | 距离平方 | 装甲余量 |
|---:|---:|---|---:|---|---:|---:|
| 57 | 62 | (604,196) → (581,191) | 2 / 24 | (602,196) | 509 | 0 |
| 58 | 63 | (604,195) → (581,190) | 2 / 24 | (602,195) | 554 | 6 |

首行两个端点分别是 533 和 985，均大于 529。子步 1 就已进入有效范围，子步 2 离中心更近。只比较两端会误报未命中。第二行只把上行也推迟一刻，最近点立刻回到 (602,196)。完整扫描对每个 d，召回 32–36 余 4，37–46 余 2，47 至 57+d 击破，58+d 至 92 余 6。该规律只概括第一关这组输入。游戏并未用区间决定命中。

可打开由 Verify 生成的 yard-6057.png 和 yard-6058.png 核对，yard-0000 为封面，0001 为操作卡，0002 至 0005 为暂停、失败、战役完成及回放。其余四位编号的首位表示关卡，后三位是无伤路线中的逻辑刻。完整逐关结果见 [arrival](Proof/arrival.csv)。
