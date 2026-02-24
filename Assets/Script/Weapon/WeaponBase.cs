using System;
using UnityEngine;

namespace Weapon
{
    [Serializable]
    public class WeaponBase
    {
        public int nowAmmo;
        public WeaponData data;
       
        
        public virtual void Shoot(Transform firePoint)
        {
            
            Vector3 mouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mouse.z = 0;
            Vector2 dir = (mouse - firePoint.position).normalized;

            GameObject bulletObj = GameObject.Instantiate(data.ammoType.bulletPrefab, firePoint.position, Quaternion.identity);
            Bullet bullet = bulletObj.GetComponent<Bullet>();
            nowAmmo--;
            if (bullet)
            {
                bullet.Init(dir, data.ammoType.damage);
            }
        }
    }
}