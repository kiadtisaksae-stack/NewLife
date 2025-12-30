using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewComboData", menuName = "Game/ComboData")]
public class SOComboData : ScriptableObject
{
    [Tooltip(" Animtion Clip for the combo attack ")]
    public List< AnimationClip> comboAnimation;
    public AnimationClip carryWeapon;
    public AnimationClip idleWeapon;

}
