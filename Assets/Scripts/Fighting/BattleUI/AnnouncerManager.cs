using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class AnnouncerManager : MonoBehaviour
{
    private TextMeshProUGUI _announcer;
    [SerializeField] private float _waitTime = 1.5f;
    private void Awake()
    {
        _announcer = GetComponent<TextMeshProUGUI>();
    }

    public IEnumerator SayWhosTurn(FighterAttributes fighter)
    {
        _announcer.text = fighter.GetName() + "'s turn!";
        yield return new WaitForSeconds(_waitTime);
    }
    
    public IEnumerator SayAttack(FighterAttributes fighter, FighterAttributes target, Attacks attack)
    {
        _announcer.text = fighter.GetName() + " used " + attack.AttackName + " on " + target.GetName();
        yield return new WaitForSeconds(_waitTime);
    }
    
    public IEnumerator SayNoStamina(FighterAttributes fighter, Attacks attack)
    {
        _announcer.text = fighter.GetName() + " doesnt have enough stamina for " + attack.AttackName;
        yield return new WaitForSeconds(_waitTime);
    }
}
