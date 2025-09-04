using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Turret : MonoBehaviour
{
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform turretHead;
    [SerializeField] private Transform playerTargetPoint;
    [SerializeField] private Transform projectileSpawnPoint;
    [SerializeField] private int damage = 2;
    [SerializeField] private float fireRate = 0.5f;
    private PlayerHealth player;

    private void Start()
    {
        player = FindFirstObjectByType<PlayerHealth>();
        StartCoroutine(FireRoutine());
    }

    void Update()
    {
        turretHead.LookAt(playerTargetPoint);
    }

    IEnumerator FireRoutine()
    {
        while (player)
        {
            yield return new WaitForSeconds(fireRate);
            var newProjectile = Instantiate(projectilePrefab, projectileSpawnPoint.position, Quaternion.identity);
            newProjectile.transform.LookAt(playerTargetPoint);
            var projectile = newProjectile.GetComponent<Projectile>();
            projectile.Init(damage);
        }
    }
}
