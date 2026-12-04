using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour, IPoolable
{
    [Header("运行时参数")]
    public float speed = 12f;
    public float lifeTime = 5f;

    public Rigidbody2D Rb { get; private set; }

    private float _lifeTimer;
    private bool _fromPool;

    private void Awake()
    {
        Rb = GetComponent<Rigidbody2D>();
        Rb.gravityScale = 0f;
        Rb.freezeRotation = true;
    }

    // 发射子弹，方向+速度
    public void Launch(Vector2 direction)
    {
        Rb.velocity = direction.normalized*speed;
    }

    public void OnSpawn()
    {
        _fromPool = true;
        _lifeTimer = lifeTime;
    }

    public void OnRecycle()
    {
        // 不停速度的话，这个对象躺在池里还带着旧速度
        Rb.velocity = Vector2.zero;
        _lifeTimer = 0f;
    }

    private void Update()
    {
        if (!_fromPool)
        {
            return;
        }

        _lifeTimer -= Time.deltaTime;
        if(_lifeTimer <= 0f)
        {
            PoolManager.Instance.Recycle(gameObject);
        }
    }
}
