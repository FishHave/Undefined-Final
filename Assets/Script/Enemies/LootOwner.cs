
using System.Collections.Generic;
using Common;
using Item;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Enemies
{
    public class LootOwner : MonoBehaviour
    {
        public List<LootEntry> loot;
        public Transform summonPoint;
        private void Start()
        {
            
            Health health = GetComponent<Health>();
            if (health)
            {
                health.OnDeath += SummonLoot;
            }
        }

        private void SummonLoot()   
        {
            List<ItemStack> loot = Select();
            foreach (ItemStack itemStack in loot)
            {
                PickupableItem itemObj = Instantiate(itemStack.type.droppedItem);
                itemObj = itemStack.GenerateItemObj(itemObj);
                Vector2 pos = summonPoint.position;
                pos.x += Random.Range(-1, 1);
                pos.y += Random.Range(-0.5f, 0f);
                itemObj.transform.position = pos;
            }
        }

        public List<ItemStack> Select()
        {
            List<ItemStack> result = new List<ItemStack>();
            foreach (LootEntry entry in loot)
            {
                float expected = Random.value;
                if (expected < entry.probability)
                {
                    result.Add(entry.item);
                }
            }

            return result;
        }
    }
    
}