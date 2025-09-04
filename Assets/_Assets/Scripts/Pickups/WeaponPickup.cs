using System;
using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

public class WeaponPickup : Pickup
{
    [SerializeField] private WeaponSO weaponSO;
    
    // public void OnTriggerEnter(Collider other)
    // {
    //     if (other.CompareTag(PLAYER_STRING))
    //     {
    //         ActiveWeapon activeWeapon = other.GetComponentInChildren<ActiveWeapon>();
    //         activeWeapon.SwitchWeapon(weaponSO);
    //         Destroy(gameObject);
    //     }
    // 
    protected override void OnPickup(ActiveWeapon activeWeapon)
    {
        activeWeapon.SwitchWeapon(weaponSO);
    }
}
