using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Generic object pool dùng được cho mọi Component (MonoBehaviour).
/// Không phải MonoBehaviour, dùng như 1 class utility bình thường.
/// </summary>
public class ObjectPool<T> where T : Component
{
    private readonly T prefab;
    private readonly Transform parent;
    private readonly Stack<T> pool = new();

    /// <summary>
    /// Tạo pool mới.
    /// </summary>
    /// <param name="prefab">Prefab gốc sẽ được nhân bản</param>
    /// <param name="initialSize">Số lượng object prewarm ban đầu</param>
    /// <param name="parent">Transform cha (có thể null)</param>
    public ObjectPool(T prefab, int initialSize = 0, Transform parent = null)
    {
        this.prefab = prefab;
        this.parent = parent;

        // Prewarm: tạo trước N instance, tắt đi, cho vào pool
        for (int i = 0; i < initialSize; i++)
        {
            T obj = CreateNewInstance();
            obj.gameObject.SetActive(false);
            pool.Push(obj);
        }
    }

    /// <summary>
    /// Lấy 1 instance ra từ pool (hoặc tạo mới nếu hết).
    /// Không set vị trí/rotation – dùng cho UI.
    /// </summary>
    public T Get()
    {
        T obj = pool.Count > 0 ? pool.Pop() : CreateNewInstance();
        obj.gameObject.SetActive(true);
        return obj;
    }

    /// <summary>
    /// Lấy 1 instance và đặt vị trí/rotation – dùng cho world object (đạn, enemy,...).
    /// </summary>
    public T Get(Vector3 position, Quaternion rotation)
    {
        T obj = Get();
        Transform t = obj.transform;
        t.SetPositionAndRotation(position, rotation);
        return obj;
    }

    /// <summary>
    /// Trả object về pool: tắt gameObject và push vào stack.
    /// </summary>
    public void Release(T obj)
    {
        if (obj == null)
            return;

        obj.gameObject.SetActive(false);
        pool.Push(obj);
    }

    private T CreateNewInstance()
    {
        T instance = Object.Instantiate(prefab, parent);
        return instance;
    }
}
