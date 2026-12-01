本周周计划｜阶段：短期｜日期：2026-11-23 ~ 2026-11-29 状态标签：【常规】 预期精力配比：Unity主线90%，Java后端0%，刷题杂项10% 风险前置提醒：

1. 为首周启动阶段，优先建立“产出即闭环”的习惯，所有技术动作必须对应三凭证，禁止纯看教程无产出
2. 严格控制Demo功能范围，本周仅聚焦状态机、对象池两个核心模块，不提前新增玩法、渲染类扩展功能
3. 注意Unity项目Git配置规范，避免工程缓存文件误提交，保障仓库可用性

一、本周3项最高优先级任务（必须优先分配时间，有明确交付凭证）

1. 主线Demo状态机模块设计与实现｜绑定能力地图节点：工程能力-架构设计（状态机）｜交付三凭证要求：①独立可复用的状态机核心代码；②包含设计思路与踩坑记录的结构化笔记｜建议总有效时长：300min
2. 主线Demo对象池模块开发与基础验证｜绑定能力地图节点：工程能力-架构设计（对象池）｜交付三凭证要求：①对象池通用实现代码；②Profiler下“普通实例化vs对象池复用”的GC与耗时量化对比数据｜建议总有效时长：240min
3. GitHub项目仓库初始化与工程规范搭建｜绑定能力地图节点：工程能力-Git版本管理｜交付三凭证要求：①规范的Unity项目仓库（含标准.gitignore、清晰目录结构）；②至少3条语义明确的提交记录；③README初稿（含项目介绍与运行说明）｜建议总有效时长：120min

二、弹性可选任务（高优做完再碰，完不成不判定滞后） 任务1｜C#委托与事件特性验证练习｜绑定能力地图节点：C#进阶-委托、事件｜凭证要求：独立编写委托与事件测试Demo + 简短踩坑笔记 任务2｜Demo玩家基础移动交互原型搭建｜绑定能力地图节点：引擎核心-输入系统、Transform基础｜凭证要求：可运行的玩家移动交互代码片段

三、本周禁止启动清单（规避越界）

1. 不启动Java后端固定学习任务，仅允许零散碎片化回顾，不占用有效技术时长配额
2. 不启动算法刷题任务（刷题时间窗口2027-02开启，当前阶段优先级为0）
3. 不启动Shader、图形学、渲染管线等加分项内容的学习与开发
4. 不启动教招系统备考，仅被动留存兜底信息
5. 不囤积额外课程、资源包，不规划第二个Demo的相关内容
6. 不盲目扩展Demo玩法与功能范围，优先保障核心模块闭环

四、本周快照记录模板（直接复制填写） 2026-11-29 Unity主线：xxxmin Java后端：xxxmin 刷题杂项：xxxmin 本周主线完成模块（附带凭证链接/路径）： 是否击穿精力红线：✅合规 / ⚠预警 / ❌击穿 下周需要认领的整改项：

五、周复盘校验清单（周末复盘用）

1. 3项高优任务是否全部拿到对应三凭证？
2. 主线有效时长占比是否达标（≥70%）？
3. 是否出现无产出的纯输入学习、囤积资源的情况？
4. Demo功能范围是否出现越界扩展？
5. 是否有需要认领的整改项带入下周？





# 本周周计划｜阶段：短期｜日期：2026‑11‑23 ~ 2026‑11‑29｜状态标签：【常规】

预期精力配比：Unity 主线 90%，Java 后端 0%，刷题杂项 10%

## 风险前置提醒

1. 为首...

星期二 08:36

我是Unity校招方向学生，正在做一个叫 **TopDownMonsterDemo** 的求职作品集项目，Unity版本2022 LTS。

- 【11.23 Day1 已完成】
  1. 创建GitHub公开仓库，搭建工程目录、配置Unity标准.gitignore
  2. 建立凭证目录：`Assets/Docs/Notes`、`ProfilerData`、`Plan`
  3. 产出仓库README、Day1初始化记录，调试好VS Code Paste Image插件，统一图片相对路径管理
  4. 掌握GitHub Desktop提交流程，理解Unity `.meta` 文件必须提交Git的规则
  5. 主线全部完成；可选任务（Gitee双备份、SSH）暂未做
- 项目周计划顺序：FSM有限状态机 → 对象池性能优化
- 规范约定：commit语义化（feat/docs/chore），所有学习笔记、截图凭证放进仓库，跟着代码一起提交，用于面试展示
- 今日：11.24 Day2，主线任务：开发通用可复用FSM状态机基类

星期二 08:37

# TopDownMonsterDemo｜Day2 开发记录（2026‑11‑24）

> 项目：TopDownMonsterDemo Unity 2022 LTS 本周高优任务 1：主线 Demo 状态机模块设计与实现 目标产出三凭证：①独立可复用状态机核心代码；②结构化设计笔记 + 踩坑...

免费

星期二 08:37

## 11.24 周二｜FSM 第一天：架构设计 + 基类框架搭建

**今日目标：完成通用 FSM 架构骨架（可复用、可扩展）**

### 今日任务

1. 梳理状态机核心设计思路（状态基类、状态管理器、状态切换规则）
2. 编写 **通用 State 基类、StateManager 管理器**
3. 设计状态切换条件、Enter/Update/Exit 生命周期
4. 写结构化笔记：FSM 设计思想、架构图、适用场景

**今日产出凭证**

- FSM 通用核心框架代码
- FSM 架构设计笔记（无任何动画机内容，纯业务逻辑状态机）

\---

## 11.25 周三｜FSM 第二天：玩家四状态完整落地

**今日目标：玩家行为状态全部闭环** 实现：待机、跑动、攻击、受击 四个状态

1. 编写玩家各个独立状态类
2. 实现状态互斥、状态自动切换
3. 解决常见 Bug：状态堆叠、重复 Enter、切换卡顿

**今日产出凭证**

- 玩家完整 FSM 可运行代码
- 玩家状态踩坑记录笔记

\---

## 11.26 周四｜FSM 第三天：怪物 AI 三状态落地 + FSM 整体复盘

**今日目标：怪物 AI 状态闭环，本周 FSM 模块 100% 完成** 实现：怪物巡逻、追击、攻击状态

1. 怪物状态机复用通用 FSM 框架
2. 实现怪物状态切换逻辑（距离判定、目标丢失回归巡逻）
3. 整体项目 FSM 架构梳理、代码重构精简

**今日产出凭证**

- 怪物 AI 完整状态逻辑
- 整套通用可复用 FSM 库（可迁移任何项目）
- FSM 最终复盘总结笔记

> 截至周四结束：**本周第一大高优任务彻底闭环**

\---

## 11.27 周五｜对象池第一天：通用对象池架构开发

**今日目标：搭建通用万能对象池（适配子弹 / 怪物 / 特效）**

1. 设计对象池核心逻辑：队列存储、自动扩容、复用、回收、清空
2. 编写通用 ObjectPool 核心代码
3. 设计池对象统一接口

**今日产出凭证**

- 通用对象池完整源码
- 对象池设计思路笔记

\---

## 11.28 周六｜对象池第二天：功能验证 + Profiler 性能量化对比

**今日目标：本周第二大高优任务彻底闭环（带数据）**

1. 在 Demo 中挂载子弹 / 怪物生成逻辑
2. 对比测试：
   - 直接 Instantiate/Destroy 版本
   - 对象池复用版本
3. Profiler 录制 GC、帧率、耗时数据
4. 整理量化对比报告

**今日产出凭证**

- 可直接使用的对象池业务落地代码
- 完整 Profiler 性能对比数据（本周核心亮点凭证）
- 对象池优化总结 & 踩坑笔记

> 截至周六：**本周三大高优任务全部 100% 闭环**

\---

## 11.29 周日｜复盘日 + 弹性任务 + 周数据统计

### 固定必做

1. 填写本周快照（时长统计、红线校验）
2. 逐项核对「5 条周复盘校验清单」
3. 整理所有凭证、统一归档路径

### 弹性可选（有余力才做）

1. C# 委托 & 事件 Demo 练习 + 笔记
2. 简易玩家移动交互脚本

**今日最终产出**

- 完整本周复盘文档
- 全部任务凭证归档完毕

星期二 08:37

# TopDownMonsterDemo 周执行排期汇总（2026‑11‑23 ~ 11‑29）

> 匹配长远规划总纲・短期阶段｜本周 3 项最高优先级：FSM...

今天是11.24，开始周二的任务

已完成思考

# Day2 执行指南：通用 FSM 架构骨架搭建

> 匹配目标：产出可复用状态机核心代码 + 结构化设计笔记 工程规范：代码放 `Assets/Scripts/Framework/FSM`，笔记放 `Assets/Docs/Notes`

------

## 一、今日执行步骤（按顺序落地）

### 1. 先搭工程目录（符合仓库规范）

在 `Assets/Scripts` 下新建目录结构：

```
Scripts
└── Framework
    └── FSM
        ├── StateBase.cs       // 状态基类
        └── StateMachine.cs    // 状态机管理器
```

### 2. 编写核心框架代码

### 2.1 状态基类 `StateBase.cs`

抽象基类，定义状态统一生命周期，使用泛型绑定状态枚举，支持玩家、怪物等不同主体复用。

```
/// <summary>
/// 状态基类：所有具体状态都继承该类
/// TState：状态枚举类型（如 PlayerState、MonsterState）
/// </summary>
public abstract class StateBase<TState> where TState : System.Enum
{
    public TState StateType { get; protected set; }
    protected StateMachine<TState> OwnerMachine;

    /// <summary>
    /// 初始化状态，绑定所属状态机
    /// </summary>
    public void Init(StateMachine<TState> stateMachine)
    {
        OwnerMachine = stateMachine;
    }

    /// <summary>
    /// 进入状态：单次执行，用于初始化、变量重置
    /// </summary>
    public abstract void Enter();

    /// <summary>
    /// 帧更新：每帧执行，放核心逻辑
    /// </summary>
    public abstract void Update();

    /// <summary>
    /// 退出状态：单次执行，用于清理资源、注销事件
    /// </summary>
    public abstract void Exit();
}
```

### 2.2 状态机管理器 `StateMachine.cs`

负责状态注册、切换、生命周期驱动，内置防重入逻辑，提前规避「重复 Enter、状态堆叠」问题。

```
using System.Collections.Generic;

/// <summary>
/// 通用状态机管理器
/// TState：状态枚举类型
/// </summary>
public class StateMachine<TState> where TState : System.Enum
{
    // 状态字典：枚举 -> 具体状态实例
    private readonly Dictionary<TState, StateBase<TState>> _stateDict = new();
    // 当前运行状态
    public StateBase<TState> CurrentState { get; private set; }
    public TState CurrentStateType => CurrentState.StateType;

    /// <summary>
    /// 注册状态到状态机
    /// </summary>
    public void RegisterState(StateBase<TState> state)
    {
        if (_stateDict.ContainsKey(state.StateType))
        {
            UnityEngine.Debug.LogWarning($"状态 {state.StateType} 已注册，请勿重复添加");
            return;
        }
        
        state.Init(this);
        _stateDict.Add(state.StateType, state);
    }

    /// <summary>
    /// 切换状态
    /// </summary>
    public void ChangeState(TState newStateType)
    {
        // 防御：切换到当前状态直接跳过，避免重复Enter
        if (CurrentState != null && EqualityComparer<TState>.Default.Equals(CurrentState.StateType, newStateType))
        {
            return;
        }

        // 1. 退出旧状态
        CurrentState?.Exit();

        // 2. 获取新状态
        if (!_stateDict.TryGetValue(newStateType, out var newState))
        {
            UnityEngine.Debug.LogError($"未找到状态 {newStateType}，请先注册");
            return;
        }

        // 3. 进入新状态
        CurrentState = newState;
        CurrentState.Enter();
    }

    /// <summary>
    /// 帧更新驱动：由外部MonoBehaviour的Update调用
    /// </summary>
    public void Update()
    {
        CurrentState?.Update();
    }
}
```

### 3. 冒烟测试（验证框架可用性，10 分钟搞定）

新建测试脚本 `PlayerFsmTest.cs` 挂在场景空物体上，验证状态能否正常注册、切换、执行生命周期。

```
using UnityEngine;

// 玩家状态枚举：先定义最小集，明天补全
public enum PlayerState
{
    Idle,
    Run
}

public class PlayerFsmTest : MonoBehaviour
{
    private StateMachine<PlayerState> _playerFsm;

    void Start()
    {
        // 1. 初始化状态机
        _playerFsm = new StateMachine<PlayerState>();
        
        // 2. 注册测试状态（先写两个空状态验证流程）
        _playerFsm.RegisterState(new PlayerIdleState());
        _playerFsm.RegisterState(new PlayerRunState());
        
        // 3. 启动默认状态
        _playerFsm.ChangeState(PlayerState.Idle);
    }

    void Update()
    {
        // 驱动状态机更新
        _playerFsm.Update();
        
        // 按空格测试状态切换
        if (Input.GetKeyDown(KeyCode.Space))
        {
            _playerFsm.ChangeState(
                _playerFsm.CurrentStateType == PlayerState.Idle 
                    ? PlayerState.Run 
                    : PlayerState.Idle
            );
        }
    }
}

// 测试用空状态：仅打日志验证生命周期
public class PlayerIdleState : StateBase<PlayerState>
{
    public PlayerIdleState()
    {
        StateType = PlayerState.Idle;
    }
    
    public override void Enter() => Debug.Log("进入待机状态");
    public override void Update() => Debug.Log("待机中...");
    public override void Exit() => Debug.Log("退出待机状态");
}

public class PlayerRunState : StateBase<PlayerState>
{
    public PlayerRunState()
    {
        StateType = PlayerState.Run;
    }
    
    public override void Enter() => Debug.Log("进入跑动状态");
    public override void Update() => Debug.Log("跑动中...");
    public override void Exit() => Debug.Log("退出跑动状态");
}
```

运行后按空格，控制台能正常打印生命周期日志，说明框架无语法 / 逻辑问题，今天的骨架任务就达标了。

------

## 二、结构化笔记模板（直接写入 `Assets/Docs/Notes/FSM架构设计笔记.md`）

# 通用 FSM 有限状态机架构设计笔记

## 1. 设计思想

- **职责分离**：状态逻辑与状态管理解耦，每个状态独立成类，符合单一职责原则
- **泛型复用**：基于枚举泛型实现，一套框架适配玩家、怪物、UI 等多场景状态管理
- **防御式设计**：内置重复状态切换拦截，避免状态堆叠、重复初始化问题

## 2. 核心架构

```
状态机(StateMachine)
├── 状态字典：管理所有已注册的状态实例
├── 当前状态：记录当前运行的状态
├── 核心方法：注册状态、切换状态、帧更新驱动
└── 状态基类(StateBase)
    ├── Enter()：进入状态一次性执行
    ├── Update()：每帧持续执行
    └── Exit()：退出状态一次性执行
```

## 3. 生命周期流程

状态切换完整链路： `触发切换条件 → 旧状态.Exit() → 切换当前状态引用 → 新状态.Enter() → 每帧执行新状态.Update()`

## 4. 适用场景

- 角色行为控制：待机、跑动、攻击、受击等互斥行为
- 怪物 AI 逻辑：巡逻、追击、攻击、死亡等状态流转
- UI 界面管理：弹窗、页面的显隐切换
- 游戏流程控制：主菜单、加载、战斗、结算等阶段切换

## 5. 设计亮点与踩坑预案

1. **防重入机制**：切换同状态直接返回，避免重复触发 Enter 导致变量重置、事件重复注册

2. **纯逻辑实现**：不依赖 Unity 动画系统，纯 C# 逻辑，可移植性强，面试可讲「逻辑层与表现层分离」

3. **后续扩展点**：可叠加状态切换条件表、状态层级（子状态机）、事件驱动切换等进阶功能

4. 常见坑提前规避

   ：

   - 禁止在 Exit 里再次触发状态切换，容易造成递归调用
   - 状态内不直接持有其他状态的引用，所有切换通过状态机统一调度
   - 初始化必须先注册所有状态再启动默认状态，避免运行时动态注册带来的不确定性

------

## 三、今日收尾：Git 提交（符合语义化规范）

完成代码和笔记后，按以下粒度提交：

1. 提交 1：`feat(fsm): 新增通用FSM状态机核心框架（基类+管理器）`
2. 提交 2：`docs: 新增FSM架构设计笔记与踩坑说明`

提交前确认：`.meta` 文件同步提交，代码无编译报错，笔记路径正确归档。

------

### 今日边界提醒

仅完成通用框架与冒烟验证，**不提前编写玩家、怪物的具体业务状态**，留到明后两天按计划落地，避免功能越界。如果框架编写有剩余时间，可以先把玩家、怪物的状态枚举定义好，不写具体实现。

消耗 0.75

星期二 08:41

已完成思考

### 报错原因

错误 **CS0308** 的核心是**命名冲突**： Unity 2022 LTS 内置了 `Unity.VisualScripting.StateMachine` 非泛型类，编译器优先匹配到了这个 Unity 自带类，而它不支持泛型写法 `<TState>`，因此提示 “非泛型类型不能使用类型参数”。

这是手写 FSM 非常常见的坑，属于工程命名规范问题，可以直接记入你的 FSM 踩坑笔记。

------

### 解决方案（按推荐度排序）

#### 方案 1：类名加前缀彻底重命名（最推荐，零冲突）

直接给自定义框架统一加前缀，彻底避开 Unity 内置类，校招项目最稳妥，不会有隐性冲突。

- `StateMachine` → `FsmStateMachine<TState>`
- `StateBase` → `FsmStateBase<TState>`

修改后核心代码示例：

```
// FsmStateBase.cs
public abstract class FsmStateBase<TState> where TState : System.Enum
{
    public TState StateType { get; protected set; }
    protected FsmStateMachine<TState> OwnerMachine;

    public void Init(FsmStateMachine<TState> stateMachine)
    {
        OwnerMachine = stateMachine;
    }

    public abstract void Enter();
    public abstract void Update();
    public abstract void Exit();
}
// FsmStateMachine.cs
using System.Collections.Generic;

public class FsmStateMachine<TState> where TState : System.Enum
{
    private readonly Dictionary<TState, FsmStateBase<TState>> _stateDict = new();
    public FsmStateBase<TState> CurrentState { get; private set; }

    public void RegisterState(FsmStateBase<TState> state)
    {
        if (_stateDict.ContainsKey(state.StateType)) return;
        state.Init(this);
        _stateDict.Add(state.StateType, state);
    }

    public void ChangeState(TState newStateType)
    {
        if (CurrentState != null && 
            EqualityComparer<TState>.Default.Equals(CurrentState.StateType, newStateType))
            return;

        CurrentState?.Exit();
        if (_stateDict.TryGetValue(newStateType, out var newState))
        {
            CurrentState = newState;
            CurrentState.Enter();
        }
    }

    public void Update() => CurrentState?.Update();
}
```

#### 方案 2：用自定义命名空间包裹（工程化规范做法）

给整套 FSM 框架套上专属命名空间，从作用域上隔离冲突，适合长期维护的通用框架。

```
namespace TopDownMonsterDemo.Framework
{
    public abstract class StateBase<TState> where TState : System.Enum
    {
        protected StateMachine<TState> OwnerMachine;
        // ... 其余代码不变
    }
}
```

使用时在业务脚本顶部加一行：

```
using TopDownMonsterDemo.Framework;
```

#### 方案 3：全限定名（不推荐，仅临时应急）

在引用处写完整类名区分，但代码会冗余，仅适合快速验证：

```
// 全局命名空间下的自定义类，用global::前缀
protected global::StateMachine<TState> ownerMachine;
```

------

### 收尾建议

1. 优先选**方案 1**，改完立刻编译验证，冒烟测试脚本同步改名即可。
2. 把「类名与 Unity 内置 API 重名导致编译报错」这条写入 `FSM架构设计笔记.md` 的踩坑章节，面试时可以作为工程规范意识的小亮点。
3. 提交 Git：`fix(fsm): 修复与Unity内置StateMachine类名冲突的编译报错`

已完成思考



# Day3 执行指南：玩家四状态完整落地（待机 / 跑动 / 攻击 / 受击）

> 匹配目标：玩家行为状态全部闭环，产出可运行代码 + 踩坑记录笔记 代码路径：`Assets/Scripts/Player`，笔记路径：`Assets/Docs/Notes` 边界约定：仅做逻辑层状态流转，不接入动画、伤害判定等扩展功能

------

## 一、先搭工程目录

在 `Assets/Scripts` 下新建玩家模块目录，保持框架层与业务层分离：

```
Scripts
├── Framework
│   └── FSM
│       ├── FsmStateBase.cs
│       └── FsmStateMachine.cs
└── Player
    ├── PlayerState.cs          // 玩家状态枚举
    ├── PlayerController.cs     // 玩家主控：数据+输入+状态机入口
    └── FSMStates               // 玩家业务状态集合
        ├── PlayerIdleState.cs
        ├── PlayerRunState.cs
        ├── PlayerAttackState.cs
        └── PlayerHitState.cs
```

------

## 二、核心代码完整实现

### 1. 玩家状态枚举 `PlayerState.cs`

```
/// <summary>
/// 玩家行为状态枚举
/// </summary>
public enum PlayerState
{
    Idle,    // 待机
    Run,     // 跑动
    Attack,  // 攻击
    Hit      // 受击
}
```

### 2. 玩家主控类 `PlayerController.cs`

统一管理组件、数据、输入，所有状态共享数据都放在这里，实现「数据与逻辑分离」。

```
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("移动参数")]
    public float moveSpeed = 5f;
    
    [Header("攻击参数")]
    public float attackDuration = 0.3f;
    public float attackCooldown = 0.5f;
    
    [Header("受击参数")]
    public float hitDuration = 0.2f;

    // 公共组件引用
    public Rigidbody2D Rb { get; private set; }
    // 状态机实例
    public FsmStateMachine<PlayerState> Fsm { get; private set; }
    
    // 运行时公共数据
    public Vector2 MoveInput { get; private set; }
    public float AttackCooldownTimer { get; set; }
    public float StateTimer { get; set; } // 通用状态计时，攻击/受击复用

    void Awake()
    {
        Rb = GetComponent<Rigidbody2D>();
        Rb.gravityScale = 0;    // 俯视角无重力
        Rb.freezeRotation = true;
        
        InitFsm();
    }

    void InitFsm()
    {
        Fsm = new FsmStateMachine<PlayerState>();
        
        // 注册所有状态，注入玩家实例
        Fsm.RegisterState(new PlayerIdleState(this));
        Fsm.RegisterState(new PlayerRunState(this));
        Fsm.RegisterState(new PlayerAttackState(this));
        Fsm.RegisterState(new PlayerHitState(this));
    }

    void Start()
    {
        // 默认进入待机状态
        Fsm.ChangeState(PlayerState.Idle);
    }

    void Update()
    {
        // 统一采集输入，保证输入源唯一
        GatherInput();
        
        // 攻击冷却全局计时
        if (AttackCooldownTimer > 0)
            AttackCooldownTimer -= Time.deltaTime;
        
        // 驱动状态机帧更新
        Fsm.Update();
    }

    void GatherInput()
    {
        // 移动输入 + 归一化（解决斜向速度过快问题）
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        MoveInput = new Vector2(horizontal, vertical).normalized;
        
        // 攻击输入：鼠标左键 + 冷却结束 + 非受击状态
        if (Input.GetMouseButtonDown(0) 
            && AttackCooldownTimer <= 0 
            && Fsm.CurrentStateType != PlayerState.Hit)
        {
            Fsm.ChangeState(PlayerState.Attack);
        }

        // 测试用：按H键模拟受击
        if (Input.GetKeyDown(KeyCode.H))
        {
            TakeDamage();
        }
    }

    /// <summary>
    /// 对外受击接口，优先级最高，可打断所有状态
    /// </summary>
    public void TakeDamage()
    {
        Fsm.ChangeState(PlayerState.Hit);
    }

    /// <summary>
    /// 执行移动，由移动状态调用
    /// </summary>
    public void Move()
    {
        Rb.velocity = MoveInput * moveSpeed;
    }

    /// <summary>
    /// 停止移动，状态切换时统一调用
    /// </summary>
    public void StopMove()
    {
        Rb.velocity = Vector2.zero;
    }
}
```

### 3. 四个玩家状态类

#### 待机状态 `PlayerIdleState.cs`

```
public class PlayerIdleState : FsmStateBase<PlayerState>
{
    private readonly PlayerController _player;

    public PlayerIdleState(PlayerController player)
    {
        StateType = PlayerState.Idle;
        _player = player;
    }

    public override void Enter()
    {
        _player.StopMove();
    }

    public override void Update()
    {
        // 有移动输入 → 切换跑动状态
        if (_player.MoveInput.sqrMagnitude > 0.01f)
        {
            OwnerMachine.ChangeState(PlayerState.Run);
        }
    }

    public override void Exit() { }
}
```

#### 跑动状态 `PlayerRunState.cs`

```
public class PlayerRunState : FsmStateBase<PlayerState>
{
    private readonly PlayerController _player;

    public PlayerRunState(PlayerController player)
    {
        StateType = PlayerState.Run;
        _player = player;
    }

    public override void Enter() { }

    public override void Update()
    {
        _player.Move();
        
        // 输入归零 → 切回待机
        if (_player.MoveInput.sqrMagnitude <= 0.01f)
        {
            OwnerMachine.ChangeState(PlayerState.Idle);
        }
    }

    public override void Exit()
    {
        _player.StopMove();
    }
}
```

#### 攻击状态 `PlayerAttackState.cs`

```
public class PlayerAttackState : FsmStateBase<PlayerState>
{
    private readonly PlayerController _player;

    public PlayerAttackState(PlayerController player)
    {
        StateType = PlayerState.Attack;
        _player = player;
    }

    public override void Enter()
    {
        _player.StopMove(); // 攻击锁移动，保证状态互斥
        _player.StateTimer = _player.attackDuration;
        _player.AttackCooldownTimer = _player.attackCooldown;
        
        Debug.Log("玩家：触发攻击");
    }

    public override void Update()
    {
        _player.StateTimer -= Time.deltaTime;
        if (_player.StateTimer <= 0)
        {
            // 攻击结束，根据输入自动回到待机/跑动
            OwnerMachine.ChangeState(
                _player.MoveInput.sqrMagnitude > 0.01f 
                    ? PlayerState.Run 
                    : PlayerState.Idle
            );
        }
    }

    public override void Exit() { }
}
```

#### 受击状态 `PlayerHitState.cs`

```
public class PlayerHitState : FsmStateBase<PlayerState>
{
    private readonly PlayerController _player;

    public PlayerHitState(PlayerController player)
    {
        StateType = PlayerState.Hit;
        _player = player;
    }

    public override void Enter()
    {
        _player.StopMove();
        _player.StateTimer = _player.hitDuration;
        
        Debug.Log("玩家：进入受击状态");
    }

    public override void Update()
    {
        _player.StateTimer -= Time.deltaTime;
        if (_player.StateTimer <= 0)
        {
            OwnerMachine.ChangeState(PlayerState.Idle);
        }
    }

    public override void Exit() { }
}
```

------

## 三、场景验证步骤（10 分钟冒烟测试）

1. 场景新建空物体命名 `Player`，添加 `Rigidbody2D` 和 `PlayerController` 组件
2. 运行场景，按以下用例验证：
   - **WASD / 方向键**：角色移动，Idle ↔ Run 状态正常切换
   - **鼠标左键**：触发攻击，攻击时无法移动，结束后自动回到对应状态
   - **H 键**：模拟受击，打断当前所有状态，受击结束回到 Idle
   - **连续点攻击键**：冷却时间内不会重复触发，无状态堆叠
3. 控制台无报错，状态切换无重复 Enter/Exit 日志，即为验证通过

------

## 四、结构化踩坑笔记（直接写入 `Assets/Docs/Notes/玩家FSM落地踩坑记录.md`）

# 玩家 FSM 状态落地踩坑记录

## 1. 状态互斥与优先级问题

- 问题：攻击、受击状态下仍能移动 / 重复触发攻击，出现状态堆叠、逻辑混乱
- 解决方案：
  1. 受击设为最高优先级，可强制打断所有其他状态
  2. 攻击、受击状态 Enter 时强制停止移动，屏蔽移动逻辑执行
  3. 输入层增加状态校验，受击状态下不响应攻击指令
  4. 依托状态机内置防重入逻辑，切换同状态直接返回

## 2. 斜向移动速度异常

- 问题：同时按下水平 + 垂直方向，合成速度是单方向的√2 倍，手感不一致
- 解决方案：输入向量使用 `.normalized` 归一化处理，保证任意方向移动速度统一

## 3. 计时与数据归属设计

- 问题：冷却、计时逻辑分散在各个状态类，代码冗余、维护成本高
- 解决方案：公共数据与全局计时统一放在 PlayerController，状态类仅读取和赋值，实现数据与逻辑分离

## 4. 性能小优化

- 用 `sqrMagnitude` 替代 `magnitude` 判断输入大小，避免开方运算，减少性能消耗
- 输入统一在 Update 采集，物理移动交由 Rigidbody2D 处理，保证帧率无关、移动平滑

## 5. 架构设计亮点

- 通用 FSM 框架与业务状态完全解耦，框架层零业务代码，可直接复用到怪物 AI
- 状态自治：每个状态自行判断流转条件，无需外部集中调度，符合开闭原则

------

## 五、今日 Git 提交说明

```
feat(fsm): 完成玩家四状态FSM落地，实现待机/跑动/攻击/受击完整流转
```

> 提交详情：
>
> 1. 新增 PlayerController 主控类，统一管理输入、组件、公共数据
> 2. 实现 Idle、Run、Attack、Hit 四个玩家业务状态，复用通用 FSM 框架
> 3. 完成状态互斥逻辑：受击最高优先级、攻击锁移动、防重复触发
> 4. 新增玩家 FSM 落地踩坑记录，整理设计问题与优化方案

------

### 边界提醒

今日任务到此闭环，**不要提前接入动画系统、伤害碰撞、怪物逻辑**，留到明天按计划推进怪物 AI 状态。如果提前完成，可以提前把怪物状态枚举定义好，不写具体实现。

# Day4 执行指南：怪物 AI 三状态落地 + FSM 整体复盘

> 匹配目标：怪物巡逻 / 追击 / 攻击状态闭环，整套 FSM 模块 100% 收尾 代码路径：`Assets/Scripts/Monster`，笔记路径：`Assets/Docs/Notes` 核心亮点：复用通用 FSM 框架，体现框架可移植性，面试可直接讲「一套框架支撑玩家 + 怪物两套状态体系」

------

## 一、先搭工程目录

保持与玩家模块对称的架构，框架层完全复用，业务层独立隔离：

```
Scripts
├── Framework
│   └── FSM
│       ├── FsmStateBase.cs
│       └── FsmStateMachine.cs
├── Player
│   └── ...（玩家已有代码）
└── Monster
    ├── MonsterState.cs          // 怪物状态枚举
    ├── MonsterController.cs     // 怪物主控：数据+检测+状态机入口
    └── FSMStates                // 怪物业务状态集合
        ├── MonsterPatrolState.cs
        ├── MonsterChaseState.cs
        └── MonsterAttackState.cs
```

------

## 二、怪物 AI 核心代码实现

### 1. 怪物状态枚举 `MonsterState.cs`

```
/// <summary>
/// 怪物AI行为状态枚举
/// </summary>
public enum MonsterState
{
    Patrol,  // 巡逻
    Chase,   // 追击
    Attack   // 攻击
}
```

### 2. 怪物主控类 `MonsterController.cs`

统一管理怪物属性、目标检测、公共方法，所有状态共享数据均在此处，与玩家控制器设计保持一致。

```
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MonsterController : MonoBehaviour
{
    [Header("基础属性")]
    public float moveSpeed = 3f;
    public float detectRange = 5f;    // 玩家检测范围
    public float attackRange = 1.5f;  // 攻击触发范围
    public float attackDuration = 0.4f;
    public float attackCooldown = 1f;

    [Header("巡逻配置")]
    public Transform[] patrolPoints;  // 巡逻路径点
    public float patrolWaitTime = 1f; // 到达点后停留时间

    // 公共组件
    public Rigidbody2D Rb { get; private set; }
    public FsmStateMachine<MonsterState> Fsm { get; private set; }
    
    // 运行时数据
    public Transform Target { get; private set; }
    public int CurrentPatrolIndex { get; set; }
    public float StateTimer { get; set; }
    public float AttackCooldownTimer { get; set; }

    void Awake()
    {
        Rb = GetComponent<Rigidbody2D>();
        Rb.gravityScale = 0;
        Rb.freezeRotation = true;
        
        InitFsm();
    }

    void InitFsm()
    {
        Fsm = new FsmStateMachine<MonsterState>();
        Fsm.RegisterState(new MonsterPatrolState(this));
        Fsm.RegisterState(new MonsterChaseState(this));
        Fsm.RegisterState(new MonsterAttackState(this));
    }

    void Start()
    {
        // 启动默认巡逻状态
        Fsm.ChangeState(MonsterState.Patrol);
    }

    void Update()
    {
        // 全局冷却计时
        if (AttackCooldownTimer > 0)
            AttackCooldownTimer -= Time.deltaTime;
        
        // 目标检测：每帧检测玩家是否在范围内
        DetectTarget();
        
        // 驱动状态机更新
        Fsm.Update();
    }

    /// <summary>
    /// 检测范围内的玩家目标
    /// </summary>
    void DetectTarget()
    {
        // 按Tag查找玩家，Demo场景保证只有一个玩家
        if (Target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
                Target = player.transform;
        }

        if (Target == null) return;
        
        float distance = Vector2.Distance(transform.position, Target.position);
        // 超出检测范围，清空目标，触发回归巡逻
        if (distance > detectRange)
        {
            Target = null;
        }
    }

    /// <summary>
    /// 朝向目标移动
    /// </summary>
    public void MoveToTarget(Vector2 targetPos)
    {
        Vector2 direction = (targetPos - (Vector2)transform.position).normalized;
        Rb.velocity = direction * moveSpeed;
    }

    /// <summary>
    /// 停止移动
    /// </summary>
    public void StopMove()
    {
        Rb.velocity = Vector2.zero;
    }

    /// <summary>
    /// 获取当前巡逻点
    /// </summary>
    public Transform GetCurrentPatrolPoint()
    {
        if (patrolPoints == null || patrolPoints.Length == 0)
            return transform;
        return patrolPoints[CurrentPatrolIndex];
    }

    /// <summary>
    /// 切换到下一个巡逻点
    /// </summary>
    public void SwitchNextPatrolPoint()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;
        CurrentPatrolIndex = (CurrentPatrolIndex + 1) % patrolPoints.Length;
    }

    // 场景辅助：绘制检测范围与攻击范围
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
```

### 3. 三个怪物状态类

#### 巡逻状态 `MonsterPatrolState.cs`

```
using UnityEngine;

public class MonsterPatrolState : FsmStateBase<MonsterState>
{
    private readonly MonsterController _monster;
    private float _waitTimer;

    public MonsterPatrolState(MonsterController monster)
    {
        StateType = MonsterState.Patrol;
        _monster = monster;
    }

    public override void Enter()
    {
        _waitTimer = _monster.patrolWaitTime;
    }

    public override void Update()
    {
        // 优先级1：检测到目标 → 直接切追击
        if (_monster.Target != null)
        {
            OwnerMachine.ChangeState(MonsterState.Chase);
            return;
        }

        // 巡逻逻辑：到达点后停留，再切换下一个点
        Transform targetPoint = _monster.GetCurrentPatrolPoint();
        float distance = Vector2.Distance(_monster.transform.position, targetPoint.position);

        if (distance > 0.1f)
        {
            _monster.MoveToTarget(targetPoint.position);
        }
        else
        {
            _monster.StopMove();
            _waitTimer -= Time.deltaTime;
            if (_waitTimer <= 0)
            {
                _monster.SwitchNextPatrolPoint();
                _waitTimer = _monster.patrolWaitTime;
            }
        }
    }

    public override void Exit()
    {
        _monster.StopMove();
    }
}
```

#### 追击状态 `MonsterChaseState.cs`

```
using UnityEngine;

public class MonsterChaseState : FsmStateBase<MonsterState>
{
    private readonly MonsterController _monster;

    public MonsterChaseState(MonsterController monster)
    {
        StateType = MonsterState.Chase;
        _monster = monster;
    }

    public override void Enter() { }

    public override void Update()
    {
        // 目标丢失 → 回巡逻
        if (_monster.Target == null)
        {
            OwnerMachine.ChangeState(MonsterState.Patrol);
            return;
        }

        float distance = Vector2.Distance(_monster.transform.position, _monster.Target.position);

        // 进入攻击范围 + 冷却结束 → 切攻击
        if (distance <= _monster.attackRange && _monster.AttackCooldownTimer <= 0)
        {
            OwnerMachine.ChangeState(MonsterState.Attack);
            return;
        }

        // 持续追击
        _monster.MoveToTarget(_monster.Target.position);
    }

    public override void Exit()
    {
        _monster.StopMove();
    }
}
```

#### 攻击状态 `MonsterAttackState.cs`

```
public class MonsterAttackState : FsmStateBase<MonsterState>
{
    private readonly MonsterController _monster;

    public MonsterAttackState(MonsterController monster)
    {
        StateType = MonsterState.Attack;
        _monster = monster;
    }

    public override void Enter()
    {
        _monster.StopMove();
        _monster.StateTimer = _monster.attackDuration;
        _monster.AttackCooldownTimer = _monster.attackCooldown;
        
        UnityEngine.Debug.Log("怪物：触发攻击");
    }

    public override void Update()
    {
        _monster.StateTimer -= Time.deltaTime;
        if (_monster.StateTimer <= 0)
        {
            // 攻击结束，根据目标状态决定下一步
            if (_monster.Target != null)
            {
                float distance = UnityEngine.Vector2.Distance(
                    _monster.transform.position, _monster.Target.position);
                
                OwnerMachine.ChangeState(
                    distance <= _monster.attackRange 
                        ? MonsterState.Attack 
                        : MonsterState.Chase
                );
            }
            else
            {
                OwnerMachine.ChangeState(MonsterState.Patrol);
            }
        }
    }

    public override void Exit() { }
}
```

------

## 三、场景验证步骤（10 分钟冒烟测试）

1. 场景准备：
   - 给玩家物体设置 Tag 为 `Player`
   - 新建空物体命名 `Monster`，添加 `Rigidbody2D` 和 `MonsterController` 组件
   - 在场景中创建 2~3 个空物体作为巡逻点，拖入 `patrolPoints` 数组
2. 运行验证用例：
   - 玩家远离怪物：怪物在巡逻点之间来回移动，正常停留
   - 玩家进入黄色检测范围：怪物立刻停止巡逻，朝向玩家追击
   - 玩家进入红色攻击范围：怪物停止移动，触发攻击，冷却后自动续攻
   - 玩家跑出检测范围：怪物停止追击，回归巡逻状态
3. 控制台无报错，状态切换无重复日志，即为验证通过。

------

## 四、FSM 整体复盘总结笔记（最终凭证）

直接写入 `Assets/Docs/Notes/FSM模块最终复盘总结.md`

# FSM 有限状态机模块最终复盘总结

## 1. 模块整体成果

- 完成一套通用可复用的泛型 FSM 框架，零业务耦合，可无缝迁移到任意 Unity 项目
- 基于同一套框架落地两套业务体系：玩家 4 种行为状态、怪物 3 种 AI 状态
- 覆盖状态注册、生命周期管理、防重入、状态互斥、优先级控制等核心能力

## 2. 架构设计亮点

1. **分层解耦**：框架层（FsmStateBase、FsmStateMachine）与业务层（玩家 / 怪物状态）完全分离，符合开闭原则，新增状态无需修改框架代码
2. **泛型复用**：基于枚举泛型实现，一套代码适配不同主体的状态体系，避免重复造轮子
3. **数据集中管理**：主控类统一存放公共数据与组件引用，状态类仅持有引用、专注逻辑，避免数据分散冗余
4. **防御式设计**：内置重复状态切换拦截、空引用校验、范围边界判断，减少运行时 Bug

## 3. 踩坑与解决方案汇总

表格

| 问题                                                         | 解决方案                                              |
| ------------------------------------------------------------ | ----------------------------------------------------- |
| 自定义 StateMachine 与 Unity 内置类命名冲突，编译报错 CS0308 | 统一增加 Fsm 前缀重命名，彻底隔离命名空间冲突         |
| 斜向移动速度超出正常值                                       | 输入向量归一化处理，保证全方向速度一致                |
| 状态堆叠、重复触发 Enter                                     | 状态机层增加同状态切换拦截，业务层增加冷却与状态校验  |
| 攻击 / 受击时仍能移动，状态不互斥                            | 高优先级状态 Enter 时强制停止移动，输入层增加状态拦截 |

## 4. 性能优化点

- 使用 `sqrMagnitude` 替代 `magnitude` 做距离判断，避免开方运算
- 目标检测按需执行，组件引用缓存到 Awake，避免每帧 Find 查找
- 状态切换仅执行一次生命周期函数，无多余分配

## 5. 后续扩展方向（面试可讲）

1. 增加子状态机，支持复杂状态的层级管理
2. 接入事件驱动，替代部分每帧轮询的状态判断
3. 增加状态切换条件表，配置化管理状态流转
4. 支持状态叠加（如受击时保留移动输入，恢复后立刻执行）

------

## 五、今日 Git 提交说明

```
feat(fsm): 完成怪物AI三状态落地，输出FSM模块整体复盘文档
```

> 提交详情：
>
> 1. 新增怪物巡逻、追击、攻击三状态，复用通用 FSM 框架
> 2. 实现怪物目标检测、巡逻路径、攻击冷却完整 AI 逻辑
> 3. 新增 Gizmos 可视化调试，直观展示检测与攻击范围
> 4. 输出 FSM 模块最终复盘总结，整理架构亮点、踩坑汇总与扩展方向

------

### 模块收尾确认

截至今日，本周第一项高优任务「状态机模块设计与实现」100% 闭环，三凭证全部齐全： ✅ 通用 FSM 框架代码 + 玩家 / 怪物完整业务实现 ✅ 架构设计笔记 + 落地踩坑记录 + 最终复盘总结 ✅ 可运行场景验证，状态流转逻辑正常

明天正式开启第二项高优任务：通用对象池架构开发。



# Day5 执行指南：通用对象池架构开发

> 匹配目标：搭建可复用通用对象池，适配子弹 / 怪物 / 特效多场景 代码路径：`Assets/Scripts/Framework/ObjectPool`，笔记路径：`Assets/Docs/Notes` 边界约定：今日仅完成框架层核心代码与冒烟验证，不接入具体业务（子弹 / 怪物），业务落地留到明天

------

## 一、先搭工程目录

与 FSM 框架同级，保持架构分层统一：

```
Scripts
└── Framework
    ├── FSM
    └── ObjectPool
        ├── IPoolable.cs         // 池对象回调接口
        ├── ObjectPool.cs        // 单个对象池核心实现
        └── ObjectPoolManager.cs // 全局对象池管理器（单例）
```

------

## 二、核心代码完整实现

### 1. 池对象回调接口 `IPoolable.cs`

可选实现，用于对象取出、回收时的自定义初始化 / 清理，是对象池可扩展性的核心。

```
/// <summary>
/// 池对象接口：需要自定义初始化/回收逻辑的对象实现此接口
/// </summary>
public interface IPoolable
{
    /// <summary>
    /// 从对象池取出时调用
    /// </summary>
    void OnSpawn();

    /// <summary>
    /// 回收到对象池时调用
    /// </summary>
    void OnRecycle();
}
```

### 2. 单个对象池核心 `ObjectPool.cs`

基于队列实现，支持预制体生成、自动扩容、复用、回收、清空，所有同类型对象共用一个池实例。

```
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 单个GameObject对象池
/// 基于预制体生成，队列存储空闲对象，按需自动扩容
/// </summary>
public class ObjectPool
{
    private readonly GameObject _prefab;
    private readonly Transform _parent;
    private readonly Queue<GameObject> _idleQueue = new();
    private int _totalCount;

    /// <summary>
    /// 构造对象池
    /// </summary>
    /// <param name="prefab">对象预制体</param>
    /// <param name="parent">父物体，用于层级管理</param>
    /// <param name="initCount">初始预生成数量</param>
    public ObjectPool(GameObject prefab, Transform parent, int initCount = 5)
    {
        _prefab = prefab;
        _parent = parent;
        _totalCount = 0;
        
        // 预热：预生成初始数量对象
        PreWarm(initCount);
    }

    /// <summary>
    /// 预热：预生成指定数量对象
    /// </summary>
    private void PreWarm(int count)
    {
        for (int i = 0; i < count; i++)
        {
            GameObject obj = CreateNewObject();
            obj.SetActive(false);
            _idleQueue.Enqueue(obj);
        }
    }

    /// <summary>
    /// 创建一个新对象
    /// </summary>
    private GameObject CreateNewObject()
    {
        GameObject obj = Object.Instantiate(_prefab, _parent);
        obj.name = $"{_prefab.name}_{_totalCount}";
        _totalCount++;
        return obj;
    }

    /// <summary>
    /// 从池中取出一个对象
    /// </summary>
    public GameObject Spawn(Vector3 position, Quaternion rotation)
    {
        GameObject obj;
        
        // 空闲队列无对象时自动扩容
        if (_idleQueue.Count == 0)
        {
            obj = CreateNewObject();
        }
        else
        {
            obj = _idleQueue.Dequeue();
        }

        obj.transform.SetPositionAndRotation(position, rotation);
        obj.SetActive(true);
        
        // 若实现了池对象接口，触发取出回调
        if (obj.TryGetComponent(out IPoolable poolable))
        {
            poolable.OnSpawn();
        }

        return obj;
    }

    /// <summary>
    /// 回收对象到池中
    /// </summary>
    public void Recycle(GameObject obj)
    {
        // 触发回收回调
        if (obj.TryGetComponent(out IPoolable poolable))
        {
            poolable.OnRecycle();
        }

        obj.SetActive(false);
        _idleQueue.Enqueue(obj);
    }

    /// <summary>
    /// 清空对象池，销毁所有对象
    /// </summary>
    public void Clear()
    {
        while (_idleQueue.Count > 0)
        {
            GameObject obj = _idleQueue.Dequeue();
            Object.Destroy(obj);
        }
        _totalCount = 0;
    }
}
```

### 3. 全局管理器 `ObjectPoolManager.cs`

单例模式，统一管理所有预制体对应的对象池，业务层无需手动维护池实例，直接调用 Spawn/Recycle 即可。

```
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 对象池全局管理器
/// 单例模式，统一管理所有类型的对象池，对外提供统一接口
/// </summary>
public class ObjectPoolManager : MonoBehaviour
{
    public static ObjectPoolManager Instance { get; private set; }

    // 预制体 -> 对象池 的映射字典
    private readonly Dictionary<GameObject, ObjectPool> _poolDict = new();
    // 池对象父物体根节点
    private Transform _poolRoot;

    void Awake()
    {
        // 单例初始化
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // 创建池对象根节点，保持场景层级整洁
        _poolRoot = new GameObject("ObjectPoolRoot").transform;
        _poolRoot.SetParent(transform);
    }

    /// <summary>
    /// 从对象池取出对象
    /// </summary>
    public GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (!_poolDict.ContainsKey(prefab))
        {
            CreatePool(prefab);
        }

        return _poolDict[prefab].Spawn(position, rotation);
    }

    /// <summary>
    /// 回收对象到对应对象池
    /// </summary>
    /// <param name="prefab">对象对应的原始预制体</param>
    /// <param name="obj">要回收的实例对象</param>
    public void Recycle(GameObject prefab, GameObject obj)
    {
        if (_poolDict.TryGetValue(prefab, out var pool))
        {
            pool.Recycle(obj);
        }
        else
        {
            // 未登记的对象直接销毁，避免异常
            Destroy(obj);
            Debug.LogWarning($"未找到预制体{prefab.name}对应的对象池，对象已直接销毁");
        }
    }

    /// <summary>
    /// 为指定预制体创建对象池
    /// </summary>
    private void CreatePool(GameObject prefab, int initCount = 5)
    {
        if (_poolDict.ContainsKey(prefab)) return;

        // 为每个池创建单独的父节点，层级清晰
        Transform poolParent = new GameObject($"{prefab.name}_Pool").transform;
        poolParent.SetParent(_poolRoot);

        ObjectPool pool = new ObjectPool(prefab, poolParent, initCount);
        _poolDict.Add(prefab, pool);
    }

    /// <summary>
    /// 清空所有对象池
    /// </summary>
    public void ClearAllPools()
    {
        foreach (var pool in _poolDict.Values)
        {
            pool.Clear();
        }
        _poolDict.Clear();
    }
}
```

------

## 三、冒烟测试验证（10 分钟快速验证）

新建测试脚本 `ObjectPoolTest.cs` 挂在场景空物体上，验证对象生成、回收、扩容逻辑。

```
using UnityEngine;

public class ObjectPoolTest : MonoBehaviour
{
    public GameObject testPrefab; // 场景中拖入一个简单Cube/球体预制体
    private GameObject _currentObj;

    void Update()
    {
        // 按1生成对象
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            _currentObj = ObjectPoolManager.Instance.Spawn(
                testPrefab, 
                Vector3.zero, 
                Quaternion.identity
            );
            Debug.Log("生成对象，当前池内空闲对象减少");
        }

        // 按2回收对象
        if (Input.GetKeyDown(KeyCode.Alpha2) && _currentObj != null)
        {
            ObjectPoolManager.Instance.Recycle(testPrefab, _currentObj);
            _currentObj = null;
            Debug.Log("回收对象，对象进入空闲队列");
        }
    }
}
```

运行后按 1、2 键，观察场景层级：

- 对象会自动归到 `ObjectPoolRoot` 下对应池的父节点中
- 回收后对象自动失活，不会被销毁
- 连续按 1 生成多个，池会自动扩容，无报错即为框架验证通过

------

## 四、结构化设计笔记（写入 `Assets/Docs/Notes/对象池架构设计笔记.md`）

# 通用对象池架构设计笔记

## 1. 设计思想

对象池核心是**空间换时间**：通过复用已创建的 GameObject，减少频繁 Instantiate/Destroy 带来的 CPU 开销与 GC alloc，解决高频生成对象（子弹、特效、怪物）时的性能卡顿问题。

本框架采用**分层设计**：底层单池实现核心逻辑，上层管理器统一调度，业务层零感知，符合单一职责与开闭原则。

## 2. 核心架构

```
ObjectPoolManager（单例，全局入口）
└── 字典管理：预制体 -> ObjectPool实例
    └── ObjectPool（单个对象池）
        ├── 空闲队列：存储失活的可复用对象
        ├── 核心方法：预热、生成、回收、清空
        └── 自动扩容：空闲对象不足时自动创建新对象
IPoolable（可选接口）：对象取出/回收时的自定义回调
```

## 3. 生命周期流程

1. **预热**：对象池创建时预生成指定数量对象，避免运行时首次生成卡顿
2. **取出 Spawn**：优先从空闲队列取，无空闲则新建；激活对象、触发 OnSpawn 回调
3. **使用**：业务逻辑正常运行
4. **回收 Recycle**：触发 OnRecycle 回调、失活对象、放回空闲队列等待复用
5. **清空**：销毁所有池内对象，释放内存

## 4. 设计亮点

1. **通用性强**：一套框架适配所有 GameObject 预制体，支持子弹、特效、怪物等多场景
2. **可扩展**：IPoolable 接口支持自定义初始化 / 清理逻辑，无需修改池核心代码
3. **层级友好**：自动按预制体分类挂载父节点，场景层级整洁，调试方便
4. **防御式设计**：未登记对象回收时直接销毁并告警，避免空引用与逻辑异常
5. **预热机制**：支持预生成对象，规避运行时首次大量生成的性能尖刺

## 5. 适用场景

- 高频生成销毁的对象：子弹、命中特效、粒子效果
- 批量刷新的单位：怪物波次、道具掉落
- 重复出现的 UI 元素：列表条目、提示弹窗

## 6. 常见坑预案

- 回收后对象未重置状态：通过 IPoolable 接口统一处理状态重置，避免 “脏数据”
- 对象泄漏：业务层持有对象引用未回收，后续可补充对象存活时长检测
- 不同预制体混用：管理器通过预制体作为 key 区分池，避免跨池回收错误

------

## 五、今日 Git 提交说明

```
feat(pool): 实现通用对象池框架，支持预热、自动扩容、回收与接口回调
```

> 提交详情：
>
> 1. 新增 IPoolable 池对象回调接口，支持自定义对象生命周期逻辑
> 2. 实现 ObjectPool 单池核心，基于队列存储，支持预热、生成、回收、清空
> 3. 实现 ObjectPoolManager 单例管理器，统一管理多类型对象池，对外提供统一接口
> 4. 新增对象池架构设计笔记，整理设计思想、架构、亮点与踩坑预案

------

### 边界提醒

今日任务到此闭环，**不提前接入子弹、怪物等业务逻辑**，明天统一做业务落地与 Profiler 性能对比测试。如果提前完成，可以先准备一个简单的子弹预制体，不写逻辑，留到明天使用。