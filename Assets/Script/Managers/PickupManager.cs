using System.Collections.Generic;
using Common;
using UnityEngine;

namespace Managers
{
    /// <summary>
    /// 拾取管理器
    /// </summary>
    public class PickupManager
    {
        
        private static List<InteractableItem> _items = new List<InteractableItem>();

        /// <summary>
        /// 注册一个掉落物品
        /// </summary>
        /// <param name="item">物品</param>
        public static void Register(InteractableItem item)
        {
            _items.Add(item);
        }

        /// <summary>
        /// 除名一个物品
        /// </summary>
        /// <param name="item">物品</param>
        public static void Unregister(InteractableItem item)
        {
            if (_items.Contains(item))
            {
                _items.Remove(item);
            }
        }

        /// <summary>
        /// 在已注册的物品中寻找距离某点最近的物品
        /// </summary>
        /// <param name="pos">对比位置</param>
        /// <returns>最近的物品</returns>
        public static InteractableItem FindNearest(Vector2 pos)
        {
            if (_items.Count == 0) return null;   
            float min = Vector2.Distance(_items[0].transform.position, pos);
            InteractableItem returnItem = _items[0];
            foreach (InteractableItem item in _items)
            {
                float d = Vector2.Distance(item.transform.position, pos);
                if (d < min)
                {
                    min = d;
                    returnItem = item;
                }
            }

            return returnItem;

        }
    }
}