using System;
using Item;
using UnityEngine;

namespace Enemies
{
    [Serializable]
    public class LootEntry
    {
        public ItemStack item;
        [Range(0, 1)] public float probability;
    }
}