using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Enemies
{
    public class SimpleMonsterSpawner : MonoBehaviour
    {
        [Header("怪物预制体")]
        public GameObject[] monsterPrefabs;      // 可生成的怪物预制体数组

        [Header("生成参数")]
        public float spawnInterval = 5f;          // 生成间隔（秒）
        public int maxMonsters = 10;              // 场景中最多同时存在的怪物数量
        public Transform[] spawnPoints;           // 指定的生成点（如果不使用随机区域）

        [Header("随机区域生成（可选）")]
        public bool useRandomArea;
        public Vector2 areaSize = new(10, 5); // 以生成器为中心的区域大小

        private List<GameObject> _activeMonsters = new(); // 当前活跃怪物列表

        void Start()
        {
            StartCoroutine(SpawnRoutine());
        }

        IEnumerator SpawnRoutine()
        {
            while (true)
            {
                yield return new WaitForSeconds(spawnInterval);

                // 清理列表中已被销毁的怪物
                _activeMonsters.RemoveAll(m => !m);

                // 如果已达到最大数量，不生成新怪物
                if (_activeMonsters.Count >= maxMonsters)
                    continue;

                // 随机选择一个怪物预制体
                if (monsterPrefabs.Length == 0) continue;
                int randomIndex = Random.Range(0, monsterPrefabs.Length);
                GameObject prefab = monsterPrefabs[randomIndex];

                // 确定生成位置
                Vector3 spawnPos = GetSpawnPosition();

                // 生成怪物并加入列表
                GameObject newMonster = Instantiate(prefab, spawnPos, Quaternion.identity);
                _activeMonsters.Add(newMonster);
            }
        }

        // 获取生成位置
        private Vector3 GetSpawnPosition()
        {
            if (useRandomArea)
            {
                float halfX = areaSize.x * 0.5f;
                float halfY = areaSize.y * 0.5f;
                float x = Random.Range(-halfX, halfX);
                float y = Random.Range(-halfY, halfY);
                return transform.position + new Vector3(x, y, -transform.position.z);
            }

            if (spawnPoints != null && spawnPoints.Length > 0)
            {
                int index = Random.Range(0, spawnPoints.Length);
                return spawnPoints[index].position;
            }

            // 默认以生成器位置为中心，小范围随机
            return transform.position + new Vector3(Random.Range(-2f, 2f), Random.Range(-2f, 2f), 0);
        }

        // 可视化生成区域（方便编辑器调整）
        void OnDrawGizmosSelected()
        {
            if (useRandomArea)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawWireCube(transform.position, areaSize);
            }
        }
    }
}