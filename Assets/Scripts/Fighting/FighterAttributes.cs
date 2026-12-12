using UnityEngine;

public class FighterAttributes : MonoBehaviour
{
     private string _name;
     private int _health;
     private int _stamina;
     private int _damage;
     private int _agility;
     private int _precision;
     private int _specialAttack;
     private int _specialDefense;
     private int _defense;
     private int _speed;
     private Attacks _attack1;
     private Attacks _attack2;
     
     private int _startHealth;
     private int _startStamina;
     
     private Sprite _picutreFront;
     private Sprite _picutreBack;

     private HealthBarUpdater _enemyHealthBar;

     public Fighter Data;
     
     public string GetName() => _name;
     public int GetHealth() => _health;
     public int GetStamina() => _stamina;
     public int GetDamage() => _damage;
     public int GetAgility() => _agility;
     public int GetPrecision() => _precision;
     public int GetSpecialAttack() => _specialAttack;
     public int GetSpecialDefense() => _specialDefense;
     public int GetDefense() => _defense;
     public int GetSpeed() => _speed;
     public Attacks GetAttack1() => _attack1;
     public Attacks GetAttack2() => _attack2;
     public int GetStartHealth() => _startHealth;
     public int GetStartStamina() => _startStamina;
     

     public void InitData()
     {
          //init data from scriptable object
          _name = Data.GetName();
          _health = Data.GetHealth();
          _stamina = Data.GetStamina();
          _damage = Data.GetDamage();
          _agility = Data.GetAgility();
          _precision = Data.GetPrecision();
          _specialAttack = Data.GetSpecialAttack();
          _specialDefense = Data.GetSpecialDefense();
          _defense = Data.GetDefense();
          _speed = Data.GetSpeed();

          _attack1 = Data.Attack1;
          _attack2 = Data.Attack2;

          //init start attributes
          _startHealth = _health;
          _startStamina = _stamina;
          
          //init sprites
          _picutreFront = Data.GetFrontSprite();
          GetComponent<SpriteRenderer>().sprite = _picutreFront;
     }
     
     public string GetDescription()
     {
          return "<b>" + _name + "</b>\n" +
                 "Health: " + Mathf.Max(0, _health) + "/" + _startHealth + "\n" +
                 "Stamina: " + _stamina + "/" + _startStamina + "\n" +
                 "Damage: " + _damage + "\n" +
                 "Defense: " + _defense + "\n" +
                 "Special Attack: " + _specialAttack + "\n" +
                 "Special Defense: " + _specialDefense + "\n" +
                 "Speed: " + _speed + "\n" +
                 "Agility: " + _agility + "\n" +
                 "Precision: " + _precision;
     }
     
     public void ReduceHealth(int damage)
     {
          _health -= damage;
     }

     public void ReduceDamage(int nerf)
     {
          _damage -= nerf;
     }

    public void IncreaseDamage(int buff)
    {
        _damage += buff;
    }

    public void ReduceSpeed(int nerf)
     {
          _speed -= nerf;
     }

     public void ReduceStamina(int reduction)
     {
          _stamina -= reduction;
     }

     public void GainStamina()
     {
          _stamina += (_startStamina / 10);
          if (_stamina > _startStamina)
          {
               _stamina = _startStamina;
          }
     }
}

