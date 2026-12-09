using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class TurnExecute : MonoBehaviour
{
    public Fighter CurrentFighter;
    private Fighter _target;

    
    public void Attack1() //lets the button set on the funciton
    {
        ExecuteAttack(CurrentFighter.Attack1);
    }
    public void Attack2() //lets the button set on the funciton
    {
        ExecuteAttack(CurrentFighter.Attack2);
    }

    public void ExecuteAttack(Attacks attack)
    {
        gameObject.GetComponent<TurnCalculator>().DelegateAttack(attack, CurrentFighter, _target); //pass the matching attack to the TurnCalculator
        gameObject.GetComponent<NewTurnmanager>()._fighterIndex++;
    }
}
