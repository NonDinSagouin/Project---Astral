using UnityEngine;

using Data;

namespace Gameplay.Combat
{
    public class Unit : MonoBehaviour
    {
        [SerializeField] private UnitDatas unitDatas;

        private string unitName;
        private int maxEnergy;
        private int energy;
        private Sprite spriteAvatar;
        private int attackDamage;
        private int attackRange;

        public string UnitName => unitName;
        public int MaxEnergy => maxEnergy;
        public int Energy => energy;
        public Sprite SpriteAvatar => spriteAvatar;
        public int AttackDamage => attackDamage;
        public int AttackRange => attackRange;

        void Awake()
        {
            maxEnergy = unitDatas.maxEnergy;
            spriteAvatar = unitDatas.spriteAvatar;
            unitName = unitDatas.unitName;
            attackDamage = unitDatas.AttackDamage;
            attackRange = unitDatas.AttackRange;

            energy = maxEnergy;
        }

        /// <summary>
        /// Consomme de l'énergie du personnage.
        /// </summary>
        /// <param name="amount">La quantité d'énergie à consommer.</param>
        public void ConsumeEnergy(int amount)
        {
            if (energy > 0) energy = Mathf.Max(0, energy - amount);
        }

        /// <summary>
        /// Restaure de l'énergie au personnage.
        /// </summary>
        /// <param name="amount">La quantité d'énergie à restaurer.</param>
        public void RestoreEnergy(int amount)
        {
            energy = Mathf.Min(maxEnergy, energy + amount);
        }

        /// <summary>
        /// Subit des dégâts.
        /// </summary>
        /// <param name="amount">La quantité de dégâts à infliger.</param>
        public void TakeDamage(int amount)
        {
            Debug.Log($"{unitName} took {amount} damage.");
        }

        /// <summary>
        /// Attaque une unité cible en lui infligeant des dégâts.
        /// </summary>
        /// <param name="target">L'unité cible à attaquer.</param>
        public void Attack(Unit target)
        {
            Debug.Log($"{unitName} attacks {target.UnitName} for {attackDamage} damage.");
            target.TakeDamage(attackDamage);
        }
    }
}