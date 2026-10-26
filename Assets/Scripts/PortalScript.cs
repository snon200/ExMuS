using UnityEngine;

public class PortalScript : MonoBehaviour
{
    public enum monsterType { enemy, creature, eye, bug };

    [Header("Monster 1")]
    public monsterType type1;
    public int minHealth1;
    public int maxHealth1;
    public float spawnChance;

    [Header("Monster 2")]
    public monsterType type2;
    public int minHealth2;
    public int maxHealth2;
}
