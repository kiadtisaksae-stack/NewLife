using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryCanvas : MonoBehaviour
{

    [Header("Quick Slots")]
    public int quickSlotAmount = 3;
    public QuickSlot[] quickSlots;

    public HeadSlot headSlot; // **เปลี่ยนเป็น HeadSlot**


    public RigthHand rightHandSlots; // **เปลี่ยนเป็น RightHandSlot**


    public LeftHand leftHandSlots; // **เปลี่ยนเป็น LeftHandSlot**


    public BodySlot bodySlot; // **เปลี่ยนเป็น BodySlot**

    public LegSlot legSlot; // **เปลี่ยนเป็น LegSlot**


    [Header("Inventory")]
    public ItemSO Empty_Item;
    public Transform slotPrefab;
    public Transform slotPanel;
    public Transform inventoryPanel;
    protected GridLayoutGroup gridLayoutGroup;
    
    [Space(5)]
    public int slotAmount = 16;
    public InventorySlot[] inventorySlot;
    [Header("Mini Canvas")]
    public RectTransform miniCanvas;
    public int carftInt;
    [Header("SaveData System")]
    [SerializeField] protected InventorySlot rigthClickSlot;
    private InputSystem_Actions input;
    private Player player;

    // Start is called before the first frame update
    void Start()
    {
        player = FindFirstObjectByType<Player>();
        gridLayoutGroup = slotPanel.GetComponent<GridLayoutGroup>();
        CreateInventorylot();

    }
    public void OnEnable()
    {
        input = new InputSystem_Actions();
        input.Inventory.Enable();
        input.Inventory.FillQuickSlot.performed += _ => FillAllQuickSlotsWithSwap();
        input.Inventory.OpenAndClose.performed += _ =>
        {
            
            
            InventoryToggle();
        };

    }
    public void InventoryToggle()
    {
        inventoryPanel.gameObject.SetActive(!inventoryPanel.gameObject.activeSelf);
        if (inventoryPanel.gameObject.activeInHierarchy)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

    }
    
    public void FillAllQuickSlotsWithSwap()
    {
        // สร้างลิสต์เก็บช่อง Inventory ที่มีไอเท็ม (ไม่รวมช่องว่าง)
        List<InventorySlot> nonEmptyInventorySlots = new List<InventorySlot>();
        foreach (InventorySlot slot in inventorySlot)
        {
            if (slot.item != Empty_Item)
            {
                nonEmptyInventorySlots.Add(slot);
            }
        }

        int inventoryIndex = 0;
        
        // วนลูปทุกช่อง QuickSlot
        for (int i = 0; i < quickSlots.Length; i++)
        {
            // ถ้า QuickSlot ว่างและยังมีไอเท็มใน Inventory
            if (quickSlots[i].item == Empty_Item && inventoryIndex < nonEmptyInventorySlots.Count)
            {
                // สลับไอเท็มระหว่าง QuickSlot กับ Inventory
                quickSlots[i].SwapSlot(nonEmptyInventorySlots[inventoryIndex]);
                inventoryIndex++;
            }
        }
    }



    #region Slot Creation Methods

  
    
    public virtual void CreateInventorylot()
    {
        inventorySlot = new InventorySlot[slotAmount];
        for (int i = 0; i < slotAmount; i++)
        {
            Transform slot = Instantiate(slotPrefab, slotPanel);// gเสก slot ออกมาใน panel
            InventorySlot inveSlot = slot.GetComponent<InventorySlot>();

            inventorySlot[i] = inveSlot;
            inveSlot.iventory = this;
            inveSlot.SetThisSlot(Empty_Item, 0);
        }
    }
    #endregion

    #region Inventory Methods Add Use Drop ohter

    public void MakeThisToTopLayer(bool toTop)
    {
        transform.GetComponent<Canvas>().sortingOrder = toTop ? 1 : -1;
    }
    public virtual void AddItem(ItemSO item, int amount)
    {
        // 1. ตรวจสอบ QuickSlot ก่อนว่ามีไอเท็มชนิดเดียวกันอยู่แล้วหรือไม่
        foreach (QuickSlot quickSlot in quickSlots)
        {
            if (quickSlot.item == item && quickSlot.stack < item.maxStack)
            {
                int spaceLeft = item.maxStack - quickSlot.stack;
                int amountToAdd = Mathf.Min(spaceLeft, amount);
                
                quickSlot.MergeThisSlot(item, amountToAdd);
                amount -= amountToAdd;
                
                if (amount <= 0) return; // เพิ่มครบแล้วออกจากฟังก์ชัน
            }
        }
        
        // 2. ถ้ายังเหลือ amount ให้หาช่อง QuickSlot ว่าง
        QuickSlot emptyQuickSlot = GetEmptyQuickSlot();
        if (emptyQuickSlot != null && amount > 0)
        {
            emptyQuickSlot.MergeThisSlot(item, amount);
            return;
        }

        // 3. ถ้าไม่มี QuickSlot ว่าง หรือไอเท็มไม่สามารถใส่ QuickSlot ได้
        InventorySlot slot = IsEmptySlotLeft(item);
        if (slot == null)
        {
            DropItem(item, amount);
            return;
        }
        slot.MergeThisSlot(item, amount);
    }
    public QuickSlot GetEmptyQuickSlot()
    {
        foreach (QuickSlot slot in quickSlots)
        {
            if (slot.item == Empty_Item)
                return slot;
        }
        return null;
    }



    

    public void DropItem(ItemSO item, int amount)
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogError("No GameObject with tag 'Player' found!");
            return;
        }

        if (item.itemSpawnPrefab == null)
        {
            Debug.LogError("No prefab in " + item.name);
            return;
        }

        // =========================
        // ตำแหน่งด้านหน้า Player
        // =========================
        float dropDistance = 1.5f;   // ระยะห่างหน้าตัว
        float heightOffset = 0.5f;   // ยกขึ้นกันจมพื้น

        Vector3 spawnPos =
            player.transform.position +
            player.transform.forward * dropDistance +
            Vector3.up * heightOffset;

        GameObject drop = Instantiate(
            item.itemSpawnPrefab,
            spawnPos,
            Quaternion.identity
        );

        // ส่งจำนวนไอเท็ม
        Item worldItem = drop.GetComponent<Item>();
        if (worldItem != null)
        {
            worldItem.SetAmount(amount);
        }


    }
    public void UseItem()//onclik ฟังชั้น
    {
        if (rigthClickSlot != null && rigthClickSlot.item != Empty_Item)
        {
            rigthClickSlot.UseItem();
            OnFinishMini();
        }
    }
    public void DropItem()//onclik ฟังชั้น
    {
        if (rigthClickSlot != null && rigthClickSlot.item != Empty_Item)
        {
            DropItem(rigthClickSlot.item, rigthClickSlot.stack);
            rigthClickSlot.SetThisSlot(Empty_Item, 0);
            OnFinishMini();
        }
    }
    public void DestroyItem()
    {
        if (rigthClickSlot != null)
        {
            rigthClickSlot.SetThisSlot(Empty_Item, 0);
            OnFinishMini();
        }
    }

    public void RemoveItem(InventorySlot slot)
    {
        slot.SetThisSlot(Empty_Item, 0);
    }


    public void SortItem(bool Ascending = true)
    {

    }

    public InventorySlot IsEmptySlotLeft(ItemSO itemChecker = null, InventorySlot itemslot = null)
    {
        if (inventorySlot == null) return null; // ป้องกันข้อผิดพลาด

        InventorySlot firstEmptySlot = null;
        foreach (InventorySlot slot in inventorySlot)
        {
            if (slot == itemslot)
                continue;
            if (slot.item == itemChecker && slot.stack < slot.item.maxStack)
            {
                return slot;
            }
            else if (slot.item == Empty_Item && firstEmptySlot == null)
            {
                firstEmptySlot = slot;
            }
        }
        return firstEmptySlot;
    }

    public void SetLayoutControlChiad(bool isControlled)
    {
        gridLayoutGroup.enabled = isControlled;
    }
    #endregion
    #region

    public void SetRightClickSlot(InventorySlot slot)
    {
        rigthClickSlot = slot;
    }
    public void OpenMini(Vector2 clickPosition)
    {
        miniCanvas.position = clickPosition;
        miniCanvas.gameObject.SetActive(true);
    }
    public void OnFinishMini()
    {
        rigthClickSlot = null;
        miniCanvas.gameObject.SetActive(false);
    }

    #endregion
    public void RefreshEquipMent()
    {
        if (player == null) player = FindFirstObjectByType<Player>();

        // --- จัดการมือขวา (Right Hand Slots) ---
        if (rightHandSlots != null)
        {
            // ส่งไอเทมจากช่องขวาไปให้ Player (ส่ง WeapownTranfrom เข้าไปด้วยถ้าต้องการแยกฟังก์ชัน)
            player.EquipRightHand(rightHandSlots.item);
        }

        // --- จัดการมือซ้าย (Left Hand Slots) ---
        if (leftHandSlots != null)
        {
            // ส่งไอเทมจากช่องซ้ายไปให้ Player
            player.EquipLeftHand(leftHandSlots.item);
        }

        // อัปเดตค่าพลังตัวละครด้วย (ถ้ามี)
        player.UpdateEquipmentStats();
    }


}
    
