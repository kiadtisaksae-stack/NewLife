using UnityEngine;

public class AnimEvents : MonoBehaviour
{

    public Player player;
    void Start()
    {
        player = GetComponentInParent<Player>();
    }
    public void OnResetAnimation()
    {
        player.ResetAnim();
    }
    public void OnCombo() // จุด OnCombo
    {
        player.IsComboTimeWindow();
    }

    public void OnEnd() // จุด OnEnd
    {
        player.EndTimeCombo();
    }
    public void OnLast()
    {
        player.LastCombo();
    }

    public void OnFinish() // จุดท้ายคลิป
    {
        player.EndCombo();
    }

    public void OnJumpStart() => player.animator.applyRootMotion = false;
    public void OnJumpEnd() => player.animator.applyRootMotion = true;

    public void CarryWeapon()
    {
        GameObject rightWeapon = player.WeapownTranfrom.gameObject;
        GameObject leftWeapon = player.shieldTranfrom.gameObject;


        if (player._isCombat)
        {
            if (player.iventory.rightHandSlots.item != player.iventory.Empty_Item)
                rightWeapon.SetActive(true);

            if (player.iventory.leftHandSlots.item != player.iventory.Empty_Item)
                leftWeapon.SetActive(true);
        }
        else
        {
            rightWeapon.SetActive(false);
            leftWeapon.SetActive(false);
        }

    }

    public void PlayEffect(GameObject effectPrefab)
    {
        if (effectPrefab != null)
        {
            // เสก Effect ออกมาตามตำแหน่งที่ต้องการ (ตัวอย่างเช่นที่มือหรือตัว)
            Instantiate(effectPrefab, player.transform.position, Quaternion.identity);
        }
    }
}
