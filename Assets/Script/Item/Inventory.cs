
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Item
{
    /// <summary>
    /// 背包组件，可以实现背包功能和一些增删查改
    /// </summary>
    public class Inventory : MonoBehaviour
    {
        [Tooltip("物品")]
        public List<ItemStack> items = new List<ItemStack>();
        [Tooltip("最大承重")]
        public float maxWeight;

        
        /// <summary>
        /// 背包当前物品种类数量
        /// </summary>
        public int Size => items.Count;

        /// <summary>
        /// 获取背包总重
        /// </summary>
        /// <returns>背包物品总重，为各个物品类型单重和数量相乘的和</returns>
        public float GetTotalWeight()
        {
            float sum = 0;
            foreach (ItemStack stack in items)
            {
                sum += stack.quantity * stack.type.weigh;
            }

            return sum;
        }

        /// <summary>
        /// 添加某物品种类的数量，如果没有则创建新项目
        /// </summary>
        /// <param name="additionType">添加物品的种类</param>
        /// <param name="count">添加的数量</param>
        /// <returns>如果添加后的物品总重超过最大承重，返回false，否则返回true</returns>
        public bool AddItem(ItemType additionType, int count)
        {
            if (!additionType || count == 0) return true;
            if (additionType.weigh * count > maxWeight - GetTotalWeight()) return false;
            foreach(ItemStack stack in items)
            {
                if (stack.type == additionType)
                {
                    stack.quantity += count;
                    return true;
                }
            }
            items.Add(new ItemStack { type = additionType, quantity = count });
            return true;
        }

        public bool AddItem(ItemStack stack)
        {
            return AddItem(stack.type, stack.quantity);
        }
        /// <summary>
        /// 获取某索引的物品堆叠
        /// </summary>
        /// <param name="i">索引</param>
        /// <returns>该索引上的物品堆叠</returns>
        public ItemStack GetItemStack(int i)
        {
            return items[i];
        }

        /// <summary>
        /// 获取某物品种类的物品堆叠
        /// </summary>
        /// <param name="type">物品种类</param>
        /// <returns>该物品种类的物品堆叠</returns>
        public ItemStack GetItemStack(ItemType type)
        {
            foreach (ItemStack stack in items)
            {
                if (stack.type == type)
                {
                    return stack;
                }
            }

            return null;
        }

        /// <summary>
        /// 移除某物品种类某数量，如果物品移除后为0个，则移除该条目
        /// </summary>
        /// <param name="type">物品种类</param>
        /// <param name="count">数量</param>
        /// <returns>如果不存在该物品种类，返回false，否则返回true</returns>
        public bool RemoveItem(ItemType type, int count)
        {
            if (!type || count == 0) return true;
            foreach (ItemStack stack in items.ToList())
            {
                if (stack.type == type)
                {
                    if (stack.quantity < count) return false;
                    stack.quantity -= count;
                    if (stack.quantity == 0)
                    {
                        items.Remove(stack);
                    }

                    return true;
                }
            }

            return false;
        }

        public bool RemoveItem(ItemType type)
        {
            if (!type) return true;
            foreach (ItemStack stack in items.ToList())
            {
                if (stack.type == type)
                {
                    items.Remove(stack);
                    return true;
                }
            }

            return false;
        }

        public bool DropItemStack(ItemType type) 
        {
            bool flag = RemoveItem(type);

            return flag;
        }

        public bool RemoveItemStack(ItemStack stack, int quantity)
        {
            if (stack == null) return true;
            foreach (ItemStack iStack in items.ToList())
            {
                if (stack != iStack) continue;
                if (stack.quantity > quantity)
                {
                    stack.quantity -= quantity;
                    return true;
                }

                if (stack.quantity == quantity)
                {
                    items.Remove(iStack);
                    return true;
                }

                return false;
            }

            return false;
        }

    }
}