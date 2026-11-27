using System;
using UnityEngine;

public class AbstractDamageable : MonoBehaviour, IDamageable
{
    [SerializeField] private int maxLife;
    private int currentLife;
    public event Action OnDeath;
    public event Action <int> OnHealthChanged;

    private void Awake()
    {
      currentLife = maxLife;
    }

    public void Damage(int damageAmount)
    {
      currentLife -= damageAmount;
      OnHealthChanged?.Invoke(currentLife);

      if (currentLife <= 0)
      {
        HandleDead();
        
      }
    }

  public void FullDamage()
   {
     currentLife = 0;
     HandleDead();
   }

   public void FullHeal()
   {
     currentLife = maxLife;
   }

  public void Heal(int healAmount)
   {
     currentLife += healAmount;

     if (currentLife > maxLife)
    {
      currentLife = maxLife;
    }
   }

  public int GetCurrentLife()
   {
     return currentLife; //No puede devolver un número que no sea un entero
   }


    protected virtual void HandleDead()
    {
      Debug.Log("Uy!!" + transform.name + "ha muerto!");
      OnDeath?.Invoke(); //No se va a inicializar hasta que aparezca uno - Signo pregunta
    }

}
