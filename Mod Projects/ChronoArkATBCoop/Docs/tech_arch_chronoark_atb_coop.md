# 《超时空方舟》联机行动条 (ATB) MOD — 技术架构与开发计划

> [!NOTE]
> 本文档基于工作区 `_decompiled/` 与 `_decompiled_firstpass/` 的实测源码审计结果编写，对应玩法规格见 [gdd_chronoark_atb_coop.md](./gdd_chronoark_atb_coop.md)。确认方案后再正式建工程写代码。

---

## 1. 源码审计核心发现（工程可行性基石）

通过审计反编译源码，确认以下 5 项原版底层特性与本 MOD 设计高度契合，可将代码侵入度压到最低：

| 源码位置 | 已验证原生能力 | 对本 MOD 的直接红利 |
| :--- | :--- | :--- |
| `_decompiled/Stat.cs` (`spd`) / `BattleEnemy.cs` / `EItem/Rapier.cs` | 角色、敌人、装备、遗物、Buff 均共用小整数 `Stat.spd` | 直接映射 `max(30, 100 + spd * 15)`，零成本兼容所有原版与第三方 MOD 速度装备/Buff |
| `_decompiled/BattleSystem.cs` (`CastSkills` / `EnemyCastSkills` / `EnemyActionScene` / `AllyCastingSkillUse`) | 玩家倒计时与敌方技能均已封装为独立 `CastingSkill`；`EnemyActionScene` 已处理死亡与眩晕，`AllyCastingSkillUse` 已处理目标死亡自动重选 | 顶部跑道的「玩家倒计时橙点」与「敌方多动红点」可直接挂载在原版 `CastingSkill` 上，零重写技能释放与动画管线 |
| `_decompiled/SkillButton.cs` (`Update()` / `interactable`) | 原版每帧统一计算 `interactable`（已内置 `AP` 与 `Stun && !CanUseStun` 判定）；`LucyChar` 不会进入眩晕 | 只需在 `SkillButton.Update` 后置补丁按 `ActiveAlly` 与 `LucyChar` 过滤 `interactable`，天然满足“公共手牌灰显队友牌 + 被控仍可打露西牌” |
| `_decompiled/RandomSave.cs` & `BattleRandom.cs` | 整局与战斗内几乎全部随机抽样走确定性种子 `PlayData.TSavedata.randomSave` | 联机无需同步海量 Unity 对象状态，只需同步种子 + 房主权威指令队列即可保证多端演算一致 |
| `_decompiled_firstpass/Steamworks/` (`SteamMatchmaking` / `SteamNetworking`) & `SteamManager.cs` | 游戏自带完整 `Steamworks.NET`（`AppId 1188930`），`SteamManager` 已常驻并每帧驱动 `SteamAPI.RunCallbacks()` | 免引入外部网络库、免自建服务器，直接使用 Steam 大厅邀请 + `SendP2PPacket` 可靠通道 + `AllowP2PPacketRelay(true)` 穿透 NAT |

> [!IMPORTANT]
> **源码级关键避坑点（已提前识别）**：
> 1. **露西牌的 `ActionAlly` 陷阱**：原版 `SkillButton.Click()` 会将 `BattleSystem.ActionAlly` 设为 `Myskill.Master`（即 `AllyTeam.LucyChar`）。因此扣行动条时**绝不能直接扣 `ActionAlly`**，必须统一扣当前停表记录的 `AtbController.CurrentActiveAlly`！
> 2. **基础费用计算时机**：`Skill.AP` 会叠加 `Master.Overload`（见 `Skill.cs` L373-386）。计算行动条消耗 `10 + baseAP * 200` 时，需剥离 `Master.Overload` 分量（保留减费卡、`FreeUse` 与固定技规则），确保过载只加蓝耗不加扣条。
> 3. **Steamworks 版本确认**：内置为经典 `SteamNetworking`（`SendP2PPacket` / `ReadP2PPacket`）而非新版 `SteamNetworkingSockets`，架构直接基于 `SteamNetworking` 双通道（通道 0 可靠指令，通道 1 不可靠悬停意图流）。

---

## 2. 总体系统架构

```mermaid
flowchart LR
    subgraph UI["UI 表现层 (UGUI + DOTween)"]
        TUI["顶部公用跑道 UI (TimelineBarUI)"]
        HUI["手牌权限遮罩与归属色标 (HandPermissionUI)"]
        PUI["底部4人归属铭牌/独立ATB条/意图连线"]
        LUI["Steam 联机大厅 / 4人选角排位 / 推荐投票弹窗"]
    end

    subgraph CORE["战斗 ATB 核心层 (单机/联机共用)"]
        ATC["AtbBattleController (大回合内状态机)"]
        SIM["AtbTimelineSimulator (确定性整数步进演算)"]
        OWN["PartyOwnershipManager (1~4号位 <-> 玩家映射)"]
    end

    subgraph HOOK["Harmony 补丁适配层"]
        HB["BattleSystemPatches (MyTurn/EnemyTurn/SkillTargetAdd/TurnEnd)"]
        HS["SkillButtonPatches (interactable 过滤/悬停预览)"]
        HC["CastingSkillPatches (CastSpeed 延迟转推条)"]
        HP["PartyAndFieldPatches (固定4人开局/营火替代/局外拦截)"]
    end

    subgraph NET["Steamworks P2P 联机层"]
        LOB["SteamLobbyService (建房/邀请/成员/掉线检测)"]
        TRN["SteamP2PTransport (Channel 0 可靠 / Channel 1 意图)"]
        CMD["HostAuthorityRouter (指令校验/编号广播/校验和/快照重连)"]
    end

    UI <--> CORE
    HOOK <--> CORE
    CORE <--> CMD
    CMD <--> TRN
    TRN <--> LOB
```

### 设计原则：单机与联机走同一套“本地回环”内核
- **单机模式**下，`HostAuthorityRouter` 直接走**本地回环（Loopback）**：玩家点击操作 → 生成 `NetCommand` → 立即本地校验并执行。
- **联机模式**下，只需将 `HostAuthorityRouter` 切换为经由 `SteamP2PTransport` 收发，**核心 ATB 引擎与所有 Harmony 补丁无需写两套逻辑**。

---

## 3. 核心模块详细设计

### 3.1 行动条调度器（`AtbBattleController` & `AtbTimelineSimulator`）

1. **数据结构（使用整数微点防浮点漂移）**：
   - 内部以 **`0 ~ 10000`（UI 展示除以 10 即 `0 ~ 1000`）** 的整型进度演算，杜绝 60fps 与 144fps 设备间的浮点累计误差。
   - 三类跑道实体统一管理：
     - `AtbAllyTrack`：绑定 `BattleAlly`（槽位 1~4）、`AtbValue`（**跨大回合持久化**）、`IsReady`、`Speed => Max(30, 100 + ally.GetStat.spd * 15)`。
     - `AtbCountdownTrack`：绑定 `CastingSkill`（来自 `CastSkills`）、`CasterSlot`（1~4）、`AtbValue`（初始 `10000 - counting * 1000`）、固定速度 `100`。
     - `AtbEnemyActionTrack`：绑定 `CastingSkill`（来自 `EnemyCastSkills`）、`EnemySpawnIndex`、`AtbValue`（初始 `Max(500, 10000 - castSpeed * 1500)`）、速度继承 `Usestate.GetStat.spd`。
2. **离散事件推进（Step-to-Next-Event）**：
   - 每次释放技能/延后/勾选 Ready 后，由 **Host** 一次性算出“距离下一个 `>= 10000` 撞线事件所需的最小步进时间 `dt`”，得到**确定性的目标快照数组**与**唯一触发事件**（撞线平局严格按 `1号位 > 2号位 > 3号位 > 4号位 > 敌方入场顺序`）。
   - Host 广播 `CmdAtbStep(targetValues[], triggeredEvent)`，所有客户端用 `DOTween` 在 `0.18s ~ 0.45s` 内平滑插值播完跑条动画，再同步触发事件：
     - 触发 `AtbCountdownTrack` → 若施法者死亡/眩晕则调用 `ActWindow.CastingWaste` 移除；否则执行原版 `AllyCastingSkillUse(casting)`；
     - 触发 `AtbEnemyActionTrack` → 执行原版 `EnemyActionScene(casting)`（原版已处理敌方死亡与眩晕跳过），移出 `EnemyCastSkills`；
     - 触发 `AtbAllyTrack` → 进入 **Wait 停表态**，开启 `ActWindow.On = true`，启动思考限时倒计时（超时自动发 `CmdDelay(-120)`）。
3. **回合末快进结算与跨回合留条**：
   - 原版 `BattleSystem.TurnEnd()` 被拦截为 `CmdToggleReady(playerSlot)`；Ready 角色跑满 `1000` 后挂起于 `1000` 不弹停表，且随时可取消 Ready。
   - 当全部存活友军均 Ready 时，进入 `FastForward` 状态：**冻结所有 `AtbAllyTrack` 数值**，仅将剩余 `AtbCountdownTrack` 与 `AtbEnemyActionTrack` 按跑道顺序全部推进并结算；清空后调用原版 `EnemyTurn(EndButton: true)` 走完 `IP_TurnEnd` → `MyTurn()`（原版回满蓝、统一抽牌、清过载、推黑雾、刷新下回合 `EnemyCastSkills`），再以**保留的 `AtbAllyTrack` 余条**重新开跑！

### 3.2 精准 Harmony 补丁清单

| 补丁目标 | 补丁类型 | 核心职责 |
| :--- | :--- | :--- |
| `BattleSystem.MyTurn` / `EnemyTurn(bool)` | Prefix / Postfix | 禁用非结束回合时原版 `CastSpeed <= 0` 触发路径；在 `MyTurn` 抽牌与敌方排阵完成后接管并启动 `AtbBattleController` |
| `BattleSystem.SkillTargetAdd(BattleChar)` & `(Skill)` | Prefix / Postfix | 拦截客机本地直接出牌改为发 `CmdPlaySkill`；在出牌前快照扣条基础费（剥离 `Overload`）；在 `ActAfter` 结束后扣 `CurrentActiveAlly` 行动条并重启跑条 |
| `BattleSystem.CastEnqueue` & `EnemyCastEnqueue` | Postfix | 自动将新入队的 `CastingSkill` 注册为 `AtbCountdownTrack` / `AtbEnemyActionTrack` |
| `CastingSkill.CastSpeed` (setter) | Postfix | 将原版“延迟敌人倒计时 `+delta`”实时转译为对应敌方红点的推条 `-delta * 150` |
| `BattleSystem.TurnEnd` | Prefix | 改为触发全队 `Ready` 投票，全员就绪后再走快进结算与真正回合结束 |
| `BattleSystem.ActAfter` | Postfix | 粒子与延迟协程全部结束后，通知 `AtbBattleController` 推进至下一撞线事件，避免提前解锁 `ActWindow.On` |
| `SkillButton.Update` / `Click` / `OnPointerEnter` | Prefix / Postfix | ① `Update` 后置按 `CurrentActiveAlly` + `LucyChar` 过滤 `interactable` 并刷新归属色标；② `Click` 在联机时拦截为发指令；③ 悬停时通知顶部跑道渲染**落点虚影**（非行动玩家悬停时走 Channel 1 广播意图连线） |
| `StartPartySelect.Init` & `Apply` / `Camp` | Prefix / Postfix | 新局固定 `select = 4` 满编开局（兼容特殊规则判断）；满 4 人时将营火招募事件替换为技能书与资源奖励 |
| `SelectSkillList` / `FieldSystem` / `Store` / `PartyInventory` | Prefix / Postfix | 联机局外同步：房主控地图移动、并行角色技能书选牌、公共三选一推荐投票、公共钱包/背包操作广播 |

### 3.3 Steamworks P2P 联机协议与容错设计

1. **房间与连接生命周期**：
   - 使用 `SteamMatchmaking.CreateLobby(ELobbyType.k_ELobbyTypeFriendsOnly, 4)` 建房，通过 Lobby Metadata 广播版本哈希与模组列表校验（防止模组不一致进房炸档）。
   - 监听 `GameLobbyJoinRequested_t` 支持直接从 Steam 好友列表点“加入游戏”。
   - 监听 `P2PSessionRequest_t` 自动对同大厅成员调用 `AcceptP2PSessionWithUser`，并启用 `SteamNetworking.AllowP2PPacketRelay(true)` 保障国内复杂 NAT 环境连通率。
2. **双通道报文设计**（JSON UTF-8 + 头部 1 字节协议版本号，封装于 `Newtonsoft.Json`）：
   - **Channel 0（`k_EP2PSendReliable` — 权威业务指令）**：
     - `C2H_PlaySkill(skillUid, targetType, targetIndex)` / `C2H_Delay()` / `C2H_ToggleReady()` / `C2H_Exchange(skillUid)` / `C2H_SelectPopup(choiceIndex)` / `C2H_OutOfCombatAction(...)`
     - `H2C_ApprovedCmd(seq, cmd, stateDigest)` / `H2C_AtbStep(seq, atbSnapshot, eventTrigger)` / `H2C_LobbySync(...)` / `H2C_FullResync(tempSaveXml, atbBattleState)`
   - **Channel 1（`k_EP2PSendUnreliableNoDelay` — 高频轻量体验流）**：
     - `HoverIntent(playerSlot, hoverTargetType, targetIndex)`（限频 10Hz，驱动队友实时意图连线）
     - `QuickPing(playerSlot, pingType, targetIndex)` / `LobbyCursorVote(playerSlot, optionIndex)`
3. **防不同步、掉线托管与续档**：
   - **轻量状态校验和**：每条 `H2C_ApprovedCmd` 附带 `(TurnNum, AP, AllyHP[], EnemyHP[], HandCount)` 摘要；若客机校验异常，自动向房主请求 `H2C_FullResync` 在安全点无缝拉齐。
   - **掉线房主接管**：监听 `LobbyChatUpdate_t`（成员离开/掉线）与心跳超时（10s），自动将该成员名下角色归属临时划归房主，战斗不暂停不炸房；原玩家重连入房后，房主下发 `TempSaveData` + `AtbBattleState` 并归还角色控制权。

---

## 4. 双目录工程结构规划（遵循 `chronoark-mod` 规范）

模组标识建议：**`ChronoArkATBCoop`**（最终可按你的偏好命名）

```text
f:\FeiyapMod\
├── ChronoArkATBCoop\                         # 游戏加载目录
│   ├── ChronoArkMod.json                     # 清单（依赖 Harmony 模组加载器）
│   ├── ChronoArkModEditor.json
│   ├── Assemblies\
│   │   └── ChronoArkATBCoop.dll              # 唯一正式 DLL（禁止残留带时间戳副本）
│   └── Localization\
│       └── LangSystemDB.csv                  # UI 按钮/提示多语言文案
│
└── Mod Projects\ChronoArkATBCoop\            # C# .NET 4.7.2 工程
    ├── ChronoArkATBCoop.csproj
    ├── Plugin.cs                             # ChronoArkPlugin 入口 + Harmony.PatchAll()
    ├── Core\
    │   ├── AtbConfig.cs                      # 常量与可调参数（1000上限/公式/超时）
    │   ├── AtbModels.cs                      # Ally/Countdown/EnemyAction 跑道数据结构
    │   ├── AtbTimelineSimulator.cs           # 纯确定性步进演算与同帧排序
    │   ├── AtbBattleController.cs            # 战斗状态机（停表/扣条/Ready/快进）
    │   └── PartyOwnershipManager.cs          # 1~4号位归属、掉线接管与本地F1~F4切换
    ├── Patches\
    │   ├── BattleLoopPatches.cs              # MyTurn / EnemyTurn / ActAfter / TurnEnd
    │   ├── SkillExecutionPatches.cs          # SkillTargetAdd / CastEnqueue / CastSpeed
    │   ├── HandPermissionPatches.cs          # SkillButton 权限过滤与悬停预览
    │   ├── PartyStartPatches.cs              # 固定4人开局与营火招募替换
    │   └── OutOfCombatSyncPatches.cs         # 大地图 / 技能书 / 遗物投票 / 公共背包
    ├── UI\
    │   ├── TimelineBarUI.cs                  # 顶部公用跑道 + 落点预览 + 多动红点
    │   ├── PartySlotOverlayUI.cs             # 底部4人色框/铭牌/独立ATB条/意图连线
    │   ├── BattleControlHUD.cs               # 停表限时/延后-120/Ready计数/快捷Ping
    │   └── CoopLobbyUI.cs                    # Steam 大厅、4人选角排位与投票界面
    └── Net\
        ├── NetProtocol.cs                    # 指令与快照 DTO（Newtonsoft.Json）
        ├── SteamLobbyService.cs              # SteamMatchmaking 建房/邀请/成员状态
        ├── SteamP2PTransport.cs              # SteamNetworking 双通道收发与心跳
        └── HostAuthorityRouter.cs            # 房主权威路由、本地回环与校验重同步
```

---

## 5. 分阶段开发与验证里程碑

每一阶段结束都产出**可进游戏直接实测验证**的独立版本，避免一次性堆砌数千行难以排查的问题：

### 里程碑 M1：单机可玩行动条核心 + 跑道 UI（最小闭环）
- **交付内容**：搭建双目录工程 + `Core/`（除联机接管外）+ `BattleLoopPatches` / `SkillExecutionPatches` / `HandPermissionPatches`（单机模式）+ `TimelineBarUI` / `PartySlotOverlayUI` / `BattleControlHUD`。
- **实测验收**：
  - [ ] `dotnet msbuild` 编译零报错，且 `Assemblies/` 仅含唯一 `ChronoArkATBCoop.dll`；
  - [ ] 单机进战斗后顶部跑道正常显示 4 角色 + 敌方多动红点，速度随 `Stat.spd` 变化；
  - [ ] 0 费迅速幻影剑 `-10` 可连续出手；3 费狙击 `-610` 退回 `390` 同时生成固定速 `100` 倒计时节点；
  - [ ] 非迅速牌仅叠原版 `+1` 蓝耗、不增加行动条消耗；
  - [ ] 被眩晕角色照常满条进操作阶段，普通牌锁定但露西牌与交换可用，点延后固定 `-120`；
  - [ ] 点结束回合后快进结算剩余倒计时与敌方红点，下回合满蓝且完整保留友方余条。

### 里程碑 M2：固定 4 人开局 + 角色分权与本地多人模拟
- **交付内容**：`PartyStartPatches` + `PartyOwnershipManager` + 底部色框铭牌 + 公共手牌权限灰显 + 本地 `F1~F4` 视角切换调试器 + 思考超时自动 `-120`。
- **实测验收**：
  - [ ] 新开存档直接 4 人满编进第 1 关，后续营火招募自动转为技能书/资源奖励；
  - [ ] 切换 P1~P4 视角时，仅当前满条角色的归属玩家能操作该角色牌与露西牌，队友牌灰显可见。

### 里程碑 M3：Steamworks P2P 联机房间 + 战斗内权威同步
- **交付内容**：`Net/` 全套 + `CoopLobbyUI`（大厅选角、拖拽排 1~4 号位、Steam 邀请）+ 战斗指令权威同步 + 意图连线与快捷 Ping + 校验和与掉线房主接管。
- **实测验收**：
  - [ ] 2~4 名 Steam 好友成功组队进本，完整打完多场常规战与 Boss 战无不同步；
  - [ ] 模拟客机强退，房主无缝接管角色打完战斗，客机重连后恢复控制权。

### 里程碑 M4：局外全流程同步、营火续档与打磨
- **交付内容**：`OutOfCombatSyncPatches`（大地图跟随与路线 Ping、并行角色技能书选牌、公共遗物/露西技能推荐投票、公共钱包购买播报、装备占用防冲突）+ 营火联机续档。
- **实测验收**：
  - [ ] 完整通关一整局（含商店、营火、遗物三选一、多次 Boss 战与中途存档重开）。

---

## 6. 动工前需要你确认的 3 件事

1. **模组命名与目录**：模组 ID 用 **`ChronoArkATBCoop`**（放 `f:\FeiyapMod\ChronoArkATBCoop` 与 `f:\FeiyapMod\Mod Projects\ChronoArkATBCoop`）可以吗，还是你有想好的名字？
2. **本机环境路径**：请确认你的游戏安装目录和 Harmony 模组加载器路径（刚才参考工程 `AlwaysInquisition.csproj` 里是 `H:/SteamLibrary/steamapps/common/Chrono Ark/...` 和 `I:\11\Assemblies\0Harmony.dll` —— 新建工程时我按你当前最新工程里的有效路径自动对齐即可）。
3. **开发节奏**：同意按 **M1 → M2 → M3 → M4** 分阶段推进吗？你确认后，我立刻开始搭建并实现 **M1（单机可玩行动条核心 + 顶部跑道 UI）**！
