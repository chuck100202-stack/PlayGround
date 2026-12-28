using System.Collections.Generic;
using UnityEngine;

public class VehiclePool : MonoBehaviour
{
    [SerializeField] private VehicleController[] prefabs;
    [SerializeField] private int initialSizePerPrefab = 4;
    [SerializeField] private float spawnRadius = 150f;
    [SerializeField] private Transform player;

    private readonly Dictionary<VehicleController, Queue<VehicleController>> pool = new();

    private void Awake()
    {
        foreach (var prefab in prefabs)
        {
            var queue = new Queue<VehicleController>();
            pool[prefab] = queue;
            for (int i = 0; i < initialSizePerPrefab; i++)
            {
                var instance = Instantiate(prefab, transform);
                instance.gameObject.SetActive(false);
                queue.Enqueue(instance);
            }
        }
    }

    public VehicleController Spawn(Vector3 position, Quaternion rotation)
    {
        if (prefabs.Length == 0 || player != null && Vector3.Distance(player.position, position) > spawnRadius)
            return null;

        var prefab = prefabs[Random.Range(0, prefabs.Length)];
        var queue = pool[prefab];
        var instance = queue.Count > 0 ? queue.Dequeue() : Instantiate(prefab, transform);
        instance.transform.SetPositionAndRotation(position, rotation);
        instance.gameObject.SetActive(true);
        return instance;
    }

    public void Recycle(VehicleController vehicle)
    {
        vehicle.SetOccupied(false);
        vehicle.gameObject.SetActive(false);
        foreach (var pair in pool)
            if (vehicle.name.StartsWith(pair.Key.name))
            {
                pair.Value.Enqueue(vehicle);
                return;
            }
    }
}
