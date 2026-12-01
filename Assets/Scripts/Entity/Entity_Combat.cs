using UnityEngine;

public class Entity_Combat : MonoBehaviour
{
    private Entity_VFX vfx;
    private Entity_Stats stats;

    public DamageScaleData basicAttackScale;

    [Header("Target detection")]
    [SerializeField] private Transform targetCheck;
    [SerializeField] private float targetCheckRadius = 1;
    [SerializeField] private LayerMask whatIsTarget;

    private void Awake()
    {
        vfx = GetComponent<Entity_VFX>();
        stats = GetComponent<Entity_Stats>();
    }

    public void PerformAttack()
    {
        foreach(var target in GetDetectedColliers())
        {
            IDamagable damegable = target.GetComponent<IDamagable>();

            if (damegable == null)
                continue; // skip this target, go to the next target

            AttackData attackData = stats.GetAttackData(basicAttackScale);
            Entity_StatusHandlers statusHandlers = target.GetComponent<Entity_StatusHandlers>();

            float elementalDamage = attackData.elementalDamage;
            float physDamage = attackData.physicalDamage;
            ElementType element = attackData.element;

            bool targetGotHit = damegable.TakeDamage(physDamage, elementalDamage, element, transform);

            if (element != ElementType.None)
                statusHandlers?.ApplyStatusEffect(element, attackData.effectData);

            if (targetGotHit)
               vfx.CreateOnHitVFX(target.transform,attackData.isCrit, element);
        }
    }

    protected Collider2D[] GetDetectedColliers()
    {
        return Physics2D.OverlapCircleAll(targetCheck.position, targetCheckRadius, whatIsTarget);
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(targetCheck.position, targetCheckRadius);
    }
}
