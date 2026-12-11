using UnityEngine;
using UnityEngine.InputSystem;

public class AxeAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private float damage = 25f;
    [SerializeField] private float attackRange = 2.5f;
    [SerializeField] private float attackRadius = 0.3f;
    [SerializeField] private LayerMask attackLayers;

    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private Camera playerCamera;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private InputActionReference attackReference;

    private bool isAttacking;

    private void OnEnable()
    {
        isAttacking = false;
        attackReference.action.Enable();
    }

    private void OnDisable()
    {
        isAttacking = false;
        attackReference.action.Disable();
    }

    private void Update()
    {
        if(Time.timeScale == 0) return;
        if(attackReference.action.WasPressedThisFrame())
        {
            Attack();
        }
    }

    private void Attack()
    {
        if (isAttacking) return;

        isAttacking = true;

        animator.SetTrigger("Attack");
    }

    public void DealDamage()
    {
        if(!isAttacking || playerHealth.IsDead) return;

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);

        if (Physics.SphereCast(ray, attackRadius, out RaycastHit hit, attackRange, attackLayers, QueryTriggerInteraction.Ignore))
        {
            IDamageable target = hit.collider.GetComponentInParent<IDamageable>();

            if (target != null) {
                target.TakeDamage(damage);
            }
        }
    }

    public void AttackFinished()
    {
        isAttacking = false;
    }
}
