
using Common;
using UnityEngine;

namespace Weapon
{
    public class Bullet : MonoBehaviour
    {
        public float speed;
        public float damage;
        public float lifetime = 3f;

        private Vector2 _dir;
        private Rigidbody2D _rb;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        public void Init(Vector2 dir, float damage)
        {
            this.damage = damage;
            _dir = dir.normalized;
            float angle = Mathf.Atan2(_dir.y, _dir.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);

            _rb.velocity = _dir * speed;
            
            Destroy(gameObject, lifetime);
            
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Enemy"))
            {
                Health health = other.GetComponent<Health>();

                if (health)
                {
                    health.Damage(damage);
                    Destroy(gameObject);
                }
            }
        }
    }
}