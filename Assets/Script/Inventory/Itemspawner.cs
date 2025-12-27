using System.Collections.Generic;
using UnityEngine;

public class Itemspawner : MonoBehaviour
{
    public static Itemspawner Instance;
    public List<ItemOBJ> itemObject;
    public float minRadius = 2.0f;
    public float maxRadius = 10.0f;
    public int initialSpawnAmount = 5; // จำนวนไอเท็มที่จะ spawn ตอน Start

    public GameObject[] itemPickerTfArray; // Array ของ GameObject สำหรับตำแหน่งเกิด
    public LayerMask groundLayer; // LayerMask สำหรับพื้นดิน

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        // เรียกฟังก์ชัน SpawnInitialItems เมื่อเกมเริ่ม
        SpawnInitialItems();
    }

    public void SpawnItem(ItemSO item, int amount)
    {
        if (item.itemSpawnPrefab == null)
        {
            Debug.LogError("No prefab in " + item.name + ", Please assign something!!!");
            return;
        }

        if (itemPickerTfArray.Length == 0)
        {
            Debug.LogError("itemPickerTfArray is empty! Please assign at least one GameObject.");
            return;
        }

        // สุ่มเลือกตำแหน่งเกิดจาก Array
        Transform randomSpawnPoint = itemPickerTfArray[Random.Range(0, itemPickerTfArray.Length)].transform;

        Vector2 randPos = Random.insideUnitCircle.normalized * minRadius;
        Vector3 offset = new Vector3(randPos.x, 0, randPos.y + 3);
        GameObject spawnItem =
            Instantiate(item.itemSpawnPrefab, randomSpawnPoint.position + offset, Quaternion.identity);
        spawnItem.GetComponent<ItemOBJ>().SetAmount(amount);
    }

   

    private void SpawnInitialItems()
    {
        if (itemPickerTfArray.Length == 0)
        {
            Debug.LogError("itemPickerTfArray is empty! Please assign at least one GameObject.");
            return;
        }

        if (itemObject.Count == 0)
        {
            Debug.LogError("itemObject List is empty! Please add ItemOBJ objects to the list.");
            return;
        }

        for (int i = 0; i < initialSpawnAmount; i++)
        {
            int ind = Random.Range(0, itemObject.Count);
            float distance = Random.Range(minRadius, maxRadius);
            Vector2 randPos = Random.insideUnitCircle.normalized * distance;
            Vector3 offset = new Vector3(randPos.x, 5, randPos.y);

            // สุ่มเลือกตำแหน่งเกิดจาก Array
            Transform randomSpawnPoint = itemPickerTfArray[Random.Range(0, itemPickerTfArray.Length)].transform;

            ItemOBJ itemobj = Instantiate(itemObject[ind], randomSpawnPoint.position + offset, Quaternion.identity);
            itemobj.RandomAmount();
        }
    }
}
