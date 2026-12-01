using System.Collections.Generic;
using UnityEngine;

public class ObjectPool
{
    private readonly Queue<GameObject> _idleQue = new();
    private GameObject _prefab;
    private readonly Transform _parent;
    private int _totalCount;
    private readonly HashSet<GameObject> _activeSet = new();

    public ObjectPool(GameObject prefab, Transform parent)
    {
        _prefab = prefab;
        _parent = parent;
    }

    public GameObject Spawn()
    {
        GameObject obj;
        if(_idleQue.Count > 0)
        {
            obj = _idleQue.Dequeue();
        }
        else
        {
            obj = Object.Instantiate(_prefab,_parent);
            _totalCount++;
        }

        obj.SetActive(true);
        _activeSet.Add(obj);
        return obj;
    }

    public void Recycle(GameObject obj)
    {
        if (!_activeSet.Contains(obj))
        {
            Debug.LogWarning($"对象{obj}已回收/不属于对象池");
            return;
        }

        _activeSet.Remove(obj);
        obj.SetActive(false);
        _idleQue.Enqueue(obj);

    }

    public void Clear()
    {
        foreach(var obj in _activeSet)
        {
            Object.Destroy(obj);
        }
        _activeSet.Clear();

        foreach(var obj in _idleQue)
        {
            Object.Destroy(obj);
        }
        _idleQue.Clear();

        _totalCount = 0;
    }
}






















