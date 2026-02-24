
using Item;
using UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemPanel : MonoBehaviour, IPointerClickHandler
{
    private Transform _uiItemIcon;
    private Transform _uiItemText;
    private Transform _uiSelectedMark;

    private InventoryPanel _parent;

    public ItemStack itemStack { get; private set; }

    private void Awake()
    {
        _uiItemIcon = transform.Find("ItemIcon");
        _uiItemText = transform.Find("ItemText");
        _uiSelectedMark = transform.Find("SelectedMark");
    }

    public void Refresh(ItemStack stack, InventoryPanel parent)
    {
        itemStack = stack;
        if (stack == null)
        {
            gameObject.SetActive(false);
            return;
        }

        _parent = parent;
        gameObject.SetActive(true);
        _uiItemIcon.GetComponent<Image>().sprite = stack.type.icon;
        _uiItemText.GetComponent<Text>().text = stack.GenerateUIText();
        SetSelectedMark(false);
    }

    public void SetSelectedMark(bool on)
    {
        _uiSelectedMark.gameObject.SetActive(on);
        
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        _parent.chosenItem = this;
    }
}
