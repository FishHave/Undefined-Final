
using System;
using UnityEngine;
using Weapon;

namespace Player
{
    public class WeaponObject : MonoBehaviour
    {
        public Transform weaponPivot;
        private SpriteRenderer _renderer;
        // private Animator _animator;
        // public Animator animator => _animator;

        private void Awake()
        {
            // _animator = GetComponent<Animator>();
            _renderer = GetComponent<SpriteRenderer>();
        }

        public void RefreshWeapon(WeaponData weapon)
        {
            _renderer.sprite = weapon.inHandSprite;
        }
        private void Update()
        {
            Vector3 mouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mouse.z = 0;
            Vector2 dir = mouse - weaponPivot.position;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }
    }
}