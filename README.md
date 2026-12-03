# Unity 游戏源码与玩法算法 · Unity Gameplay Code

这里收录 281 款 Unity 游戏的 C# 核心玩法源码与算法示例，覆盖三消、塔防、颜色排序、跑酷等玩法。每个案例附有中文注释和对应的[开工铺](https://kaigongpu.com/)完整工程链接。

Explore C# gameplay code and game mechanics for 281 Unity games, including match-3 puzzles, tower defense, color sorting, and runners.

## 试玩三消交换与回退

在网页棋盘上点击相邻两格，观察一次成功消除和一次失败回退。教程解释了判定规则，并配有可独立编译的 C# 示例。

[在线试玩](https://joyplus-ln.github.io/kaigongpuGames/) · [阅读 Unity 三消教程](Games/1208-puzzle-match-kit-study/GUIDE.md) · [观看短录屏](https://joyplus-ln.github.io/kaigongpuGames/#walkthrough)

## 按玩法与算法找代码

| 玩法或算法 | 案例 | 代码看点 |
| --- | --- | --- |
| 三消算法 · Match-3 | [Puzzle Match Workshop](Games/1208-puzzle-match-kit-study/README.md) | 试换相邻方块，检测新三连，无匹配时撤销交换。 |
| 颜色排序与广度优先搜索 · Color Sorting, BFS | [Bead Bloom](Games/1018-bead-bloom/README.md) | 在拼豆棋盘上搜索相连的同色空格。 |
| 塔防与敌人波次 · Tower Defense, Enemy Waves | [King Bird Defense](Games/1135-king-bird-defense-study/README.md) | 按等待时间和波内间隔刷怪，处理波次结束。 |
| 射线检测与反弹 · Raycast Reflection | [Bankshot Bowling](Games/1016-bankshot-bowling/README.md) | 用碰撞点和表面法线计算保龄球反弹路径。 |
| 方块消除 · Grid Line Clearing | [Block Blast](Games/1024-block-blast-study/README.md) | 同时清空满行和满列，交点只计一次。 |
| 六边形网格路径 · Hex Grid Traversal | [Arrow Pop](Games/1011-arrow-pop/README.md) | 沿箭头逐格检查通路、障碍与变向道具。 |

## 阅读与使用

276 段摘录标有原工程文件路径和行号，可对照完整工程查看调用关系。5 段「原创示例」使用标准 C#，可独立编译。完整 Unity 工程的场景、资源和配套脚本可通过各案例的商品页获取。

## 游戏目录

### 益智解谜（152）

| 游戏 | 玩法标签 | 片段内容 | 完整工程 |
| --- | --- | --- | --- |
| [Amber Mosaic · 琥珀拼格](Games/1007-amber-mosaic/README.md) | 方块消除、拖放拼板、无尽挑战 | 在方块落下后查找已填满的行列，并决定消行或普通落块计分。 | [开工铺](https://kaigongpu.com/product/amber-mosaic) |
| [Colonyroute Workshop · 蚂蚁军团](Games/1008-ant-legion-study/README.md) | 画线解谜、路径规划、物理解谜 | 把画线新增点加入轨迹，并在障碍模式下为最新线段生成围栏。 | [开工铺](https://kaigongpu.com/product/ant-legion-study) |
| [Arrow Pop 箭头蹦蹦消](Games/1011-arrow-pop/README.md) | 箭头消除、顺序解谜 | 沿六边形箭头方向逐格试走，返回可移出、强制停止或被挡及经过的路径。 | [开工铺](https://kaigongpu.com/product/arrow-pop) |
| [Ball Craze: Sort Game · 颜色传送带分类](Games/1013-ball-craze-sort-study/README.md) | 颜色排序、传送带分拣、槽位管理 | 在托盘栏中寻找第一个还能接收指定颜色物件的托盘。 | [开工铺](https://kaigongpu.com/product/ball-craze-sort-study) |
| [Skybundle Studio · 彩球排序消除](Games/1015-balloon-sort-study/README.md) | 颜色排序、槽位管理、分层棋盘 | 从各列队首筛选能接收指定颜色彩球的盒子。 | [开工铺](https://kaigongpu.com/product/balloon-sort-study) |
| [Bead Bloom 豆豆开花](Games/1018-bead-bloom/README.md) | 颜色排序、拼豆拼图、像素填色 | 用广度优先搜索找出可以放回同色拼豆的连续空格。 | [开工铺](https://kaigongpu.com/product/bead-bloom?utm_source=github&utm_medium=referral&utm_campaign=unity_gameplay_catalog&utm_content=color-sorting) |
| [Beadgrove Studio · 拼豆](Games/1019-beadgrove-study/README.md) | 颜色排序、拼豆拼图、槽位管理 | 把暂存槽里的拼豆按颜色重新归组，并恢复原来选中颜色的选区。 | [开工铺](https://kaigongpu.com/product/beadgrove-study) |
| [Blast Bop 方块蹦蹦爆](Games/1021-blast-bop/README.md) | 方块消除、拖放拼板、无尽挑战 | 检查一个拖动中的方块形状能否放在指定棋盘位置。 | [开工铺](https://kaigongpu.com/product/blast-bop) |
| [Shardgrid Studio · 色块消除](Games/1022-block-blaster-jam-study/README.md) | 颜色射击、分层棋盘、槽位管理 | 让指定队列的首个彩色炮台进入第一个可用发射槽。 | [开工铺](https://kaigongpu.com/product/block-blaster-jam-study) |
| [Block Blast Puzzle · 拖放消行与宝石收集](Games/1023-block-blast-puzzle-study/README.md) | 方块消除、拖放拼板、无尽挑战 | 在模拟棋盘上试放候选形状并为可行落点打分。 | [开工铺](https://kaigongpu.com/product/block-blast-puzzle-study) |
| [Block Blast · 方块消除](Games/1024-block-blast-study/README.md) | 方块消除、拖放拼板、无尽挑战 | 一次找齐并清空棋盘上的满行和满列，行列交点只计一次。（原创示例） | [开工铺](https://kaigongpu.com/product/block-blast-study) |
| [Block Canopy · 方块林冠](Games/1025-block-canopy/README.md) | 下落方块、方块消除 | 统计下落方块棋盘每一行的占格数，找出应被消除的满行。 | [开工铺](https://kaigongpu.com/product/block-canopy) |
| [Block Shooter · 方块射击](Games/1026-block-shooter-study/README.md) | 颜色射击、传送带分拣、槽位管理 | 按轨道分组和行道顺序，让炮台等待目标进入射程并持续开火。 | [开工铺](https://kaigongpu.com/product/block-shooter-study) |
| [Brew Tray · 咖啡托盘](Games/1031-brew-tray/README.md) | 颜色排序、传送带分拣、槽位管理 | 把传送带队首咖啡杯放到匹配托盘，写入撤销记录并推进队列。 | [开工铺](https://kaigongpu.com/product/brew-tray) |
| [Brookwork · 水流解密](Games/1033-brookwork-study/README.md) | 滑块解谜、管道连通、路径规划 | 旋转管道块后更新水道端点，并重建仍匹配的水流。 | [开工铺](https://kaigongpu.com/product/brookwork-study) |
| [泡泡弹射合成 · Bubble Merge Study](Games/1035-bubble-merge-study/README.md) | 物理合成、弹射、目标收集 | 为合成玩法寻找同一分支、同一阶段的两枚气泡。 | [开工铺](https://kaigongpu.com/product/bubble-merge-study) |
| [泡泡龙 · Bubble Trail Study](Games/1037-bubble-shooter-kit-study/README.md) | 泡泡龙、颜色匹配 | 从顶边沿六邻域搜索仍有支撑的泡泡，移除其余泡泡。（原创示例） | [开工铺](https://kaigongpu.com/product/bubble-shooter-kit-study) |
| [泡泡龙 · Bubble Rescue](Games/1038-bubble-shooter-study/README.md) | 泡泡龙、颜色匹配 | 根据发射方向、两侧墙壁和反弹上限，计算泡泡瞄准线的折点。（原创示例） | [开工铺](https://kaigongpu.com/product/bubble-shooter-study) |
| [Bus Escape · 排队上车 BusAway](Games/1041-bus-away-study/README.md) | 巴士调度、颜色排序、槽位管理 | 让车辆进入目标停车位并登记为可以接客的已停车辆。 | [开工铺](https://kaigongpu.com/product/bus-away-study) |
| [Bus Buddies 上车搭个伴](Games/1042-bus-buddies/README.md) | 巴士调度、颜色排序、槽位管理 | 为乘客队列的第一人寻找同色且还有座位的车辆。 | [开工铺](https://kaigongpu.com/product/bus-buddies) |
| [Bus Stop Jam · 排队上车](Games/1043-bus-stop-jam-study/README.md) | 巴士调度、颜色排序、槽位管理 | 将等候栏内与当前公交同色的乘客送上车并压紧空位。 | [开工铺](https://kaigongpu.com/product/bus-stop-jam-study) |
| [Cake Cozy 蛋糕小窝](Games/1044-cake-cozy/README.md) | 二合、订单任务、装修翻新 | 检查二合棋盘是否存在可用的合并组，并为候选组计算提示优先级。 | [开工铺](https://kaigongpu.com/product/cake-cozy) |
| [Whisklight Workshop · 蛋糕二合装修](Games/1045-cake-merge-study/README.md) | 二合、订单任务、装修翻新 | 在两个物品完成合并后生成升级物品，并计算新生产器的库存。 | [开工铺](https://kaigongpu.com/product/cake-merge-study) |
| [蛋糕排序 · Cake Sort 3D Color Puzzle](Games/1046-cake-sort-study/README.md) | 叠片排序、颜色排序 | 判断切片排序的搬运路线是否已经没有步骤可排。 | [开工铺](https://kaigongpu.com/product/cake-sort-study) |
| [甜蜜童话冒险消除 · Candy Fairy Workshop](Games/1047-candy-fairy-tales-study/README.md) | 三消、剧情关卡、连锁消除 | 枚举三消棋盘上的相邻换位，找出有消除收益的走法。 | [开工铺](https://kaigongpu.com/product/candy-fairy-tales-study) |
| [Cardmill Studio · 卡片工厂排序](Games/1050-card-factory-study/README.md) | 颜色排序、传送带分拣、槽位管理 | 让传送带上经过的同色卡牌自动进入收集盒，并在盒满后安排换盒。 | [开工铺](https://kaigongpu.com/product/card-factory-study) |
| [汽车拥堵解密 · Car Match Study](Games/1051-car-match-study/README.md) | 车辆配色、交通解谜、槽位三消 | 扫描停车槽中的同类车辆，凑满三辆就触发合并。 | [开工铺](https://kaigongpu.com/product/car-match-study) |
| [猫咪数独 · Cat Grid Workshop](Games/1054-cat-sudoku-study/README.md) | 逻辑推理、猫咪数独 | 根据棋盘上已放置的猫，生成下一组可排除位置的提示。 | [开工铺](https://kaigongpu.com/product/cat-sudoku-study) |
| [Clover Grid · 猫咪数独 1500 关和关卡编辑器](Games/1059-clover-grid-study/README.md) | 逻辑推理、猫咪数独 | 验证猫咪数独的解答是否在任意一行或一列放了多只猫。 | [开工铺](https://kaigongpu.com/product/clover-grid-study) |
| [Clue Corners · 角落线索](Games/1060-clue-corners/README.md) | 隐藏物品、找物、限时挑战 | 在找物场景中从同一点击位置的多个命中对象里选出一个。 | [开工铺](https://kaigongpu.com/product/clue-corners) |
| [Tilegrove Studio · 彩色方块消除大冒险](Games/1062-color-block-adventure-study/README.md) | 滑块解谜、颜色出口、顺序解谜 | 通过方块前方射线判断滑行会遇到阻挡还是可用的颜色出口。 | [开工铺](https://kaigongpu.com/product/color-block-adventure-study) |
| [色块消除 ColorBlockJam · Color Gate Workshop](Games/1063-color-block-jam-study/README.md) | 滑块解谜、颜色出口、限时挑战 | 在滑块附近寻找出口，并对符合出口规则的方块启动回收。 | [开工铺](https://kaigongpu.com/product/color-block-jam-study) |
| [3D 色块消除 · Color Block Jam](Games/1064-color-block-wood-study/README.md) | 滑块解谜、颜色出口、限时挑战 | 检查滑块朝向出口的整条边是否都对准目标门。 | [开工铺](https://kaigongpu.com/product/color-block-wood-study) |
| [Color Cube Shooter · 像素方块射击](Games/1065-color-cube-study/README.md) | 颜色射击、像素消除、槽位管理 | 给等候槽里的射手分配可命中的像素块，并统一触发特殊齐射。 | [开工铺](https://kaigongpu.com/product/color-cube-study) |
| [色块挪动消除 · Color Shift Workshop](Games/1066-color-move-study/README.md) | 滑块解谜、颜色出口、路径规划 | 为正在拖动的拼块查找同色出口，并触发第一个合法的吸入动作。 | [开工铺](https://kaigongpu.com/product/color-move-study) |
| [益智色彩谜题 · Color Canvas Workshop](Games/1067-color-puzzle-study/README.md) | 换色解谜、区域填色、步数限制 | 在砖块换色后把接壤的同色区域合并成一个区域。 | [开工铺](https://kaigongpu.com/product/color-puzzle-study) |
| [合成大西瓜 Demo · 水果合成](Games/1068-compound-big-watermelon-study/README.md) | 物理合成、合成大西瓜、落物堆叠 | 在落下的水果发生碰撞时判断是否应交给合成流程。 | [开工铺](https://kaigongpu.com/product/compound-big-watermelon-study) |
| [Spanwell Studio · 同类塔归类](Games/1069-connect-tower-study/README.md) | 叠片排序、槽位管理 | 把排序方块移到目标柱后检查连续同类方块的数量变化。 | [开工铺](https://kaigongpu.com/product/connect-tower-study) |
| [Looplane Studio · 传送带排序](Games/1070-conveyor-sort-study/README.md) | 颜色排序、传送带分拣、槽位管理 | 把同类物件插入传送带暂存槽并重新排位。 | [开工铺](https://kaigongpu.com/product/conveyor-sort-study) |
| [Cookie Cats Pop](Games/1071-cookie-cats-pop-study/README.md) | 泡泡龙、颜色匹配 | 从起点向相邻格递归扩展，建立可参与消除的泡泡连通簇。 | [开工铺](https://kaigongpu.com/product/cookie-cats-pop-study) |
| [Critter Alcove · 动物小院](Games/1076-critter-alcove/README.md) | 立体三消、槽位三消、限时挑战 | 在匹配后播放汇合效果并从暂存栏移除已匹配的动物。 | [开工铺](https://kaigongpu.com/product/critter-alcove) |
| [Prismloop Workshop · 钻石循环](Games/1079-diamond-loop-sort-study/README.md) | 颜色排序、传送带分拣、像素消除 | 为待收集钻石选择最近且可接收它的同色传送带容器。 | [开工铺](https://kaigongpu.com/product/diamond-loop-sort-study) |
| [Lanternpin Workshop · 营救女孩打龙](Games/1081-dragon-puzzle-study/README.md) | 箭头消除、颜色射击、槽位管理 | 在炮台射程内寻找颜色吻合且可选的龙身节段。 | [开工铺](https://kaigongpu.com/product/dragon-puzzle-study) |
| [画画解谜 · DrawHappyPuzzle](Games/1083-draw-happy-puzzle-study/README.md) | 画线解谜、图形补全 | 按当前关卡的候选图形名称判定识别出来的笔画是否通过。 | [开工铺](https://kaigongpu.com/product/draw-happy-puzzle-study) |
| [Gemfall Workshop · 萨满消除](Games/1085-drop-jewel-study/README.md) | 下落方块、滑块解谜、方块消除 | 扫描宝石所在行的占用情况，计算向左或向右可达的极限列。 | [开工铺](https://kaigongpu.com/product/drop-jewel-study) |
| [Coilpath Workshop · 箭头与蛇阵](Games/1091-escape-arrow-snake-study/README.md) | 箭头消除、顺序解谜 | 沿箭头朝向逐格检查，判断箭头能否退出棋盘。 | [开工铺](https://kaigongpu.com/product/escape-arrow-snake-study) |
| [箭头逃离 · Arrow Grid Workshop](Games/1092-escape-arrow-study/README.md) | 箭头消除、顺序解谜 | 沿箭头方向试探前方网格，并记录失败时可用于回弹的路径。 | [开工铺](https://kaigongpu.com/product/escape-arrow-study) |
| [Falling Pixels](Games/1093-falling-pixels/README.md) | 下落方块、方块消除、无尽挑战 | 检测下落方块的棋盘满行，更新行数及分数并调度后续流程。 | [开工铺](https://kaigongpu.com/product/falling-pixels) |
| [Farm Block · 动物滑动与配对](Games/1096-farm-block-study/README.md) | 滑块解谜、动物配对、槽位管理 | 为移除道具从已生成动物中寻找同编号的一对。 | [开工铺](https://kaigongpu.com/product/farm-block-study) |
| [Farm Link Orchard · 农场水果连线](Games/1098-farm-link-study/README.md) | 连线消除、水果消除、限时挑战 | 在拖动时增加或回退水果连线中的格子。 | [开工铺](https://kaigongpu.com/product/farm-link-study) |
| [Find It · 场景找物](Games/1101-find-it-study/README.md) | 隐藏物品、找物、场景互动 | 处理玩家点击隐藏物件后的发现状态及对应反馈。 | [开工铺](https://kaigongpu.com/product/find-it-study) |
| [Foodie Match Workshop · 烧烤排序 150 关](Games/1105-foodie-match-study/README.md) | 订单分拣、食材归类、槽位管理 | 为点选食材在当前订单中选出最适合接收它的盒子。 | [开工铺](https://kaigongpu.com/product/foodie-match-study) |
| [Fruit Claw · 水果抓爪](Games/1107-fruit-claw/README.md) | 物理合成、合成大西瓜、抓爪投放 | 把碰撞触发合成的两块水果回收到对象池，然后生成高一级的水果。 | [开工铺](https://kaigongpu.com/product/fruit-claw) |
| [Fruit Mania · 水果消消乐](Games/1108-fruit-mania-study/README.md) | 三消、水果消除、步数限制 | 从可组合的稳定水果出发，递归扩展同色匹配范围。 | [开工铺](https://kaigongpu.com/product/fruit-mania-study) |
| [Fruit Cascade Study · 缤纷消水果](Games/1109-fruit-merge-study/README.md) | 水果消除、物理配对、图鉴收集 | 按果袋内外和高度的优先顺序，给清除道具寻找可消除的一对水果。 | [开工铺](https://kaigongpu.com/product/fruit-merge-study) |
| [Gem Canopy（宝石林冠）](Games/1111-gem-canopy/README.md) | 三消、宝石消除、连锁消除 | 遍历棋盘寻找还能形成消除的交换，并留存可用于提示的宝石对。 | [开工铺](https://kaigongpu.com/product/gem-canopy) |
| [Gem Grotto · 宝石洞窟](Games/1112-gem-grotto/README.md) | 方块消除、拖放拼板、无尽挑战 | 检查本次落块涉及的行列是否填满，并将满行满列标为可消除。 | [开工铺](https://kaigongpu.com/product/gem-grotto) |
| [Gem Sorting Puzzle · 拼豆排序](Games/1113-gem-sort-study/README.md) | 颜色排序、拼豆拼图、像素填色 | 从玩家点中的宝石收集八邻域连通的同色宝石组。 | [开工铺](https://kaigongpu.com/product/gem-sort-study) |
| [Shelfbeam Workshop · 货柜消除](Games/1114-goods-triple-sort-study/README.md) | 货柜三消、槽位管理 | 检查货柜前排是否能清除或需要从后排补货。 | [开工铺](https://kaigongpu.com/product/goods-triple-sort-study) |
| [Goosenook Studio · 抓大鹅](Games/1115-goosenook-study/README.md) | 立体三消、槽位三消 | 检查槽中刚放入的物件是否构成一组连续三件同类物品。 | [开工铺](https://kaigongpu.com/product/goosenook-study) |
| [Helix Channel（旋槽迷宫）](Games/1117-helix-channel/README.md) | 旋转迷宫、轨道连通、物理解谜 | 把水平拖动转换为木环绕竖直轴的旋转。 | [开工铺](https://kaigongpu.com/product/helix-channel) |
| [英雄救公主 · Tower Merge Workshop](Games/1118-hero-merge228-study/README.md) | 数值解谜、战力比较、爬塔闯关 | 攻击动作结束后决定继续处理房间、开启下一座塔或完成关卡。 | [开工铺](https://kaigongpu.com/product/hero-merge228-study) |
| [Hexa Hug 六角抱抱叠](Games/1119-hexa-hug/README.md) | 叠片排序、六边形棋盘、连锁消除 | 清除叠堆顶部一整段同色筹码，并更新关卡目标。 | [开工铺](https://kaigongpu.com/product/hexa-hug) |
| [Hexa Puzzle · 六边形镶嵌](Games/1120-hexa-puzzle-block-study/README.md) | 图形拼板、六边形棋盘 | 完成拼块落板操作，登记格子覆盖状态并检查是否拼完。 | [开工铺](https://kaigongpu.com/product/hexa-puzzle-block-study) |
| [Hexa Sort Puzzle · 六边形筹码归类](Games/1121-hexa-sort-puzzle-study/README.md) | 叠片排序、六边形棋盘、连锁消除 | 把第二个六边形叠堆顶部一段同色筹码向第一个叠堆转移。 | [开工铺](https://kaigongpu.com/product/hexa-sort-puzzle-study) |
| [益智类游戏模板 · Puzzle Lab Workshop](Games/1122-hyper-casual-puzzle-study/README.md) | 玩法合集、颜色排序、螺丝解谜 | 在螺丝玩法中处理带螺帽和无螺帽螺柱的移除请求。 | [开工铺](https://kaigongpu.com/product/hyper-casual-puzzle-study) |
| [Impostor Sort Puzzle · 彩色角色排序](Games/1128-impostor-sort-puzzle-study/README.md) | 颜色排序、箱体分类、槽位管理 | 判定角色箱已经放满且箱内角色全是同一种。 | [开工铺](https://kaigongpu.com/product/impostor-sort-puzzle-study) |
| [Jelly Garden Workshop · 糖果消消乐 100 关](Games/1131-jelly-garden-study/README.md) | 三消、连锁消除、多目标关卡 | 遍历三消棋盘并将满足最少数量的组合汇总给结算流程。 | [开工铺](https://kaigongpu.com/product/jelly-garden-study) |
| [碎片拼图 · Puzzle Piece Gallery](Games/1132-jigsaw-puzzle-study/README.md) | 图片拼图、异形拼块 | 逐格核对当前拼图是否与正确布局完全一致。 | [开工铺](https://kaigongpu.com/product/jigsaw-puzzle-study) |
| [Keepsake Tray](Games/1133-keepsake-tray/README.md) | 立体三消、槽位三消、限时挑战 | 参照插入位置确认托盘有无三连并标记匹配物件。 | [开工铺](https://kaigongpu.com/product/keepsake-tray) |
| [Keybound Rooms（寻钥密室）](Games/1134-keybound-rooms/README.md) | 密室逃脱、点击冒险、道具组合 | 查找产出指定组合道具的配方并扣除对应材料。 | [开工铺](https://kaigongpu.com/product/keybound-rooms) |
| [Kitty Hideout 喵喵躲猫猫](Games/1136-kitty-hideout/README.md) | 滑块解谜、颜色匹配、猫咪收集 | 检测洞口附近的同色猫咪，并在仍有收集名额时触发入洞处理。 | [开工铺](https://kaigongpu.com/product/kitty-hideout) |
| [猫咪洞洞乐 · Kitty Hole Workshop](Games/1137-kitty-hole-jam-study/README.md) | 滑块解谜、颜色匹配、猫咪收集 | 在收集猫咪后扣减盒子剩余配额，配额清零时离场。 | [开工铺](https://kaigongpu.com/product/kitty-hole-jam-study) |
| [Cat Tower Blast Study · 3D 旋转猫咪消除](Games/1138-klepto-cats-study/README.md) | 成组消除、旋转棋盘、道具连锁 | 判断环形塔身上的候选方块能否接在已选方块旁。 | [开工铺](https://kaigongpu.com/product/klepto-cats-study) |
| [Lattice Doubling（六格倍增）](Games/1142-lattice-doubling/README.md) | 数字合成、2048 式合成、数字连线 | 遍历六边形棋盘查找可连线的同值邻格，找不到时安排结束本局。 | [开工铺](https://kaigongpu.com/product/lattice-doubling) |
| [Pebblepath Workshop · 连连看](Games/1145-link-pair-study/README.md) | 连连看、图案配对 | 对选中的两个位置派发直线、L 形、Z 形和 U 形的连通检查。 | [开工铺](https://kaigongpu.com/product/link-pair-study) |
| [Carousel Cove · 行李箱排序](Games/1147-luggage-sort-study/README.md) | 行李分拣、传送带分拣、槽位管理 | 统计暂存槽内各色行李，挑出能交给乘客的同色三件并判断是否堵槽失败。 | [开工铺](https://kaigongpu.com/product/luggage-sort-study) |
| [Magic Water Sort · 魔法倒水排序](Games/1149-magic-water-sort-study/README.md) | 倒水排序、颜色排序 | 准备一次倒水，将允许转移的顶部同色液体预写到目标瓶。 | [开工铺](https://kaigongpu.com/product/magic-water-sort-study) |
| [Marblewick Studio · 弹球分类](Games/1150-marble-sort-balls-study/README.md) | 颜色排序、传送带分拣、槽位管理 | 检查滚动轨道是否被弹球占满，以及队首是否还有可以接球的同色盒。 | [开工铺](https://kaigongpu.com/product/marble-sort-balls-study) |
| [Marble Switchyard（滚球轨道）](Games/1151-marble-switchyard/README.md) | 滑块解谜、轨道连通、路径规划 | 从起始木块沿轨道逐格追踪，判断小球能否到达目标。 | [开工铺](https://kaigongpu.com/product/marble-switchyard) |
| [Hearthloom Studio · 三消家装](Games/1152-match3-kit-home-design-study/README.md) | 三消、装修翻新、多目标关卡 | 筛选可供三消匹配搜索的两枚待交换棋子。 | [开工铺](https://kaigongpu.com/product/match3-kit-home-design-study) |
| [匹配消除 1000 关 · Trail Tile Workshop](Games/1153-match1000-study/README.md) | 叠层三消、槽位三消 | 遍历托盘按图案计数，凑齐三枚时释放槽位并安排消除。 | [开工铺](https://kaigongpu.com/product/match1000-study) |
| [方块爱消除 TileMatch · Harbor Tile Workshop](Games/1154-match-blocks-study/README.md) | 叠层三消、槽位三消 | 将点选的牌放入首个空槽，记录撤销信息后检查三消。 | [开工铺](https://kaigongpu.com/product/match-blocks-study) |
| [Match Joy · 3D 三件收集消除](Games/1155-match-joy-study/README.md) | 立体三消、槽位三消 | 顺序扫描托盘内连续的同类立体物件，命中三连后发起消除。 | [开工铺](https://kaigongpu.com/product/match-joy-study) |
| [Meadow Grid · 猫咪数独](Games/1157-meadow-grid-study/README.md) | 逻辑推理、猫咪数独 | 用双击确认格内猜测，猜中揭示隐藏对象，猜错扣掉一颗心。 | [开工铺](https://kaigongpu.com/product/meadow-grid-study) |
| [Merge Adventure · 二合订单与庭院翻新](Games/1159-merge-adventure-study/README.md) | 二合、订单任务、装修翻新 | 验证源物品和目标物品是否满足二合条件。 | [开工铺](https://kaigongpu.com/product/merge-adventure-study) |
| [Merge Block Rain · 数字拖拽合成](Games/1160-merge-block-rain-study/README.md) | 数字合成、数值解谜、连锁消除 | 把卡片提供的增减值应用到棋盘方块，并更新最高数字纪录。 | [开工铺](https://kaigongpu.com/product/merge-block-rain-study) |
| [Merge Mirth 合合小镇](Games/1162-merge-mirth/README.md) | 二合、订单任务、装修翻新 | 移除二合的两个对象，在目标格生成升一级的同类物品。 | [开工铺](https://kaigongpu.com/product/merge-mirth) |
| [Mint Relay · 硬币分堆与合成](Games/1165-mint-relay-study/README.md) | 硬币排序、数字合成、槽位管理 | 按可搬运数量把选中的硬币逐枚移到目标堆，最后清除选择并复查堆叠。 | [开工铺](https://kaigongpu.com/product/mint-relay-study) |
| [Miss Robins · 三消与家装](Games/1166-miss-robins-study/README.md) | 三消、装修翻新、颜色匹配 | 应用三消格位的重力规则，处理新棋子生成和已有棋子落位。 | [开工铺](https://kaigongpu.com/product/miss-robins-study) |
| [Mosaic Grove · 拼图小径](Games/1169-mosaic-grove/README.md) | 图片拼图、异形拼块 | 按拼片在原图中的相对位置吸附拼片，并合并其已有拼片组。 | [开工铺](https://kaigongpu.com/product/mosaic-grove) |
| [Mossgate Rush（墓门突围）](Games/1170-mossgate-rush/README.md) | 滑块解谜、路径规划、编队撤离 | 按单位当前朝向筛选允许的滑动方向，沿对应轴线启动移动。 | [开工铺](https://kaigongpu.com/product/mossgate-rush) |
| [Nook Merge（合成小屋）](Games/1176-nook-merge/README.md) | 二合、装修翻新 | 处理家具图标落手的位置，决定放回、移动、交换、合成或完成摆放。 | [开工铺](https://kaigongpu.com/product/nook-merge) |
| [2248 数字掉落合成方块 · Number Drop](Games/1177-number-drop-study/README.md) | 数字合成、下落方块、连锁消除 | 按顺序找出棋盘中相邻同值的落块对，组织本轮合并。 | [开工铺](https://kaigongpu.com/product/number-drop-study) |
| [Nut And Bolt Sort · 螺母排序](Games/1178-nuts-and-bolt-sort-study/README.md) | 颜色排序、螺母排序、槽位管理 | 从螺栓顶部向下收集连续同色的可移动螺母。 | [开工铺](https://kaigongpu.com/product/nuts-and-bolt-sort-study) |
| [Orbit Sum · 轨道合数](Games/1180-orbit-sum/README.md) | 数字合成、物理合成、反弹瞄准 | 处理相撞数字块的合并，在合法时移除一块并升级另一块。 | [开工铺](https://kaigongpu.com/product/orbit-sum) |
| [Orchard Stack · 水果排序](Games/1182-orchard-stack-study/README.md) | 槽位三消、订单分拣、限时挑战 | 沿托盘查找第一组相邻同类食物，将三件食物合成结果送往对应顾客。 | [开工铺](https://kaigongpu.com/product/orchard-stack-study) |
| [Paddock Parade · 牧场出栏](Games/1183-paddock-parade/README.md) | 滑块解谜、动物配对、槽位管理 | 用导航格占用状态控制动物沿路线逐格移动和离场。 | [开工铺](https://kaigongpu.com/product/paddock-parade) |
| [Palette Rack · 色块叠放](Games/1184-palette-rack-study/README.md) | 颜色排序、成组消除、步数限制 | 从箱顶向下寻找连续同色组，返回每组可参与消除的数量。 | [开工铺](https://kaigongpu.com/product/palette-rack-study) |
| [Pandora's Crush](Games/1186-pandora-crush-study/README.md) | 三消、宝石消除、多目标关卡 | 遍历宝石棋盘，把达到指定数量的相邻匹配组汇总给消除流程。 | [开工铺](https://kaigongpu.com/product/pandora-crush-study) |
| [Park Inc · 停车场挪车](Games/1187-park-inc-study/README.md) | 停车解谜、滑块解谜、顺序解谜 | 根据车辆摆放角度和拖动分量确定前进轴线，启动一次滑动车辆。 | [开工铺](https://kaigongpu.com/product/park-inc-study) |
| [Park Them All · 车辆与乘客配色](Games/1188-park-them-all-study/README.md) | 巴士调度、颜色排序、槽位管理 | 为每条队列的队首乘客查找同色且未满座的候车车辆。 | [开工铺](https://kaigongpu.com/product/park-them-all-study) |
| [Pawfield · 猫咪数独 1500 关](Games/1189-pawfield-study/README.md) | 逻辑推理、猫咪数独 | 判断某个格子是否和已发现的猫处于互斥位置。 | [开工铺](https://kaigongpu.com/product/pawfield-study) |
| [Picture Puzzle · 滑块拼图](Games/1193-picture-puzzle-study/README.md) | 滑块解谜、图片拼图、限时挑战 | 核对一张图的全部拼块相对位置，满足要求时提交整图收集。 | [开工铺](https://kaigongpu.com/product/picture-puzzle-study) |
| [管道连连看 · Pipe Junction Workshop](Games/1196-pipe-connect-study/README.md) | 管道连通、路径规划、同色连线 | 拖过新格时延长或回退当前管道，并在到达同色端点时闭合。 | [开工铺](https://kaigongpu.com/product/pipe-connect-study) |
| [Pixel Shooter 3D Jam · 彩色像素消除](Games/1198-pixel-shooter-study/README.md) | 颜色射击、像素消除、槽位管理 | 沿小猪前方查找同色像素，满足冷却和弹药条件时发射。 | [开工铺](https://kaigongpu.com/product/pixel-shooter-study) |
| [Pocket Find 口袋寻物](Games/1200-pocket-find/README.md) | 隐藏物品、找物、限时挑战 | 将场景中点到的物品对应到目标清单，标记找到并重新检查通关。 | [开工铺](https://kaigongpu.com/product/pocket-find) |
| [Pop Blocks Workshop · 方块消除](Games/1201-pop-blocks-kit-study/README.md) | 成组消除、道具连锁、步数限制 | 消除达到数量门槛的同色连通组，并让上方方块下落填补空位。（原创示例） | [开工铺](https://kaigongpu.com/product/pop-blocks-kit-study) |
| [Prism Parcel · 珠块输送与盒子解堵](Games/1202-prism-parcel-study/README.md) | 颜色排序、传送带分拣、槽位管理 | 查找已经进入槽位且颜色匹配的盒子，把轨道上的色块送进去。 | [开工铺](https://kaigongpu.com/product/prism-parcel-study) |
| [Puck Cascade · 星轨弹盘](Games/1205-puck-cascade/README.md) | 数字合成、物理合成、弹盘发射 | 检测两个数字圆盘相撞时是否同值，符合条件时交给管理器结算合成。 | [开工铺](https://kaigongpu.com/product/puck-cascade) |
| [Puzzleharbor Studio · 拼图](Games/1207-puzzleharbor-study/README.md) | 图片拼图、拼块组合 | 尝试将已组合的拼片整体平移，并把占位拼片搬回腾出的源格。 | [开工铺](https://kaigongpu.com/product/puzzleharbor-study) |
| [Puzzle Match Workshop · 方块消除](Games/1208-puzzle-match-kit-study/README.md) | 成组消除、道具连锁、多目标关卡 | 试换相邻方块，消除新产生的横向或纵向三连，失败时撤销交换。（原创示例） | [开工铺](https://kaigongpu.com/product/puzzle-match-kit-study?utm_source=github&utm_medium=referral&utm_campaign=unity_gameplay_catalog&utm_content=match3) |
| [Rescue Hero](Games/1209-rescue-hero-study/README.md) | 拔针解谜、物理解谜、路径规划 | 检测正在抽动的针是否碰到另一根阻挡针，并在碰撞时停止抽针。 | [开工铺](https://kaigongpu.com/product/rescue-hero-study) |
| [Ribbon Release · 彩带切割](Games/1210-ribbon-release/README.md) | 切割解谜、物理解谜、三维操作 | 按命中的彩带方向生成断开的彩带效果，把原彩带移出列表并安排通关检查。 | [开工铺](https://kaigongpu.com/product/ribbon-release) |
| [Rivet Foundry · 铆钉工坊](Games/1213-rivet-foundry/README.md) | 螺丝解谜、物理解谜、顺序解谜 | 把选中的螺丝移到指定底板孔，并为它固定的每块板建立物理铰链。 | [开工铺](https://kaigongpu.com/product/rivet-foundry) |
| [Sand Flow Workshop · 流沙拼图](Games/1216-sand-flow-study/README.md) | 颜色排序、传送带分拣、像素消除 | 在桶口范围内从画面底部抽取同色沙粒，并返回实际抽取数量。 | [开工铺](https://kaigongpu.com/product/sand-flow-study) |
| [Save My Pet · 画线保护小狗](Games/1217-save-my-pet-study/README.md) | 画线解谜、物理解谜、保护目标 | 按碰撞对象更新蜜蜂状态，处理碰到狗、画线或危险地块的结果。 | [开工铺](https://kaigongpu.com/product/save-my-pet-study) |
| [Scavenger · 农场找物](Games/1219-scavenger-farm-study/README.md) | 隐藏物品、找物、地图探索 | 玩家找到场景物品时保存收集进度，再让清单滚动到对应图标并准备移动动画。 | [开工铺](https://kaigongpu.com/product/scavenger-farm-study) |
| [Screw Master · 打螺丝 119 关](Games/1220-screw-master119-study/README.md) | 螺丝解谜、物理解谜、限时挑战 | 处理限时关卡的点击射线，将未锁住的螺丝选中或移入可用孔位。 | [开工铺](https://kaigongpu.com/product/screw-master119-study) |
| [Screw Puzzle Game 3D · 3D 螺丝装盒](Games/1221-screw-pin3-dstudy/README.md) | 螺丝解谜、颜色排序、槽位管理 | 根据螺丝颜色把它送入当前收集盒，或移入空的暂存孔。 | [开工铺](https://kaigongpu.com/product/screw-pin3-dstudy) |
| [Screw Puzzle · 木板拆螺丝](Games/1222-screw-puzzle-study/README.md) | 螺丝解谜、物理解谜、顺序解谜 | 移走螺丝后重算木板的活动固定点，再更新木板刚体状态。 | [开工铺](https://kaigongpu.com/product/screw-puzzle-study) |
| [Serpent Commons · 蛇蛇路径](Games/1223-serpent-commons-study/README.md) | 画线解谜、路径规划、颜色射击 | 检查画出的蛇线路是否能从前一格延伸到指定目标格。 | [开工铺](https://kaigongpu.com/product/serpent-commons-study) |
| [Slices · 扇形拼盘](Games/1226-slices-puzzle-study/README.md) | 图形拼板、拼盘消除、连锁消除 | 在圆盘放满时同时清空它和环上相邻的两个圆盘。 | [开工铺](https://kaigongpu.com/product/slices-puzzle-study) |
| [Sliding Puzzle Workshop · 滑动拼图](Games/1227-sliding-puzzle-study/README.md) | 滑块解谜、图片拼图、数字排序 | 找到滑块可使用的空位后交换网格坐标，并把滑块移动到新位置。 | [开工铺](https://kaigongpu.com/product/sliding-puzzle-study) |
| [箭头迷宫消除 · Arrow Serpent Workshop](Games/1231-snake-escape-study/README.md) | 箭头消除、顺序解谜 | 蛇头向前撞到另一条静止的蛇时扣除生命，并让本蛇停下回到起点。 | [开工铺](https://kaigongpu.com/product/snake-escape-study) |
| [Sort The Bubbles · 彩球排序](Games/1233-sort-the-bubbles-study/README.md) | 颜色排序、彩球排序 | 判断一个彩球筐是否满足关卡完成条件。 | [开工铺](https://kaigongpu.com/product/sort-the-bubbles-study) |
| [Stack Loom · 积木管列分类](Games/1237-stack-loom-study/README.md) | 颜色排序、叠片排序、槽位管理 | 检查一列积木是否已经按同一类型填满。 | [开工铺](https://kaigongpu.com/product/stack-loom-study) |
| [Sudoku · 数独](Games/1241-sudoku-study/README.md) | 数独、逻辑推理、数字填格 | 逐格检查当前数独是否完成，同时输出每个数字在棋盘上的出现次数。 | [开工铺](https://kaigongpu.com/product/sudoku-study) |
| [Sweet Sugar Workshop · 甜蜜糖果](Games/1247-sweet-sugar-study/README.md) | 三消、连锁消除、多目标关卡 | 结算两颗条纹糖果组合造成的横向和纵向消除。 | [开工铺](https://kaigongpu.com/product/sweet-sugar-study) |
| [缠绕的绳子 · Knot Path Workshop](Games/1248-tangle-rope-study/README.md) | 解绳益智、物理解谜、孔位调度 | 松手时把绳端放到选中的孔位，未找到可用孔时还原上次位置。 | [开工铺](https://kaigongpu.com/product/tangle-rope-study) |
| [Tap Away Puzzle · 箭头方块解谜](Games/1249-tap-away-puzzle-study/README.md) | 箭头消除、顺序解谜、步数限制 | 沿箭头移动方块到找到的落点，结束后恢复碰撞并处理反弹反馈。 | [开工铺](https://kaigongpu.com/product/tap-away-puzzle-study) |
| [Tap Out · 六边形箭头解谜](Games/1250-tap-out-study/README.md) | 箭头消除、顺序解谜 | 沿箭头逐格判断六边形方块的通行状态，返回路径和机关是否改变过方向。 | [开工铺](https://kaigongpu.com/product/tap-out-study) |
| [Panelgrove Workshop · 蚂蚁消消乐](Games/1251-tap-to-blast-block-study/README.md) | 成组消除、道具连锁、步数限制 | 按相邻同色方块的数量预览本组消除能生成的道具图标。 | [开工铺](https://kaigongpu.com/product/tap-to-blast-block-study) |
| [Threadwell Studio · 打螺丝](Games/1254-threadwell-study/README.md) | 螺丝解谜、颜色排序、三维拆解 | 点选螺丝后优先送入同色且未满的盒，找不到时转入暂存区。 | [开工铺](https://kaigongpu.com/product/threadwell-study) |
| [Tile Hollow · 叠层三消](Games/1256-tile-hollow-study/README.md) | 叠层三消、槽位三消 | 按图案统计托盘里的牌，判断预计消除后是否还有空位。 | [开工铺](https://kaigongpu.com/product/tile-hollow-study) |
| [羊了个羊 TileMatch · Orchard Tile Workshop](Games/1257-tile-match-study/README.md) | 叠层三消、槽位三消 | 扫描托盘里连续的同类牌，凑满三张时返回匹配并可立即触发消除。 | [开工铺](https://kaigongpu.com/product/tile-match-study) |
| [Tile Tandem · 连线搭档](Games/1258-tile-tandem/README.md) | 图案配对、路径规划、滑动消除 | 用广度优先搜索判断两个棋盘位置能否通过空格相连。 | [开工铺](https://kaigongpu.com/product/tile-tandem) |
| [Trace Garden · 一笔花径](Games/1262-trace-garden/README.md) | 一笔画、路径规划、覆盖棋盘 | 拖动进入新方格时延长一笔画路径，沿原边倒退时撤回上一步。 | [开工铺](https://kaigongpu.com/product/trace-garden) |
| [Traffic Jam Escape · 拥堵突围计划](Games/1263-traffic-jam-escape-study/README.md) | 交通解谜、箭头出车、顺序解谜 | 按目标航向推进车辆，保存行进轨迹并在回退时逐帧还原位置和转角。 | [开工铺](https://kaigongpu.com/product/traffic-jam-escape-study) |
| [Trail Harbor · 蚂蚁搬运](Games/1264-trail-harbor-study/README.md) | 颜色排序、像素消除、槽位管理 | 在露出的同色像素块中寻找实际步数最少的搬运目标。 | [开工铺](https://kaigongpu.com/product/trail-harbor-study) |
| [Triple Pick · 限时 3D 收集消除](Games/1266-triple-pick-study/README.md) | 立体三消、槽位三消、限时挑战 | 为新收集的物件寻找托盘插入位置，尽量与同类物件相邻摆放。 | [开工铺](https://kaigongpu.com/product/triple-pick-study) |
| [Zumar Deluxe · 乌龟祖玛](Games/1267-turtle-marble-zuma-study/README.md) | 祖玛、轨道弹珠、连锁消除 | 发射炮台中的首颗弹珠，并在离开槽位后补上下一发。 | [开工铺](https://kaigongpu.com/product/turtle-marble-zuma-study) |
| [Twinework Studio · 打个毛线](Games/1268-twinework-study/README.md) | 颜色排序、线轴分拣、槽位管理 | 检查线轴的四个正交方向是否至少有一格能用于移出。 | [开工铺](https://kaigongpu.com/product/twinework-study) |
| [Vial Cascade（水色归瓶）](Games/1269-vial-cascade/README.md) | 倒水排序、颜色排序 | 处理试管选择和合法倒水，并在倒水前记录可用于撤销的两支试管状态。 | [开工铺](https://kaigongpu.com/product/vial-cascade) |
| [Water Puzzle · 彩色液体排序](Games/1272-water-puzzle-study/README.md) | 倒水排序、颜色排序 | 在试管间倒入同色液体，更新两边的液量并回收倒空的源液层。 | [开工铺](https://kaigongpu.com/product/water-puzzle-study) |
| [Whiskerview Studio · 找到猫找茬](Games/1273-whiskerview-study/README.md) | 隐藏物品、找物、场景互动 | 找到猫后登记名称并推进本关收集数量，全部找到时触发胜利。 | [开工铺](https://kaigongpu.com/product/whiskerview-study) |
| [Wood Block Puzzle · 木头方块拼图](Games/1274-wood-block-study/README.md) | 方块消除、拖放拼板 | 把拖放方块的各个子块映射到可放置的棋盘格，判断整个拼块能否落下。 | [开工铺](https://kaigongpu.com/product/wood-block-study) |
| [Wool Craze · 毛线编织](Games/1275-wool-craze-study/README.md) | 颜色排序、毛线拆解、三维拆解 | 综合当前模型、暂存槽和储存区里剩余的线段数量，选出下一只收集盒的颜色。 | [开工铺](https://kaigongpu.com/product/wool-craze-study) |
| [玩个毛线 · Wool Sort Workshop](Games/1276-wool-sort-study/README.md) | 颜色排序、毛线分拣、像素填色 | 扫描暂存区，将一段能匹配当前订单的毛线转入订单槽。 | [开工铺](https://kaigongpu.com/product/wool-sort-study) |
| [Mosscoil Workshop · 蠕虫堆堆乐](Games/1277-worm-stack-study/README.md) | 箭头消除、三维棋盘、顺序解谜 | 沿蠕虫头部的移动方向检测一个棋格内的阻挡，并切换碰撞反馈。 | [开工铺](https://kaigongpu.com/product/worm-stack-study) |
| [Zoo Bubble Rescue · 动物泡泡龙](Games/1280-zoo-bubble-shooter-study/README.md) | 泡泡龙、动物园建设、剧情关卡 | 根据命中位置构建要消除的同色泡泡组，以及相邻的命中即消道具组。 | [开工铺](https://kaigongpu.com/product/zoo-bubble-shooter-study) |
| [ZooTilesMatch3 · Meadow Tile Workshop](Games/1281-zoo-tiles-study/README.md) | 叠层三消、槽位三消 | 扫描托盘并找出与新入槽牌同类的槽位，供后续三消处理。 | [开工铺](https://kaigongpu.com/product/zoo-tiles-study) |

### 模拟经营（32）

| 游戏 | 玩法标签 | 片段内容 | 完整工程 |
| --- | --- | --- | --- |
| [Farming Survival（2D Farming Game）](Games/1001-2-dfarming-study/README.md) | 农场种植、荒岛生存、资源管理 | 处理浇水后的作物倒计时，并按品种推进生长阶段和更新地块。 | [开工铺](https://kaigongpu.com/product/2-dfarming-study) |
| [Army Builder Factory · 军队建造工厂](Games/1009-army-builder-factory-study/README.md) | 生产加工、搬运经营、自动战斗 | 验证每种投入物料是否充足，并在满足条件后扣除生产成本。 | [开工铺](https://kaigongpu.com/product/army-builder-factory-study) |
| [Boss Market · 超市大亨](Games/1029-boss-market-study/README.md) | 超市经营、搬运经营、生产升级 | 从超市货架卖出一件商品，并重新计算待补货数量。 | [开工铺](https://kaigongpu.com/product/boss-market-study) |
| [小小帝国 · BuildTheKingdom](Games/1039-build-the-kingdom-study/README.md) | 放置经营、城镇建造、资源管理 | 结算点击建筑产生的金币，并处理暴击产金。 | [开工铺](https://kaigongpu.com/product/build-the-kingdom-study) |
| [CedarCart Market（雪松超市）](Games/1055-cedar-cart-market/README.md) | 超市经营、放置经营、生产升级 | 升级超市部门后重建该部门的场景对象，并迁移现有队列和员工。 | [开工铺](https://kaigongpu.com/product/cedar-cart-market) |
| [City Island 5 · 城市岛屿建造](Games/1057-city-island-study/README.md) | 城市建造、岛屿探索、资源管理 | 根据城市等级、购买额度和已有建筑数量计算下一座建筑的成本。 | [开工铺](https://kaigongpu.com/product/city-island-study) |
| [烹饪大师 · Kitchen Service Workshop](Games/1072-cook-study/README.md) | 餐厅经营、时间管理、烹饪出餐 | 根据待出餐的物品类型找到正在等待的主订单或子订单。 | [开工铺](https://kaigongpu.com/product/cook-study) |
| [考古专家 · Dino Museum](Games/1080-dino-museum-study/README.md) | 考古模拟、物品收集、骨架拼装 | 将化石收进背包，并根据处理状态送入相应清单。 | [开工铺](https://kaigongpu.com/product/dino-museum-study) |
| [Dream Restaurant 3D · 梦幻餐厅经营店](Games/1084-dream-restaurant-study/README.md) | 餐厅经营、搬运经营、雇员升级 | 角色靠近餐桌时用随身食物匹配当前订单并完成送餐。 | [开工铺](https://kaigongpu.com/product/dream-restaurant-study) |
| [Family Farm · 家庭农场](Games/1094-family-farm-study/README.md) | 农场种植、超市经营、搬运经营 | 为农场雇员挑选可工作的田地，并决定是否先去取材料。 | [开工铺](https://kaigongpu.com/product/family-farm-study) |
| [Farm Defense: Survival Z · 农场种植与防守](Games/1097-farm-defense-study/README.md) | 农场种植、波次防守、局内构筑 | 统计田块当前阶段的剩余量，判断是否完成并安排少量自动补做。 | [开工铺](https://kaigongpu.com/product/farm-defense-study) |
| [Family Farm · 家园农场镇](Games/1099-farm-town-study/README.md) | 农场种植、资源管理 | 根据地块状态在选择种子、查看生长进度和开启收割工具之间切换。 | [开工铺](https://kaigongpu.com/product/farm-town-study) |
| [Hearthlift Cafe（暖炉餐厅）](Games/1116-hearthlift-cafe/README.md) | 放置经营、餐厅经营、生产升级 | 依据现有现金估算一个岗位还可连续提升多少级。 | [开工铺](https://kaigongpu.com/product/hearthlift-cafe) |
| [Idle Airplane Tycoon · 放置机场](Games/1123-idle-airplane-study/README.md) | 放置经营、生产加工、生产升级 | 驱动工人完成低处零件工序，并在安排返程后触发收入反馈。 | [开工铺](https://kaigongpu.com/product/idle-airplane-study) |
| [Idle Shipyard · 放置造船厂](Games/1126-idle-shipyard-study/README.md) | 放置经营、生产加工、生产升级 | 计算当前工区以外的已解锁地图产线能提供多少收益。 | [开工铺](https://kaigongpu.com/product/idle-shipyard-study) |
| [小小农场主 · Little Farmer Study](Games/1146-little-farmer-study/README.md) | 农场种植、店铺经营、搬运经营 | 处理顾客购买结果，缺货时反馈商品，成交时计算金币和经验。 | [开工铺](https://kaigongpu.com/product/little-farmer-study) |
| [Lumber Mill · 木材厂模拟器](Games/1148-lumber-mill-study/README.md) | 木材加工、搬运经营、生产升级 | 收料台登记新送达的原木，摆放货物并在具备转换设备时启动加工。 | [开工铺](https://kaigongpu.com/product/lumber-mill-study) |
| [肌肉合成健身模拟器 · Merge Muscle Tycoon](Games/1163-merge-muscle-study/README.md) | 二合、放置经营、拳手养成 | 在两个不同训练台中搜索可供自动合并的同级拳手。 | [开工铺](https://kaigongpu.com/product/merge-muscle-study) |
| [My Gym Empire · 我的健身帝国](Games/1173-my-gym-empire-study/README.md) | 健身房经营、搬运经营、设施升级 | 扫描玩家携带的物品，将第一个符合顾客需求的物品交付并结算收入。 | [开工铺](https://kaigongpu.com/product/my-gym-empire-study) |
| [My Mini Mart · 我的小小超市](Games/1174-my-mini-mart-study/README.md) | 超市经营、生产加工、雇员升级 | 角色进入货架和收银触发区后，分别完成补货和收款。 | [开工铺](https://kaigongpu.com/product/my-mini-mart-study) |
| [Perfect Hotel · 完美旅店](Games/1190-perfect-hotel-study/README.md) | 旅店经营、服务订单、设施升级 | 顾客住宿计时结束后释放房间占用，并安排顾客前往洗手间、排队或离场。 | [开工铺](https://kaigongpu.com/product/perfect-hotel-study) |
| [My Perfect Mine](Games/1191-perfect-mine-study/README.md) | 矿区经营、员工管理、生产升级 | 对矿块的四个侧面做射线检查，记录邻近遮挡并汇报是否存在开放侧面。 | [开工铺](https://kaigongpu.com/product/perfect-mine-study) |
| [Pet Doctor · 宠物医院](Games/1192-pet-doctor-study/README.md) | 宠物护理、医院经营、设施升级 | 判断当前携带的护理道具能否治愈诊台上的动物。 | [开工铺](https://kaigongpu.com/product/pet-doctor-study) |
| [Pizza Ready · 披萨小店](Games/1199-pizza-shop-study/README.md) | 餐厅经营、搬运经营、烹饪出餐 | 按披萨数量和单价生成顾客付款，并把钱放到收银台的钱堆。 | [开工铺](https://kaigongpu.com/product/pizza-shop-study) |
| [Prison Tycoon · 监狱建造大亨](Games/1204-prison-tycoon-study/README.md) | 场地经营、搬运经营、工作站解锁 | 周期性查找当前库存最少的工作站，指派助手搬运补货。 | [开工铺](https://kaigongpu.com/product/prison-tycoon-study) |
| [Rivet Circuit · 铆钉战车](Games/1212-rivet-circuit/README.md) | 二合、放置战斗、战车养成 | 累计当前敌人类型的击破数量，在达到配置数量后推进波次或解锁下一轮。 | [开工铺](https://kaigongpu.com/product/rivet-circuit) |
| [Soundleaf Clinic · 耳科诊所](Games/1234-soundleaf-clinic-study/README.md) | 诊疗模拟、器械操作、图形拼板 | 在器械任务和当前阶段均完成时切换诊疗流程。 | [开工铺](https://kaigongpu.com/product/soundleaf-clinic-study) |
| [Tap To Richest · 点击成富翁](Games/1252-tap-to-richest-study/README.md) | 放置经营、点击经营、离线收益 | 领取本次离线收益时把待领取金额计入本地金币余额，然后保存游戏进度。 | [开工铺](https://kaigongpu.com/product/tap-to-richest-study) |
| [Tidehaven Workshop · 生存岛](Games/1255-tidehaven-workshop-study/README.md) | 岛屿经营、资源采集、生产加工 | 加工台按配方消耗原料、更新进度，并在加工完成后将成品加入产出仓。 | [开工铺](https://kaigongpu.com/product/tidehaven-workshop-study) |
| [汉堡店 · Burger Workshop](Games/1260-top-burger-study/README.md) | 餐厅经营、烹饪出餐、时间管理 | 从可用配菜集合中随机选出指定数量，生成订单清单和菜品图标。 | [开工铺](https://kaigongpu.com/product/top-burger-study) |
| [Town Lumber · 城镇建设者伐木场](Games/1261-town-lumber-study/README.md) | 岛屿经营、资源采集、区域解锁 | 拾取木材时增加角色库存，并把木材模型叠到背包槽位。 | [开工铺](https://kaigongpu.com/product/town-lumber-study) |
| [3D 陷阱大师 · Trap Master](Games/1265-trap-master-study/README.md) | 放置经营、机关布置、生产升级 | 为陷阱经营关卡增加积分，首次达到目标后结算胜利并关闭自动出怪。 | [开工铺](https://kaigongpu.com/product/trap-master-study) |

### 街机休闲（28）

| 游戏 | 玩法标签 | 片段内容 | 完整工程 |
| --- | --- | --- | --- |
| [无敌香肠人派对 · Sausage Survival Master](Games/1004-aimaster-study/README.md) | 闯关派对、淘汰赛、AI 对手 | 登记闯关角色冲过终点时的完赛状态和名单。 | [开工铺](https://kaigongpu.com/product/aimaster-study) |
| [Hollowdrift Workshop · 黑洞吞噬](Games/1012-attack-hole-evolution-study/README.md) | 吞噬成长、限时收集、Boss 战 | 结算黑洞触发区内被吞下的单位，将对应预制体记入本局收集列表。 | [开工铺](https://kaigongpu.com/product/attack-hole-evolution-study) |
| [神偷模拟器 · Balloon Vault Workshop](Games/1014-balloon-man-study/README.md) | 物理互动、限时收集、撤离闯关 | 在拾取现金后计算收集堆的下一个排布位置。 | [开工铺](https://kaigongpu.com/product/balloon-man-study) |
| [Boat Ride · 船只竞速](Games/1027-boat-ride-study/README.md) | 无尽跑酷、驾驶避障 | 把转向输入转换为船的横移和减速，并按前进速度累计分数。 | [开工铺](https://kaigongpu.com/product/boat-ride-study) |
| [Bubble Runner · 气泡跑酷](Games/1036-bubble-runner-study/README.md) | 跑酷、吞噬成长、躲避障碍 | 将跑酷角色的碰撞位置映射到障碍格，并按该格强度缩小角色。 | [开工铺](https://kaigongpu.com/product/bubble-runner-study) |
| [Bullet Army Run · 百弹齐发](Games/1040-bullet-army-run-study/README.md) | 跑酷射击、数值选门 | 处理弹丸击中跑酷增益门后的加值和分裂解锁。 | [开工铺](https://kaigongpu.com/product/bullet-army-run-study) |
| [Canstack Studio · 打罐子大炮射击](Games/1049-canstack-study/README.md) | 物理射击、目标击倒 | 判断击倒类关卡里的箱子是否还在运动。 | [开工铺](https://kaigongpu.com/product/canstack-study) |
| [Clash Masters · 队伍跑酷](Games/1058-clash-masters-study/README.md) | 队伍跑酷、数值选门、队伍对战 | 计算跑酷队伍穿过加法门或乘法门后应新增的人数。 | [开工铺](https://kaigongpu.com/product/clash-masters-study) |
| [疯狂的砖块 · Brick Physics Workshop](Games/1075-crazy-bricks-study/README.md) | 打砖块、反弹瞄准 | 每轮把能移动的砖块下移一格，并依据最靠下的砖块发出危险或结束事件。 | [开工铺](https://kaigongpu.com/product/crazy-bricks-study) |
| [Droppy Tower · 摆臂叠高楼](Games/1086-droppy-tower-study/README.md) | 叠塔、物理堆叠、时机挑战 | 堆叠方块的关节断裂时切换到物理掉落，并回退叠塔进度。 | [开工铺](https://kaigongpu.com/product/droppy-tower-study) |
| [Fish Rush! · 小鱼冲冲冲](Games/1103-fish-rush-study/README.md) | 跑酷、吞噬成长、二合 | 松手时判断两条鱼能否合成，或将拖动的鱼放入空槽。 | [开工铺](https://kaigongpu.com/product/fish-rush-study) |
| [Gatecharge Run（闯门冲锋）](Games/1110-gatecharge-run/README.md) | 跑酷射击、数值选门、武器升级 | 按枪械配置生成多颗弹丸，并分别设置散布角、发射朝向与追踪属性。 | [开工铺](https://kaigongpu.com/product/gatecharge-run) |
| [Infinite Runner Study · 无尽跑酷](Games/1129-infinite-runner-study/README.md) | 无尽跑酷、三车道跑酷、躲避障碍 | 逐帧处理跑酷角色的跳跃、快速落地与向前移动。 | [开工铺](https://kaigongpu.com/product/infinite-runner-study) |
| [Alloyline Workshop · 见缝插针](Games/1161-merge-hit-weapons-study/README.md) | 二合、时机挑战、道具投掷 | 根据投掷物首次碰撞的对象，选择附着、伤害结算或弹开。 | [开工铺](https://kaigongpu.com/product/merge-hit-weapons-study) |
| [Stridefield Workshop · MOST 跑酷模板](Games/1171-most-runner-study/README.md) | 玩法合集、跑酷、数值选门 | 把跑酷选门上显示的文字解析成布尔值、数学操作或自定义文字。 | [开工铺](https://kaigongpu.com/product/most-runner-study) |
| [Orbitsmith · 轨道工坊](Games/1179-orbitsmith/README.md) | 打砖块、反弹瞄准、放置成长 | 响应球命中后的方块状态，在生命耗尽时移除方块并累计破坏目标。 | [开工铺](https://kaigongpu.com/product/orbitsmith) |
| [Orchard Spiral（果盘螺旋塔）](Games/1181-orchard-spiral/README.md) | 旋转避障、反应挑战、下落闯关 | 处理弹球与普通层板的碰撞，在强化状态下破坏碰到的层板。 | [开工铺](https://kaigongpu.com/product/orchard-spiral) |
| [疯狂鸽子 · Pigeon Pop](Games/1194-pigeon-pop-study/README.md) | 时机挑战、旋转目标 | 处理鸽子啄击，结合当前位置和关卡物件状态判定是否啄到昆虫、果壳或种子。 | [开工铺](https://kaigongpu.com/product/pigeon-pop-study) |
| [Pinata Masters · 彩罐粉碎大师](Games/1195-pinata-masters-study/README.md) | 道具投掷、时机挑战、武器升级 | 在武器就绪、还有弹药时执行投掷，并更新剩余次数。 | [开工铺](https://kaigongpu.com/product/pinata-masters-study) |
| [Prism Trail · 棱彩蛇径](Games/1203-prism-trail/README.md) | 跑酷、颜色匹配、躲避障碍 | 将跑酷触发区分派为终点结算、障碍碰撞或颜色切换。 | [开工铺](https://kaigongpu.com/product/prism-trail) |
| [Switchtrail Lab · RunHitFun](Games/1215-run-hit-fun-study/README.md) | 跑酷射击、双车道跑酷 | 在每帧平滑换道，并在定时攻击点消耗弹药攻击锁定目标。 | [开工铺](https://kaigongpu.com/product/run-hit-fun-study) |
| [Skylatch Tower · 天际叠塔](Games/1224-skylatch-tower/README.md) | 叠塔、时机挑战、无尽挑战 | 按住输入时放大新方块，松手时比较上一块尺寸并决定得分或失去生命。 | [开工铺](https://kaigongpu.com/product/skylatch-tower) |
| [Smash Fest · 打罐子小小破坏力](Games/1228-smash-fest-study/README.md) | 物理射击、目标击倒、弹药限制 | 从对象池取出球，根据炮口和目标位置计算初速度后发射。 | [开工铺](https://kaigongpu.com/product/smash-fest-study) |
| [Reedcoil Workshop · 贪吃蛇](Games/1229-snake132-study/README.md) | 贪吃蛇、竞技场、吞噬成长 | 在蛇尾追加一个身体节段，更新节数及角色尺寸。 | [开工铺](https://kaigongpu.com/product/snake132-study) |
| [Beaconwake Workshop · 语素追踪者](Games/1235-spacy-hunter-study/README.md) | 无尽跑酷、驾驶避障 | 在跑酷中按触发对象处理飞行器撞毁、激光拾取和磁铁拾取。 | [开工铺](https://kaigongpu.com/product/spacy-hunter-study) |
| [Train Surfers · 地铁跑酷小女孩](Games/1240-subway-girls-study/README.md) | 无尽跑酷、三车道跑酷、躲避障碍 | 根据手势起点和终点判断变道、跳跃或下蹲。 | [开工铺](https://kaigongpu.com/product/subway-girls-study) |
| [Orbitwell Workshop · 超级黑洞吞噬](Games/1243-super-hole-attack-study/README.md) | 吞噬成长、限时收集、Boss 战 | 收集物穿过黑洞触发区时增加金币、对应弹药和进度，并移除场上物体。 | [开工铺](https://kaigongpu.com/product/super-hole-attack-study) |
| [Miregleam Workshop · 超级史莱姆吞噬](Games/1244-super-slime-study/README.md) | 吞噬成长、限时收集、Boss 战 | 根据碰撞体尺寸决定能否吞下物体，并累加成长进度与收集清单。 | [开工铺](https://kaigongpu.com/product/super-slime-study) |

### 动作（19）

| 游戏 | 玩法标签 | 片段内容 | 完整工程 |
| --- | --- | --- | --- |
| [泡泡大作战 · Bomb Arena Study](Games/1028-bomb-study/README.md) | 迷宫闯关、放置炸弹、限时撤离 | 根据迷宫格状态处理游戏内爆风的延续、连锁或可破坏障碍。 | [开工铺](https://kaigongpu.com/product/bomb-study) |
| [Brotato · 土豆兄弟本地研究工程](Games/1034-brotato-study/README.md) | 割草生存、波次战斗、局内构筑 | 为自动攻击武器寻找探测范围内最近的敌人。 | [开工铺](https://kaigongpu.com/product/brotato-study) |
| [Corner Bouts · 擂台回合](Games/1073-corner-bouts/README.md) | 格斗、竞技场、外观解锁 | 在受击时累计拳击次数、扣除生命，并按条件触发击倒或死亡。 | [开工铺](https://kaigongpu.com/product/corner-bouts) |
| [Cloudspar Studio · 龙珠超级赛亚人](Games/1082-dragon-saiyan-fighter-study/README.md) | 横版格斗、平台跳跃、技能战斗 | 根据侦测和出招状态，在近身连击、等待技能和默认攻击之间切换。 | [开工铺](https://kaigongpu.com/product/dragon-saiyan-fighter-study) |
| [Emberfall Swarm · 余火虫潮](Games/1089-emberfall-swarm/README.md) | 割草生存、装备养成、局内构筑 | 在敌人碰到不同攻击物时记录击杀并执行相应的死亡流程。 | [开工铺](https://kaigongpu.com/product/emberfall-swarm) |
| [遥远的王国 · Faraway Kingdoms](Games/1095-faraway-kingdoms-study/README.md) | 小队冒险、资源收集、城堡建设 | 给战利品寻找玩家可到达的掉落位置并投放宝箱。 | [开工铺](https://kaigongpu.com/product/faraway-kingdoms-study) |
| [Fighter Escape · 俯视角生存](Games/1100-fighter-escape-study/README.md) | 割草生存、自动攻击、城市地图 | 在场上驱动自动弩箭追向敌人，或在没有目标时选择备用去向。 | [开工铺](https://kaigongpu.com/product/fighter-escape-study) |
| [Foundry Line · 铸线战役](Games/1106-foundry-line-study/README.md) | 横版动作、平台跳跃、战役闯关 | 用圆形范围查找近战命中对象，区分普通伤害与弹体反弹。 | [开工铺](https://kaigongpu.com/product/foundry-line-study) |
| [Lantern Chase · 捉迷藏](Games/1140-lantern-chase-study/README.md) | 捉迷藏、迷宫闯关、视野躲避 | 用球形范围、视角和视线遮挡判断搜寻者能看见哪些目标。 | [开工铺](https://kaigongpu.com/product/lantern-chase-study) |
| [Lantern Vault（灯影地牢）](Games/1141-lantern-vault/README.md) | 地牢冒险、俯视战斗、像素风 | 敌人受击扣除生命，击败后回收敌人并发放击杀积分和金币。 | [开工铺](https://kaigongpu.com/product/lantern-vault) |
| [Merge Squad 2048 · 小队合成与生存](Games/1164-merge-squad2048-study/README.md) | 割草生存、二合、小队战斗 | 从摄像机视口外向地面求交生成敌人，并根据关卡和局内进度设置敌人属性。 | [开工铺](https://kaigongpu.com/product/merge-squad2048-study) |
| [Monster Survivors · 走位、经验和武器成长](Games/1168-monster-survivors-study/README.md) | 割草生存、波次战斗、局内构筑 | 在活跃敌人数量上限内批量投放波次敌人，并为每个敌人寻找合法坐标。 | [开工铺](https://kaigongpu.com/product/monster-survivors-study) |
| [Ridgeward · 山脊守卫](Games/1211-ridgeward/README.md) | 时机战斗、英雄养成、武器选择 | 在攻击结束阶段结算对目标的伤害、武器损耗和角色后续走向。 | [开工铺](https://kaigongpu.com/product/ridgeward) |
| [Heroes Arena](Games/1214-runeclash-arena/README.md) | 竞技场、英雄技能、英雄养成 | 检查英雄技能的冷却和法力，根据技能等级生成带伤害的技能物体。 | [开工铺](https://kaigongpu.com/product/runeclash-arena) |
| [电锯英雄 · Saw Arcade Workshop](Games/1218-saw-hit-study/README.md) | 迷宫闯关、躲避障碍、俯视闯关 | 移动锯循环预警，采样玩家位置并刷新追踪目标。 | [开工铺](https://kaigongpu.com/product/saw-hit-study) |
| [Slice Chef: Food Survivor · 飞刀厨神](Games/1225-slice-chef-study/README.md) | 割草生存、自动攻击、局内构筑 | 在敌人倒下后发放经验或生成经验宝石，并更新本局击败计数。 | [开工铺](https://kaigongpu.com/product/slice-chef-study) |
| [Quietstep Studio · 隐形刺客杀手](Games/1238-stealth-assassin-study/README.md) | 潜行闯关、视野躲避、任务关卡 | 判断敌人能否对视野中的对象开始瞄准。 | [开工铺](https://kaigongpu.com/product/stealth-assassin-study) |
| [Survival.io · 忍者生存与局内技能](Games/1246-survival-io-study/README.md) | 割草生存、装备养成、局内构筑 | 按照武器配置生成一串弹体，为每发设置伤害、射程和目标位置。 | [开工铺](https://kaigongpu.com/product/survival-io-study) |
| [Zombie Slayer · 僵尸围城与自动射击](Games/1279-zombie-siege-study/README.md) | 割草生存、僵尸题材、自动射击 | 在屏幕内选择距离最近的敌人，再依据当前武器射程更新自动攻击状态。 | [开工铺](https://kaigongpu.com/product/zombie-siege-study) |

### 射击（15）

| 游戏 | 玩法标签 | 片段内容 | 完整工程 |
| --- | --- | --- | --- |
| [飞机大战雷霆战机（PlaneBattle）](Games/1002-aether-squad/README.md) | 飞行射击、卷轴闯关 | 按射击间隔为战机生成直射或角度弹。 | [开工铺](https://kaigongpu.com/product/aether-squad) |
| [Alloy Patrol · 机器人](Games/1005-alloy-patrol-study/README.md) | 俯视射击、装备养成、地图闯关 | 生成俯视射击敌人的八向环形弹幕。 | [开工铺](https://kaigongpu.com/product/alloy-patrol-study) |
| [弓箭传说Cosin](Games/1030-bramble-arc/README.md) | 自动射击、房间闯关 | 根据移动状态、出手间隔和面向判断驱动英雄自动攻击。 | [开工铺](https://kaigongpu.com/product/bramble-arc) |
| [The Catapult Shooter · 导弹弹射器](Games/1052-catapult-shooter-study/README.md) | 物理弹射、守塔、同屏双人 | 根据拉动距离和发射者类型为游戏中的投石弹丸施加初速度冲量。 | [开工铺](https://kaigongpu.com/product/catapult-shooter-study) |
| [Cedar Frontline · 雪松前线](Games/1056-cedar-frontline/README.md) | 第三人称射击、AI 对手、装备选择 | 检查准星命中的对象是否满足自动开火条件。 | [开工铺](https://kaigongpu.com/product/cedar-frontline) |
| [Foamfront · 泡泡射击](Games/1104-foamfront-study/README.md) | 触点瞄准、关卡清场、泡沫射击 | 根据碰撞层、发射者与命中对象状态分发泡沫弹命中。 | [开工铺](https://kaigongpu.com/product/foamfront-study) |
| [Lineguard · 火柴人射击僵尸](Games/1144-lineguard-study/README.md) | 载具射击、二合、装备养成 | 从拖拽终点命中的车间零件中查找合法合成对象。 | [开工铺](https://kaigongpu.com/product/lineguard-study) |
| [Virus Blast（游戏内标题 BIO BLAST）](Games/1175-neon-spore/README.md) | 飞行射击、数值目标、躲避障碍 | 根据射击状态切换飞船所挂的两把辅助武器。 | [开工铺](https://kaigongpu.com/product/neon-spore) |
| [熊猫指挥官 · Panda Defense Workshop](Games/1185-panda-commander-study/README.md) | 飞行射击、卷轴闯关、战机升级 | 在敌机进入摄像机附近时，轮询对象池为敌机发射子弹。 | [开工铺](https://kaigongpu.com/product/panda-commander-study) |
| [Super Snipper](Games/1232-snipper-study/README.md) | 狙击射击、移动靶、关卡挑战 | 在瞄准状态释放输入时用射线识别游戏目标，并根据标签触发对应的射击反馈。 | [开工铺](https://kaigongpu.com/product/snipper-study) |
| [组队突突突 · Patrol Squad Workshop](Games/1236-squad-shooter-study/README.md) | 自动射击、房间闯关、角色养成 | 角色进门后切换到下一间房并激活敌人，最后一个出口则触发关卡结算。 | [开工铺](https://kaigongpu.com/product/squad-shooter-study) |
| [Frontier Relay Workshop · 英雄突击队](Games/1245-supper-commando-study/README.md) | 横版射击、平台跳跃、战役闯关 | 根据落地状态选择跳跃、向下穿过平台或消耗空中跳跃次数。 | [开工铺](https://kaigongpu.com/product/supper-commando-study) |
| [The Archer · 房间式弓箭地牢](Games/1253-the-archer-study/README.md) | 自动射击、地牢冒险、局内构筑 | 根据多重箭与射击模式为角色排布各发箭矢的起点和方向。 | [开工铺](https://kaigongpu.com/product/the-archer-study) |
| [War of Ships.io · 战舰大作战](Games/1271-war-of-ships-study/README.md) | 海战、缩圈生存、舰船养成 | 从场上其他舰船中找出距离最近且进入攻击判定范围的目标。 | [开工铺](https://kaigongpu.com/product/war-of-ships-study) |
| [The Zombie Realm · 僵尸射击塔防](Games/1278-zombie-defense-study/README.md) | 防守射击、僵尸题材、装备养成 | 按当前武器的剩余弹药装填弹匣，并解除换弹状态。 | [开工铺](https://kaigongpu.com/product/zombie-defense-study) |

### 策略（15）

| 游戏 | 玩法标签 | 片段内容 | 完整工程 |
| --- | --- | --- | --- |
| [Age of Battle · 我们是战士](Games/1003-age-of-battle-study/README.md) | 推线对战、兵种部署、资源管理 | 为推线单位刷新攻击目标，并根据目标和兵种决定接战状态。 | [开工铺](https://kaigongpu.com/product/age-of-battle-study) |
| [军队突袭 · Army Raid](Games/1010-army-raid-study/README.md) | 兵种部署、自动战斗、攻城 | 处理自动战斗单位扣血、退场和击倒敌军后的金币奖励。 | [开工铺](https://kaigongpu.com/product/army-raid-study) |
| [英雄之战 · Arena Tactics Workshop](Games/1017-battle-hero-study/README.md) | 推线对战、兵种部署、攻城 | 按关卡波次、兵种小组与生成间隔派出攻城守军。 | [开工铺](https://kaigongpu.com/product/battle-hero-study) |
| [Pawpalette Workshop · 萌猫合并卡牌](Games/1053-cat-merge-card-study/README.md) | 二合、卡牌养成、放置战斗 | 检查培养区是否至少有一对可供自动合并的猫卡。 | [开工铺](https://kaigongpu.com/product/cat-merge-card-study) |
| [Cog Bastion · 齿轮堡垒](Games/1061-cog-bastion-study/README.md) | 自动战斗、齿轮连接、兵种部署 | 把齿轮拖放到最近的格子并决定购买、合并或退回。 | [开工铺](https://kaigongpu.com/product/cog-bastion-study) |
| [Dusk Bulwark](Games/1088-dusk-bulwark/README.md) | 防线生存、自动攻击、局内构筑 | 按接触到的防线或攻击物更新敌人的攻击与受伤状态。 | [开工铺](https://kaigongpu.com/product/dusk-bulwark) |
| [Idle Counter Terrorists · 小队放置策略](Games/1124-idle-counter-terrorists-study/README.md) | 兵种部署、小队战术、自动战斗 | 为小队成员挑选武器射程内最近的单位，并监听目标死亡。 | [开工铺](https://kaigongpu.com/product/idle-counter-terrorists-study) |
| [Idle Tower Defense · 放置塔防](Games/1127-idle-tower-defense-study/README.md) | 塔防、放置战斗、波次防守 | 处理炮塔受击，按战斗状态、护盾余量与生命值分流。 | [开工铺](https://kaigongpu.com/product/idle-tower-defense-study) |
| [King Bird Defense · 路线塔防](Games/1135-king-bird-defense-study/README.md) | 塔防、波次防守、炮塔升级 | 按首发等待时间与波内间隔生成敌人，处理一波结束后的状态。 | [开工铺](https://kaigongpu.com/product/king-bird-defense-study?utm_source=github&utm_medium=referral&utm_campaign=unity_gameplay_catalog&utm_content=tower-defense) |
| [Meow Meld 合出喵王](Games/1158-meow-meld/README.md) | 二合、卡牌养成、队伍养成 | 遍历训练格，把资料 ID 相同的两张猫咪卡自动合并。 | [开工铺](https://kaigongpu.com/product/meow-meld) |
| [Pirates Defense · 海盗放置塔防](Games/1197-pirates-defense-study/README.md) | 塔防、卡牌部署、多路防守 | 将拖拽结束的海盗卡部署到有效通路，并扣除本局金币。 | [开工铺](https://kaigongpu.com/product/pirates-defense-study) |
| [Coilwatch Workshop · 蛇战塔防](Games/1230-snake-army-defense-study/README.md) | 塔防、兵种部署、波次防守 | 蛇形敌方单位的火箭炮塔按配置间隔轮流从左右炮口发射。 | [开工铺](https://kaigongpu.com/product/snake-army-defense-study) |
| [Stick Guys Defense · 城堡防守](Games/1239-stick-guys-defense-study/README.md) | 塔防、放置战斗、兵种养成 | 让守城单位按攻击类型等候不同时间，再对普通目标或首领结算伤害。 | [开工铺](https://kaigongpu.com/product/stick-guys-defense-study) |
| [电视人塔防监控人 · Toilet Fight: Police vs Zombie](Games/1259-toilet-fight-study/README.md) | 塔防、画线部署、兵种部署 | 按画线轨迹在合法区域生成防守单位，并按当前系数扣除部署资源。 | [开工铺](https://kaigongpu.com/product/toilet-fight-study) |
| [War Island · 战争之岛](Games/1270-war-island-study/README.md) | 占领据点、资源采集、兵种部署 | 在玩家进入旗帜触发区时，根据关卡进度启动占领旗点或本关胜利流程。 | [开工铺](https://kaigongpu.com/product/war-island-study) |

### 角色扮演（RPG）（6）

| 游戏 | 玩法标签 | 片段内容 | 完整工程 |
| --- | --- | --- | --- |
| [Almost a Hero](Games/1006-almost-ahero-study/README.md) | 放置 RPG、点击战斗、英雄养成 | 消耗技能点提升英雄技能，并沿当前分支恢复符合条件的装备技能等级。 | [开工铺](https://kaigongpu.com/product/almost-ahero-study) |
| [Crownweave · 帝国骑士战斗三消](Games/1077-crownweave-study/README.md) | 三消、英雄养成、剧情战斗 | 检查指定方块能否与某个方向的连续两个方块组成同类型三连。 | [开工铺](https://kaigongpu.com/product/crownweave-study) |
| [热血地牢 · Dungeon Raid Workshop](Games/1087-dungeon-raid-study/README.md) | 动作 RPG、地牢冒险、装备养成 | 结算剑击或法术造成的敌方伤害，并在敌人死亡时发放经验。 | [开工铺](https://kaigongpu.com/product/dungeon-raid-study) |
| [英雄无敌挂机 · Forge Vanguard Workshop](Games/1125-idle-hero-click-study/README.md) | 放置 RPG、自动战斗、英雄养成 | 结算上阵队友的一次随机攻击，包括未命中、普通攻击与暴击。 | [开工铺](https://kaigongpu.com/product/idle-hero-click-study) |
| [Featherhold Workshop · 萌鸡传说](Games/1143-legend-chicken-study/README.md) | 自动战斗、队伍养成、装备养成 | 根据当前关卡的战斗次数和刷怪模式，决定展开首领预告还是继续生成普通敌人。 | [开工铺](https://kaigongpu.com/product/legend-chicken-study) |
| [气泡英雄 · MatchLandPuzzleRPG](Games/1156-match-land-study/README.md) | 三消、队伍养成、市场经营 | 将本轮消除的棋子类型映射为可以出手的英雄，再逐个安排攻击。 | [开工铺](https://kaigongpu.com/product/match-land-study) |

### 体育（5）

| 游戏 | 玩法标签 | 片段内容 | 完整工程 |
| --- | --- | --- | --- |
| [Bankshot Bowling（弹墙保龄球）](Games/1016-bankshot-bowling/README.md) | 保龄球、反弹瞄准、物理解谜 | 用逐段射线计算保龄球瞄准时的反弹路径。 | [开工铺](https://kaigongpu.com/product/bankshot-bowling) |
| [超级 3D 篮球（basketball battle fr2k）](Games/1074-court-tempo/README.md) | 篮球、队伍对抗、AI 对手 | 判断发生身体碰撞时能否拦截持球对手。 | [开工铺](https://kaigongpu.com/product/court-tempo) |
| [Cushion Circuit（走位台球）](Games/1078-cushion-circuit/README.md) | 台球、反弹瞄准、关卡挑战 | 在玩家松开球杆时根据拖动距离折算击球力度，并请求出杆。 | [开工铺](https://kaigongpu.com/product/cushion-circuit) |
| [3D 真实钓鱼 · Fishing Hook](Games/1102-fishing-hook-study/README.md) | 钓鱼模拟、时机挑战、张力控制 | 比较抛竿读条与目标标记的位置，区分两种时机结果。 | [开工铺](https://kaigongpu.com/product/fishing-hook-study) |
| [Puppet Climb 3D · 攀岩我最溜](Games/1206-puppet-climb-study/README.md) | 物理攀岩、蓄力跳跃、时机挑战 | 释放蓄力时清空布偶各部位的旧速度，并在髋部施加新的力。 | [开工铺](https://kaigongpu.com/product/puppet-climb-study) |

### 棋牌桌游（3）

| 游戏 | 玩法标签 | 片段内容 | 完整工程 |
| --- | --- | --- | --- |
| [Jade Atrium · 玉庭麻将](Games/1130-jade-atrium-study/README.md) | 麻将接龙、图案配对、叠层解谜 | 按叠放麻将牌的上方与左右阻挡关系判断该牌能否参与配对。 | [开工铺](https://kaigongpu.com/product/jade-atrium-study) |
| [Monopol · 大富翁棋盘本地研究](Games/1167-monopol-study/README.md) | 大富翁式棋盘、骰子走格、地产事件 | 结算抽到的棋盘事件卡，按卡类型发钱或把棋子移动到指定地块。 | [开工铺](https://kaigongpu.com/product/monopol-study) |
| [Suit Stacks · 花色叠叠](Games/1242-suit-stacks/README.md) | 纸牌排序、叠片排序、槽位管理 | 处理点列后的高亮、取消选中，以及向目标列放入已选牌。 | [开工铺](https://kaigongpu.com/product/suit-stacks) |

### 竞速（3）

| 游戏 | 玩法标签 | 片段内容 | 完整工程 |
| --- | --- | --- | --- |
| [特技骑手 · Bike Arena Workshop](Games/1020-bike-attack-race-study/README.md) | 摩托竞速、道具竞速、车辆解锁 | 根据玩家速度修正 AI 摩托的车速和车道位置。 | [开工铺](https://kaigongpu.com/product/bike-attack-race-study) |
| [Bridge Run](Games/1032-bridge-run-study/README.md) | 搭桥竞速、资源收集、障碍赛 | 处理竞速角色捡砖，或在有存砖时替换对手搭好的台阶。 | [开工铺](https://kaigongpu.com/product/bridge-run-study) |
| [Kocheng Team Racing · 卡通车竞速](Games/1139-kocheng-team-racing-study/README.md) | 卡丁车竞速、道具竞速、关卡挑战 | 定期按玩家和电脑车的赛程差调整电脑车速上限。 | [开工铺](https://kaigongpu.com/product/kocheng-team-racing-study) |

### 音乐节奏（2）

| 游戏 | 玩法标签 | 片段内容 | 完整工程 |
| --- | --- | --- | --- |
| [糖果钢琴黑白块 · Sugar Keys Workshop](Games/1048-candy-piano-study/README.md) | 音游、落键玩法、长按音符 | 判断下落音符离开可操作区域后应按完成还是漏键结算。 | [开工铺](https://kaigongpu.com/product/candy-piano-study) |
| [Music Cat! Piano Tiles Game 3D · 律动小猫](Games/1172-music-cat-study/README.md) | 节奏跑酷、音符收集 | 小猫命中音符时，根据角色与音符中心的横向距离分配判定和分数。 | [开工铺](https://kaigongpu.com/product/music-cat-study) |

### 博彩模拟（1）

| 游戏 | 玩法标签 | 片段内容 | 完整工程 |
| --- | --- | --- | --- |
| [Ember Reels · 余烬转轮](Games/1090-ember-reels/README.md) | 老虎机模拟、转轴玩法、虚拟币 | 扫描已选择的中奖线，并单独按散布符号数量匹配奖励。 | [开工铺](https://kaigongpu.com/product/ember-reels) |
