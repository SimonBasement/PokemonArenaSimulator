using UnityEngine;

public class FighterTooltipTrigger : TooltipTrigger
{
    protected override string GetText()
    {
        return GetComponent<FighterAttributes>().GetDescription();
    }
}
