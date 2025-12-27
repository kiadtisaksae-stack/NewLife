using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public class Player : Character
{
    [Header("Hand setting")]
    public Transform WeapownTranfrom;
    public Transform shieldTranfrom;
    Vector3 _inputDirection;
    bool _isAttacking = false;
    bool _isInteract = false;
    private InputSystem_Actions input;
    public PlayerSO playerData;
    public InventoryCanvas iventory;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
        animator = GetComponent<Animator>();
        iventory = FindFirstObjectByType<InventoryCanvas>();

    }
    public override void SetUP()
    {
        base.SetUP();
        Damage = playerData.Damage;
        Deffent = playerData.Deffent;
        maxHealth = playerData.maxHealth;
        health = maxHealth;
    }
    public void OnEnable()
    {
        input = new InputSystem_Actions();
        input.Player.Enable();
        input.Player.CursorToggle.performed += _ =>
        {
            if (Cursor.lockState == CursorLockMode.Locked)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        };
        input.Player.Attack.performed += _ => _isAttacking = true;
        input.Player.Interact.performed += _ => _isInteract = true;
    }

    public void FixedUpdate()
    {
      
        Attack(_isAttacking);
        Interact(_isInteract);
    }
    public void Update()
    {
        HandleInput();
    }
    
    private void HandleInput()
    {
        
        //if (Input.GetMouseButtonDown(0)) {
        //    _isAttacking = true;
        //}
        //if (Input.GetKeyDown(KeyCode.E))
        //{
        //    _isInteract = true;
        //}

    }
    public void Attack(bool isAttacking) {
        if (isAttacking) {
            animator.SetTrigger("Attack");
            var e = InFront as Idestoryable;
            if (e != null)
            {
                e.TakeDamage(Damage);
                Debug.Log($"{gameObject.name} attacks for {Damage} damage.");
            }
            _isAttacking = false;
        }
    }
    private void Interact(bool interactable)
    {
        if (interactable)
        {
            IInteractable e = InFront as IInteractable;
            if (e != null) {
                e.Interact(this);
            }
            _isInteract = false;

        }
    }
    public void EquipWeapon(ItemSO item)
    {
        // 🔥 ถ้ามีของอยู่ในมือ ให้ลบทิ้งก่อน
        if (WeapownTranfrom.childCount > 0)
        {
            for (int i = WeapownTranfrom.childCount - 1; i >= 0; i--)
            {
                Destroy(WeapownTranfrom.GetChild(i).gameObject);
            }
        }

        // ❌ ไม่มี item หรือเป็น Empty
        if (item == null || iventory == null || item == iventory.Empty_Item)
            return;

        // ❌ ไม่มี prefab
        if (item._MeshPrefab == null)
            return;

        // ✅ ใส่อาวุธใหม่
        Instantiate(item._MeshPrefab, WeapownTranfrom);
    }
    public void UpdateEquipmentStats()
    {
      
        int equipmentDamage = 0;
        int equipmentDefence = 0;

        // ✅ คำนวณค่าจาก Equipment ที่สวมใส่
        equipmentDamage += GetSlotDamage(iventory.headSlot);
        equipmentDefence += GetSlotDefence(iventory.headSlot);

        equipmentDamage += GetSlotDamage(iventory.bodySlot);
        equipmentDefence += GetSlotDefence(iventory.bodySlot);

        equipmentDamage += GetSlotDamage(iventory.legSlot);
        equipmentDefence += GetSlotDefence(iventory.legSlot);

        equipmentDamage += GetSlotDamage(iventory.rightHandSlots);
        equipmentDefence += GetSlotDefence(iventory.rightHandSlots);

        equipmentDamage += GetSlotDamage(iventory.leftHandSlots);
        equipmentDefence += GetSlotDefence(iventory.leftHandSlots);

        UpdateStatus(playerData.Damage + equipmentDamage, playerData.Deffent + equipmentDefence);
        //GameManager.Instance.UpdateStatus(Damage, Defence);
    }

    private int GetSlotDamage(InventorySlot slot)
    {
        return (slot != null && slot.item != iventory.Empty_Item) ? slot.item.Damage : 0;
    }

    private int GetSlotDefence(InventorySlot slot)
    {
        return (slot != null && slot.item != iventory.Empty_Item) ? slot.item.Deffent : 0;
    }
    public void UpdateStatus(int damage, int defence)
    {
        Damage = damage;
        Deffent = defence;
    }
    //à¾ÔèÁàµÔÁ¿Ñ§¡ìªÑ¹¡ÒÃÃÑ¡ÉÒáÅÐÃÑº¤ÇÒÁàÊÕÂËÒÂ


}
