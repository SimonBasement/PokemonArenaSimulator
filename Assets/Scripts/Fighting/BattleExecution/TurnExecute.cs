using Unity.VisualScripting;
using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class TurnExecute : MonoBehaviour
{
    public FighterAttributes CurrentFighter;
    private FighterAttributes _target;

    [SerializeField] private AnnouncerManager _announcerManager;
    
    public void Attack1()
    {
        StopAllCoroutines();
        StartCoroutine(ExecuteAttack(CurrentFighter.GetAttack1()));
    }

    public void Attack2()
    {
        StopAllCoroutines();
        StartCoroutine(ExecuteAttack(CurrentFighter.GetAttack2()));
    }

    private IEnumerator ExecuteAttack(Attacks attack)
    {
        _target = null;
        yield return new WaitUntil(() => _target != null);

        GetComponent<TurnCalculator>().DelegateAttack(attack, CurrentFighter, _target);
        yield return _announcerManager.SayAttack(CurrentFighter, attack);
        GetComponent<NewTurnmanager>().NextTurn();
    }

    public void GetTarget(FighterAttributes clicked)
    {
        _target = clicked;
    }
}
