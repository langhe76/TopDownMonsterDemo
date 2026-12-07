# 12-07~12-11 每日计划（短期｜常规）

> 对齐依据：`Assets/Docs/Plan/` 周计划 + 当前仓库实际状态（最后一次提交 `ba9cc97`）
> 本周主线预算：480min（Unity 主线 100%，Java 0，刷题 0）
> 硬性底线：至少 3 个工作日留下有效产出块，单日不超 120min，不熬夜补时长

## 一、开工前校准：周计划 vs 代码真实状态

周计划按"从零搭建"写的，实际仓库已经跑到前面了，直接照原计划做会重复劳动，所以先对齐：

| 周计划任务 | 代码真实状态 | 本周实际要做的 |
|---|---|---|
| 任务1 对象池闭环 | 池本体+PoolManager+PoolBenchmark 已完成；子弹（Bullet）、特效（EffectPlayer）已实现 IPoolable；怪物未接入；Profiler 只有 11-23 一张截图 | 补怪物接入 + 补量化对比数据 + 补复盘笔记终版 |
| 任务2 事件总线 | 完全没有，`PlayerController.GatherInput()` 直接读 Input | 从零搭建 + 输入解耦（唯一全新模块） |
| 任务3 怪物 FSM | 巡逻/追击/攻击三状态已落地（`ad974da`），但**没有 Prefab**、没有生成器、与对象池零联动 | 改为"对象池生成联动 + 复用验证" |

补充：`ObjectPool.cs` 里你自己留了两处 `？？不懂`（第 47 行"先激活再入活跃集合再回调"、第 70 行"回收时先 OnRecycle 再 SetActive(false)"），本周顺手补成结论，这是面试高频追问点。

## 二、每日计划

### Day1｜周一 12-07｜怪物接入 IPoolable（90min）

- **主块 60min**
  1. `MonsterController` 实现 `IPoolable`：`OnSpawn()` 里把"每次生成都要归零"的状态全部复位（状态计时、攻击冷却、当前巡逻点、`Rb.velocity`）；`OnRecycle()` 里 `StopMove()` + 清计时器。
  2. 从零建 `Monster.prefab`（当前 `Assets/Prefabs` 是空的）：`MonsterController` + `Rigidbody2D` + `CircleCollider2D` + Tag。
- **已知坑（提前避）**
  - `FsmStateMachine.ChangeState()` 遇到同状态直接 `return`，怪物回收后如果还停在 Patrol，再 Spawn 时 `Enter()` 不会重跑 → 必须加"强制重进当前状态"的能力（`Reset()` 或 `ForceChangeState()`），否则复用后怪物会僵住。
  - `Rb.velocity` 不清零，复用瞬间会带着上一轮速度飞出去。
- **收尾 15min**：`Docs/Notes/ObjectPool/` 建"对象池落地踩坑与优化思路.md"，先把今天这两个坑写进去。
- **完成判定**：怪物能从池里取出并在场景正常巡逻；回收后 Hierarchy 里 `Pool_Monster` 下对象为灰色未激活。
- **commit**：`feat(objectpool): 怪物接入对象池，实现 IPoolable 生命周期复位`

### Day2｜周二 12-08｜生成器 + 复用验证（90min）

- **主块 60min**
  1. 新建 `MonsterSpawner`：Inspector 配 `monsterPrefab` + `spawnCount=3`，`Start()` 走 `PoolManager.Instance.Spawn()`，不再手动往场景拖怪物。
  2. 加一个临时测试入口（按键即可）：回收 1 只 / 全部回收，用来观察池统计。
- **验证动作**
  - 生成 3 只 → 全部回收 → 再生成 3 只，`TryGetStats` 里 `total` 不应从 3 涨到 6（涨了说明复用了新实例，`Contains` 没命中）。
  - 截图 `Docs/ProfilerData/怪物池复用_Hierarchy.png`。
- **收尾 15min**：把"复用验证结果"补进踩坑笔记。
- **完成判定**：三类对象（子弹、特效、怪物）都能走同一个 `PoolManager` 生成/回收，周计划任务1的第①项凭证拿到。
- **commit**：`feat(objectpool): 新增怪物生成器，验证三类对象复用链路`

### Day3｜周三 12-09｜Profiler 量化对比报告（100min）

- **主块 70min**
  1. 场景挂 `PoolBenchmark`（子弹 300 个，`batchPerFrame=10`），按键 1 跑裸实例化、按键 2 跑池复用，各录一组 Profiler（CPU 模块看 `GC Alloc` 与帧耗时）。
  2. 每组截图 2 张：Profiler CPU 曲线 + 峰值帧选中后的 `GC Alloc` 明细。
- **收尾 30min**：新建 `Docs/ProfilerData/对象池对比数据.md`，一张表填完：

| 模式 | 对象数 | 累计 GC Alloc | 峰值帧耗时 | 平均帧耗时 | 实际实例化次数 |
|---|---|---|---|---|---|
| 裸 Instantiate/Destroy | 300 |  |  |  | 300 |
| PoolManager 复用 | 300 |  |  |  |  |

- **完成判定**：表格无空格；周计划任务1第②项凭证（量化对比）拿到。
- **commit**：`docs(profiler): 对象池与裸实例化 GC/帧耗时对比数据`

### Day4｜周四 12-10｜事件总线核心（100min）

- **主块 70min**
  1. 新建 `Scripts/FrameWork/EventBus/EventBus.cs`：静态类，泛型 `Subscribe<T>(Action<T>)` / `Unsubscribe<T>(Action<T>)` / `Publish<T>(T)`，底层 `Dictionary<Type, Delegate>`。
  2. 新建 `EventDefine.cs`：先定义本周要用的两个事件（移动输入、攻击输入）。
- **已知坑（提前避）**
  - 注销必须传"同一个委托实例"，`Unsubscribe(new Action(...))` 删不掉 → 订阅时就把委托存成字段。
  - `Publish` 遍历时若有订阅者注销会抛异常 → 先拷贝到临时列表再遍历。
- **收尾 30min**：写一个一次性冒烟测试脚本，跑通"订阅 → 发布收到日志 → 注销 → 再发布不触发"。
- **完成判定**：三行日志顺序正确，注销后无响应。周计划任务2第①项凭证拿到。
- **commit**：`feat(eventbus): 事件总线核心接口与冒烟验证`

### Day5｜周五 12-11｜玩家输入解耦 + 周快照（100min）

- **主块 60min**
  1. 新建 `PlayerInputReader`：只干一件事——采 `Input.GetAxisRaw`/鼠标，`Publish` 事件。
  2. `PlayerController` 里删掉 `GatherInput()` 的采集逻辑，改成 `OnEnable` 订阅、`OnDisable` 注销，`MoveInput` 从事件回调里取。
  3. 回场景验证：移动、攻击、受击三状态仍正常（尤其攻击冷却的时机判断，别丢）。
- **收尾 40min**
  1. 笔记：`Docs/Notes/EventBus/事件总线设计思路与解耦踩坑.md`（为什么用泛型而不是字符串事件名、注销漏掉的后果、解耦前后 PlayerController 职责变化）。
  2. 填周快照（周计划第四部分模板）+ 过一遍第五部分复盘五问。
  3. `git add -A` + 提交，确认 `Docs` 下凭证齐全。
- **完成判定**：PlayerController 里再没有 `Input.` 字样（除注释）；周计划任务2第②③项凭证拿到。
- **commit**：`feat(eventbus): 玩家输入采集解耦，PlayerController 改为事件驱动`

## 三、弹性位（只在高优当天做完、且状态不差时启用）

- 玩家移动边界限制（`Mathf.Clamp` 卡相机可视区）+ 简短测试记录 → 放 Day2 或 Day4 尾巴，20min 内能闭环。
- 怪物 Prefab 目录分层 + 出生点规范化 → 若 Day2 顺，直接把 `Prefabs/Monsters/` 分好。

## 四、熔断与顺延规则

1. 某天没做完：整块顺延到次日弹性位，**不加班补时长、不把两天任务压进一天**。
2. 连续 2 天无有效产出块：启动"基线待机 3 天"，只保留 Demo 最小维护，不追三凭证，不计滞后。
3. 任一模块超出预估 40min 仍未跑通：立刻停手，只记录卡点，第二天换个切入点，不允许死磕。
4. 本周禁区不变：Java 后端、算法刷题、UGUI/Animator/刚体物理深度、Shader/小地图/ScriptableObject、Addressable、教材通读、教招备考，一律不碰。

## 五、周末凭证自查（12-11 晚对一遍）

- [ ] 对象池：怪物 Prefab + IPoolable 复位 + 三类对象复用验证截图
- [ ] 对象池：`对象池对比数据.md` 表格填满 + Profiler 截图 ≥2 张
- [ ] 对象池：`对象池落地踩坑与优化思路.md`（含两处"不懂"的结论）
- [ ] 事件总线：`EventBus.cs` + `EventDefine.cs` + 冒烟测试三行日志
- [ ] 输入解耦：`PlayerInputReader` + PlayerController 无 `Input.` 调用
- [ ] 笔记：事件总线设计思路与解耦踩坑
- [ ] 有效产出天数 ≥3，主线时长记录已写进 `每日打卡记录.md`
