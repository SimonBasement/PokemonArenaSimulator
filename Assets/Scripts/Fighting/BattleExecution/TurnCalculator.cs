using UnityEngine;

public class TurnCalculator : MonoBehaviour
{
    public bool DelegateAttack(Attacks attack, FighterAttributes attacker, FighterAttributes target)
    {
        if (!CheckViable(attack, attacker)) return false;

        attacker.ReduceStamina(attack.StaminaCost);

        if (attack.AttackType == AttackType.Damage) { DamageAtack(attack, attacker, target); }
        if (attack.AttackType == AttackType.Buff) { BuffAttack(attack, attacker, target); }
        if (attack.AttackType == AttackType.Nerf) { NerfAttack(attack, attacker, target); }

        return true;
    }

    private bool CheckViable(Attacks attack, FighterAttributes attacker)
    {
        return attack.StaminaCost <= attacker.GetStamina();
    }

    private void DamageAtack(Attacks attack, FighterAttributes attacker, FighterAttributes target)
    {
        float defenseMult = 100f / (100f + (float)target.GetDefense()); //the factor of how much of the damage gets through; Higher defense means lower mult
        float attackMult = Mathf.Clamp(0.5f + attacker.GetDamage() / 100f, 0.25f, 2f);
        float damage = (float)attack.Damage * attackMult * defenseMult;
        target.ReduceHealth(Mathf.Max(1, Mathf.RoundToInt(damage)));
    }

    private void BuffAttack(Attacks attack, FighterAttributes attacker, FighterAttributes target)
    {
        int buff = attack.Damage + attacker.GetSpecialAttack();
        target.IncreaseDamage(buff);
    }

    private void NerfAttack(Attacks attack, FighterAttributes attacker, FighterAttributes target)
    {
        int nerf = attack.Damage + attacker.GetSpecialAttack() - target.GetSpecialDefense();
        target.ReduceDamage(Mathf.Max(0, nerf));
    }
}
