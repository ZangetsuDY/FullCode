using UnityEngine;
using UnityEngine.U2D.Animation;

[System.Serializable]
public struct CurrentWeaponSkill
{
    public string Name;
    public GameObject ProjectilePrefab;
    public int damageSkill;
}

public class WeaponSkill : MonoBehaviour
{
    public CurrentWeaponSkill[] currentWeaponSkills;
}
