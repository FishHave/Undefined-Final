
using System;
using UnityEngine;

namespace Common
{
    /// <summary>
    /// 生命组件
    /// </summary>
    public class Health : MonoBehaviour
    {
        [Tooltip("生命值")]
        public float health;
        [Tooltip("最大生命值")]
        public float maxHealth;

        public Action OnDeath;

        public void Damage(float damage)
        {
            health -= damage;
            if (health <= 0)
            {
                OnDeath.Invoke();
                Destroy(gameObject);
            }
        }
    }
}
