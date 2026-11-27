using UnityEngine;

public class FooDamageable : AbstractDamageable
{
    protected override void HandleDead()
    {
        Debug.Log("Dead" + transform.name);
        base.HandleDead();
    }
}
