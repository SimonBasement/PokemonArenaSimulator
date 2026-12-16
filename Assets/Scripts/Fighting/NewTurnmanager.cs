using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NewTurnmanager : MonoBehaviour
{
    [SerializeField] private Transform _playerTeam;
    [SerializeField] private Transform _kiTeam;
    
    private FighterAttributes[] _team1;
    private FighterAttributes[] _team2;
    [SerializeField] private int _maxRounds = 10;
    
    [SerializeField] private TextMeshProUGUI _attack1Button;
    [SerializeField] private TextMeshProUGUI _attack2Button;
    [SerializeField] private AnnouncerManager _announcerManager;

    [SerializeField] private GameObject _indicatorPrefab;
    private GameObject _indicator;

    private FighterAttributes[] _order;
    private int _fighterIndex = -1;
    private int _roundCount = 0;

    private void Start()
    {
        _team1 = _playerTeam.GetComponentsInChildren<FighterAttributes>();
        _team2 = _kiTeam.GetComponentsInChildren<FighterAttributes>();
        // put both teams into one array
        _order = new FighterAttributes[_team1.Length + _team2.Length];
        _team1.CopyTo(_order, 0);
        _team2.CopyTo(_order, _team1.Length);


        // fastest first
        Array.Sort(_order, (a, b) => b.GetSpeed().CompareTo(a.GetSpeed()));
        
        NextTurn();
    }

    public void NextTurn()
    {
        if (IsDefeated(_team1) || IsDefeated(_team2))
        {
            EndFight();
            return;
        }

        // go to the next fighter who is still alive
        do
        {
            _fighterIndex = (_fighterIndex + 1) % _order.Length;
            if (_fighterIndex == 0) _roundCount++; // a new round starts
        }
        while (_order[_fighterIndex].GetHealth() <= 0);

        if (_roundCount > _maxRounds)
        {
            EndFight();
            return;
        }

        FighterAttributes current = _order[_fighterIndex];
        current.GainStamina();
        GetComponent<TurnExecute>().CurrentFighter = current;

        Destroy(_indicator);
        _indicator = Instantiate(_indicatorPrefab, current.GetComponentInParent<Transform>());
        
        StartCoroutine(_announcerManager.SayWhosTurn(current));
        _attack1Button.text = current.GetAttack1().AttackName;
        _attack2Button.text = current.GetAttack2().AttackName;
        UpdateBars();

        //handle if enemy turn
        bool isEnemy = current.transform.IsChildOf(_kiTeam);
        _attack1Button.GetComponentInParent<Button>().interactable = !isEnemy;
        _attack2Button.GetComponentInParent<Button>().interactable = !isEnemy;

        if (isEnemy) GetComponent<EnemyAI>().TakeTurn(current, _team1);
    }
    
    private void UpdateBars()
    {
        foreach (FighterAttributes fighter in _order)
        {
            fighter.GetComponent<HealthBarUpdater>().ValueChange();
        }
    }

    private bool IsDefeated(FighterAttributes[] team)
    {
        foreach (FighterAttributes fighter in team)
        {
            if (fighter.GetHealth() > 0) return false;
        }
        return true;
    }

    private void EndFight()
    {
        UpdateBars();
        _attack1Button.GetComponentInParent<Button>().interactable = false;
        _attack2Button.GetComponentInParent<Button>().interactable = false;
    }
}