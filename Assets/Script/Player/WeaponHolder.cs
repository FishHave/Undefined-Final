
using System.Collections;
using Core;
using Item;
using Player;
using UnityEngine;
using Weapon;

public class WeaponHolder : MonoBehaviour
{
    public bool isReloading;
    public WeaponBase weapon;
    public Transform firePoint;
    public KeyCode shootKey = KeyCode.Mouse0;
    public float reloadPercentage;
    private WeaponObject _weaponObj;
    private Inventory _inventory;
    public Inventory inventory
    {
        get
        {
            if (!_inventory)
            {
                _inventory = GetComponent<Inventory>();
            }
            return _inventory;
        }
        private set => _inventory = value;
    }
    private float _nextFireRate;
    public WeaponData weaponData => weapon.data;
    public int nowAmmo => weapon.nowAmmo;
    public Sprite weaponIcon => weaponData.icon;
    public AmmoData ammoData => weapon.data.ammoType;
    public ItemType ammoItem => weapon.data.ammoType.bulletItem;
    private Coroutine _reloadCoroutine;
    private void Awake()
    {
        isReloading = false;
        _weaponObj = transform.Find("Weapon").GetComponent<WeaponObject>();
    }

    private void Start()
    {
        _weaponObj.RefreshWeapon(weaponData);
    }

    private void Update()
    {
        if (isReloading) return;
        if (GameManager.instance)
        {
            if (GameManager.instance.gameState == GameState.Ui)
            {
                return;
            } 
        }

        bool fireKey;
        if (weaponData.fireType == FireType.Auto) fireKey = Input.GetKey(shootKey);
        else fireKey = Input.GetKeyDown(shootKey);
        if (fireKey && Time.time >= _nextFireRate)
        {
            Shoot();
            _nextFireRate = Time.time + weaponData.fireRate;
        }

        if (Input.GetKeyDown(KeyCode.R) && nowAmmo < weaponData.ammoCountPer)
        {
            StartReload();
        }
    }
    private void StartReload()
    {
        Inventory inventory = GetComponent<Inventory>();
        ItemStack ammoStack = inventory.GetItemStack(ammoItem);
        if (ammoStack == null)
        {
            ToastManager.instance.Show("子弹不足",1);
            return;
        }

        if (_reloadCoroutine != null)
        {
            StopCoroutine(_reloadCoroutine);
        }
        
        _reloadCoroutine = StartCoroutine(Reload(ammoStack));
    }
    private IEnumerator Reload(ItemStack ammoStack)
    {
        
        int maxAmmo = weaponData.ammoCountPer;
        int ammo = nowAmmo;
        int rest = maxAmmo - ammo;

        isReloading = true;
        
        // _weaponObj.animator.SetBool("isReloading", true);
        float elapsed = 0f;
        while (elapsed < weaponData.reloadingTime)
        {
            elapsed += Time.deltaTime;
            reloadPercentage = elapsed / weaponData.reloadingTime;
            yield return null;

        }

        //先复制，缩短变量名
        int ownCount = ammoStack.quantity;
        if (ownCount >= rest)
        {
            weapon.nowAmmo = maxAmmo;
            inventory.RemoveItem(ammoItem, rest);
        }
        else
        {
            weapon.nowAmmo += ownCount;
            inventory.RemoveItem(ammoItem);
        }
        // _weaponObj.animator.SetBool("isReloading", false);
        isReloading = false;
        _reloadCoroutine = null;
    }

    private void Shoot()
    {
        if (nowAmmo <= 0)
        {
            ToastManager.instance.Show("子弹不足！");
            return;
        }
        weapon.Shoot(firePoint);
    }
}
