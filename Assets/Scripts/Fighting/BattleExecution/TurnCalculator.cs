using UnityEngine;

public class TurnCalculator : MonoBehaviour
{
    [SerializeField] private AnnouncerManager _announcerManager;
    public void DelegateAttack(Attacks attack, FighterAttributes attacker, FighterAttributes target)
    {
        if (CheckViable(attack, attacker))
        {
            attacker.ReduceStamina(attack.StaminaCost);

            if (attack.AttackType == AttackType.Damage) { DamageAtack(attack, attacker, target); }
            if (attack.AttackType == AttackType.Buff) { BuffAttack(attack, attacker, target); }
            if (attack.AttackType == AttackType.Nerf) { NerfAttack(attack, attacker, target); }
        }
        else
        {
            StartCoroutine(_announcerManager.SayNoStamina(attacker, attack));
        }
    }

    private bool CheckViable(Attacks attack, FighterAttributes attacker)
    {
        return attack.StaminaCost <= attacker.GetStamina();
    }

    private void DamageAtack(Attacks attack, FighterAttributes attacker, FighterAttributes target)
    {
        int damage = attack.Damage + attacker.GetDamage() - (target.GetDefense() / 2);
        target.ReduceHealth(Mathf.Max(0, damage));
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
