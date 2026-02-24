using Common;
using UnityEngine;

namespace Enemies
{
    public class Enemy : MonoBehaviour
    {
        [Header("移动参数")]
        public float moveSpeed = 2f;           // 移动速度
        public float patrolRange = 5f;         // 从出生点开始的巡逻范围（左右各）
        public float chaseRange = 8f;           // 发现玩家的范围
        public float attackRange = 2f;          // 攻击范围
        public float attackCooldown = 1f;       // 攻击间隔

        [Header("攻击")]
        public int attackDamage = 1;            // 攻击伤害

        private Vector3 startPos;               // 初始位置（巡逻中心）
        private float attackTimer;               // 攻击计时器
        private int facingDirection = 1;         // 当前朝向：1=右，-1=左

        public PlayerController player;

        enum State { Idle, Patrol, Chase, Attack }
        private State currentState = State.Patrol;

        void Start()
        {
            player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
            startPos = transform.position;
        }

        void Update()
        {
            if (!player) return;

            // 状态切换逻辑
            float distToPlayer = Vector2.Distance(transform.position, player.transform.position);

            if (distToPlayer <= attackRange)
                currentState = State.Attack;
            else if (distToPlayer <= chaseRange)
                currentState = State.Chase;
            else
                currentState = State.Patrol;

            // 执行当前状态
            switch (currentState)
            {
                case State.Patrol:
                    Patrol();
                    break;
                case State.Chase:
                    Chase();
                    break;
                case State.Attack:
                    Attack();
                    break;
                case State.Idle:
                    // 可添加待机动画，这里简单处理为不移动
                    break;
            }

            // 攻击计时器更新
            if (attackTimer > 0)
                attackTimer -= Time.deltaTime;
        }

        void Patrol()
        {
            // 在初始位置左右来回移动
            float offset = Mathf.PingPong(Time.time * moveSpeed, patrolRange) - patrolRange / 2f;
            Vector3 targetPos = startPos + new Vector3(offset, 0, 0);
            MoveTowards(targetPos);
        }

        void Chase()
        {
            // 向玩家移动
            MoveTowards(player.transform.position);
        }

        void Attack()
        {
            // 停止移动，面向玩家
            FacePlayer();

            // 攻击冷却
            if (attackTimer <= 0)
            {
                // 造成伤害（假设玩家有PlayerHealth脚本）
                Health playerHealth = player.GetComponent<Health>();
                if (playerHealth)
                    playerHealth.Damage(attackDamage);

                // 重置攻击计时器
                attackTimer = attackCooldown;

                // 可以播放攻击动画
            }
        }

        // 移动到目标位置（只水平移动）
        void MoveTowards(Vector3 target)
        {
            Vector3 dir = (target - transform.position).normalized;
            // 水平移动
            transform.Translate(dir.x * moveSpeed * Time.deltaTime, 0, 0);

            // 翻转朝向
            if (dir.x > 0) facingDirection = 1;
            else if (dir.x < 0) facingDirection = -1;
            transform.localScale = new Vector3(facingDirection, 1, 1);
        }

        void FacePlayer()
        {
            // 根据玩家位置决定朝向
            if (player.transform.position.x > transform.position.x)
                facingDirection = 1;
            else
                facingDirection = -1;
            transform.localScale = new Vector3(facingDirection, 1, 1);
        }

        // 可视化调试
        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, chaseRange);
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);
        }
    }
}