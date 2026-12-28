# 潮印社 · Tide Prints 1.0

一套围绕双色套印制作的困难解谜闯关开发题。20 关，四章，最短路线从 1 步到 16 步。用原生 Canvas 2D 画出大版与样纸。无需网络、账号或 npm 包。

## 拆分与启动

- 单发给受测者 TASK.md 和 seed 文件夹。seed/index.html 是空版，typecase.svg 是四枚样章，plates.json 是 20 关起点、目标与轮位。起始文件不含最短解。
- 评测者保留 game、qa、notes、proof 和本说明。现代桌面浏览器直接打开 game/index.html。要求支持 Canvas 2D、Path2D、Pointer Events、requestAnimationFrame、dialog、现代 JavaScript。页面只读取同目录脚本、矢量图和样式。若浏览器限制本地文件，在项目根目录执行 `python -m http.server 8126 --bind 127.0.0.1`，访问 `http://127.0.0.1:8126/game/`。结束后在终端按 Ctrl+C。
- 建议使用 Node.js 18 以上执行 JavaScript 测试。另用 Python 3.10 以上从坐标变化独立求解，无需安装第三方模块。测试命令从本目录运行。原始记录为 Windows、Node.js v24.24.0、Python 3.14.5。
- 随包 29 个文件，其中第 29 个是额外的浏览器验收程序。实测使用 Microsoft Edge 159.0.4402.78 的无窗口模式，浏览器的精简引擎标识为 HeadlessChrome/159.0.0.0。直接玩不需要安装 Python 或 Node.js。

## 一分钟上手

第一版按 1。看朱日顺时针转，靛浪逆时针转，中心出现紫色叠印，得到第一张朱印。点下一版，按 1、2。接下来试着只看一层，在心里想好另一层会去哪里。

- 按铜钮、下方标号或数字键。红弧带动朱，蓝弧带动靛。数字两旁有点的是同号联动。单号键同时驱动两组，算一步。色版内固定的四格各转四分之一圈。反向操作可按三次正转，也可按 Z 退一步。
- 朱日与靛浪按钮分别单看一层。重叠处同时出现太阳和浪头。空白有细小十字。错位数始终按完整两色版的不同格数计算。只看一层时另一层仍随轮转动。
- H 给出一步提示。版面在某条已证明的最短路上时，直接取该路线的后缀。偏离时限深搜索 8 步，每侧最多 3500 个状态。若没找到，提示撤回，不会把近似距离显示成最短路。连续按提示操作能回到有确定路线的版面。
- R 重新装版。胜利后 N 进入下一关，末关打开版簿。任何时候可选关，切换到另一版时丢弃当前未完成的走法。当前关号及已通关的最佳步数保存在本机的 tideprints.1.album 项。浏览器拒绝存储时退回内存记录。刷新后不会恢复未走完的步骤。
- 最少步数完成盖朱印。超过步数完成盖靛印。已获得的较好成绩不会被覆盖。关底允许撤回重试。

## 复查

~~~text
node qa/check.cjs
python -B qa/measure.py
node qa/adapter.cjs
node qa/cuts.cjs
node qa/preview.cjs 10 - check
node qa/preview.cjs 10 5 check
node qa/preview.cjs 20 141314314241323 check
node qa/preview.cjs 20 1413143142413235 check
python -B qa/browser.py
~~~

qa/preview.cjs 接收关号、无分隔的编号序列、输出模式。空序列用减号。check 以文本打印状态。press 和 goal 将大版或样纸的 SVG 发到标准输出。后两种模式的第 4 个参数为墨层（1 朱、2 靛、3 合色），第 5 个参数是要高亮的钮。只重放有效操作，空转或通关后的多余动作会报错。

qa/solutions.json 列出所有答案、最少步数和最短路条数。qa/run.txt 含原始命令与运行输出。qa/playtest.md 是完整评分表。proof 包含第 1 关开局、第 10 关按 5 后、第 20 关最后一步前及末版样纸。SVG 来自与页面相同的绘图指令，不包含浏览器的外层菜单。

### 在浏览器里验收

运行上面最后一条命令，或用 `python -B qa/browser.py --browser "浏览器程序路径"` 选择已安装的 Edge、Chrome 或 Chromium。在普通桌面账户下运行，需允许写入工程的上级目录和本机临时端口。程序只在回环地址临时提供测试页及 game 下的 8 个静态文件。它以独立空白配置启动无窗口浏览器，结束时关闭本机服务、清理临时配置。不会使用玩家的进度，也无需下载驱动。

测试父页在独立画框中加载未经改写的 game/index.html。它用 DOM 事件按键、点击编号和画布坐标，从第一关走到末关。每步用查看墨层按钮结束过渡，抽取画布内各格的主色，与 Python 按坐标独立计算的局面比对，逐次核对错位数、用步和通关状态。另查 8 种窗口尺寸及一次窄屏胜利布局，刷新后回看版簿。通过需进程退出码 0，出现 PASS、20 版、175 次有效操作、175 次画面比对、9 次布局检查、保存 20/20。若失败，以 FAIL 后的关号、步号或检查项为起点。此项测试不衡量物理触屏手感或动画帧率。

## 实现入口

game/press.js 负责两色版置换、错位距离和双向按层搜索。game/book.js 将两份 JSON 写成可用本地脚本直接读取的表，避免跨源请求。game/session.js 管理操作历史、只读提示、评分和存档。game/cuts.js 同时输出 Canvas 绘制指令和 SVG。game/shop.js 负责输入控制和界面。game/index.html、game/shop.css、game/bay.svg 提供工作台、排版和海湾插画。

notes/01-design.md 是最初的装版思路，notes/02-review.md 包括设计迭代、验证方法和程序试玩反馈。RIGHTS.md 列出来源和授权。
