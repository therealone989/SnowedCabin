using UnityEngine;
using UnityEngine.InputSystem;

public class CrossbowAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private float attackCooldown = 1.5f;
    [SerializeField] private Projectile projectilePrefab;
    [SerializeField] private float aimDistance = 100f;
    [SerializeField] private LayerMask aimLayers;
    [Header("References")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Transform firePoint;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private InputActionReference attackReference;

    private float cooldownTimer;

    private void OnEnable()
    {
        attackReference.action.Enable();
    }

    private void OnDisable()
    {
        attackReference.action.Disable();
    }

    private void Attack()
    {
        if (cooldownTimer > 0)
        {
            return;
        }

        if (playerHealth.IsDead)
        {
            return;
        }

        cooldownTimer = attackCooldown;
        Shoot();
    }

    private void Shoot()
    {
        Vector3 hitPoint = GetAimPoint();

        Vector3 direction = (hitPoint - firePoint.position).normalized;

        Projectile projectile = Instantiate(
            projectilePrefab,
            firePoint.position,
            Quaternion.LookRotation(direction));

        projectile.Initialize(playerHealth.gameObject, direction);
    }

    private void Update()
    {
        if (Time.timeScale == 0) return;
        
        if (cooldownTimer > 0)
        {
            cooldownTimer -= Time.deltaTime;
        }

        if (attackReference.action.WasPressedThisFrame())
        {
            Attack();
        }
    }
    
    private Vector3 GetAimPoint()
    {
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, aimDistance, aimLayers, QueryTriggerInteraction.Ignore))
        {
            return hit.point;
        }

        return ray.GetPoint(aimDistance);
    }
}