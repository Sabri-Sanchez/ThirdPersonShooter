using UnityEngine;

public class testDamageable : MonoBehaviour
{
    [SerializeField] private AbstractDamageable aDamageable;
    [SerializeField] private int damageToApply;
    public bool damage;

    // Update is called once per frame
    void Update()
    {
        if (damage)
        {
            damage = false;
            aDamageable.Damage(damageToApply);
        }
    }
}
