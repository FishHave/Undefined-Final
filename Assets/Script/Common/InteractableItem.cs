
using Managers;
using UnityEngine;

namespace Common
{
    /// <summary>
    /// 基础可互动物件
    /// </summary>
    public class InteractableItem : MonoBehaviour, IInteractable
    {
        /// <summary>
        /// 拾取标记，当玩家靠近后出现
        /// </summary>
        public Transform pickMark { get; private set; }


        public SpriteRenderer renderer;
        private bool _playerIn;
        private PlayerController _player;

        /// <summary>
        /// 获取物品图标
        /// </summary>
        /// <returns>物品图标精灵</returns>
        public virtual Sprite GetIcon()
        {
            return null;
        }
        private void Awake()
        {
            pickMark = transform.Find("PickMark");
            pickMark.gameObject.SetActive(false);
            renderer = GetComponent<SpriteRenderer>();
            if (renderer)
            {
                renderer.sprite = GetIcon();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            _player = other.gameObject.GetComponent<PlayerController>();
            pickMark.gameObject.SetActive(true);
            _playerIn = true;
            PickupManager.Register(this);
        }
        
        private void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            pickMark.gameObject.SetActive(false);
            _playerIn = false;
            PickupManager.Unregister(this);
        }

        /// <summary>
        /// 未实现的互动方法
        /// </summary>
        /// <param name="player">互动玩家</param>
        public virtual void Interact(PlayerController player)
        {
        }

    }
}