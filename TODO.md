# GameHelper 插件：TODO 与接手上下文

更新日期为 2027-01-01。后续 agent 请先读本文，再读 [插件说明](Plugins/ShowMeWisp/README.md) 和 [Windows 调试说明](Plugins/ShowMeWisp/WINDOWS-DEBUG.zh-CN.md)。

## ShowMeWisp 祭坛高亮及地形采样（2027-01-01）

- [x] 预兆和献祭祭坛独立地图方框与场景立体框。复用 Radar 已有 ScanSleepingEntities 和 TgtTilesLocations，检测到幽林信号后后台扫描远处祭坛并自动记录地形。未改核心或 Radar。
- [x] ShowMeWisp 139 项回归通过。rebuild-test.ps1 更新 Test，首次 0 错误、4 警告，最终增量构建 0 错误、0 警告。25 项加载与接口检查通过，插件 DLL 与构建一致，ShowMeWisp 配置哈希不变。
- [ ] 用户跑几次后复盘 Test/Plugins/ShowMeWisp/diagnostics/altars/*.jsonl。按 areaHash 去重并区分血色幽火，比较 awake / sleeping 首次发现距离、地形键及相对偏移、同键已到访位置的漏报和误报。未验证实机显示、远距实体可见性或固定地形关联，不提前标记猜测位置。

## ShowMeWisp 支持 Crimson Wildwood（2026-12-31）

- [x] 本机 PoE2 资源索引确认 wisp_blood_sml/med/big.ao，添加血色幽火独立颜色、缩放和连线。Chests.datc64 确认 ConquerorsVampireOmenChest 对应 OmenShrineVampiric 模型，标注“血色预兆祭坛”。OmenChest 与 LandmarkOmenChest 标注“预兆祭坛”。沿用宝箱开启状态与地面框，无核心修改。
- [x] ShowMeWisp 127 项回归通过。rebuild-test.ps1 部署成功，0 错误、4 警告。Test 通过 25 项插件加载与接口检查，ShowMeWisp DLL 哈希与构建一致，插件个人设置哈希不变。
- [ ] 待在 Crimson Wildwood 实测 awake 实体、红色幽火三档与连线、祭坛标签和开启后隐藏。若仍缺失，使用插件一次性对比 awake / sleeping，关键字 Azmeri。

## 同步 GameHelper 1.6.1（2026-12-30）

- [x] 合并 MordWraith main 的 7c3eb84。核心与启动器文件版本 1.6.1，核心程序集 3.1.1.0。更新涉及进程和实体读取、Radar、HealthBars、PoBCompare。插件加载测试增加 HealthBars。
- [x] Windows Release 编译 0 错误、4 条警告。ShowMeWisp 118、UniqueLoot 60、Combat 80、Follow 344、CombatReader 77、Bloodybot2 141 项回归及 15 项部署保护检查通过。rebuild-test.ps1 更新 Test，0 错误、0 警告。实际部署通过 25 项加载与接口检查、4 项 Atlas2 藏身处和 8 项招兵筛选模拟检查。原 24 个插件齐全，50 个 DLL 与构建输出一致，43 个配置及布局文件逐字节不变。记录见 artifacts/diagnostics/core-1.6.1-20261230。
- [ ] 未运行需要 PoB2 源码和天赋树的同步测试。游戏内读取、叠加显示与装备比较待实测。

## 集成 RecruitTracker（2026-12-29）

- [x] 从 APXEOLOG/GameHelper2-RecruitTracker v1.0.2（8614d3e）引入 MIT 源码和许可证，改为内置插件，增加 38 条简体中文界面翻译。默认打开地图时显示招兵窗口和标签，隐藏已完成和空哨站。不发送输入。
- [x] Windows Release 编译 0 错误、4 条警告。15 项部署保护检查通过。rebuild-test.ps1 更新 Test，0 错误、0 警告。Test 通过 24 项加载与接口检查及 8 项模拟筛选检查。插件 DLL 与编译输出一致，42 个个人配置和布局文件不变。记录见 artifacts/diagnostics/recruit-20261229。
- [ ] 待实机确认兵种、阵营、剩余人数和路线。打开异界地图并关闭右侧面板，点击顶部的“招兵”（Recruits）可切换窗口。

## 同步 GameHelper 1.6.0（2026-12-29）

- [x] 合并 MordWraith main 至 81011bb，含 1.5.26 和 1.6.0。核心和启动器文件版本 1.6.0，核心程序集 3.1.0.0。按用户要求保留 StashUtility、RunecraftHelper 和已有定制。更新包含技能图标索引、地图界面读取、Radar、LootValue、PoBCompare 和 PlayerBuffBar。
- [x] Windows Release 编译 0 错误、4 条警告。ShowMeWisp 118、UniqueLoot 60、Combat 80、Follow 344、CombatReader 77、Bloodybot2 141 项及部署保护 15 项通过。rebuild-test.ps1 成功，0 错误、0 警告。Test 通过 23 项加载和接口检查，原 23 个插件齐全，49 个 DLL 与输出一致，42 个配置与布局文件逐字节一致。记录见 artifacts/diagnostics/core-1.6.0-20261229。
- [x] Test 的 Atlas2 通过 4 项藏身处模拟检查。模拟 Conquerors_Endgame_Recruit 可按 Recruitment Outpost 搜索。按兵种筛选见上方 RecruitTracker 记录。
- [ ] 待实机验证地图、技能、招兵哨站显示及其他游戏内功能。

## 恢复 RunecraftHelper（2026-12-25）

- [x] 上游 3296e4e 取消内置，按用户要求从移除前的 73a3203 恢复 RunecraftHelper 源码、配方、图标及本地化，重新加入解决方案和部署检查。以后同步保留此插件。
- [x] Release 编译通过。15 项部署保护检查通过，rebuild-test.ps1 更新 Test，0 错误、0 警告。实际部署通过 18 项加载和接口检查，包含插件加载和配方读取。配方目录 324 条。插件 DLL 哈希与构建一致，41 个配置和布局文件不变，原启用状态保留。
- [x] 用 Test 插件读取原缓存 309 条价格，独立联网测试从 poe.ninja 刷新到 352 条，按物品图标查询成功。测试结果仅写入 artifacts/diagnostics/runecraft-20261225，未覆盖个人缓存。
- [ ] 待实机确认 Expedition 制作面板价格绘制。

## Atlas2 玩家藏身处奖励（2026-12-25）

- [x] 奖励缓存排除已完成的玩家藏身处，同时清除对应的路线选择。保留未解锁目标和完整寻路图。离线模拟同一节点可进入、已完成、重复刷新和未解锁四种情况通过。整套 Release 编译 0 错误、7 条警告，构建目录通过含 Atlas2 的 16 项加载和接口检查。记录见 `artifacts/diagnostics/atlas-hideouts-20261225`。
- [x] 关闭占用进程后重跑 rebuild-test.ps1，部署 0 错误、0 警告。Test 通过 16 项插件加载和接口检查及上述 4 项藏身处模拟检查，Atlas2.dll 与构建输出哈希一致，41 个配置及布局文件逐字节不变。
- [ ] 待游戏内确认完成标志及奖励显示。

## 同步 GameHelper 1.5.25（2026-12-24）

- [x] 合并 MordWraith main 的 `07b15eb`，包含 v1.5.25 标签 `45aa181` 之后的更新。核心和启动器文件版本为 1.5.25，核心程序集版本沿用上游 3.0.12.0，供插件兼容性检查使用。保留本地重建脚本和插件迁移，适配内存加载并跳过只含配置的插件目录。
- [x] 新增 PoBCompare、Conquerors。按上游取消内置 Atlas、RitualHelper、LootTracker、RunecraftHelper、StashValueByZx0，保留 Atlas2 和原有个人配置。
- [x] Windows Release 编译 0 错误、7 条警告。ShowMeWisp 118、UniqueLoot 60、Combat 80、Follow 344、CombatReader 77、Bloodybot2 141 项回归通过。部署保护 15 项通过。rebuild-test.ps1 更新 Test，0 错误、3 条警告。Test 实际加载和 API 检查 15 项通过，48 个 DLL 与构建输出哈希一致，37 个个人配置和布局文件逐字节一致。备份和日志见 `artifacts/diagnostics/core-1.5.25-20261224`。
- [ ] 实机验证 PoE2 读取、叠加层、跟随及新增插件功能。

## 同步 GameHelper 1.5.16（2026-12-14）

- [x] 合并 MordWraith 的 `main`，对应 `v1.5.16` 标签 `c98156f`。包含键鼠暂停菜单识别、技能充能与冷却 API、PlayerBuffBar 技能冷却显示，以及 Radar 和 AutoHotKeyTrigger 更新。标签源码中的核心和启动器版本仍未更新，本 fork 两处统一为 1.5.16。
- [x] Windows Release 整套编译通过，0 错误、7 条已有源码警告。ShowMeWisp 118 项、UniqueLoot 60 项、Combat 80 项、Follow 344 项、CombatReader 77 项、Bloodybot2 141 项回归通过。运行 `rebuild-test.ps1` 更新本机 `Test`，部署构建 0 错误、0 警告，实际运行目录通过 13 项加载和 API 检查。核对 11 个部署文件与构建输出哈希一致，包含 PlayerBuffBar 新的技能图标资源。
- [x] 37 个个人配置和布局文件逐字节一致。核对 `plugins.json` 意义一致后恢复原始字节，归档旧启动器日志。验证记录与备份位于 `artifacts/diagnostics/core-1.5.16-20261214-211104095`。
- [ ] 实机验证新版暂停菜单、技能冷却、PoE2 游戏读取和叠加层绘制。

## 同步 GameHelper 1.5.15（2026-12-13）

- [x] 合并 MordWraith 的 1.5.15 发布源码 `b2ae9cf`。`v1.5.15` 标签指向 `5020770`，后续发布源码统一了核心的版本号并更新了 RitualHelper。同步包含 PoE2 1.0 offsets、游戏数据、新的 SkiaSharp 纹理实现及配套上游插件。核心和启动器均为 1.5.15。保留 fork 的地图投影、实体扫描、掉落物读取、插件迁移和跳过在线二进制更新的启动方式。SimpleBars 沿用核心的路径纹理接口，移除未使用的 ImageSharp 引用。
- [x] Windows 完整 Release 编译通过，0 错误、7 条已有源码警告。ShowMeWisp 118 项、UniqueLoot 60 项、Combat 80 项、Follow 344 项、CombatReader 77 项、Bloodybot2 141 项检查通过。运行 `rebuild-test.ps1` 更新整套 `Test`，增量编译 0 错误、0 警告，实际部署目录通过全部 13 项插件发现、加载和接口检查，11 个核心、依赖及插件文件与构建输出的 SHA-256 一致。
- [x] 37 个个人配置和布局文件与更新前逐字节一致。旧 `plugins.json` 经语义检查后恢复原始字节。此前的 `Error.log` 和 `launcher.log` 同配置归档在 `artifacts/diagnostics/core-1.5.15-20261213-155602517`，该目录也记录了构建、测试和部署结果。
- [ ] 实机验证 PoE2 内存读取、地图及纹理绘制、幽火、暗金掉落和跟随。现有测试使用离线样本和实际部署的插件加载器，未启动 GameHelper 图形界面。

## 按用户要求撤回冻结排查改动（2026-10-25）

- [x] 用户明确要求撤回本轮全部改动，并自行切回 DX12、不再用 Vulkan；停止后续渲染方案研究。以 `git revert --no-commit e06e17b 8f1cf9a` 撤回自动运行日志、Present 依赖修补及其构建接入/专用测试。核对应用源码与排查前 `5580616` 完全一致，本节仅记录回退交接。不改游戏或 NVIDIA 设置，个人配置和此前插件功能保留；独立诊断程序均已自行结束，本地证据/配置备份留在忽略目录 `artifacts/diagnostics`。
- [x] 先完整 clean，再整套 Release 编译成功，0 错误、63 条既有警告；构建输出的 13 项实际插件发现/加载/API 检查通过。CTO 依赖恢复为 NuGet 原版，SHA-256 `B60BDF884B48949AB9376C8CD390A6E5E5D2D6F7DB0804C0ED77E59ED50AE89A`，没有残留修补工具输出。证据：本机 `artifacts/diagnostics/revert-freeze-clean.log`、`revert-freeze-solution-build.log`、`revert-freeze-built-plugin-tests.log`。
- [x] 首轮 Test 回退被 `Ocndec Mrvafwtyhp Hysdmdip.exe`（PID 53600）占用保护阻止；用户正常关闭并确认后，独立备份 37 个配置/布局及 1 份运行日志，再通过 `rebuild-test.ps1` 成功更新整套 Test，0 错误、56 条既有 NU1900 网络审计警告。实际 Test 的 13 项插件检查通过，原版 CTO 哈希匹配，部署核心与构建输出哈希一致，修补工具没有残留；37 个配置/布局与备份逐字节一致（`plugins.json` 仅格式改变，经 JSON 语义一致检查后恢复原字节）。原日志归档至独立备份；回退后的正式脚本不再含本轮新增的日志保留逻辑。证据：`artifacts/diagnostics/revert-freeze-verification.json`、`revert-freeze-backup-location.txt`、`revert-freeze-test-deploy-final.log`、`revert-freeze-deployed-plugin-tests.log`。保留历史，通过普通回退提交同步用户 fork main；没有强杀进程或启动 GameHelper/发送游戏输入。

## Bloodybot2 Follow：一键暂停移动 / Park，移除队长精英计数停止（2026-10-23）

- [x] 用户认为自动躲避效果不好，明确移除“按队长周围怪物数量停止跟随”，改为可手动停车的一键移动暂停。Follow 页新增点击录制的暂停/恢复键，默认 F7；按一次只暂停移动，再按一次恢复，F6 / Esc / Web 停止仍停止整套运行。
- [x] Park 立即释放共享 WASD / P2 箭头，清空寻路、旧路线、P2 纠偏、脱困及低血撤离状态。暂停优先于全部自动移动；已接受技能正常释放，战斗仍按原监测角色、映射、条件和冷却独立运行，不依赖队长可见或导航地形。手动选停车位置后保持 Park；恢复从新鲜位置重新寻路。预览、150 ms 释放、失焦/面板/聊天、配置版本和发键前复核、断更及主动停止保护保留。
- [x] 删除队长精英扫描与危险停止逻辑/UI/持久化字段，旧 avoidDanger / dangerRange / dangerEliteLimit 读取和导入时忽略，加载不改写个人文件；显式保存备份原文件并移除旧字段。缺少暂停键的旧配置默认 F7，原启停已用 F7 则自动选 F8；保留旧 Follower 迁移、原文件、Bloodybot1 样式和稳定/延后 datalist。暂停键不得与移动、启停或技能键冲突。
- [x] 最终回归通过：141 项配置/运行/真实 HTTP、344 项 Follow、77 项真实适配器夹具、80 项 Combat、48 项无头 Chrome（含录制/保存/旧导入/布局）；包含 Park 覆盖低血撤离/P2 纠偏、松键失败重试、保持已接受技能、预览、断更、Esc/配置应用停止。均使用模拟数据和输入，未连接游戏。Chrome 截图人工检查通过，证据：`artifacts/bloodybot2/park-20261023`；最终截图：`artifacts/bloodybot2/ui-1792792798015`。仅修改插件内部接口，无核心、offsets 或公共框架 API 添加。
- [x] 整套 `rebuild-test.ps1` 成功更新 Test，最终 0 错误、56 条既有 NU1900 包审计网络警告；首轮重建另有 4 条既有 WorldDrawing nullable 警告，修改的插件源码无新增编译警告。Test 的 13 项实际插件发现/加载/API 检查通过，Bloodybot2 DLL 与构建输出 SHA-256 一致。37 个个人配置/布局与独立备份逐一核对；`plugins.json` 仅格式变化，经 JSON 语义一致检查后恢复原字节。保留脚本配置归档，无强杀进程或绕过文件锁。已核对远端用户 fork main 与修改前本地一致；提交推送目标仅 `mxc1868/Gamehelper` 的 main，不创建 ZIP/Release。
- [ ] 实机确认 F7 暂停/恢复、手动停车、P1/P2 松键、队长离开画面后继续施法及原技能规则/映射；离线、Chrome 和加载检查不等于游戏验证。低血撤离保留为独立的可选功能，Park 期间不执行。

## Bloodybot2 Follow：Life+ES 低于 50% 时逃离黄怪群（2026-10-10）

- [x] 用户追加低血撤离，确认任一存活 P1/P2 低于 50% 都触发、优先保护比例最低者，并明确 P1 的 WASD 同时控制双人、P2 的箭头可单独控制。Follow 页新增默认关闭的“低血自动撤离”，生命比例按 `(当前 Life + 当前 ES) / (可用 Life 上限 + 可用 ES 上限)` 加权计算，扣除保留；无 ES 可用，未知/矛盾读数松键等待。相同比例优先 P1，尸体排除；P1 用共享 WASD 撤离双人，P2 仅用箭头撤离自身。
- [x] 黄怪检测 / 聚类 / 安全距离可配置，默认 50 / 15 / 30 格，范围分别为 5–150 / 3–50 / 3–检测范围。只聚类自身检测范围的可见 Rare，按相邻距离建立连通分组并计算中心，优先离开最近怪群；暗金只参与队长危险暂停。安全距离按到全部检测到的黄怪的最小距离计算，包含可见免伤黄怪，排除无效、死亡、友方和隐藏怪；超过 256 个黄怪松键等待，不能把截断扫描当作安全。
- [x] 每次新鲜观测重新规划地形可达的远离路线，搜索上限 4096 节点 / 8 ms，可先走更安全的中间位置；逐段/转向检查地形和黄怪间距。撤离覆盖普通 Follow、队长危险暂停、P2 纠偏、原脱困和新技能；已接受技能先释放，安全/无路等待期间战斗仍按独立规则运行。无远离路线则松键重试，不盲目推进。到达安全距离或无附近黄怪时仍暂停跟随等血，全部存活角色回到至少 50% 后按新鲜状态恢复普通导航。低血判断不依赖队长可见/存活或战斗监测对象。
- [x] 切换保护对象前释放旧按键/路线/搜索/纠偏/恢复状态，保留 150 ms 移动租期、预览、手动接管、失焦/聊天/面板、身份/区域复核、断更与主动停止保护。游戏内显示比例、撤离角色、怪群中心/数量、目标及路线。旧文件/旧导出缺少字段默认关闭，加载不改写个人配置；保持原样式、稳定/延后更新 datalist、旧 Follower 文件。只修改插件内部，无核心、offsets 或公共框架 API 添加。
- [x] 350 项 Follow、85 项真实适配器/危险/撤离输入交接、132 项配置/运行/真实 HTTP、80 项 Combat、48 项无头 Chrome 检查通过。新增覆盖加权比例、50% 边界、保留/无 ES/未知读数、最低存活角色、独立队长选择、多个/链式怪群、群中心、墙体/包围/预算/中间路线、黄怪筛选/免伤/隐藏/扫描超限、WASD→箭头→WASD 松键顺序、失败重试、已接受技能、主动停止、旧配置不改写及旧导出导入。HTTP / Chrome 使用获准的本机模拟服务，无游戏内存/真实输入；界面截图人工检查通过。证据：`artifacts/bloodybot2/low-health-escape-20261010`；Chrome 截图：`artifacts/bloodybot2/ui-1791677428160`。
- [x] 成功执行 `rebuild-test.ps1` 更新整套 Test：0 错误、60 条既有警告（56 条 NU1900 包审计网络警告、4 条 WorldDrawing nullable 警告），新增插件代码无编译警告。Test 的 13 项实际插件发现/加载/API 检查通过，Bloodybot2 DLL 与构建输出 SHA-256 一致。37 个个人配置/布局与独立备份哈希全部一致，`plugins.json` 经 JSON 语义一致性检查后恢复原字节；保留脚本配置归档，未强杀进程或绕过文件锁。构建、备份和核验日志在上述证据目录。源码已核对远端用户 fork `main`，提交推送只到该 fork；不创建 ZIP/Release。
- [ ] 实机确认真实 Life/ES、最低比例者切换、P1 共享/P2 单独位移、怪群移动/两侧包围/墙角时的路径及回血恢复。只依赖当前 AwakeEntities 和地形，不能保证读取范围外敌人、AOE 或所有地图碰撞；离线/Chrome/加载检查不等于游戏验证。

## Bloodybot2 Follow：队长周围精英超限时暂停（2026-10-10）

- [x] 用户要求增加“躲避危险”toggle，并确认危险范围以队长（Follow 目标）为中心。Follow 页新增持久化开关、检测范围和精英数量上限；默认关闭、50 格、上限 3，范围 1–150 格，上限 0–100。黄怪 / 暗金怪合计严格超过上限才暂停（3→4 暂停，降回 3 恢复），包含范围边界，上限 0 表示出现第一个精英就暂停。
- [x] 危险检测独立于战斗监测角色、战斗开关、技能范围及条件，直接扫描队长周围的 AwakeEntities。抽取插件内部共享 `MonsterReader`，保留 Radar 的 Monster / EntityState.None / 稀有度识别，排除无效、核心判死/友方、隐藏怪物和无效位置；已知免伤精英仍计入危险，战斗仍排除免伤目标。无核心、offsets 或公共框架 API 改动。
- [x] 超限立即释放共享 WASD / P2 箭头，取消旧搜索/路线、纠偏与脱困，保留启动状态；危险解除后按新鲜角色和队长位置恢复正常导航。战斗技能继续按独立规则运行，已经接受的技能短按保留。危险判断覆盖普通跟随、P2 纠偏、脱困和预览；150 ms 过期释放、手动输入、主动停止、配置应用、切区/失焦等既有保护保留。状态窗显示危险原因、范围、上限和当前计数。
- [x] 旧 v2 文件和导入缺少新字段时默认关闭，加载不改写个人配置；原样保留 `styles.css`、稳定/延后更新的 datalist、旧 Follower 配置和迁移。README / Web 说明已更新。
- [x] 324 项 Follow、65 项真实适配器/危险暂停、125 项配置/运行/真实 HTTP、80 项 Combat 和 44 项无头 Chrome 检查通过。新增覆盖队长范围独立于跟随者的 150 格扫描、几何/数量边界、稀有度/隐藏/免伤、WASD / 箭头松键、取消搜索/脱困、独立技能、释放失败重试、主动停止、旧配置不改写和旧导出导入。HTTP / Chrome 在普通沙箱遇到既知 HTTP.sys / 本机连接限制后，于获准的本机模拟服务环境通过；没有连接游戏或发送真实输入。定向插件源码编译成功，仅有既存核心/NU1900 警告。证据目录：`artifacts/bloodybot2/danger-20261010`；Chrome 截图：`artifacts/bloodybot2/ui-1791671684271`。
- [x] 成功执行 `rebuild-test.ps1` 更新整套 Test：0 错误、60 条既有警告（56 条 NU1900 包审计网络警告、4 条 WorldDrawing nullable 警告），新增插件代码无编译警告。Test 的 13 项实际插件发现/加载/API 检查通过，Bloodybot2 DLL 与构建输出 SHA-256 一致。37 个个人配置/布局与独立备份哈希全部一致，`plugins.json` 经 JSON 语义一致性检查后恢复原字节；脚本配置归档仍保留，未强杀进程或绕过文件锁。构建、配置快照和核验记录在上述证据目录。源码已核对远端用户 fork `main`，提交推送只到该 fork；不创建 ZIP/Release。
- [ ] 实机确认队长周围计数、接近/离开范围、数量超限/解除后恢复，以及 P2 纠偏/脱困期间的危险暂停。只统计当前 AwakeEntities 可读怪物，不保证读取范围外的敌人；功能仅暂停移动，不会主动绕开怪物或 AOE。合成、Chrome 与加载检查不等于游戏验证。

## Bloodybot2：按最近存活角色控制距离，死亡后继续跟随（2026-10-06）

- [x] 用户报告 P1 距离尚远但 P2 已靠近队长、可能受到 AOE，以及一人死亡后跟随暂停。共同跟随的停止/恢复距离改为存活 P1/P2 到队长距离的较小值；任意存活角色进入停止范围即松键、取消旧路线/脱困，全部存活角色达到恢复距离才继续。共享 WASD 仍按 P1 位置转向，双方存活时的 P2→P1 纠偏仍独立按归队规则判断。
- [x] 一人死亡时保留启动状态，排除尸体坐标/投影/距离：P2 死亡由 P1 用 WASD 跟队长，P1 死亡由 P2 仅用箭头直接跟队长，暂停双人纠偏。存活组合改变时释放旧输入、取消搜索/路线、清除脱困与距离滞回，复活后按新鲜位置重新判断双人协调。全部死亡则松键并至少每 250 ms 重试，复活后自动继续；队长死亡仍等待队长恢复，角色或关键数据不可读仍松键等待。发键前重新核对本帧的存活组合，若变化则取消输入并重新读取。
- [x] 保留 150 ms 过期释放、预览、手动输入、失焦/面板/聊天、区域和实体身份复核、主动停止、技能冷却及纠偏/脱困优先。战斗仍按用户指定的监测角色和技能映射，不因死亡自动换角色。只修改 Bloodybot2 内部导航；没有核心、offsets 或公共框架 API 变更。Web 说明、README 和状态窗口同步更新，原 Bloodybot1 `styles.css` 哈希保持不变。
- [x] 318 项 Follow 导航、118 项配置/运行/真实 HTTP、80 项 Combat 检查通过。新增覆盖 P2 先进入停止半径、最近角色交换、双方才可恢复、尸体在队长身边/坐标不可用、P1/P2 单独存活、双方死亡等待、复活、WASD→箭头切换顺序及 150 ms 释放。HTTP 先遇到已知受限沙箱 HTTP.sys 无效句柄，在获准的本机回环模拟服务环境通过；没有连接游戏或发送真实输入。
- [x] 成功执行 `rebuild-test.ps1` 更新整套 Test：0 错误、60 条警告（56 条既有 NU1900 包审计网络警告、4 条既有 WorldDrawing nullable 警告）；新增插件代码没有编译警告。Test 的 13 项实际插件发现/加载/API 检查通过，Bloodybot2 DLL 与当前构建输出 SHA-256 一致。37 个个人配置/布局与独立备份哈希全部一致，`plugins.json` 经 JSON 语义一致性核对后恢复原字节；保留旧 Follower 配置和脚本归档，未强杀进程或绕过占用保护。备份、测试、整套构建和校验记录在 `artifacts/bloodybot2/nearest-survivor-20261006`。提交推送目标仍为用户 fork `main`，不创建 ZIP/Release。
- [ ] 实机确认 P2 比 P1 更近时的停止/恢复，以及 P1/P2 分别死亡、双方死亡再复活、存活状态变化时的路线和按键交接。角色实体或 Life 不可读时仍会先等待，不能根据陌生角色猜测存活者；编译、合成回归及加载检查不等于游戏验证。

## Bloodybot2：两秒顶墙后探索、失败方向记忆与 P2 归队（2026-10-04）

- **本轮最新指令：用户已退出 GameHelper，明确“build 并且推送”，解除前轮暂不编译的限制。已完成本轮回归、整套 Test 构建部署、实际插件加载和配置一致性检查；按既有授权提交推送到用户 fork `main`，不创建 ZIP/Release。**
- [x] `UnstuckRecovery` 共用于共同跟随和 P2 纠偏。明确无路先朝当前目标直走；连续新鲜观测 2 秒没有至少 2 格位移后探索。有正常路线但卡住仍按配置的 `StuckMilliseconds`，触发后直接探索，不追加两秒。每次推进最多 600 ms、观察至少 120 ms；短暂松键/重新寻路不重置脱困计时，暂停与超过 150 ms 的观测间断不计入。无有效坐标/投影时松键等待。
- [x] 探索按侧向、斜向、后退分档随机左右顺序，一轮不重复已尝试方向，不以地形否决试探；无位移的方向在卡点 12 格内记忆 10 秒，普通重新寻路/短暂停顿保留，离开卡点、到期、身份/区域/启停重置时清除。一轮用尽松键休息 1 秒。有位移的方向先继续脱离墙角 8 格，再允许试走新路线；单方向累计推进最多约 2.4 秒或 16 格。持续从真实新位置寻路，新路线须观察至少 300 ms 且实际移动 4 格才结束恢复；仅出现路线或挪动一小步不会清除脱困。停止半径/P2 归队可提前结束。
- [x] `SearchPath` 返回 Found、StartBlocked、GoalBlocked、Unreachable、BudgetExceeded、Cancelled、Invalid；保留内部 `FindPath` 精确终点包装供既有测试使用。搜索超时/取消保持可用旧路线并重试，不当作墙体阻挡。目标附近落脚点由目标一侧的有界短路径集合产生，不将目标圆范围内的隔墙位置直接视为可达；目标网格被误标时，仅接受该目标实际观测过、仍可走且相距不超过 4 格的位置作为参照。明确关闭的门阻断这种回退；不吸附/改写跟随者起点。
- [x] P2 到归队范围后，直线检测失败会做上限 1024 节点/3 ms 的局部路径复核，路长须不超过归队距离加 2 格；支持短拐角归队，保留隔墙和长绕路的纠偏。恢复期间仍仅发当前阶段的键：共同 WASD 按 P1 位移观察，P2 纠偏暂停共同 WASD、仅发箭头并观察 P2 位移。保留预览、150 ms 输入租期、区域/角色/目标身份复核、主动停止及战斗优先级边界。无核心/offsets 或公共框架 API 修改。
- [x] 更新 Web 说明、README 和状态文字；保留已有配置结构与样式。补写 `tests/Follower.Tests/Program.cs`：两秒边界、不重复候选、失败记忆位置/过期/重置、有效侧移保持、新路线实际位移验证、暂停/断更、换向/无效投影、两种键位和 150 ms 松键；另含搜索原因、目标附近落脚点、历史位置、关门、短拐角与隔墙归队样本。
- [x] 本轮 296 项 Follow 导航、118 项配置/运行/真实 HTTP、80 项 Combat 检查全部通过；包含新增搜索分类、目标落脚点/历史位置、归队短路径、两秒边界、随机方向记忆、有效侧移保持、路线位移验证及暂停/输入租期回归。HTTP 在获准的本机模拟服务环境执行，未连接游戏或发送真实输入。源码逐段审阅、调用点核对及 `git diff --check` 通过，原 Bloodybot1 `styles.css` 哈希保持不变。
- [x] 用户退出后备份 37 个配置/布局，成功执行 `rebuild-test.ps1` 更新整套 Test；0 错误、60 条警告（56 条 NU1900 网络审计警告、4 条既有 WorldDrawing nullable 警告）。此前插件定向构建另有 3 条既有核心 nullable/XML 警告；新增插件代码无编译警告。Test 的 13 项实际插件发现/加载/API 检查通过，Bloodybot2 DLL 与构建输出 SHA-256 一致。37 个配置/布局与部署前备份哈希全部一致，`plugins.json` 仅在 JSON 语义一致性检查通过后恢复原字节；保留旧 Follower 配置及构建备份归档。未强制终止进程或绕过占用保护。日志、独立配置快照及校验记录：`artifacts/bloodybot2/corner-recovery-20261004`。
- [ ] 实机确认 P2 顶墙两秒后探索、有效侧移是否足够离开拐角、P1 静止贴墙时的目标历史位置、短绕行归队、同卡点重复失败和失焦/停止恢复。地形整体不可信且没有目标历史位置时仍只能实际试探，不能保证每种地图碰撞都能解决。

## Bloodybot2 Follow：停止半径、无路立即直走及加大脱困（2026-10-03）

- [x] 用户报告设置 30 格仍走到队长身边、贴墙容易 no path、脱困位移太小。源码确认旧停止条件还要求 `grid.Clear`，地形/墙角判断为阻挡时会覆盖停止半径。现停止/恢复仅按实际网格直线距离及滞回判断；进入停止范围即释放移动、取消脱困和旧路线，同时保留正在进行的技能短按。双人共同跟随仍按 P1→队长，P2 单独纠偏仍按 P2→P1 的归队规则，不能被普通停止半径提前结束。
- [x] 寻路返回无路线或当前有效路线没有可用行走方向时，立即进入朝当前目标的强制推进，不再等待无进展计时；首次寻路尚未完成、路线过期或队长已移远则先等新路径，有路但不移动仍使用原 `StuckMilliseconds`。脱困判定在新的战斗请求前执行，保留纠偏/脱困优先。共享 WASD 指向队长，P2 纠偏只发箭头指向 P1，均不依赖地形方向过滤。
- [x] 每次推进上限由 150 ms 改为 600 ms；相对脱困起点位移达到 8 格才重新寻路（原为 1 格），每次观察 120 ms，每轮最多八次，整轮失败休息 1 秒。长推进仍只续租最多 150 ms 输入，保持失焦、面板、过期状态、预览、主动停止、目标换向及切区释放；停止半径可提前结束推进。仅修改插件内部逻辑，无核心公共 API 或 offsets 改动。
- [x] 只读检查本次 Test 的已保存配置仍为停止 18 / 恢复 25；未替用户改写设置，不能据此确定用户当时实际运行的配置。状态窗新增生效中的 Stop / Resume；网页与 README 说明“停止 30 时恢复至少 33，保存并应用后生效”。未修改原 Bloodybot1 样式、候选列表或个人配置。
- [x] 249 项 Follow、118 项配置/运行/真实 HTTP、80 项 Combat 检查通过；覆盖 30 格边界、阻挡地形下停止/滞回、无路立即推进、1 格位移不提前退出、600 ms 连续按住、150 ms 断更释放、换向和双人映射。HTTP 测试在普通沙箱遇到既知 HTTP.sys 无效句柄后，获准使用本机模拟服务通过；未连接游戏或发送真实输入。
- [x] 已成功运行 `rebuild-test.ps1` 更新整套 Test，并在最终修改后再次构建部署。最终构建 0 错误、56 条 NU1900 网络审计警告；前一次整套构建另有 4 条既存 WorldDrawing nullable 警告。新增插件代码无编译警告。最终 Test 的 13 项实际发现/加载/API 检查通过，Bloodybot2 DLL 与构建输出 SHA-256 一致。37 个配置/布局与本轮备份哈希全部一致，`plugins.json` 的格式变化经语义一致性检查后恢复原字节；保留旧 Follower 配置和构建配置归档。证据、独立配置快照及最终校验在 `artifacts/bloodybot2/follow-distance-20261003`。已核对用户 fork main 与修改前本地一致；提交推送仅到该 fork，不创建 ZIP/Release。
- [ ] 实机确认 30 格停止、贴墙 no path 后直接推进幅度、P2 归队和战斗交接；观察状态窗生效的距离。直走只能尝试游戏碰撞滑动，不能保证绕过真实墙体或开门；编译/离线检查不等于游戏验证。

## Bloodybot2 Follow：队长丢失与更新中断自动恢复（2026-10-02）

- [x] 用户确认将两种自动停止改为松键等待：`target_missing` 不再关闭 Follow，按既有至少 250 ms 间隔重试；逻辑更新中断超过 400 ms（包括 F9）保留启动状态，清除旧路线/寻路并等待。状态窗明确显示队长暂不可见或画面更新中断；超时/更新恢复事件只在状态转换时记录。
- [x] 保留 150 ms 过期松键保护；宿主传入读取起止时间，耗时超过 150 ms 的旧读取不能恢复导航或刷新看门狗，导航发移动键前也检查本次处理耗时。恢复时重新读取角色/寻路，仍检查前台、面板、角色、区域和预览，保留技能冷却、共享 WASD/P2 纠偏及脱困优先。Esc、启停键、网页主动停止、配置应用、切区、禁用及游戏关闭仍要求重新启动。仅调整插件自身 Runtime/Navigation 接口，没有新增框架 API 或 offsets。
- [x] 118 项配置/运行/真实 HTTP、226 项 Follow 导航、80 项 Combat 检查通过；覆盖队长消失后重现、150/400 ms 边界、旧读取/旧配置拒绝、重复看门狗与绘制不恢复输入、主动停止不被恢复、技能冷却及预览。HTTP 测试在普通沙箱遇到已知 HTTP.sys 无效句柄后，获准在外部运行模拟测试服务通过；未连接游戏或发送真实按键。日志：`artifacts/bloodybot2/auto-resume-20261002`。
- [x] 整套 Windows Release 源码构建成功，0 错误、7 条既存核心/WorldDrawing 警告；构建输出的 13 项实际插件发现/加载/API 检查通过。已从用户 fork 拉取并核对 `main`，本轮修改前本地与远端一致；`git diff --check` 通过。
- [x] 10 月 2 日 01:06 的首次部署被 `Test/Oevatdf.exe`（PID 33572）占用阻止。用户正常关闭后，重新备份当前 37 个配置/布局，并于 01:13 成功运行 `rebuild-test.ps1` 更新整套 Test；本次增量构建 0 错误/0 警告（此前完整源码构建的 7 条既存警告见上）。Test 的 13 项实际插件发现/加载/API 检查通过，Bloodybot2 DLL 与构建输出哈希一致。37 个文件与本轮部署前哈希全部一致；`plugins.json` 的脚本格式变化经 JSON 语义一致性检查后恢复原字节。新备份、部署/加载日志及校验记录位于 `artifacts/bloodybot2/auto-resume-20261002/deploy-after-close`。未强制终止进程或绕过占用保护；提交目标为用户 fork `main`，不创建 ZIP/Release。
- [ ] 游戏内确认队长短暂离开读取范围后可继续跟随、F9/卡顿恢复后继续、等待期间主动停止后不会自行恢复；离线测试不等于游戏验证。

## Bloodybot2 移除手柄聊天开关与状态窗闪烁修复（2026-10-01）

- [x] 用户要求删除“允许手柄模式下聊天状态不可读”开关。已从 General、配置模型和 Follower 迁移中移除，核心手柄模式下缺少 ChatParent 自动兼容；键鼠缺失聊天状态仍阻止，已识别聊天/面板、Enter、Esc、前台、预览等保护保留。旧 v1/v2 文件、旧导出及旧浏览器 HTTP 请求中的 `allowControllerWithoutChat` 均接受并忽略；加载不改原文件，显式保存/导出不再含该字段，保存仍保留原文件备份。
- [x] 定位状态窗口闪烁：整合后的 `FollowMode.Tick` 内调用 ImGui 绘制，但 `Bloodybot2Core.DrawUI` 每 75 ms 才进入 Tick，其余帧直接返回，导致窗口/路线多数帧不绘制。现将绘制移到每个宿主 DrawUI 帧的 finally 路径，经过 runtime 锁与配置/停止操作串行；Follow Tick 只更新逻辑。跳过读取、暂停和停止时也可显示状态。绘制不推进导航/战斗，不发键，不刷新看门狗。仅插件接口增加 DrawOverlay，无核心 API 或 offsets 修改。
- [x] 100 项配置/运行/真实 HTTP 检查、221 项 Follow、80 项 Combat、31 项真实适配器离线样本通过；新增旧开关兼容及跨更新间隔连续绘制/阻止输入/看门狗回归。插件 Release 编译 0 错误/0 警告。
- [x] 隔离无头 Chrome 的 39 项检查通过：开关缺席、旧导出导入保存、预览、录制、草稿/冲突、下拉稳定性、1440/1100/390px 布局，无 JS/CSP 错误。截图 `artifacts/bloodybot2/ui-1790916711847`。原 Bloodybot1 styles.css 哈希保持不变。测试服务已正常结束，无真实游戏输入。
- [x] 已成功运行 `rebuild-test.ps1` 更新整套 Test：0 错误、4 条既存 WorldDrawing nullable 警告。Test 的 13 项实际插件发现/加载/API 检查通过，Bloodybot2 DLL 与构建输出哈希一致；37 个既有配置均与本轮部署前哈希一致（plugins.json 经语义核对后恢复原字节）。配置备份和构建/加载日志：`artifacts/bloodybot2/status-controller-20261001`。提交推送到用户 fork main，不创建 ZIP/Release。
- [ ] 重启 GameHelper 并刷新 Chrome 后，实机确认状态窗口/路线不再间歇消失、手柄正常跟随。尚未验证实际游戏 ImGui 显示；当前核心仍不能可靠识别手柄聊天是否打开，使用聊天前用启停键/Esc 停止。

## Bloodybot2 怪物计数沿用 Radar；Test 根目录占用修复（2026-10-01）

- [x] 用户报告白、蓝、黄、暗金全为 0，明确要求沿用 Radar 的精英图标识别。核对 `Plugins/Radar/Radar.cs` 的普通怪物分支：`AwakeEntities` → `EntityTypes.Monster` / `EntityStates.None` → `ObjectMagicProperties.Rarity`。Bloodybot2 原先额外强制读取怪物 Life/Positioned/Targetable，已移除这些重复门槛；死亡/友方/隐藏 Boss 采用核心状态，Radar 的 `is_hidden_monster=1` 单独排除。仍保留有效实体、组件父地址、150 格扫描范围、规则自己的范围、隐藏 Buff 与已知免伤限制；未修改 Radar、核心或 offsets，无新增框架 API。
- [x] 新增 `tests/CombatReader.Tests`，以真实核心 Entity/组件类型的离线缓存样本调用实际适配器，再接 CombatEngine；旧版在“核心判活但 Life 为 0”用例失败，修复后 31 项通过。覆盖四种稀有度、缺少 Life/Positioned/Targetable、Targetable=false、核心状态、POI 怪物、隐藏/免伤、范围与玩家保护。未读取游戏内存或发送输入；先前本地 HTTP 只读状态在藏身处，不能据此确认实战根因。
- [x] 额外运行 80 项 Combat、87 项 Bloodybot2 配置/运行/HTTP、221 项 Follow 导航、118 项幽火/迁移检查，均通过。本次未更改 Web UI，也未增加诊断页面；用户最新要求优先采用 Radar 逻辑。
- [x] `rebuild-test.ps1` 首次成功编译，但清空文件后删除 Test 根目录失败（本会话工作目录被持有），部署尚未完成。先从本次独立备份恢复全部 37 个配置并核对哈希，再修改 `Remove-DeployDirectory`：检查进程/所有文件锁后，只删除经绝对路径边界核验的子项，保留目标根目录；未强杀进程、绕过 DLL 锁或清空配置来绕锁。15 项部署保护测试通过，新增真实当前目录句柄占用回归。修复后脚本完整成功；首次重试的增量构建 0 错误/0 警告，提交前最后一次整套构建 0 错误、7 条既存警告（核心 nullable/XML 3 条、WorldDrawing nullable 4 条）。
- [x] 已更新 Test，13 项实际插件发现/加载/API 检查通过，Bloodybot2 DLL 哈希与构建输出一致。37 个既有配置哈希全部保持一致；脚本对 `plugins.json` 的既有大小写迁移仅改变格式，在确认 JSON 语义相同后恢复原始字节。独立备份、测试和构建日志：`artifacts/bloodybot2/radar-detection-20261001`；旧 Follower 配置仍保留。前轮已暂存的 Follow 整合另行提交，本次修复独立提交到用户 fork 的 main；不创建 ZIP/Release。
- [ ] 用户重新启动 Test 后，在有怪物的地图中比较 Radar 与监测页四种计数及技能触发。附近有效敌人数为 150 格内，技能规则仍按各自范围（当前为 50 格）和 Buff 条件判断。离线/加载检查不等于游戏实测。

## Bloodybot2：General / Follow、录制按键及提交前更新 Test（2026-09-28）

本节为最新要求，替代下面历史记录中的“暂不接入 Follower”和“只交付源码、不更新 Test”。用户要求通用配置进入 General，必须明确选择模式，当前只支持 Follow，模式专属设置单独显示；迁移完后删除独立 Follower。继续不做 Simulacrum，只用 Chrome。

- [x] General：模式、配置名、预览、战斗开关、监测角色、手柄聊天许可和启停快捷键。选择 Follow 后显示导航页面，配置队长、P1/P2、纠偏/停止/恢复距离、寻路、脱困、状态和路线。未选模式不能保存/启动；没有战斗规则或关闭战斗仍可跟随。
- [x] `Plugins/Bloodybot2/Navigation` 接入原 Follower 寻路/输入/双人协调/脱困；战斗保留为独立 `Modules/Combat`。纠偏/脱困优先，施法释放移动并在停顿后重算路线，技能间隔和无进展记录保留。独立 Follower 项目、源码和原生 UI 已移除；保留迁移说明及运行配置。核心仅新增内部发现去重与旧启用状态继承，没有新增公共 API 或 offsets。
- [x] 配置升级为 schemaVersion=2。首次可读旧 Follower 设置，已有 Bloodybot2 v1 优先保留自身通用/战斗设置，仅补充旧导航；仍需明确选择模式并保存。损坏旧设置不污染有效配置；旧文件不修改，v2 不重复迁移。实际个人配置尚未在游戏中执行迁移。
- [x] 原始 Bloodybot1 `cf4dc688ee6ad1b9ea16904c080df4fe8d8410f0` 的 `styles.css` 原样沿用，SHA-256 为 `C03788C150B6B32CD1666D1434F980FC3CDEF2276CE7FC264444F12AB1685C25`；补充布局在 `bloodybot2.css`。技能键和启停键改为点击录制，Esc/失焦/超时取消，拦截录制中的 Ctrl+S，拒绝移动键和组合键。
- [x] 找到下拉被打断的前端原因：600 ms 状态轮询反复重建 datalist。现内容相同保留节点，关联输入获得焦点时延后变更，失焦后应用。Chrome 自动化验证节点稳定/延后更新；游戏开着时原生候选弹窗仍待用户确认。
- [x] Windows 整套 Release 构建成功，0 错误、3 条既存核心警告。87 项配置/运行/真实 HTTP、221 项迁移后的 Follow 导航、80 项 Combat、37 项 Chrome、118 项幽火/内部迁移、13 项部署保护以及构建输出的 13 项真实加载检查通过。Chrome 检查 1440/1100/390px、录制、模式选择、导入导出、草稿/冲突；截图 `artifacts/bloodybot2/ui-1790655996955`。所有输入均模拟，没有连接游戏或发送真实按键。
- [x] **用户最新交付规则已写入 AGENTS.md：每次提交前运行 `rebuild-test.ps1`，重新编译并更新 Test，再验证实际插件加载。** 保留配置归档及占用保护，不能强杀进程或清空设置绕过锁；不得只编译 bin 后声称 Test 已更新。继续提交到用户 fork 的 main，不发布 ZIP/Release。
- [x] 9 月 28 日 21:31 的部署曾因 `Test/Ocbxvmov.exe`（PID 73796）仍在运行而停止；当时未替换 Test，35 个配置备份在 `artifacts/bloodybot2/deploy-20260928-213137`。2026-10-01 此历史阻塞已解除，成功运行 `rebuild-test.ps1` 更新整套 Test，13 项实际插件加载通过，当前 37 个配置逐一哈希核对一致。本次备份和日志在 `artifacts/bloodybot2/radar-detection-20261001`。
- [ ] 游戏内验证：Follow 与技能交接、P2 纠偏/脱困优先、配置迁移、角色/怪物/技能读数、映射与实际施法效果、Esc/F9/失焦/切区释放。离线通过不等于游戏验证。

## 独立 Bloodybot2 与 Chrome 本地 Web 配置（2026-09-28）

用户改为直接实现 Bloodybot2，暂时不继续 Follower，要求像 Bloodybot1 一样通过本地 Web UI 配置；明确**不做 Simulacrum**，PoE2 与 PoE1 的该策略不同。浏览器必须用 **Chrome，不用 Edge**。本轮仍仅交付源码，不更新 Test 或个人配置。

- [x] 阅读用户 Bloodybot1 `cf4dc688ee6ad1b9ea16904c080df4fe8d8410f0` 的 WebConfigServer、配置与 UI 结构。新增 `Plugins/Bloodybot2`，复用独立 `Modules/Combat`，不依赖/修改 Follower 源码，不改核心与 offsets；新增插件公开 API 仅为本插件自己的 Runtime/Navigation/Input 接口，不是 GameHelper 框架新增能力。
- [x] Chrome 本地页面：技能队列排序/复制/删除、敌人稀有度/数量/范围、生命/护盾/魔力、Buff 存在/缺少、技能就绪、按键/间隔/时长/停顿；现场角色/敌人/技能/Buff 扫描、运行记录；导入/导出/重新加载、草稿和跨页面版本冲突提示。桌面与 390px 窄屏布局验证。原生 UI 只显示状态和 Chrome/复制网址入口。
- [x] `BotRuntime` 拆开配置、导航、战斗和输入；`INavigationMode` 当前只有手动移动。F6 启停、Esc 停止，默认空规则/预览，重启不自动开战斗；网页停止不依赖 DrawUI。75 ms 状态读取，150 ms 快照门槛，25 ms 松键看门狗，400 ms 画面中断（F9）停止。保存/切区/禁用/游戏关闭停止；失焦/面板/聊天/修饰键等阻止施法，发送前复核。短按失败不消耗间隔，暂停不重置间隔，key-up 失败保留并重试。
- [x] 本机 HTTP 端口从 38432 尝试到 38439；资源嵌入 DLL，Host/Origin/令牌校验、CSP、请求上限与超时。验证发现 Windows HttpListener.Start 失败后对象可能关闭，修复为每次失败重新创建 listener，并通过真实端口占用测试。HTTP 线程不读游戏内存；配置变更后旧扫描被版本检查拒绝。
- [x] `config/config.json` 校验后临时文件 flush + 原子替换，保留 `.bak`；损坏主文件可回退备份但不自动覆盖，显式保存时归档损坏文件。失败不发布运行配置/版本号，宿主定时 SaveSettings 不会覆盖 Web 配置；个人配置未提交。
- [x] 声明与 Follower 互斥且启动优先级较低，避免新 DLL 默认发现时抢占已有 Follower；用户主动启用后切换。监测指定 P1/P2 名称不改变输入路由，仍需用户映射；手柄聊天缺失默认阻止，网页可明确允许。
- [x] Windows 整套 Release 构建成功，0 错误，完整构建出现 WorldDrawing 4 个既有 nullable 警告；前一次核心重新编译出现 3 个既有 nullable/XML 警告。Bloodybot2 定向最终构建为 0 警告/0 错误；没有借增量构建声称全库清洁重建零警告。64 项配置/运行/真实回环 HTTP 检查、19 项无头 Chrome 页面检查、80 项 Combat、222 项 Follower、14 项实际插件加载/独立依赖/API 检查通过。HTTP 测试在受限沙箱中遇到 HTTP.sys 无效句柄，使用获准的本机模拟服务执行完成；未连接游戏、未发送真实输入。
- [x] Chrome 用独立测试 profile，仅连接假运行器；桌面/窄屏/监测截图在忽略目录 `artifacts/bloodybot2`。无 npm/CDN 依赖。实际加载器检查显式解析延迟加载的 Combat 依赖，不调用新插件 OnEnable（防止开启真实输入看门狗）。
- [ ] 实机核对：怪物过滤/角色读数、Actor 技能就绪内部名语义、手柄聊天与映射、F6/Esc/F9/切区/失焦释放、实际施法成功、80 ms 短按及停顿是否合适。当前仅按键，不自动瞄准/追怪/走位；不把离线和 Chrome 模拟结果当作游戏验证。

入口：[Bloodybot2 使用与架构](Plugins/Bloodybot2/README.md)。后续将 Follower 接为导航类型需单独授权，本版不要加入 Simulacrum。提交到用户 fork `main`，不创建 ZIP/Release，不部署 `Test`。

## 编译失败后的配置恢复与备份保护（2026-09-28）

- [x] 用户明确请求恢复整个 GameHelper 配置，并说明未关闭运行中的 GameHelper 就编译，失败后 Test/configs 丢失。本轮授权仅恢复配置和修复导致再次丢失的构建保护；没有重新部署二进制、启动程序或发送游戏输入。
- [x] 找到 `test-runtime-backup` 中的较新插件设置，以及 `artifacts/wisps/before-showmewisp-unique-20260922-234638/Test/configs` 的完整旧主设置/启用列表。当前核心设置与旧备份有效内容相同，仅手柄模式是后来开启，旧 metadata 数组有重复；保留当前核心文件。Follower 的名字、快捷键、双人及预览等原有字段与较新备份一致，新加 Combat 仍关闭，保留当前文件。
- [x] 先确认 Test 中没有运行进程，将全部 35 个配置/布局文件、备份来源与恢复结果保存到本机 `artifacts/config-recovery/20260928-183413`。按 9 月 22 日旧表恢复已有插件启用选择，保留后来使用的 Follower：启用 AutoPot、Follower、LootValue、Radar、ShowMeWisp、UniqueLoot；另外恢复 LootTracker/RunecraftHelper 被本次误开启后改变的设置。实际改动 3 个配置文件，其余 32 个哈希保持不变；全部 JSON 解析成功，恢复来源和 SHA-256 记录在该目录 `recovery.json`。9 月 22 日之后已丢失且无备份的插件开关变化不能凭空推断；不要声称有丢失前一刻的完整快照。个人配置未提交。
- [x] 核对启动器会随机重命名 EXE，而旧构建占用检查只认 GameHelper/GameHelper.App，且先删除旧备份再检查占用。现在构建前和备份前检查目标目录内的所有进程，包括随机名、子目录及匹配名称但无权读取模块的进程；删除前逐文件检查锁，锁定时尚未删除任何文件。仍有检查后并发启动的竞态，不能声称完全事务化部署。
- [x] 构建不再删除 `test-runtime-backup`，更新前把已有配置另存至 `artifacts/config-recovery/build-backups/<时间戳-GUID>`；工作备份合并保存，不把失败部署目录中已缺少的路径从备份删除。历史归档不自动清理，个人数据目录已加入 gitignore。没有运行构建/镜像/发布脚本的主流程。
- [x] 新增 `tests/DeployConfig.Tests.ps1`，只提取构建辅助函数，在隔离临时目录模拟随机进程、模块访问失败、目录边界、真实文件锁、缺失核心配置、重复备份和恢复；13 项通过，临时目录已清理。测试发现并修正单进程结果的数组包装，PowerShell 语法及 `git diff --check` 通过。
- [x] 恢复后用户于本地 18:36 重新启动，启用列表仍为上述六项；Follower 设置和 imgui.ini 随后有新写入，保留这些后续更改，不再用恢复快照覆盖。只读检查已能识别该目录中新启动的随机名进程。

## Follower 基础战斗与独立 Combat 模块（2026-09-28）

用户要求参考自己的 PoE1 [Bloodybot](https://github.com/mxc1868/Bloodybot)，先给 Follower 加附近精英/Unique 与人物状态触发技能的能力；战斗独立，后续 Bloodybot2 将 Follower 作为一种导航方式，并可能增加 Simulacrum 策略。本轮只完成基础战斗接入，未实现自动刷图/波次或整个 Bloodybot2。

- [x] 通过 Git 读取 Bloodybot `cf4dc688ee6ad1b9ea16904c080df4fe8d8410f0`，核对 CombatBehavior/TargetSelector/Conditions/Caster 分层。新增 `Modules/Combat`，输出独立 `BloodyBot.Combat.dll`：状态快照、按顺序取首个满足条件的规则、按键建议、接受输入后的限频记录，以及可注入后端的短按/超时松键。模块不引用 GameHelper、GameOffsets、Follower、ImGui 或 Win32；PoE1 offsets/技能栏解析未照搬。
- [x] Follower 设置新增持久化战斗开关和最多 32 条可排序规则：附近敌人稀有度/范围/数量，生命/护盾/魔力低于阈值、最低魔力、Buff 存在/缺失、可选指定内部技能就绪。新增规则默认 Rare + Unique、50 格、至少 1 个、80 ms 短按、250 ms 停顿、2000 ms 重复间隔；默认战斗关闭、技能键未绑定，不改变旧配置已选择的导航/预览。支持扫描角色 Buff 和技能名称，双语设置与状态。
- [x] `CombatSnapshotReader` 仅使用原有公开 AwakeEntities、Life、Render、Positioned、Targetable、ObjectMagicProperties、Stats、Buffs、Actor 与区域接口，并检查组件父地址。过滤死亡、友方、不可选中、已知免伤、隐藏和无效坐标；城镇/藏身处、入场保护或角色关键数据不可读不施法。未知条件数据不视为满足；无护盾不视为护盾 0%。未改 GameHelper 核心、GameOffsets 或 Radar，无新增框架 API。
- [x] 跟随开关控制战斗，已靠近队长停止移动时仍可施法；预览只展示建议，不发送输入、不消耗间隔。双人模式可监测 P1/P2，位置/生命/Buff 均使用所选角色；P2 纠偏和脱困优先。**选择监测 P2 不代表输入自动控制 P2**，技能键仍依赖用户现有映射。仅按键，沿用当前鼠标/手柄瞄准，不自动瞄准或追怪；近距离不是视线可达判定。
- [x] 发技能前释放移动键，按键和施法停顿期间让出导航，结束后重新寻路。同键共享限频，全局至少 300 ms，施法结束后另留至少 150 ms 恢复移动。计时只扣除施法静止时间，不清除先前无进展记录，避免频繁施法使脱困永远不触发。技能键有 25 ms 看门狗，最长请求按住 200 ms，失焦/主动停止/切区/面板/预览遵循原有保护；key-up 失败保留归属重试。手柄聊天不可读的原限制仍在。
- [x] `GameOverlay.sln` 包含独立模块；插件复制 `Follower.deps.json` 和 `BloodyBot.Combat.dll/pdb` 到运行插件目录，实际加载器验证依赖从插件目录加载且无宿主反向引用。
- [x] 最终 Windows 整套 Release 构建成功，0 错误、0 警告（使用已还原缓存、`--no-restore --disable-build-servers -p:UseSharedCompilation=false -m:1`；还原时 `NuGetAudit=false`，没有宣称完成在线漏洞审计）。80 项 Combat 合成检查、222 项 Follower 离线检查、12 项实际插件发现/加载/依赖/API 检查通过；101 个中英文资源键和占位符匹配，`git diff --check` 通过。无游戏连接/真实输入测试，未更新 Test、QKeyMapper 或运行设置，仍仅交付源码。
- [ ] 实机确认：普通/稀有/Unique 计数、死亡/免伤过滤、P1/P2 状态读取、实际技能映射、80 ms 短按是否足够、250 ms 停顿是否足够、Buff/技能就绪数据、预览与重启保存、施法后继续导航、脱困/纠偏优先、失焦/F9/主动停止后释放。Windows 接受按键不等于游戏已施法；如需自动瞄准、长按引导或各角色独立技能组，另行扩展。

入口：[Follower 使用说明](Plugins/Follower/README.md)、[Combat 模块与后续架构](Modules/Combat/README.md)。验证命令：`dotnet run --project tests/Combat.Tests/Combat.Tests.csproj -c Release`、`dotnet run --project tests/Follower.Tests/Follower.Tests.csproj -c Release`、`dotnet run --project tests/PluginLoad.Tests/PluginLoad.Tests.csproj -c Release -- GameHelper/bin/Release/net10.0-windows/win-x64`。

## Follower 启动即 manual input 误判修复（2026-09-28）

- [x] 用户报告没有按键，但一启动就显示 `resume when movement ...`。只读采样两秒的 WASD/箭头/修饰键，Windows 持续报告 W 按下；采样时可见 QKeyMapper 进程，没有 GameHelper 进程。旧代码把 `GetAsyncKeyState` 中不属于当前按键租期的移动键直接认作手动输入；启动时租期为空，遗留 W 立即触发等待。尚未查明 W 状态产生来源，不能据此断言是 QKeyMapper 的问题；未发送按键或松键探针。
- [x] 新增插件内部 `ManualMovementTracker`：每次启停键启动先记录已按下的移动键，这些旧状态不直接触发手动暂停，观察到松开后再参与检测。自己的每次按下/释放均按具体虚拟键记录，等待至少 200 毫秒稳定且观察到松开才重新参与检测；跨 WASD/箭头切换、定时器释放和停止后重启保留记录，避免自己发键或松键延迟触发自己暂停。
- [x] 真正的其他移动键仍会暂停并自动恢复；Ctrl/Alt/Windows 保留即时阻止输入，不忽略其启动状态。手动等待提示新增具体键名，如 `Manual input (A + Ctrl)`，不再只给泛化提示。此机制仍不是物理键盘来源识别，启动时按住或与插件共用的同一个移动键可能不会被当作接管；主动接管继续用启停键/Esc。
- [x] 217 项 Follower 离线检查通过，包含旧 W 启动不暂停、新 A 仍触发、释放后 W 再按有效、合成输入延迟、旧布局松键、定时器到期与重启；11 项实际插件发现/加载/API 检查通过。Windows Release 插件构建 0 错误，仅 2 条既存 NU1900 网络警告；中英文键与占位符检查、`git diff --check` 通过。
- [x] 更新 README。未修改核心、GameOffsets、Radar、QKeyMapper/运行配置；未发送游戏输入，未更新 Test，仍交付源码。
- [ ] 实机复核新版本启动不会再因旧 W 进入 manual input、共享/纠偏切换及真实手动接管。如果仍提示 manual，请记录括号内具体按键供后续定位。

## Follower 朝目标强制脱困（2026-09-28）

- [x] 用户实测上一版脱困不好用，指出地形判断不准，最终明确要求“直接尝试向队长方向无条件 WASD 进行脱困”。代码确认旧版试探也要求 `grid.Clear`，起点/方向被错误标为障碍时会全部跳过，且先试侧向。本轮以最新要求替代下面历史章节的八方向轮试与阻挡过滤。
- [x] 共同跟随卡住后按 **P1→队长当前方向** 强制短按 WASD，不依赖 A* 路线、不经过地形/墙角/门阻挡过滤。P2 单独纠偏仍按已确认的 **P2→P1** 方向只发箭头，两组输入互斥。目标换方向时先松开旧键，再朝新方向尝试；没有有效目标方向时明确显示等待坐标/投影。
- [x] 原无进展触发时间保留（默认 2.5 秒），每次约 150 毫秒短按、120 毫秒观察，每轮最多八次朝当前目标的尝试；至少 1 格实际位移就恢复正常寻路，整轮失败休息 1 秒、重算并继续。正常导航的绕障与门判断保留；强制脱困只绕过方向阻挡判定，不能自动开门或保证穿过真实碰撞。前台、角色/区域有效性、面板、预览、主动停止和释放保护保留；地形数据完全缺失、坐标越界、600 格范围限制仍先等待。
- [x] 新增“直接朝目标而非侧向”的断言在旧实现失败；修改后 204 项 Follower 离线检查通过，包括全阻挡地形仍朝目标发键、移动目标换向先释放、持续短按/间歇、位移后重算、无效投影等待和两阶段输入。最终 Windows Release 插件构建 0 错误，仅 2 条既存 NU1900 网络警告；11 项实际插件发现/加载/API 检查通过，中英文键与占位符、`git diff --check` 通过。
- [x] README/中英文状态同步。未改核心、GameOffsets、Radar、QKeyMapper 或运行配置，未发游戏输入、未更新 Test，仍只交付源码。
- [ ] 实机复核这版直接朝队长强制短按在误判阻挡位置的效果、方向与位移反馈，以及 P2 纠偏时仅向 P1 发箭头；离线断言不等于游戏内效果验证。

## Follower 自动等待与短按脱困（2026-09-28）

- [x] 用户确认尽量保持跟随开启，卡住时尝试其他方向。运行开关与发键状态拆开：失焦、面板/设置、额外手动移动/修饰键、绘制间断、切图/游戏状态、P1/P2 暂时缺失/死亡、角色身份变化、地形/坐标/距离限制、输入失败和异常均松键等待，条件恢复后自动重新寻路。普通等待每 250 毫秒检查、输入失败 500 毫秒、异常 1 秒。队长名字仍可见但死亡/组件暂不可读也等待；找不到所选队长、角色配置缺失/冲突/同名歧义仍退出跟随。以下历史章节的“发生这些情况需按键重启”已由本节替代。
- [x] 默认 2.5 秒无至少 2 格位移后进入脱困；无路线/没有方向/等待寻路同样计时，避免无限等待却永远不触发。每轮最多八个方向，每次约 150 毫秒短按、120 毫秒松键观察；至少 1 格实际位移便松键重算，整轮失败则休息 1 秒、重算后继续尝试，不因次数耗尽退出。当前地形/投影/关门检查仍生效，全部方向阻挡时只等待重算，不能强行穿墙或自动开门。原 `StuckMilliseconds` 配置沿用，新菜单说明为脱困触发时间。
- [x] 双人规则保持 **共享 WASD 按 P1→队长；箭头按 P2→P1 纠偏**，仍是默认 35/12 间距切换。共同阶段用 WASD 脱困，纠偏阶段仅用箭头；阶段切换前释放旧键，始终互斥。纠偏中短暂失焦/开面板/手动操作保留阶段，恢复后继续靠拢 P1；切图或角色身份改变重新定位。
- [x] 启停键/Esc/禁用仍是主动停止，事件和等待计时不会重新开启。25 毫秒定时器保留按键释放保护，脱困使用更短租期，并记住游戏前台的 Esc，防止 F9 暂停绘制时主动停止被恢复覆盖。只预览仍不发送输入；打开设置仅等待，已经开启跟随时取消预览并关闭设置会自动实际移动，README 与中英文提示已同步说明。
- [x] 202 项 Follower 离线检查通过，11 项真实插件发现/加载/API 检查通过；最终 Windows Release 插件构建 0 错误，仅 2 条既存 NU1900 包漏洞元数据源不可达警告。中英文键集合/格式占位符与 `git diff --check` 通过。未发送游戏按键，未更新 Test；本轮无核心、GameOffsets 或 Radar 改动，无新增框架 API，源码交付。
- [x] 用户中途报告 WASD 不动，要求只读检查 QKeyMapper。本机已保存映射确认为 WASD→两个虚拟手柄、箭头→第二个手柄；发现 Test 的 Follower 仍开启预览，用户随后确认“确实是预览的问题”。未修改 QKeyMapper/运行配置、未安装驱动或改输入后端；不要据此声称整套跟随或脱困已实机验证。
- [ ] 实机复核：连续碰撞时的八方向试探、短按时长与虚拟手柄响应、无路/关门等待、两阶段脱困与切换、失焦/面板/绘制恢复、主动停止保持关闭。手柄聊天仍不可读，打开前需启停键/Esc 主动停止；Enter 按住只临时阻止输入。

## Follower 本地双人共同跟随与 P2 纠偏（2026-09-28）

- [x] 用户已自行绑定虚拟手柄：上下左右箭头仅控制 P2，WASD 同时移动 P1/P2。最终明确规则是 **WASD 按 P1 → 队长路线共同跟随；两人分离时暂停 WASD/P1，箭头按 P2 → P1 路线纠偏，靠拢后恢复共同跟随**。纠偏只看两人间距，不等待 P2 追上队长，不记录足迹。此请求新增本地双人用法，不恢复后台双开调查，也不安装或修改虚拟手柄。
- [x] 新增“本地双人：共享 WASD + P2 方向键纠偏”，扫描名单分别选择队长、P1、P2，包含核心当前角色；不假设核心 Player 是哪一方，不取第一个其他玩家。选择立即保存；P2 必须不同于 P1 和队长，同名歧义/缺失/死亡/任一角色身份变化均停止。允许 P1 本身为队长。原有 WASD 模式和队长配置保留，旧配置不自动切换；切换模式重回预览。
- [x] 纠偏默认在 P1/P2 间距 >=35 格时触发，<=12 格且两人间可直达时退出，两档均可调。正常路线起点为 P1、目标为队长，纠偏起点为 P2、目标为 P1；卡住检测、方向投影和预览高度随阶段使用受控角色。阶段切换取消旧搜索/路线、重置进展计时但保留正常跟随距离状态；不会同时持有 WASD 和箭头。释放失败保留旧扫描码给定时器重试；方向键均使用扩展扫描码。额外手动 WASD/箭头会停止；Esc/启停键/失焦/租期超时保留。四个箭头排除出启停键，旧冲突配置归一为 F6。
- [x] 仅双人模式允许手柄界面和其缺失的 ChatParent；键鼠模式仍要求可读聊天指针。现有核心不暴露手柄聊天状态，界面和 README 已说明打开前需停止跟随；Enter、已识别面板和设置仍阻止输入。本轮无 GameHelper 核心、GameOffsets 或 Radar 改动，无新增框架 API。
- [x] Windows Release 插件编译成功，0 错误、2 条既存 NU1900 网络警告；134 项 Follower 离线检查通过，11 项真实插件发现/加载/API 检查通过。未连接游戏或发送真实按键；未更新 Test，交付源码。
- [ ] 实机验证：三角色名单和保存、35/12 间距触发与恢复、P1→队长/P2→P1 路线切换、虚拟手柄接受合成 WASD/箭头、四向及斜向、两种输入释放后切换的实际效果、手柄/键鼠 UI 切换、面板识别、失焦/F9/停用释放。物理键可用不代表合成输入已验证；仍受地形/门和两角色速度差异限制。

## Follower 贴墙与窄路寻路修复（2026-09-26）

- [x] 用户实测反馈 Follower 很容易无法抵达，尤其贴墙时，要求对照 Radar。已确认原因：原 `Walkable` 按 `Clearance` 扩大禁行区，默认 1 会把墙边可走格当成障碍，同时影响起终点检查、转向和停止距离判断。新增“默认间距允许贴墙起步”回归在旧实现上失败，修复后通过。
- [x] `Clearance` 改为路径代价偏好，靠墙越近代价越高，但不改变真实格子的连通性；允许贴墙起终点、窄道和窄门。有空间时优先离墙，路线前瞻比较同一代价，避免跳过节点后又沿墙直走。实际方向检查和距离停止使用真实障碍；仍禁止穿墙、斜切墙角及跨越已关闭门。菜单改名“期望离墙间距”并说明含义，旧配置数值保留。
- [x] 对照确认 Radar 不扩大墙体、起终点可在半径 75 格内重定位，并简化显示路线；默认 100 万次迭代、2500 格距离上限，门附近无条件覆盖。Follower 保留原有真实阻挡端点拒绝、关门检查、4 万次出队/约 100 毫秒与 600 格上限，不采用可能跨墙的重定位。本轮无 Radar、核心或框架 API 改动。
- [x] 87 项 Follower 合成检查通过（原 62 项基础上增加贴墙、窄道转向、离墙偏好、分数坐标、窄门开关与近距离停止场景）；Windows Release 插件构建 0 错误，仅 2 条既存 NU1900 网络警告；11 项真实插件发现/加载/API 检查通过。未连接游戏或发送按键，未更新 Test；只交付源码。
- [ ] 修复后实机复核：贴墙起步、队长贴墙、窄路转弯、门和坡道。如果仍不可达，需要区分原始地形端点阻挡、门组件状态、搜索预算或方向投影问题；本次合成验证不代表这些实机场景均已解决。

## Follower 前台 WASD 跟随（2026-09-25）

用户要求参考 Radar 新增 Follower，已明确小号运行在另一台电脑或虚拟机，窗口保持前台；队长必须从扫描名单选择，不要手打名字。仍按既有要求仅交付源码，不更新 Test、不制作 ZIP/Release。

- [x] 检查本地与 MordWraith 上游插件目录、公开搜索，未确认可直接使用的 GameHelper Follower。Radar 的队长标识来自配置名字，不是可靠的组队队长字段；它的门覆盖把所有门附近强制视为可通行，不能直接当作移动依据。
- [x] 新增 `Plugins/Follower` 并加入整套解决方案构建。扫描附近有效 Player，排除小号自己、按名字去重排序后下拉选择，选中立即保存；不提供手动输入框，也不自动选择最近玩家。名单是附近可见玩家，尚不能保证都是队友。
- [x] 复用现有公开 AwakeEntities/Player/Render/Life/TriggerableBlockage/地形/投影接口；独立实现有界可取消 A*、严格边界与墙角检查、离墙间距、已知开门覆盖/关门阻挡、路线更新和屏幕方向到 WASD 转换。无 GameHelper 核心、GameOffsets 或 Radar 改动，无新增框架 API，无 Radar DLL 依赖。
- [x] 默认仅预览、可配置快捷键启停（默认 F6）、Esc 停止、停止/恢复距离滞回、卡住超时；失焦、目标丢失/身份变化、切图、死亡、聊天/大面板/设置、异常时停止。独立按键租期定时器处理 F9/绘制卡顿与焦点变化；正常禁用/退出释放按键。关闭预览才发送前台 SendInput；不支持后台双开、自动开门、传送门或跨区。
- [x] Windows Release 插件及整套解决方案构建成功；Follower 62 项纯逻辑测试通过；真实 PManager 插件发现/加载/API 检查扩展到 Follower，共 11 项通过。首次插件构建有 3 条既存核心警告；整套构建另有 4 条既存 WorldDrawing 警告，NuGet 漏洞元数据网络不可达产生 NU1900 警告。无新插件编译警告；构建时未做游戏输入实测，后续单键验证见下。
- [x] 用户随后要求测试同机客户端的后台输入。2026-09-25 本地时间（UTC 2026-09-26），对当前 PoE2 定向发送 `PostMessage WM_KEYDOWN/WM_KEYUP`：后台多轮、前台对照均返回投递成功，但用户均未观察到移动。不能据此启用后台跟随，也不能将消息投递成功当作游戏接受输入。
- [x] 改用与 Follower 相同的 `SendInput` W 扫描码 0x11，于 UTC 02:15:37 在游戏前台按住约 510 毫秒后松开；按下/松开各接受 1 个输入，系统 W 状态由按下恢复未按下，全程游戏保持前台。用户明确确认“这次动了”。这是独立探针的前台 W 实测，未启动完整 Follower，不代表寻路、其他方向或插件生命周期已通过实测。保持现有 SendInput 实现和前台限制。
- [x] 后续依次测试后台 `SendMessageTimeout`、`AttachThreadInput + SetKeyboardState + 窗口消息`、真实 `SendInput`（临时测试窗前台、游戏后台），每项均发送 3 次约半秒 W；用户逐项确认没有移动。测试已释放 W、恢复线程键盘状态并解除连接，临时测试窗已关闭。API 成功仅表示系统接受调用，不代表角色移动。
- [x] 用户最终选择两台机器，取消继续测试后台输入。虚拟手柄测试未执行，未安装驱动或下载手柄 SDK。已删除本轮 `gamehelper-follower-probe` 临时目录及两张截图（共 17,858,978 字节），核对无测试进程残留。保留 Follower 源码与前台限制，不自动重启后台输入调查；未更新 Test。
- [x] 用户指出 F8 与游戏截图冲突，新增菜单“开始/停止快捷键”下拉选择，选中立即保存；默认改为 F6，旧配置缺少该字段时也使用 F6。读键和中英文提示均使用当前选择；排除 WASD、Esc、Enter、修饰键和鼠标键，改键时同步按住状态，避免凭空产生一次启停。无核心 API 改动。Windows Release 插件构建成功（0 错误，3 条既存核心警告及 2 条 NU1900 网络警告），62 项 Follower 检查、11 项加载/API 检查和中英文格式化检查通过；未发送实机按键，菜单操作与重启保存仍待实测，未更新 Test。
- [ ] 实机验证：附近名字选择与保存；启停快捷键选择、重启保存与状态提示；预览方向；WASD 直行/斜行；拐角/窄道/坡道/开关门；距离启停；手动接管；目标走远、死亡、切区；Alt-Tab、聊天、F9 和禁用后的释放。操作系统强制结束进程不执行清理；同时按住插件已按下的同一个移动键不能可靠识别，使用 Esc 或启停快捷键接管。

说明：[Follower README](Plugins/Follower/README.md)。验证命令：`dotnet run --project tests/Follower.Tests/Follower.Tests.csproj -c Release`；`dotnet run --project tests/PluginLoad.Tests/PluginLoad.Tests.csproj -c Release -- GameHelper/bin/Release/net10.0-windows/win-x64`。当前加载检查要求构建目录包含 Follower，旧 Test 未部署该插件。

## UniqueLoot 默认只显示高亮名称（2026-09-23 UTC）

- [x] 增加 `OnlyShowHighlightedItemNames=true` 及中英文设置项。默认地面名称也只显示勾选且高亮启用的物品，旧配置缺少该字段时默认开启；关闭该项恢复普通名称及原 ShowUnknown 过滤。屏幕列表仍始终只含高亮项。
- [x] 用户明确选择“本次只提交源码，我稍后自行更新”。不再尝试覆盖 Test，也不再等待用户退出程序；后续部署需新请求。
- [x] 此选项加入后 Windows Release 构建成功，0 错误、3 条既存核心警告；现有 UniqueLoot 60 项回归通过，未进行游戏内显示验证。

## UniqueLoot 高亮样式调整（2026-09-23 UTC）

- [x] 用户要求所有高亮默认金色，去掉 `[!]`，图标与文字分别占上、下两行；地面高亮与屏幕列表共用居中布局，列表间距按两行总高度计算，缺图时不保留空白图片行。
- [x] 物品勾选列表增加逐项颜色选择，修改文字和边框颜色并立即保存；保留启用状态，同名称不同外观一起改色，取消/重选和重启保留配色。
- [x] 新增高亮配置 `DefaultColorVersion=1`，仅把完全匹配旧魔血默认紫色方案的未版本化配置迁移为金色；保留其他自定义颜色，后续主动选紫色不会反复迁移。
- [x] Windows Release 插件构建成功，0 错误、3 条既存核心警告；UniqueLoot 60 项回归和构建目录的 10 项真实插件发现/加载/API 检查通过。
- [x] 高亮样式源码已提交并推送 `32f25b8`。Test 更新首次因运行中的 GameHelper 占用 `UniqueLoot.dll` 而中止（尚未替换文件）；用户随后取消本次部署，选择自行更新。备份为 `artifacts/unique/before-gold-stacked-20260922-235517/UniqueLoot`。游戏内视觉效果仍待用户确认。

## ShowMeWisp 改名与幽火三档方框（2026-09-23 UTC）

用户要求整体改名为 `ShowMeWisp`，并确认 Small / Medium / Big 指幽火自身大小，不是宝箱。本 fork 缺少三档逻辑；后续在 `D:\PoE Trade\WhereTheWispsAt` 的旧源码和交接记录中找到资源模型规则及三档倍率说明，已按旧规则恢复。

- [x] 项目、目录、DLL、命名空间、Core/Settings 类、测试项目、解决方案、构建/打包引用与当前文档使用新名称。上游参考仓库链接保留原名。历史章节的源码路径已按新名称更新，当时实际插件名为 `WhereTheWispsAt`。
- [x] 内部 `PluginRenames` 让插件管理器在新 DLL 存在时跳过旧目录，首次建立新元数据时继承旧 Enable 值；新插件优先读取自己的配置，没有时读取旧 `WhereTheWispsAt/config/settings.txt`。保存使用新目录，旧配置/诊断不删除。未新增公共框架 API。
- [x] 严格限定资源模型目录 `Metadata/Effects/Spells/monsters_effects/League_Azmeri/resources/wisp_doodads/wisp_`，四类颜色模型的 `_sml` / `_med` / `_big.ao` 对应三档大小；无后缀、未知模型不猜大小。Animated 路径已有颜色时优先使用，否则回退到上述 ModelPath 家族。宝箱和补给不采用幽火倍率。
- [x] 默认 Small / Medium / Big 倍率为 0.6 / 1 / 1.6，地图基础 5 像素对应 3 / 5 / 8 像素；相同倍率作用于大地图、小地图和启用后的地面框。双语设置提供总开关、三档倍率及大小计数；API 对比和绘制诊断记录大小。
- [x] Windows 回归 114 项通过，包含颜色/三档模型、未知后缀、非幽火排除、倍率和旧配置/启用状态继承；真实核心插件发现、加载与新增 API 检查共 10 项通过。
- [ ] 旧目录交接记录报告 2026-09-14 蓝/黄三档实机样本，紫/神圣仍为规则与合成测试。本次未重新采集当前游戏数据，视觉效果仍待验证。旧记录还报告过 API 等价样本；当前 fork 尚未独立复核或迁移为无核心修改插件，不应自动开展该重构。

## UniqueLoot 可选高亮清单与物品图标（2026-09-23 UTC）

- [x] 用户确认 Radar 是窗口宽度问题，取消修复；本次 Radar 源码无改动。
- [x] UniqueLoot 设置增加可搜索、可勾选的清单和“仅查看已勾选”过滤；同名称多外观归为一项，共用贴图仍保留全部候选。旧高亮规则初始化选择，取消/重新勾选保留自定义颜色和字号；通过临时文件替换保存到 `config/highlights.json`，立即生效。
- [x] 屏幕掉落列表只显示选中的高亮物品，独立于普通地面文字名额；高亮文字默认至少 1.6 倍，可调 1.3–2.5 倍，保留颜色、边框和背景。普通地面文字仍由原设置控制。
- [x] 内置 439 张 WebP 图标（约 5.7 MiB），来自公开 PoE2DB 图标 CDN，439/446 条 asset 有图，7 条缺图回退大字；设置清单、地面高亮和屏幕列表支持图片。运行时仅加载本地图像、不联网；纹理缓存有上限，禁用时释放。
- [x] `Icons/sources.json` 保留 URL、文件名、SHA-256、大小及缺图情况；`scripts/fetch-unique-icons.ps1` 可复现下载。所有 439 图像均用部署版本 ImageSharp 解码成功。无新框架 API，无 ZIP/Release。
- [x] UniqueLoot 53 项离线检查通过：全清单选择/取消/保存重载、旧样式保留、候选/外观分组、列表资格与字号；Windows 整套 Release 编译成功。实际游戏读取、位置和 UI 点击仍需用户验证。
- [x] 本机 Test 已覆盖 452 个核心/插件/图标文件，34 个既存配置及诊断文件哈希保持不变；覆盖前完整备份为 `artifacts/wisps/before-showmewisp-unique-20260922-234638/Test`。部署后 10 项真实插件发现/加载/API 检查全通过，439 张图标部署齐全。此前 `test-runtime-backup` 被用户构建流程重新生成，旧备份已不在该位置；本次备份位于不会被该流程重置的 artifacts。

## Windows：同步 1.5.11、恢复插件加载（2026-09-23 UTC）

用户报告插件列表没有幽火，并要求同步 1.5.11、保留本 fork 补丁后重新编译。

- [x] 联网核对 `MordWraith/Gamehelper` 的 `v1.5.11` 标签和 main：均为 `0d11fe76014862c45a21d759fefd28129eeddfc5`，发布页也指向该提交。已抓取到 `upstream/v1.5.11`；它早已是本地 main 的祖先，无待合并的上游提交。该标签源码中的核心版本仍写着 1.5.10，不能仅凭版本字段认定未同步。未运行覆盖式 `sync-gordin.ps1`。
- [x] 实际复现：`Test/launcher.log` 记录启动器安装上游 1.5.11；上游核心在 `PManager.LoadPlugin` 的类型枚举阶段抛出 `ReflectionTypeLoadException`，明确缺少 `GameHelper.Utils.MapProjection`。同一个幽火 DLL 在配套核心成功加载。上游核心同时缺少实体扫描接口及 `WorldItem.TryReadItem`；UniqueLoot 虽可实例化，仍不能据此认定扫描可用。
- [x] 保留全部现有幽火/UniqueLoot 核心与插件补丁，将核心和启动器版本统一为 1.5.11。本 fork 的 `Launcher/Program.cs` 跳过在线更新，继续正常启动 overlay；后续从 fork 拉取源码并编译更新。原有上游下载器与维护/发布工具未改造，不要用于本 fork 的更新或发布。
- [x] Windows .NET SDK 10.0.302 整套 `GameOverlay.sln` Release 编译成功，0 错误。首次整套重编译有 7 条既存警告（核心 3 条、WorldDrawing 4 条）；最后增量编译有 3 条核心警告。
- [x] Windows 离线检查：幽火 67 项、UniqueLoot 40 项通过。修正幽火测试读取正在写入的日志时的 Windows 共享模式（测试读取端使用 `FileShare.ReadWrite`），未更改插件日志写入行为。
- [x] 新增 `tests/PluginLoad.Tests`：直接调用部署核心的实际 `PluginAssemblyLoadContext` / `PManager.LoadPlugin`，验证 ShowMeWisp、UniqueLoot、Radar 的加载与实例化，并检查 6 项新增核心类型/接口。已在原版 Test 核心复现失败，配套 1.5.11 编译目录和更新后的 Test 目录均通过全部 9 项检查。不启动 overlay、不调用 OnEnable、不读取游戏、不写设置。
- [x] 已更新本机 `D:\PoE Trade\Gamehelper\Test` 的程序文件；覆盖前完整备份到 `test-runtime-backup/before-patched-1.5.11-20260922-224142/Test`，哈希确认原有 33 个配置/诊断文件保持不变。用户可直接运行 `Test/GameHelper.exe`，F12 启用 `ShowMeWisp`。未制作新 ZIP 或 Release。
- [ ] 当前 PoE2 场景中的幽火分类、地图显示、UniqueLoot 掉落读取和 API 对比仍待用户实测；加载检查通过不等于这些功能已验证。

后续重现：`dotnet build GameOverlay.sln -c Release`；`dotnet run --project tests/PluginLoad.Tests/PluginLoad.Tests.csproj -c Release -- Test`。后者最后一个参数应指向要验证的实际运行目录。

## 新功能：UniqueLoot 暗金 asset 识别（2026-09-23）

用户要求参考 [exApiTools/Ground-Items-With-Linq](https://github.com/exApiTools/Ground-Items-With-Linq)，在 GameHelper 中无需鉴定即可提示暗金掉落名称。按当前项目 PoE2 实现；这是新增任务，幽火实机验证仍未完成。

- [x] 核对原插件：`ItemVisualIdentities` 与 `UniqueItemDescriptions` 联结并按完整 ArtPath 分组，`RenderItem.ResourcePath` 查询多个名称候选。没有移植 LINQ 规则引擎。
- [x] 新增 `Plugins/UniqueLoot`：物品旁文字和屏幕列表、全路径匹配、多候选/未知/贴图读取失败状态、中英文设置、自定义映射覆盖、扫描上限和有界诊断导出。
- [x] 复用本仓库原有 `AwakeEntities`、`WorldItem`、`RenderItem`、`Mods`、`Render`。**本次新增核心 API 是 `WorldItem.TryReadItem(out Item)`**：重建内部物品并校验读取前后指针；未新增或改动 offsets 数值。插件不依赖此前幽火 `ScanEntities` API。
- [x] 内置 PoE2 导出版本 `4.5.5.2`，源提交 `repoe-fork/poe2@b818b843337cae43b090b272fd98bbc0fd3a34f3`，446 条路径、441 个名称、3 条共用路径；来源及更新方式见 [数据说明](Plugins/UniqueLoot/Data/SOURCES.md)。与价格数据无关。
- [x] Linux 编译成功。UniqueLoot **40 项离线检查通过**；ShowMeWisp **67 项回归检查通过**。前者检验映射/覆盖/高亮配置，不是游戏内存和绘制测试；后者包含原 63 项以及 4 项 Sacred 颜色默认值/迁移检查。干净编译有 3 条既存核心警告。
- [x] 初版 `scripts/package-wisps.py --include-unique` 生成完整自包含 Windows x64 ZIP + SHA-256（约 45.4 MiB），包含三个插件和 .NET 10.0.12。检查必要文件、x64 PE、自包含运行时配置、ZIP CRC、252 个包内文件哈希与双语资源键。
- [x] **远程目标已恢复并获授权**：2026-09-23 用户重新建立 `mxc1868/Gamehelper` fork，并明确要求同步本地工作。已核对仓库所有者、main 分支和写入权限，保留远端 `0d11fe7` 上游更新并合并本地幽火/UniqueLoot 历史。完整包与 checksum 的发布入口：[UniqueLoot + 幽火调试版](https://github.com/mxc1868/Gamehelper/releases/tag/unique-debug-2026-09-23)；发布前须确认源码、构建清单与 Release 指向同一提交。
- [x] 默认高亮猎首（金色）和魔血（紫红色）：PoE2DB Icon 与内置 `.dds` asset 交叉确认，完整路径匹配；1.3 倍字号、描边及列表优先显示，默认规则在 `Plugins/UniqueLoot/highlights.default.json`，首次启用生成 `config/highlights.json`，可编辑并重新加载。
- [x] Sacred Wisp 默认改为橙色；旧默认白色一次性迁移，保留其他自定义颜色。
- [x] **最新交付要求**：用户于 2026-09-23 明确表示自己在 Windows 编译，不再制作测试包。后续仅提交并推送源码到本 fork 的 `main`，除非用户再次要求打包。已发布的初版 `unique-debug-2026-09-23` 对应 `5e66127`，不含后续腰带高亮/橙色幽火修改；没有发布 r2 包。
- [ ] Windows 实测：未鉴定暗金名称与鉴定后对照；地面投影；拾取/丢回；切区、禁用/重启；过滤设置、扫描截断与性能。读取失败时交回 `Plugins/UniqueLoot/diagnostics/latest-scan.json`、host 日志及构建清单。

初版构建：`artifacts/unique/GameHelper-unique-debug-win-x64.zip`，不含后续高亮与 Sacred 色彩修改；当前使用 main 源码编译。使用和限制详见 [UniqueLoot 说明](Plugins/UniqueLoot/README.md)。没有可靠的原有 `Identified` 属性，所以显示地面所有暗金的 asset 候选（包括已鉴定的），不猜测该字段；不读取随机词缀/数值。仅扫描公开 awake 集合，是否漏掉当前客户端地面实体仍待实机证据；静态映射不会自动覆盖未来更新。新增说明不代表原版框架已经提供新接口。

## 用户目标与当前交付

把 [exCore2/WhereTheWispsAt](https://github.com/exCore2/WhereTheWispsAt) 的幽火标记功能迁移到 GameHelper，最终希望尽量只维护插件。用户在 Windows 玩游戏；现已明确可自行编译（2026-09-23），当前交付 main 源码，先前 Linux 打包流程保留但不再默认执行。

- 当前仓库：<https://github.com/mxc1868/Gamehelper>，本地 Windows `D:\PoE Trade\Gamehelper`，分支 `main`（历史 Linux 工作区为 `/home/ubuntu/Gamehelper`）。幽火实现提交 `05d1116`，UniqueLoot 实现提交 `dfee696`，均在同一分支上；恢复后的 fork 已有更新 `0d11fe7`，通过 merge 保留，现已确认它也是上游 `v1.5.11` 标签指向的提交。
- 历史 fork 删除后于 2026-09-23 恢复。旧 `wisps-debug-2026-09-14` Release 未恢复，不再作为下载入口；使用新的 `unique-debug-2026-09-23` 完整包（包含 UniqueLoot、ShowMeWisp、Radar）。
- 源码同步到本 fork 的 main；如用户另行要求打包，完整 ZIP 和 checksum 放 GitHub Releases。不把 DLL 和运行时逐个提交进源码历史。
- 初始基础源码来自 `MordWraith/Gamehelper` 提交 `5e581b16c834bbdee831e28910f4786f9e22ab94`；本次同步保留恢复后 fork 中的 `0d11fe7`（核心版本 1.5.10、部署实体记录及地形容量等更新）。与 Gordin/GameHelper2 共用大量核心及 offsets 源码，但不能推断未来版本始终兼容。
- 用户已要求清理此前的 ExileCore2 / ExileApi 逆向研究，并转向 GameHelper；此前研究文档和临时目录已经清理。当前不做付费授权绕过或相关研究。

## 已完成

- [x] 原生 `PCore<ShowMeWispSettings>` 插件，幽火颜色、地图标记、相邻 ID 连线、宝箱和事件、可选地面框、中英文设置。
- [x] 显式标注未知颜色与不可用状态；没有凭空补燃料百分比或精确模型旋转。
- [x] 新增核心定向扫描 API，按 metadata 过滤后建立新实体/组件对象；正常绘制读 awake，避免共享对象缓存影响该路线。
- [x] 地图投影提取为 `GameHelper/Utils/MapProjection.cs`，Radar 复用相同公式。没有修改 `GameOffsets` 数值。
- [x] 诊断日志：各扫描阶段计数、失败样本、组件父指针验证、路径、坐标、StateMachine 名称/值、渲染条件、投影参数、实体变化。
- [x] 一次性 awake / sleeping 实体源对比。它与“原有 API / 新增 API 对比”是两个不同的功能。
- [x] **完成三路 API 对照日志**：`public_lookup`、`public_component_recreate`、`fresh_entity_scan`；使用同一分类/状态读取代码，按实体 ID + 地址 + metadata 比较。
- [x] API 对照记录缺失实体、不可用观测、组件/路径/分类/状态/坐标差异、过滤开关、时间/区域、耗时、截断标记、有限样本。空结果或两边都失败不计为可用观测一致。
- [x] 60 秒录制内以最短 2 秒间隔进行 API 对照，也有手动单次按钮。公开集合读取使用 `shouldCache:false` 避免额外填充共享缓存；不会自动修改全局实体过滤设置。
- [x] 日志轮换最多 3 × 2 MiB；自动停止、报告导出、写入失败展示。独立定时协程确保 F9 跳过 DrawUI 时仍可记录心跳和停止。
- [x] Linux 可构建 Windows x64 自包含包，包含配套核心、ShowMeWisp、Radar、.NET 10 运行时、字体、语言文件、启动脚本及构建清单。
- [x] 根目录 `AGENTS.md` 指向此接手文档；仓库首页提供本 fork 的完整包下载与调试入口。

## 已验证与尚未验证

已完成 Linux 编译，当前 **67 项**不依赖游戏的幽火回归检查通过（原 63 项 + Sacred 色彩默认值/迁移 4 项）。测试覆盖分类、连线、地图数学、配置边界、并发采样上限、日志轮换/超时/I/O 错误、API 差异比较。**测试输入是合成数据，不是 Windows 实机样本。** 后续版本以测试运行输出和 Release 说明为准。

历史打包检查包括必要文件、自包含 runtimeconfig、Windows x64 PE、ZIP CRC 和 SHA-256 清单。本次已在 Windows 通过实际插件管理器的加载/实例化检查；尚未验证 overlay 启动与游戏内读取、最终显示，详见本页最新 Windows 验证记录。

## P0：用实机证据决定是否保留新核心 API

- [ ] 用户运行已更新的 Windows `Test/GameHelper.exe`，接受现有 `app.manifest` 要求的管理员权限，F12 启用插件并进行游戏内测试。
- [ ] 在确实有幽火/宝箱/井的区域录制 60 秒，覆盖静止、移动、采集、开启/激活、切图；收集 `diagnostics/`、host 日志、`build-manifest.json` 和实际观察说明。
- [ ] 检查 `api_comparison`：公开集合是否缺少新增扫描能读到的目标？是否仅因 `ProcessAllRenderableEntities=false`？报告只记录设置，不自动切换。
- [ ] 若要排除过滤设置影响，可在 GH 原有设置中手动短时开启“处理所有可渲染实体”后再录制，并核对开关值与耗时。该设置会扩大整个框架处理范围，需要观察实际性能；测试后恢复自己的配置。
- [ ] 比较公开读取与公开构造函数重读组件：同实体路径/颜色/状态是否只有重读路线更新？重复差异是否跨多个稳定场景采样持续？
- [ ] 比较公开构造函数路线与新实体扫描：是否仍存在目标缺失、组件地址表过期、父指针不符或激活状态不一致？不能把单次先后读取的差异当作缓存失效定论。
- [ ] 只在 `CompleteWindow=true`、未截断、同一区域且有可用目标的样本上讨论覆盖率；一致的未知颜色/未知状态也不代表功能已确认。
- [ ] **做架构决定并写下依据**：若原有 API 覆盖和更新都足够，则把投影移回插件、去掉对新扫描 API 的生产依赖，并在未修改核心上验证；若不足，列出失败样本、最小核心改动和每次升级需要合并的位置。

重要源码事实：

1. `AreaInstance.AwakeEntities` 原本就是公开集合；`ProcessAllRenderableEntities` 会影响视觉实体是否进入集合。
2. `Entity.TryGetComponent<T>(..., shouldCache:false)` **先查已有缓存**；false 只控制未命中时是否写入缓存，不保证强制重读。
3. `Animated`、`Render`、`Chest`、`StateMachine` 的带地址构造函数原本就是 public。对已找到组件的地址重新构造组件，是本次加入对照的零新 API 候选方案；但它不能补回根本未进入公开集合的实体。
4. `Entity` 构造函数以及底层进程 Handle/部分事件是 internal，不能当作公开插件 API。当前新 `ScanEntities` 正是放在核心内实现实体重建。
5. `Animated.UpdateData(false)` 不重新加载路径；`Entity` 对某些无用实体会跳过组件更新。这是需要实测的风险来源，尚不是当前幽火必然受影响的证据。

## P1：功能与性能验收

- [ ] 验证当前 PoE2 的 Awake / Sleeping 布局和目标 metadata；当前日志存在并不意味着 offsets 正确。
- [ ] 在当前游戏复核 Animated/ModelPath 的四类颜色及 `_sml` / `_med` / `_big` 大小分类；旧目录证据与本次离线测试见顶部记录。
- [ ] 检查地图缩放、拖动、窗口尺寸、高度差、小地图裁剪和地面框位置。
- [ ] 用开箱、激活前后样本确认 `Chest.IsOpened` 与 `StateMachine` 的 `activated=1` 语义。
- [ ] 测试切图、回城、失焦、面板遮挡、F9、关闭游戏、禁用/重新启用，确认显示和日志没有跨区域误判。
- [ ] 比较普通扫描与诊断开启的耗时、帧率、内存。对照读数不是逐帧执行；慢扫描会自动延长间隔。
- [ ] 燃料百分比与精确旋转暂不实现；取得当前版本真实字段证据后再评估。

## 关键文件与维护边界

| 文件 | 职责 |
| --- | --- |
| `Plugins/ShowMeWisp/ShowMeWispCore.cs` | 插件生命周期、扫描、共同的组件读取和状态解释 |
| `ShowMeWispCore.ApiComparison.cs`（同目录） | 原有 API 与新增扫描的采集调度 |
| `WispApiComparison.cs`（同目录） | 有界快照、实体身份匹配、差异字段和样本 |
| `ShowMeWispCore.Diagnostics.cs`、`WispDiagnostics.cs` | 限时录制、报告、心跳、版本信息 |
| `WispModel.cs`、`WispRenderer.cs` | 分类/连线与 ImGui 绘制 |
| `GameHelper/RemoteObjects/States/InGameStateObjects/AreaInstance.cs` | 新增 `ScanEntities` / `ScanAwakeEntities`；升级核心时需保留或移除的改动 |
| `EntityScanDiagnostics.cs`（同目录） | 扫描阶段计数和有限失败样本 |
| `GameHelper/Utils/MapProjection.cs`、`Plugins/Radar/Helper.cs` | 共用投影计算；最终插件独立化时可调整 |
| `scripts/package-wisps.py` | Linux 构建和打包，不自动推送或发布 |
| `tests/ShowMeWisp.Tests` | Linux 合成数据回归检查 |

## 复现构建与发布

一般 Linux 环境：

```bash
dotnet run --project tests/ShowMeWisp.Tests/ShowMeWisp.Tests.csproj -c Release
python3 scripts/package-wisps.py
```

当前工作区已还原依赖的离线方式（路径是开发缓存，不是项目依赖）：

```bash
DOTNET_CLI_HOME=/tmp/gamehelper-unique/dotnet-home dotnet build tests/ShowMeWisp.Tests/ShowMeWisp.Tests.csproj -c Release --no-restore -m:1 -nr:false --disable-build-servers
DOTNET_CLI_HOME=/tmp/gamehelper-unique/dotnet-home dotnet tests/ShowMeWisp.Tests/bin/Release/net10.0/ShowMeWisp.Tests.dll
DOTNET_CLI_HOME=/tmp/gamehelper-unique/dotnet-home python3 scripts/package-wisps.py --packages /tmp/gamehelper-unique/nuget --source /tmp/gamehelper-unique/nuget
```

交付前先提交源码，再重新打包，让清单中的 BaseCommit 对应本地提交。默认输出 `artifacts/wisps/ShowMeWisp-debug-win-x64.zip` 及 `.sha256`；加 `--include-unique` 输出 `artifacts/unique/GameHelper-unique-debug-win-x64.zip` 及 `.sha256`。提供完整包，单独更新插件 DLL 目前不够。当前源码同步目标为 `mxc1868/Gamehelper` 的 main；用户现自行在 Windows 编译，未经新请求不执行上述打包/Release 步骤。将来需要打包时建议使用干净提交/临时 worktree，避免混入其他尚未提交的评估文档。

原仓库的 `scripts/sync-gordin.ps1` 使用覆盖式同步，其他维护/启动器脚本也可能仍指向上游。不要直接运行它们更新当前分支或发布本 fork；先检查目标和差异，避免丢掉新增 API 或拿错编译包。
