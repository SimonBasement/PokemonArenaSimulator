using Unity.VisualScripting;
using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class TurnExecute : MonoBehaviour
{
    public FighterAttributes CurrentFighter;
    private FighterAttributes _target;
    private bool _isBusy;

    [SerializeField] private AnnouncerManager _announcerManager;
    
    public void Attack1()
    {
        if (_isBusy) return;
        StopAllCoroutines();
        StartCoroutine(ExecuteAttack(CurrentFighter.GetAttack1()));
    }

    public void Attack2()
    {
        if (_isBusy) return;
        StopAllCoroutines();
        StartCoroutine(ExecuteAttack(CurrentFighter.GetAttack2()));
    }

    private IEnumerator ExecuteAttack(Attacks attack)
    {
        _target = null;
        yield return new WaitUntil(() => _target != null);

        _isBusy = true; // blocks the buttons during the messages
        bool success = GetComponent<TurnCalculator>().DelegateAttack(attack, CurrentFighter, _target);

        if (success) yield return _announcerManager.SayAttack(CurrentFighter, _target, attack);
        else yield return _announcerManager.SayNoStamina(CurrentFighter, attack);

        _isBusy = false;
        GetComponent<NewTurnmanager>().NextTurn();
    }

    public void GetTarget(FighterAttributes clicked)
    {
        _target = clicked;
    }
}
