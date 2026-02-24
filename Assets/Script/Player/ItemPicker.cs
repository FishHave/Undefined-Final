
using Common;
using Item;
using Managers;
using UnityEngine;

/// <summary>
/// 物品拾取者组件
/// </summary>
[RequireComponent(typeof(Inventory))]
[RequireComponent(typeof(Collider2D))]
public class ItemPicker : MonoBehaviour
{
    private PlayerController _player;

    private void Awake()
    {
        _player = GetComponent<PlayerController>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            InteractableItem item = PickupManager.FindNearest(transform.position);
            if (item)
            {
                item.Interact(_player);
            }
        }
    }
}
