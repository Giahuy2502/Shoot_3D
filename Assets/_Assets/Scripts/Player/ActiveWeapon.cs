using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using Cinemachine;
using StarterAssets;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

public class ActiveWeapon : MonoBehaviour
{
    private WeaponSO currentWeaponSO;
    [SerializeField] private WeaponSO startingWeaponSo;
    [SerializeField] private CinemachineVirtualCamera playerFollowCamera;
    [SerializeField] private Camera weaponCamera;
    [SerializeField] private GameObject zoomVignete;
    [SerializeField] TextMeshProUGUI ammoText;
    private Animator animator;
    private StarterAssetsInputs starterAssetsInputs;
    private FirstPersonController firstPersonController;
    private Weapon currentWeapon;
    private const string SHOOT_STRING = "Shoot";

    private float timeSinceLastShoot = 0f;
    private float defaultFOV;
    private float defaultRotationSpeed;
    private int currentAmmo;
    private void Awake()
    {
        starterAssetsInputs = GetComponentInParent<StarterAssetsInputs>();  
        firstPersonController = GetComponentInParent<FirstPersonController>();
        animator = GetComponentInChildren<Animator>();
        defaultFOV = playerFollowCamera.m_Lens.FieldOfView;
        defaultRotationSpeed = firstPersonController.RotationSpeed;
    }

    private void Start()
    {
        SwitchWeapon(startingWeaponSo);
        AdjustAmmo(currentWeaponSO.MagazineSize);
    }

    private void Update()
    {
        timeSinceLastShoot += Time.deltaTime;
        HandleShoot();
        HandleZoom();
    }
    
    public void AdjustAmmo(int amount)
    {
        currentAmmo += amount;
        if (currentAmmo > currentWeaponSO.MagazineSize)
        {
            currentAmmo = currentWeaponSO.MagazineSize;
        }
        ammoText.text = currentAmmo.ToString("D2");
    }
    private void HandleShoot()
    {
        if (!starterAssetsInputs.shoot) return;
        if (timeSinceLastShoot >= currentWeaponSO.FireRate && currentAmmo > 0)
        {
            currentWeapon.Shoot(currentWeaponSO);
            animator.Play(SHOOT_STRING,0 , 0f);
            timeSinceLastShoot = 0f;
            AdjustAmmo(-1);
        }
        if(!currentWeaponSO.isAutomatic) starterAssetsInputs.ShootInput(false);
    }

    public void SwitchWeapon(WeaponSO weaponSo)
    {
        if (currentWeapon)
        {
            Destroy(currentWeapon.gameObject);
        }

        Weapon newWeapon = Instantiate(weaponSo.weaponPrefabs, transform).GetComponent<Weapon>();
        currentWeapon = newWeapon;
        this.currentWeaponSO = weaponSo;
        AdjustAmmo(currentWeaponSO.MagazineSize);
    }

    public void HandleZoom()
    {
        if (!currentWeaponSO.CanZoom) return; 

        if (starterAssetsInputs.zoom)
        {
            zoomVignete.SetActive(true);
            playerFollowCamera.m_Lens.FieldOfView = currentWeaponSO.ZoomAmount;
            weaponCamera.fieldOfView = currentWeaponSO.ZoomAmount;
            firstPersonController.ChangeRotationSpeed(currentWeaponSO.ZoomRotationSpeed);
            Debug.Log("Zoom in");
        }
        else
        {
            zoomVignete.SetActive(false);
            playerFollowCamera.m_Lens.FieldOfView = defaultFOV;
            weaponCamera.fieldOfView = defaultFOV;
            firstPersonController.ChangeRotationSpeed(defaultRotationSpeed);
            Debug.Log("Zoom out");
        }
    }
}
