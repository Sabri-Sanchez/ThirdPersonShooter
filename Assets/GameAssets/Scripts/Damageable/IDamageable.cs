///<summary>
/// Interface that represents the behaviour of any element that can receive damage
///</summary>

public interface IDamageable
{
    // Damage - Apply a damage to the current damageable

    void Damage(int damageAmount);

    // Heal - Heal the current player.

    void Heal(int healAmount);

    // FullDamage - Apply the max damage to the damageable. As result, current life is less or equal to 0.

    void FullDamage();

    // FullHeal - Apply the maximum life to the damageable object.

    void FullHeal();

    // GetCurrentLife - Provides the current damageable amount of life. Return current amount of life.

    int GetCurrentLife();
}
