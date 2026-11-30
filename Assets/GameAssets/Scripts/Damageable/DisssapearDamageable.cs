using UnityEngine;

public class DisssapearDamageable : AbstractDamageable
{
    protected override void HandleDead()
    {
        Destroy(this.gameObject);
    }
}
