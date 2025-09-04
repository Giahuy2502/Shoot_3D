using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(menuName = "3dShoot/WeaponSO",fileName = "WeaponSO")]
public class WeaponSO : ScriptableObject
{
    public GameObject weaponPrefabs;
    public int Damage = 1;
    public float FireRate = 0.5f;
    public GameObject hitVFXPrefabs;
    public bool isAutomatic = false;
    public bool CanZoom = false;
    public float ZoomAmount = 10f;
    public float ZoomRotationSpeed = 0.3f;
    public int MagazineSize = 12;
}
