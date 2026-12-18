# 12-14~12-18 每日计划（短期｜常规）

> 版本：12-18 周五 19:40 复核版（Day1~Day3 已执行完毕，本文件只保留对账结论 + 今晚剩余计划）
> 对齐依据：`规划/00_使用说明.md`、`规划/01_进度总账.md`、`规划/02_质检规则.md` + 本周周计划 + 仓库实测状态
> 仓库实测：`git log` 最新 `4ae7bc0 feat(combat)`；工作区有 7 项未提交改动（两个 prefab 的 BoxCollider2D、两篇笔记、EventBus 注释、.gitignore、PlayerAttackState）
> 今晚可用时长：19:40 起约 120min，**21:45 收工**，不熬夜补时长
> 今晚硬性底线：只做「验证 + 质检 + 记账复盘 + 提交」，**不再开新代码、不加新功能**

---

## 一、本周对账（Day1~Day3）

| 日 | 原计划 | 实际结果 | 证据 |
|---|---|---|---|
| Day1 12-15 | 事件总线核心 | ✅ 完成 | `cdaa8f3 feat：事件总线模块`、`FrameWork/EventBus/EventBus.cs`、`EventBusSmokeTest.cs` |
| Day2 12-16 | 输入解耦落地 | ✅ 完成 | `3309de6 feat(eventbus)`、`Player/PlayerInputReader.cs`（12-15 19:18 落盘） |
| Day3 12-17 | 对象池 Profiler 数据化 | ✅ 完成 | `058c142 docs(profiler)`、`Docs/ProfilerData/对象池对比数据.md` + 2 张 Profiler 截图、`对象池落地复盘终版.md` |
| Day3 12-17 | 战斗 FSM 接入（提前开工） | ⚠ 代码闭环、**运行验证未过** | `4ae7bc0 feat(combat)`、`MonsterHitState.cs`、`MonsterController.TakeDamage`、`Notes/Combat/战斗模块受击与攻击判定.md` |

**结论：本周三个高优任务，任务1、任务2 已闭环；任务3 只差「跑通 + 留证」这一步。** 卡点（`Monster.prefab` 缺 Collider2D）今天已补进工作区，但还没进 Play 验证、也没提交。

同时还有两项**质检欠账**必须今晚清：闭卷复述补考（12-17 模拟 35 分，判假闭环）、空白默写未做。

---

## 二、今晚执行计划（12-18 周五）

### Block 1｜19:40–20:15（35min）战斗运行验证 —— 任务3 的最后一环

1. 打开战斗场景，确认 `Monster.prefab`、`Player.prefab` 的 `BoxCollider2D` 已生效（工作区改动，Unity 里看 Inspector 有没有 Collider）。
2. Play，按 `Notes/Combat/战斗模块受击与攻击判定.md` 第六节 4 条跑：
   - F1 生成怪 → 靠近 → 左键攻击 → Console 出「受击，剩余血量 2」
   - 连砍 3 下 → 剩 0 → 怪回池（`Pool_Monster` 下灰色）
   - F4 看统计 active 递减；再 F1 → 新怪满血（第一刀后剩 2 不是 1）
   - 怪进 Attack 状态（Console「怪物：触发攻击」）→ 证明 Chase 冷却 bug 修复生效
3. **留证**：Console 原文（4 条对应日志）粘进笔记「六、验证」下，补一行为「实测记录 12-18 20:0x」；Hierarchy 回池截图存 `Docs/ProfilerData/战斗验证_受击回池.png`。

- **通过判定**：4 条全过 → 战斗模块从 ⚠ 改 ✅（三凭证齐全：代码 `4ae7bc0` + 范围判定跑通 + 笔记）。
- **失败处置**：Console 红字/日志缺失原样抄进笔记，标「卡点：xxx」，**最多再试 40min**，20:20 强制停手转下一块，不死磕。
- **commit**：`fix(combat): 补齐怪物与玩家 Collider2D，受击链路验证通过`

### Block 2｜20:15–20:45（30min）闭卷复述补考

- **闭卷**：空白文件，不看笔记、不看源码、不开 IDE（可以开一个空白 txt）。
- **题号**：11、12、13、14、16、17（重做）+ 口述 18、19。
- **口径**（沿用 12-17 那次）：单选 30 / 简答 24 / 找茬 16 / 手写 15 / 口述 15，满分 100，≥60 视为通过。
- **过了**：下周可启动 UGUI；把分数写进 `01_进度总账.md` 三、质检状态。
- **没过**：如实记「⚠未过」，下周周计划第 1 条高优写「闭卷复述补考 ≤30min」，补考通过前不启动 UGUI、不安排该模块新功能。**不判时间滞后**。

### Block 3｜20:45–21:00（15min）空白默写

- **主抽 `ObjectPool.Recycle`**（`02_质检规则.md` 指定「下次抽」的就是它），空白文件默写 → 与源码 diff。
- **判定**：diff ≤2 处且只是命名/格式 = 通过；≥3 处或关键逻辑缺失 = 当周重写一遍并记进快照。
- 顺带说明一处口径差异：`01_进度总账.md` 写了「ChangeState / Recycle / Publish 三个都 diff」，但 `02_质检规则.md` 规定「每周 1 次、只指定 1 个方法」。**今晚按规则只认 `Recycle`**，另两个当加练，不占时长、不写进质检结论（避免单周质检超 25min 上限）。

### Block 4｜21:00–21:25（25min）记账 + 周五复盘

1. **补记账**（本周要修的老毛病）：
   - 12-16 对象池 Profiler 实测那笔（Hermes 账本 12-16 空档）
   - 今天两笔：战斗验证 xx min、质检（复述+默写）xx min
   - 格式：`Unity主线:xxmin <模块> #三凭证 路径：<...>`
2. **周快照**：读 `D:\Hermes\knowledge-base\self-review\supervision\snapshots\周快照-2026-12-14.md`；没出就先 `python supervision.py week`。
3. **更新 `规划/01_进度总账.md`**（本周唯一一次改写）：
   - 模块台账「战斗」行改 ✅ / 改交付日、补凭证路径
   - 三、质检状态：写复述分数与默写 diff 结果；方法池轮换到 `EventBus.Publish`
   - 四、本周剩余待办逐条勾掉
   - 第五节「下周入参块」按 12-21~12-25 改写（滞后等级、复盘决议、已完成模块池）
4. **填 `Assets/Docs/Plan/周复盘校验.md`**（当前是空文件）：周计划五问 + 质检两问（是否次日复述、默写 diff 结果）。

### Block 5｜21:25–21:40（15min）提交收尾

- 一次性提交工作区 7 项改动（prefab、两篇笔记、EventBus 注释、PlayerAttackState、.gitignore）。
- `Assets/Scripts/Practice.cs` 是空临时文件（只有 using），**删掉或加进 `.gitignore`**，别混进提交。
- 推 GitHub（`README` 里有仓库地址），确认远程有今天这批提交。

---

## 三、今晚禁止清单（继承周计划，一条都不越）

Java 后端、算法刷题、UGUI 全量开发、Animator 深度接入、刚体物理复杂交互、Shader / RenderTexture 小地图 / ScriptableObject、Addressable、教材通读、教招备考。
**今晚尤其禁止**：验证没过就顺手改架构、顺手加特效飘字、顺手重构 EventBus。

---

## 四、时间不够时的取舍顺序

1. 先保 Block 1（验证）——任务3 能不能 ✅ 全看这 35min。
2. 再保 Block 4 的记账与总账更新——**漏记比少做更亏**，这是本周明确要修的毛病。
3. 复述补考与默写合计 ≤45min，超时就停，宁可记「未过 / 未做」也不许拖到 22:30 之后。
4. 牺牲顺序永远是：笔记润色 → 截图 → 提交信息措辞 → 代码/验证。

---

## 五、今晚收尾自查（逐条打勾）

- [ ] 战斗：4 条验证过 + Console 原文与截图进笔记 → 台账改 ✅
- [ ] 闭卷补考分数落地（通过 or 未过都写）
- [ ] 空白默写 `ObjectPool.Recycle` + diff 结论
- [ ] 12-16 补记账 + 12-18 两笔记账
- [ ] `01_进度总账.md` 更新完（含下周入参块）
- [ ] `周复盘校验.md` 填完
- [ ] 工作区干净（`git status` 无残留，`Practice.cs` 已处理）
- [ ] 快照模板四行填完：Unity 主线 xxmin / Java 0 / 刷题 0 / 是否击穿红线＝合规