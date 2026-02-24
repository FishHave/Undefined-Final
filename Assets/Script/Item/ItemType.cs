using Common;
using UnityEngine;
using UnityEngine.Events;

namespace Item
{
    /// <summary>
    /// 物品种类对象
    /// </summary>
    [CreateAssetMenu(fileName = "New ItemType", menuName = "Undefined/Item Type")]
    public class ItemType : ScriptableObject
    {
        [Tooltip("名称")]
        public string name;
        [Tooltip("单位重量")]
        public float weigh;
        [Tooltip("描述")]
        [TextArea]
        public string description;
        [Tooltip("图标")]
        public Sprite icon;

        [Tooltip("预制体")] public PickupableItem droppedItem;
        [Tooltip("分类")] public ItemCategory category;
        public UnityEvent<PlayerController> behaviour;
    }

    public enum ItemCategory
    {
        Consumption, Weapon, Ammo, Property
    }
}