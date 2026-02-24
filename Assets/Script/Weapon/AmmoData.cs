using Item;
using UnityEngine;

namespace Weapon
{
    [CreateAssetMenu(fileName = "New Ammo Data", menuName = "Undefined/Ammo Data")]
    public class AmmoData : ScriptableObject
    {
        public ItemType bulletItem;
        public string ammoName;
        public float damage;
        public float lifeTime;
        public GameObject bulletPrefab;
    }
}