using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Small GameObject pool used for provider-driven remote avatar reuse.</summary>
public sealed class Phase01ObjectPool : MonoBehaviour
{
    private readonly Dictionary<string, Queue<GameObject>> available = new Dictionary<string, Queue<GameObject>>();
    private readonly Dictionary<GameObject, string> objectKeys = new Dictionary<GameObject, string>();

    public GameObject Get(string key, Transform parent, Func<GameObject> factory)
    {
        Queue<GameObject> queue;
        if (!available.TryGetValue(key, out queue))
        {
            queue = new Queue<GameObject>();
            available[key] = queue;
        }

        while (queue.Count > 0)
        {
            GameObject pooled = queue.Dequeue();
            if (pooled == null) continue;
            pooled.SetActive(true);
            pooled.transform.SetParent(parent, false);
            objectKeys[pooled] = key;
            return pooled;
        }

        GameObject created = factory == null ? null : factory();
        if (created == null) return null;
        created.transform.SetParent(parent, false);
        objectKeys[created] = key;
        return created;
    }

    public void Release(GameObject instance)
    {
        if (instance == null) return;
        string key;
        if (!objectKeys.TryGetValue(instance, out key))
        {
            Destroy(instance);
            return;
        }

        instance.SetActive(false);
        instance.transform.SetParent(transform, false);
        Queue<GameObject> queue;
        if (!available.TryGetValue(key, out queue))
        {
            queue = new Queue<GameObject>();
            available[key] = queue;
        }
        queue.Enqueue(instance);
    }
}
