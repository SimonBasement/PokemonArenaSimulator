using Unity.VisualScripting;
using UnityEngine;

public class TurnCalculator : MonoBehaviour
{

    public void DelegateAttack(Attacks attack, Fighter attacker, Fighter target)
    {
        if (CheckViable(attack, attacker))
        {
            if (attack.AttackType == AttackType.Damage) { DamageAtack(attack, attacker, target); }
            if (attack.AttackType == AttackType.Buff) { BuffAttack(attack, attacker, target); }
            if (attack.AttackType == AttackType.Nerf) { NerfAttack(attack, attacker, target); }
        }
    }

    private bool CheckViable(Attacks attack, Fighter attacker)
    {
        if (attack.StaminaCost <= attacker.GetStamina()) { return true; }
        else {  return false; }
    }

    private void DamageAtack(Attacks attack, Fighter attacker, Fighter target)
    {
        int damage = attack.Damage + attacker.GetDamage() - target.GetDefense(); //calculate how much damage gets to the target
        target.GetComponent<FighterAttributes>().ReduceHealth(damage);
    }

    private void BuffAttack(Attacks attack, Fighter attacker, Fighter target)
    {
        int buff = attack.Damage + attacker.GetSpecialAttack();
        target.GetComponent<FighterAttributes>().IncreaseDamage(buff);
    }

    private void NerfAttack(Attacks attack, Fighter attacker, Fighter target)
    {
        int nerf = attack.Damage + attacker.GetSpecialAttack() - target.GetSpecialDefense(); //calculate how much damage gets to the target
        target.GetComponent<FighterAttributes>().ReduceDamage(nerf);
    }
}
