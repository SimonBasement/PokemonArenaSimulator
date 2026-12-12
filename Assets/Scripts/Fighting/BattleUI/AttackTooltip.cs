using UnityEngine;

public class AttackTooltip : TooltipTrigger
{
    [SerializeField] private int _attackNumber = 1; // 1 or 2
    [SerializeField] private TurnExecute _turnExecute;

    protected override string GetText()
    {
        FighterAttributes fighter = _turnExecute.CurrentFighter;
        if (fighter == null) return null;

        Attacks attack = _attackNumber == 1 ? fighter.GetAttack1() : fighter.GetAttack2();
        return attack.GetDescription();
    }
}
