using System;
using Common;
using UnityEngine;

namespace Item
{
    /// <summary>
    /// 物品堆叠对象
    /// </summary>
    [Serializable]
    public class ItemStack
    {
        [Tooltip("物品种类")]
        public ItemType type;
        [Tooltip("数量")]
        public int quantity;

        /// <summary>
        /// 生成UI提示文本
        /// </summary>
        /// <returns>UI提示文本，格式为物品名称 物品数量</returns>
        public string GenerateUIText()
        {
            return $"{type.name} {quantity}";
        }

        public PickupableItem GenerateItemObj(PickupableItem item)
        {
            item.item = this;
            return item;
        }

        
    }
}
