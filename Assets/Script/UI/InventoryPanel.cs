using Common;
using Item;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class InventoryPanel : MonoBehaviour
    {
        
        
        public ItemPanel itemPrefab;
        private Inventory _inventory;
        private Transform _uiItemsPanel;
        private Transform _uiDescriptionText;
        private Transform _uiInventoryInfoText;
        private Transform _uiDropButton;
        private Transform _uiUseButton;
        private ItemPanel _chosenPanel;

        private void UpdateButtons(ItemStack stack)
        {
            if (stack == null || !stack.type)
            {
                _uiDropButton.GetComponent<Button>().interactable = false;
                _uiUseButton.GetComponent<Button>().interactable = false;
                return;
            }
            if (stack.type)
            {
                _uiDropButton.GetComponent<Button>().interactable = true;
                if (stack.type.category == ItemCategory.Consumption)
                {
                    _uiUseButton.GetComponent<Button>().interactable = true;
                }
                else
                {
                    _uiUseButton.GetComponent<Button>().interactable = false;
                }
            }
            else
            {
                _uiDropButton.GetComponent<Button>().interactable = false;
                _uiUseButton.GetComponent<Button>().interactable = false;
            }
        }
        public ItemPanel chosenItem
        {
            get => _chosenPanel; 
            set
            {
                if (_chosenPanel)
                {
                    _chosenPanel.SetSelectedMark(false);
                }

                if (value)
                {
                    value.SetSelectedMark(true);
                    UpdateInfoPanel(value.itemStack);
                    UpdateButtons(value.itemStack);
                }
                else
                {
                    UpdateInfoPanel(null);
                    UpdateButtons(null);
                }
                _chosenPanel = value;
            }
        }

        private void InitButtons()
        {
            _uiDropButton.GetComponent<Button>().onClick.AddListener(DropButtonBehaviour);
            _uiUseButton.GetComponent<Button>().onClick.AddListener(UseButtonBehaviour);
        }
        public ItemStack item => chosenItem.itemStack;

        private void UpdateInfoPanel(ItemStack givenStack)
        {
            if (givenStack == null)
            {
                _uiDescriptionText.GetComponent<Text>().text = "";
                return;
            }
            _uiDescriptionText.GetComponent<Text>().text = givenStack.type.description;
        }

        private void DropButtonBehaviour()
        {
            if (_inventory.DropItemStack(chosenItem.itemStack.type))
            {
                Refresh(_inventory);
                _inventory.DropItemStack(item.type);
                PickupableItem itemObj = item.GenerateItemObj(Instantiate(item.type.droppedItem));
                itemObj.transform.position = _inventory.transform.position;
                chosenItem = null;
            }
        }

        private void UseButtonBehaviour()
        {
            if (_inventory.RemoveItemStack(item, 1))
            {
                item.type.behaviour.Invoke(_inventory.GetComponent<PlayerController>());
                Refresh(_inventory);
            }
        }
        private void Awake()
        {
            _uiItemsPanel = transform.Find("Left/ItemPanel/Viewport/Content");
            _uiDescriptionText = transform.Find("RightTop/Description");
            _uiInventoryInfoText = transform.Find("RightBottom/InventoryInfoText");
            _uiDropButton = transform.Find("RightBottom/DropButton");
            _uiUseButton = transform.Find("RightBottom/UseButton");
            InitButtons();
        }

        public void Refresh(Inventory inventory)
        {
            _inventory = inventory;
            ClearItemPanels();
            if (!inventory) return;
            foreach (ItemStack stack in inventory.items)
            {
                ItemPanel panel = Instantiate(itemPrefab, _uiItemsPanel);
                panel.Refresh(stack, this);
            }
        
            _uiInventoryInfoText.GetComponent<Text>().text = GenerateInventoryInfoText(inventory);
        }

        private string GenerateInventoryInfoText(Inventory inventory)
        {
            Health health = inventory.GetComponent<Health>();
            string healthText;
            if (!health)
            {
                Debug.LogError("玩家缺少生命值组件");
                healthText = "";
            }
            else
            {
                healthText = GenerateHealthInfoText(health);
            }
            return
                $"{GenerateWeightInfoText(inventory)}\n" +
                $"{healthText}\n" +
                $"{GenerateEvidenceChain()}";
        }

        private string GenerateWeightInfoText(Inventory inventory)
        {
            return $"背包总重：{inventory.GetTotalWeight()}/{inventory.maxWeight}";
        }

        private string GenerateHealthInfoText(Health health)
        {
            float healthRate = health.health / health.maxHealth;
            if (healthRate < 0.05)
            {
                return "生命状况：U\n请尽快进行紧急医疗救助，大量失血与器官受损将在短期内夺走您的生命。无法联系附近的医疗机构。";
            }
            if (healthRate < 0.1)
            {
                return "生命状况：D\n心脏已濒临停转，意识模糊，供血严重不足。建议进行紧急输血并注射急救凝血剂。";
            }
            if (healthRate < 0.2)
            {
                return "生命状况：C-\n心脏跳动异常，皮肤大规模受损，血液大量流失，意识濒临休克，请尽快使用心脏除颤器。";
            }
            if (healthRate < 0.3)
            {
                return "生命状况：C\n";
            }

            if (healthRate < 0.4)
            {
                return "生命状况：C+";
            }

            if (healthRate < 0.5)
            {
                return "生命状况：B-";
            }

            if (healthRate < 0.6)
            {
                return "生命状况：B";
            }

            if (healthRate < 0.7)
            {
                return "生命状况：B+";
            }

            if (healthRate < 0.8)
            {
                return "生命状况：A-";
            }

            if (healthRate < 0.9)
            {
                return "生命状况：A";
            }

            return "生命状况：A+\n您正处于最佳状态。";
        }

        private string GenerateEvidenceChain()
        {
            return "证据链完整度：0%";
        }
        private void ClearItemPanels()
        {
            for (int i = 0; i < _uiItemsPanel.childCount; i++)
            {
                Transform child = _uiItemsPanel.GetChild(i);
                if (child.GetComponent<ItemPanel>())
                {
                    Destroy(_uiItemsPanel.GetChild(i).gameObject);   
                }
            }
        }
    }
}
