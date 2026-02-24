using UnityEngine;

namespace Weapon
{
    [CreateAssetMenu(fileName = "New Weapon Data", menuName = "Undefined/Weapon Data")]
    public class WeaponData : ScriptableObject
    {
        
        public float fireRate;
        public Sprite icon;
        public Sprite inHandSprite;
        public string weaponName;
        public float ammoSpeed;
        public int ammoCountPer;
        public AmmoData ammoType;
        public FireType fireType;
        public float reloadingTime;
        [TextArea] public string description;
    }

    public enum FireType
    {
        Auto, SemiAuto
    }
}