using UnityEngine;

namespace Data
{
    [CreateAssetMenu(fileName = "NewUnitDatas", menuName = "Data/Unit")]
    public class UnitDatas : ScriptableObject
    {
        public string unitName;
        public int maxEnergy;
        public Sprite spriteAvatar;

        public int AttackDamage;
        public int AttackRange;
    }
}