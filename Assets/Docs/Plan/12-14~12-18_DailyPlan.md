# 12-14~12-18 每日计划（短期｜常规）

> 对齐依据：本周周计划（短期，Unity 主线 100%）+ 仓库真实状态（最后提交 `f0a3028` 12-11 16:50；12-14 无新提交，台账也无记录）
> 周计划预算：600min（5 天口径）。实际只剩 4 天（今天 12-15 起），按 **120~150min/天** 排，合计约 550min
> 硬性底线：4 天都留下有效产出块；三个任务的**三凭证齐全**优先于凑满 600min，缺的时长不熬夜补

## 一、开工前校准：周计划 vs 代码真实状态

周计划三项任务按"从零开始"写的，实际仓库已经有一部分，先对齐再动手：

| 周计划任务 | 代码真实状态 | 本周实际要做的 |
|---|---|---|
| 任务1 事件总线 + 输入解耦 | `Scripts/FrameWork/` 下**没有** EventBus 目录；`PlayerController.GatherInput()` 仍直接读 `Input.GetAxisRaw` / `Input.GetMouseButton` | 全新搭建（唯一纯新增模块），并完成输入解耦 |
| 任务2 对象池 Profiler 数据化 | `Docs/ProfilerData/` 只有截图和类图，**没有量化对比表**；`PoolBenchmark.cs` 已自带 `GC.GetAllocatedBytesForCurrentThread()` 打点（按键 1/2/3），且工作区有未提交改动 | 跑数据、填表、补复盘终版——这活比想的轻，数据基本自动出 |
| 任务3 玩家攻击 + 怪物受击 FSM | `PlayerAttackState` 存在但**只打了一行日志，没有判定也没有伤害**；`MonsterState` 只有 Patrol/Chase/Attack，**没有 Hit**；`MonsterController` 无血量、无受击入口 | 受击状态 + 血量 + 攻击判定三件都要新写，是本周最重的一块 |

补充两点：

1. 12-14（周一）没有提交也没有记账。如果当天其实做了活，走弹性任务 1 补录，别让有效产出白丢。
2. `ObjectPool.cs` 里你自己留的两处 `？？不懂`（先激活再入活跃集合、回收时先 OnRecycle 再 SetActive）一直没补结论，这是面试高频追问点，本周顺手收掉。

## 二、每日计划

### Day1｜周二 12-15｜事件总线核心（约 130min）

- **主块 90min**
  1. 新建 `Scripts/FrameWork/EventBus/EventBus.cs`：静态类，泛型 `Subscribe<T>(Action<T>)` / `Unsubscribe<T>(Action<T>)` / `Publish<T>(T)`，底层 `Dictionary<Type, Delegate>`。
  2. 新建 `EventBus/EventDefine.cs`：定义本周要用的两个事件——移动输入（`Vector2`）、攻击输入（无参或带冷却标记）。
- **已知坑（提前避）**
  - 注销必须传"同一个委托实例"，`Unsubscribe(new Action(...))` 删不掉 → 订阅时就存成字段。
  - `Publish` 遍历中若有订阅者注销会抛异常 → 先拷到临时列表再遍历。
  - 值类型事件（`Vector2`）走 `Action<T>` 不装箱，但若改成 `object` 泛化就会每帧装箱，别为了"通用"退回去。
- **收尾 40min**：一次性冒烟测试脚本，跑通"订阅 → 发布收到日志 → 注销 → 再发布不触发"，三行日志顺序正确。
- **完成判定**：注销后无响应，无异常红字；周计划任务1 第①项凭证到手。
- **commit**：`feat(eventbus): 事件总线核心接口与冒烟验证`

### Day2｜周三 12-16｜输入解耦落地 + 任务1 闭环（约 130min）

- **主块 70min**
  1. 新建 `PlayerInputReader`：只干一件事——采 `Input.GetAxisRaw` / `GetMouseButton(0)` / `KeyCode.H`，`Publish` 对应事件。
  2. `PlayerController` 删掉 `GatherInput()` 的采集逻辑，改为 `OnEnable` 订阅、`OnDisable` 注销；`MoveInput` 与攻击意图从回调里取。
  3. 场景回归：移动 / 攻击 / 受击三状态仍正常，**尤其攻击冷却时机**（`AttackCoolDownTimer` 现在是在 `Update` 里递减的，别跟着被搬走或搬丢）。
- **收尾 50min**
  1. 新建 `Docs/Notes/EventBus/事件总线设计思路与解耦踩坑.md`：为什么用泛型而不是字符串事件名、注销漏掉的后果、解耦前后 `PlayerController` 职责范围的变化。
  2. 记一笔：`Unity主线:130min 事件总线+输入解耦 #三凭证 路径：Assets/Scripts/FrameWork/EventBus`
- **完成判定**：`PlayerController` 里除注释外再没有 `Input.` 字样；任务1 第②③项凭证到手 → **任务1 闭环**。
- **commit**：`feat(eventbus): 玩家输入采集解耦，PlayerController 改为事件驱动`

### Day3｜周四 12-17｜对象池 Profiler 数据化 + 任务2 闭环（约 140min）

- **主块 80min**
  1. 场景挂 `PoolBenchmark`（`bulletPrefab` 拖 Bullet，`totalCount=300`，`batchPerFrame=10`），按键 1 跑裸实例化、按键 2 跑池复用，**各跑 2 轮取稳定值**。
  2. Console 里 `[Measure 裸实例化]` / `[Measure 对象池]` 那行就是现成的三个数（累计托管分配 / 总耗时 / 峰值帧），先抄下来。
  3. Profiler：CPU 模块各录一组，截图 2 张——曲线全貌 + 峰值帧选中后的 `GC Alloc` 明细。
- **收尾 50min**
  1. 新建 `Docs/ProfilerData/对象池对比数据.md`，表格填满（不留空格）：

  | 模式 | 对象数 | 累计托管分配 | 总耗时 | 峰值帧耗时 | 实际实例化次数 |
  |---|---|---|---|---|---|
  | 裸 Instantiate/Destroy | 300 |  |  |  | 300 |
  | PoolManager 复用 | 300 |  |  |  |  |

  2. 把 `对象池架构设计笔记2.md` 收成终版复盘：三类对象（子弹 / 特效 / 怪物）接入流程、优化效果、边界问题（重复回收、Clear 顺序、池上限缺失）、适用场景。
  3. 截图归档进 `Docs/ProfilerData/`，并在表下一行写测试说明（场景、参数、机器）。
- **完成判定**：表格无空格 + 截图 ≥2 张 + 复盘含三类对象 → 任务2 三凭证齐全，**任务2 闭环**。
- **commit**：`docs(profiler): 对象池与裸实例化 GC/帧耗时量化对比`

### Day4｜周五 12-18｜战斗受击状态接入 + 周快照（约 150min）

- **主块 A 90min：怪物受击链路**
  1. `MonsterState` 加 `Hit`；新建 `Monster\FsmStates\MonsterHitState.cs`：受击硬直（`hitDuration`），期间 `StopMove()`、不追杀，结束后按 `Target` 距离回 Chase / Patrol。
  2. `MonsterController` 加 `maxHp` / `currentHp` / `TakeDamage(int dmg)`：扣血 → 切 `Hit`（用 `ForceReenter`，连击也能重进）→ 血量 ≤0 走 `PoolManager.Recycle`。
  3. `OnSpawn()` 里补一行 `currentHp = maxHp`——**漏这行，池里复用出来的怪就是残血或负血**，这是对象池和 FSM 交叉最容易踩的坑。
- **主块 B 40min：玩家攻击判定**
  1. `PlayerAttackState.Enter()` 里做一次范围判定：`Physics2D.OverlapCircleAll(攻击点, attackRadius, enemyMask)`，命中怪调 `TakeDamage`。
  2. 判定点用攻击瞬间一次采样，不要每帧刷（攻击时长 0.3s，每帧判定会多段伤害）。
- **收尾 20min**
  1. 写一页 `Docs/Notes/` 战斗模块状态切换说明（谁切谁、触发条件、打断规则）。
  2. 填周快照（周计划第四部分模板）+ 过一遍复盘五问。
- **完成判定**：怪被打中切 Hit、扣血、死亡回池；再生成是满血。任务3 第①③凭证到手，第②项（范围判定 + 扣血 + 状态反馈）跑通。
- **若时间不够**：先保证"受击状态 + 血量 + 一次范围判定"能跑，伤害飘字 / UI 反馈明确标注"下周补"，不要为了好看压缩验证时间。
- **commit**：`feat(combat): 怪物受击状态与玩家范围攻击判定接入`

## 三、弹性位（只在高优当天做完、且状态不差时启用）

- **补录 12-08~12-13 记账**（周计划弹性任务1）：按 `supervision/log/` 空档 + `git log` 时间线倒推，15min 内做完，别让"实际产出但未记账"第二次发生。
- **攻击碰撞图层过滤**（周计划弹性任务2）：加 `Enemy` 层，`OverlapCircleAll` 传 `LayerMask`，补一段碰撞/触发适用场景对比。放 Day4 主块 B 里顺手做最省时。
- **`ObjectPool.cs` 两处 `？？不懂` 补结论**：写进对象池复盘笔记，20min 内闭环。

## 四、熔断与顺延规则

1. 某天没做完：整块顺延到次日弹性位，**不加班补时长、不把两天任务压进一天**。
2. 连续 2 天无有效产出块：启动"基线待机 3 天"，只保留 Demo 最小维护，不追三凭证，不计滞后。
3. 任一模块超出预估 40min 仍未跑通：立刻停手，只记录卡点，第二天换切入点，不允许死磕。
4. 某天只有 60~90min：主块优先，收尾可整体顺延；牺牲顺序永远是"笔记 → 截图 → 代码"。
5. 禁区不变：Java 后端、算法刷题、UGUI 全量、Animator 深度、刚体物理复杂交互、Shader / 小地图 / ScriptableObject、Addressable、教材通读、教招备考，一律不碰。

## 五、每天两件事（不做等于白干）

1. **单任务块结束立刻记一笔**（这是本周明确要修的毛病）：
   `Unity主线:90min 事件总线核心 #三凭证 路径：Assets/Scripts/FrameWork/EventBus`
   —— `#三凭证` 后面必须跟 `路径：`，没归档就写 `未归档`。
2. **当天 commit**：哪怕只写完一半，也提交一次并写明"到哪一步、卡在哪"，第二天直接接上。

## 六、周五晚凭证自查（12-18 对一遍）

- [ ] 事件总线：`EventBus.cs` + `EventDefine.cs` + 冒烟测试三行日志
- [ ] 输入解耦：`PlayerInputReader` 落地，`PlayerController` 无 `Input.` 调用
- [ ] 事件总线笔记：设计思路 + 解耦收益 + 踩坑
- [ ] 对象池：`对象池对比数据.md` 表格无空格 + Profiler 截图 ≥2
- [ ] 对象池：复盘终版含三类对象接入流程 / 边界问题 / 适用场景
- [ ] 战斗 FSM：`MonsterState.Hit` + `MonsterHitState` + `TakeDamage` + `OnSpawn` 血量重置
- [ ] 战斗 FSM：玩家范围攻击判定跑通，怪受击扣血、死亡回池
- [ ] 有效产出天数 = 4，四天都有记账条目
- [ ] 周快照填完（Unity 主线 min / Java 0 / 刷题 0 / 是否击穿红线）
