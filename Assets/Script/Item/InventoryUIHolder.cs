
using Core;
using UI;
using UnityEngine;

namespace Item
{
    /// <summary>
    /// 背包持有者组件，用以沟通背包和UI
    /// </summary>
    [RequireComponent(typeof(Inventory))]
    public class InventoryUIHolder : MonoBehaviour
    {
        private Inventory _inventory;
        [Tooltip("背包面板")]
        public InventoryPanel panel;

        /// <summary>
        /// 背包面板可用状态
        /// </summary>
        public bool panelActive
        {
            get => panel.gameObject.activeSelf;
            private set => panel.gameObject.SetActive(value);
        }

        private void Awake()
        {
            _inventory = GetComponent<Inventory>();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Tab))
            {
                panel.gameObject.SetActive(!panelActive);
                if (GameManager.instance)
                {
                    GameManager.instance.gameState = panelActive ? GameState.Ui : GameState.Play;
                }
                if (panelActive)
                {
                    panel.Refresh(_inventory);
                }
            }
        }
    }
}