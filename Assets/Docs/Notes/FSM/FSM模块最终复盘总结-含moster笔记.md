1. 问：这里有一定的性能开销，我的思路：用距离决定要不要给Target赋值，我现接着学，后面再改。

```
if (Target == null) 
{            
	GameObject player = GameObject.FindGameObjectWithTag("Player");           
	if (player != null)  Target = player.transform;        
}
```



####  **`GameObject.FindGameObjectWithTag("Player")` 是全局查找**，会在**整个场景所有激活的 GameObject**里搜索标签为 `Player` 的物体。

------

和另外两个容易混淆的对比

1. ```
   FindGameObjectWithTag("Player")
   ```

   - 范围：**整个场景**，只找**激活**的对象，找到第一个就返回
   - 找不到返回 `null`
   - 性能：开销比较大，**不要放在 Update 里频繁调用**

2. ```
   GameObject.Find("Player")
   ```

    按名字查找

   - 也是全局查找，比 tag 查找更慢，支持层级路径查找
   - 同样只找激活物体

3. ```
   transform.Find("xxx")
   ```

   - ❗这个**不是全局**！只在**自己的子物体**里查找，支持找未激活子物体（但是不能递归找更深？纠正：`transform.Find` 只能直接子级，不会递归遍历孙子）
   - 性能远好于上面两个



transform.position   这是个3维向量，想用得转成2维，（vector2）



void OnDrawGizmosSelected() ，Unity 官方自带的消息回调函数**（Awake/Start/Update）**，是 Editor 调试专用回调。























































































































































