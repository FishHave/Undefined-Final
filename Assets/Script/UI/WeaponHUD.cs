using System;
using Item;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class WeaponHUD : MonoBehaviour
    {
        public WeaponHolder holder;
        private Transform _uiWeaponIcon;
        private Transform _uiNowAmmoText;
        private Transform _uiRestAmmoText;
        private Transform _uiReloadingBar;
        private void Awake()
        {
            _uiWeaponIcon = transform.Find("WeaponIcon");
            _uiNowAmmoText = transform.Find("NowAmmo");
            _uiRestAmmoText = transform.Find("RestAmmo");
            _uiReloadingBar = transform.Find("ReloadingBar");
        }

        public void SetReloadingBarVisibility(bool visibility)
        {
            _uiReloadingBar.gameObject.SetActive(visibility);
        }
        public void UpdateReloadingBar(float percentage)
        {
            _uiReloadingBar.localScale = new Vector3(1 - percentage,_uiReloadingBar.localScale.y, _uiReloadingBar.localScale.z);
        }
        private void Start()
        {
            _uiReloadingBar.gameObject.SetActive(false);
        }

        private void Update()
        {
            if (!holder) return;

            _uiWeaponIcon.GetComponent<Image>().sprite = holder.weaponIcon;
            _uiNowAmmoText.GetComponent<Text>().text = holder.nowAmmo.ToString();
            ItemStack ammo = holder.inventory.GetItemStack(holder.ammoItem);
            string result = "";
            if (ammo == null)
            {
                result = "0";
            }
            else
            {
                result = ammo.quantity.ToString();
            }

            _uiRestAmmoText.GetComponent<Text>().text = result;
            if (holder.isReloading)
            {
                SetReloadingBarVisibility(true);
                UpdateReloadingBar(holder.reloadPercentage);   
            }
            else
            {
                SetReloadingBarVisibility(false);
            }
        }
    }
}
