using UnityEngine;

public class ComboAnimEvents : InputHandler
{
    public Animator anim;
    private bool canContinue = false; // เช็คว่ามีการคลิกต่อไหม
    protected void Awake()
    {
        base.Awake();
        if (anim == null)
        {
            anim = GetComponent<Animator>();
        }
    }

    void Update()
    {
        
    }
    protected override void OnEnable()
    {
        base.OnEnable();
        //input.Player.Attack.performed += ctx => OnAttackInput();
    }
    protected override void OnDisable()
    {
        base.OnDisable();
        
    }

    // Function นี้จะถูกเรียกจาก Animation Event
    public void CheckComboInput()
    {
        if (canContinue)
        {
            // ถ้าคลิกทัน ให้เล่นต่อ
            anim.speed = 1f;
            canContinue = false; // รีเซ็ตค่าเพื่อรอจุดเช็คถัดไป
        }
        else
        {
            // ถ้าคลิกไม่ทัน ให้กลับไปท่า Idle
            anim.Play("Idle"); // ชื่อ State ของท่า Idle ใน Animator
            anim.speed = 1f; // คืนค่าความเร็ว
        }
    }

    // อาจจะต้องมี Function เสริมเพื่อ "หยุด" หรือ "ชะลอ" ในจุดเช็ค
    // ถ้าอยากให้มันหน่วงแบบหยุดกึกเลย
    public void PauseAnimation()
    {
        if (!canContinue)
        {
            anim.speed = 0f; // หยุดภาพไว้
            // ใช้ Invoke เพื่อให้เวลารอ ถ้าผ่านไป 0.5 วินาทีแล้วไม่คลิก ให้กลับ Idle
            Invoke("ReturnToIdle", 0.5f);
        }
    }

    void ReturnToIdle()
    {
        if (!canContinue)
        {
            anim.speed = 1f;
            anim.Play("Idle");
        }
    }
}
