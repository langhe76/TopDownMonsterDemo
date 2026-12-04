using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 特效播放器类
/// </summary>
[RequireComponent(typeof(ParticleSystem))]
public class EffectPlayer : MonoBehaviour, IPoolable
{
    // 一般都需要一个私有字段来接收，如_timer
    [Header("存活时长")]
    public float lifeTime = 0.6f;

    private ParticleSystem _ps;
    private float _timer;

    private void Awake()
    {
        _ps = GetComponent<ParticleSystem>();
    }

    public void OnSpawn()
    {
        // 实际上这里就是在初始化
        _timer = lifeTime;
        _ps.Play();
    }

    public void OnRecycle()
    {
        
        // StopEmittingAndClear：停发射并把已存在的粒子清掉，否则下次复用会看到上一轮的残留
        _ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        // 每次取出都会重置时间，这一行有点没必要
        _timer = 0f;
    }

    private void Update()
    {
        _timer -= Time.deltaTime;
        if (_timer <= 0f)
        {
            PoolManager.Instance.Recycle(gameObject);
        }
    }
}
