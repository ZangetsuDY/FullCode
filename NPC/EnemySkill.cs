using UnityEngine;

public class EnemySkill : MonoBehaviour
{
    public CurrentEnemySkill[] currentEnemySkills;

    [System.Serializable]
    public struct CurrentEnemySkill
    {
        public string Name;
        public GameObject ProjectilePrefab;
        public int damageSkill;
    }
}
