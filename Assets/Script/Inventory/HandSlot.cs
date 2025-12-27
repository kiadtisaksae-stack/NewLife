using UnityEngine;
using UnityEngine.EventSystems;

public class HandSlot : InventorySlot
{
    public PlayerController playerController;
    public float throwForce = 15f;
    public float spawnOffset = 0.5f;

    protected override void Start()
    {
        base.Start(); // เรียก Start() ของคลาสแม่
        playerController = FindObjectOfType<PlayerController>();
        
        // ตรวจสอบการอ้างอิงที่จำเป็น
        if (draggable == null)
        {
            draggable = GetComponent<RectTransform>();
            Debug.LogWarning("Draggable not set, using GetComponent as fallback");
        }
    }
    void Update()
    {
        // ตรวจสอบการกดปุ่ม Fire (คลิกซ้ายในเกม)
        if (Input.GetButtonDown("Fire1") && item != iventory.Empty_Item)
        {
            ThrowItem();
        }
        if (Input.GetButtonDown("Fire3"))
        {
            iventory.FillAllQuickSlotsWithSwap();
        }
    }

    public override void OnBeginDrag(PointerEventData eventData)
    {
        // ตรวจสอบการอ้างอิงก่อนใช้งาน
        if (canvasGroup == null || draggable == null || iventory == null)
        {
            Debug.LogError("Essential references missing in HandSlot!");
            return;
        }

        base.OnBeginDrag(eventData); // เรียกเมธอดของคลาสแม่
    }

    public override void OnDrag(PointerEventData eventData)
    {
        if (canvas == null || draggable == null) return;
        base.OnDrag(eventData);
    }

    public override void OnEndDrag(PointerEventData eventData)
    {
        if (canvasGroup == null || draggable == null) return;
        base.OnEndDrag(eventData);
    }

    public void ThrowItem()
    {
        //if (item == iventory.Empty_Item || item.gamePrefab == null || playerController == null)
        //    return;

        //Vector3 spawnPosition = playerController.holdArea.position + 
        //                       playerController.holdArea.forward * spawnOffset;

        //GameObject thrownItem = Instantiate(
        //    item.gamePrefab,
        //    spawnPosition,
        //    playerController.holdArea.rotation
        //);

        //ItemOBJ itemObj = thrownItem.GetComponent<ItemOBJ>();
        //if (itemObj != null) itemObj.SetAmount(1);

        //Rigidbody rb = thrownItem.GetComponent<Rigidbody>();
        //if (rb != null)
        //{
        //    rb.AddForce(playerController.holdArea.forward * throwForce, ForceMode.Impulse);
        //}

        //UseItem();
    }
}
