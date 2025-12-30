using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public class Player : Character
{
    [Header("Hand setting")]
    public Transform WeapownTranfrom;
    public Transform shieldTranfrom;
    public Transform carryTranfrom;
    Vector3 _inputDirection;
    public bool _isAttacking = false;
    public bool _isCombat = false;
    bool _isInteract = false;
    private InputSystem_Actions input;
    public PlayerSO playerData;
    public InventoryCanvas iventory;

    [Header("Combo System")]
    public SOComboData _comboSOData;
    public SOComboData NoneWeapon;
    private string currentAnimation = "";

    private AnimatorOverrideController overrideController;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
        animator = GetComponent<Animator>();
        if (animator.runtimeAnimatorController != null)
        {
            overrideController = new AnimatorOverrideController(animator.runtimeAnimatorController);
            animator.runtimeAnimatorController = overrideController;
        }
        iventory = FindFirstObjectByType<InventoryCanvas>();
        

    }
    public override void SetUP()
    {
        base.SetUP();
        Damage = playerData.Damage;
        Deffent = playerData.Deffent;
        maxHealth = playerData.maxHealth;
        health = maxHealth;
        _comboSOData = NoneWeapon;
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
        input.Player.Attack.performed += _ =>
        {
            if (!_isCombat)
            {
                return;
            }
            _isAttacking = true;
        };
        input.Player.Interact.performed += _ => _isInteract = true;
        input.Player.CarryWeapon.performed += _ =>
        {
            if (iventory == null) return;

            if (animator.IsInTransition(0)) return;

            if (_isCombat)
            {
                _isCombat = false;

                if (_comboSOData != null && _comboSOData.carryWeapon != null)
                    ChangeAnimations(_comboSOData.carryWeapon.name);
                else
                    ChangeAnimations("Idle");

                _comboSOData = NoneWeapon;
            }
            else
            {
                ItemSO weaponToUse = GetWeaponToUse(); 

                if (weaponToUse == null || weaponToUse.comboData == null) return;

                _isCombat = true; 
                _comboSOData = weaponToUse.comboData;

                if (_comboSOData.idleWeapon != null)
                    ChangeAnimations(_comboSOData.idleWeapon.name);
            }

        };
    }

    public void FixedUpdate()
    {
      
        Attack(_isAttacking);
        Interact(_isInteract);
    }
    public void Update()
    {
        
    }
    private ItemSO GetWeaponToUse()
    {
        if (iventory.rightHandSlots.item != iventory.Empty_Item) return iventory.rightHandSlots.item;
        if (iventory.leftHandSlots.item != iventory.Empty_Item && iventory.leftHandSlots.item.type == 8) return iventory.leftHandSlots.item;
        return null;
    }

    public void OnSwitchWeapons(SOComboData sOCombo , int state)
    {
        currentAnimation = sOCombo.comboAnimation[state].name;
    }
    private bool _isInCombo = false;
    private bool canChainCombo = false;
    private bool inputReceived = false;
    private bool isLastCombo = false;
    private int comboStep = 0;

    public void Attack(bool isAttacking) 
    {
        if (isAttacking)
        {
            if (_isInCombo)
            {
                if (canChainCombo)
                {
                    inputReceived = true;
                }
            }
            else
            {
                StartAttack(0);
            }
            _isAttacking = false;
        }
        
    }
    public void DoDamage()
    {
        var e = InFront as Idestoryable;
        if (e != null)
        {
            e.TakeDamage(Damage);
            Debug.Log($"{gameObject.name} attacks for {Damage} damage.");
        }
    }
    public void StartAttack(int comboIndex)
    {
        _isInCombo = true;
        PlayComboAtk(comboIndex);
        DoDamage();

    }
    public void StopAttack()
    {
        ChangeAnimations("Idle");

        _isInCombo = false;
        
        comboStep = 0;
        
    }
    public void ResetAnim()
    {
        StopAttack();
    }
    public void PlayComboAtk(int comboIndex)
    {
        ChangeAnimations(_comboSOData.comboAnimation[comboIndex].name);
        DoDamage();
    }
    private void ChangeAnimations(string animationName, float crossFadeDuration = 0.2f)
    {
        if (currentAnimation != animationName)
        {
            currentAnimation = animationName;
            animator.CrossFade(animationName, crossFadeDuration);
        }
    }
    public void IsComboTimeWindow()
    {
        canChainCombo = true;
    }
    public void EndTimeCombo()
    {
        
        if(canChainCombo)
        {
            if (inputReceived)
            {
                comboStep++;
                PlayComboAtk(comboStep);
                inputReceived = false;
            }
            else
            {
                comboStep = 0;
                _isInCombo = false;
                ChangeAnimations("Idle");
            }
        }
    }
    public void LastCombo()
    {
        isLastCombo = true;
    }
    public void EndCombo()
    {
        if(isLastCombo)
        {
            StopAttack();
            isLastCombo = false;
        }
        else if (!inputReceived)
        {
            StopAttack();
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
    public void EquipRightHand(ItemSO item)
    {
        ClearHand(WeapownTranfrom);

        if (item == null || item == iventory.Empty_Item || item._MeshPrefab == null)
            return;

        Instantiate(item._MeshPrefab, WeapownTranfrom);
    }

    public void EquipLeftHand(ItemSO item)
    {
        // ใช้ shieldTranfrom ตามที่คุณต้องการ
        ClearHand(shieldTranfrom);

        if (item == null || item == iventory.Empty_Item || item._MeshPrefab == null)
            return;

        Instantiate(item._MeshPrefab, shieldTranfrom);
    }

    private void ClearHand(Transform hand)
    {
        if (hand == null) return;
        for (int i = hand.childCount - 1; i >= 0; i--)
        {
            Destroy(hand.GetChild(i).gameObject);
        }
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
   
    

}
