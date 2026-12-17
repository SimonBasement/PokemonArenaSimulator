using System.Collections;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [SerializeField] private float _thinkTime = 1.5f;
    [SerializeField] private int _attackCount = 2;

    public void TakeTurn(FighterAttributes enemy, FighterAttributes[] targets)
    {
        StartCoroutine(Act(enemy, targets));
    }

    private IEnumerator Act(FighterAttributes enemy, FighterAttributes[] targets)
    {
        yield return new WaitForSeconds(_thinkTime);

        TurnExecute execute = GetComponent<TurnExecute>();
        Attacks attack;

        switch (Random.Range(1, _attackCount + 1)) //number from 1 up to _attackCount
        {
            case 2:
                attack = enemy.GetAttack2();
                execute.Attack2();
                break;
            default: // attack 1 is default in case random fails
                attack = enemy.GetAttack1();
                execute.Attack1();
                break;
        }

        FighterAttributes target = enemy; // buffs go on the AI fighter itself
        if (attack.AttackType != AttackType.Buff) target = GetTarget(targets);
        execute.GetTarget(target);
    }

    private FighterAttributes GetTarget(FighterAttributes[] team)
    {
        FighterAttributes target;
        do
        {
            target = team[Random.Range(0, team.Length)];
        }
        while (target.GetHealth() <= 0);
        return target;
    }
}
