using TMPro;
using UnityEngine;
using UnityEngine.AI;

public class ItemOBJ : MonoBehaviour
{
    public ItemSO item;
    public int amount = 1;
    public TextMeshProUGUI amountText;
    public int IDs;
    private Rigidbody rb;
    [Header("BaseDamage")]
    public float baseATK;
    [Header("EffectItem")]
    public bool isNormal;
    public bool isSlow;
    public float slowDuration;
    public float slowFactor;
    public bool isChainDamage;
    public bool isDotDamage;
    public float dotDuration;
    public float dotDamage;
    public bool isParalysis;
    public float paralysisDuration;
    [Header("RaduiusAllItemEffect")]
    public float effectRadius;

    [Header("Item Spawn Settings")]
    public bool isItemspawn; // ตรวจสอบว่าเป็นไอเท็มที่เกิดบนพื้นหรือไม่


    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            //Debug.Log("No have Rigidbody " + gameObject.name);
        }

        // กำหนด tag อัตโนมัติถ้าเป็นไอเท็มที่เกิดบนพื้น
        if (isItemspawn)
        {
            gameObject.tag = "Itemspawn";
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            
            Destroy(gameObject);
        }
        else if (other.CompareTag("Enemy"))
        {
            if (isItemspawn == true)
            {
                return;
            } 
            if (!isItemspawn)
            {
                
                Destroy(gameObject);
            }
        }
        else if (other.CompareTag("ground"))
        {
            HandleGroundCollision();
        }
        else // เมื่อชนกับสิ่งอื่นที่ไม่ใช่ Player หรือ Enemy
        {
            //HandleOtherCollision();
        }
    }

    public void SetAmount(int newAmount)
    {
        amount = newAmount;
        amountText.text = amount.ToString();
    }
    public void RandomAmount()
    {
        amount = Random.Range(1, item.maxStack + 1);
        amountText.text = amount.ToString();
    }

    
    private void HandleGroundCollision()
    {
        isItemspawn = true;
        // เด้งขึ้นสูง 1 หน่วยจากพื้น
        transform.position += Vector3.up * 1f;

        // ปิด Rigidbody เพื่อหยุดการเคลื่อนที่
        if (rb != null)
        {
            rb.isKinematic = true; // หยุดการคำนวณฟิสิกส์
            rb.linearVelocity = Vector3.zero; // ลบความเร็ว
            rb.angularVelocity = Vector3.zero; // ลบความเร็วการหมุน
        }
        //Debug.Log("Hit ground - Stopped movement");
    }
    private void HandleOtherCollision()
    {
        isItemspawn = true;
        // เคลื่อนที่แนวดิ่ง
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero; // ลบความเร็ว
            rb.angularVelocity = Vector3.zero; // ลบความเร็วการหมุน
        }

        Debug.Log("Hit ground - Stopped movement");
    }
  
}
