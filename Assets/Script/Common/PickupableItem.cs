using System;
using Item;
using UnityEngine;

namespace Common
{
    /// <summary>
    /// 可互动物品
    /// </summary>
    public class PickupableItem : InteractableItem
    {
        public ItemStack item;
        public override Sprite GetIcon()
        {
            return item.type.icon;
        }

        private void Update()
        {
            base.renderer.sprite = GetIcon();
        }

        /// <summary>
        /// 覆写的互动方法，拾取物品，当玩家背包满后提示信息
        /// </summary>
        /// <param name="player">互动玩家</param>
        public override void Interact(PlayerController player)
        {
            Inventory inventory = player.GetComponent<Inventory>();
            if (!inventory)
            {
                Debug.LogError("玩家缺失背包组件");
                return;
            }
            bool success = inventory.AddItem(item);
            if (!success)
            {
                ToastManager.instance.Show("背包已满！");
                return;
            } 
            Destroy(gameObject);
        }
    }
}