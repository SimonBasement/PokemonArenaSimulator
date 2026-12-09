using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NewTurnmanager : MonoBehaviour
{
    [SerializeField] private Fighter[] _fighter;
    [SerializeField] private int _maxRounds = 10;

    private FighterAttack _fighterAttack;
    private FighterAttributes _fighterAttributes;

    [SerializeField] private TextMeshProUGUI _announcer;
    [SerializeField] private TextMeshProUGUI _attack1Button;
    [SerializeField] private TextMeshProUGUI _attack2Button;

    public bool didExecute = false;

    private bool _fightIsRunning = true;
    private int _roundCount = 0; //counts how many full rounds have been executed
    private int _fighterCount;
    public int _fighterIndex = 0; //counts how many fighters had their turn this round

    private void Start()
    {
        _fighterCount = _fighter.Length;
        while (_fightIsRunning && _roundCount < _maxRounds) //iterates over rounds
        {
            //_attack1Button.text = _fighter[_fighterIndex].GetComponent<FighterAttributes>().GetAttack1().AttackName; //changes name on the buttons
            //_attack2Button.text = _fighter[_fighterIndex].GetComponent<FighterAttributes>().GetAttack2().AttackName;

            gameObject.GetComponent<TurnExecute>().CurrentFighter = _fighter[_fighterIndex]; //sets current fighter as current one in TurnExecute
        }
    }

    public Fighter[] GetOrder(Fighter[] fighters)
    {
        Fighter[] orderedList = fighters;

        //Debug.Log(fighters[0].GetComponent<FighterAttributes>().GetName());
        //Debug.Log(fighters[1].GetComponent<FighterAttributes>().GetName());

        //for (int i = 0; i < _fighter.Length; i++) //bubble sort
        //{
        //    for (int j = i + 1; j < _fighter.Length; j++)
        //    {
        //        int SpeedI = _fighter[i].GetComponent<FighterAttributes>().GetSpeed();
        //        int SpeedJ = _fighter[j].GetComponent<FighterAttributes>().GetSpeed();
        //        if (SpeedJ < SpeedI)
        //        {
        //            Fighter temp = _fighter[i];
        //            _fighter[i] = _fighter[j];
        //            _fighter[j] = temp;
        //        }
        //    }
        //}

        return orderedList;
    }

    private void Select(GameObject fighter)
    {
        Debug.Log(fighter.GetComponent<FighterAttributes>().GetName());
        FighterAttributes attributes = fighter.GetComponent<FighterAttributes>();
        _announcer.text = attributes.GetName() + "s turn!";

        _attack1Button.text = attributes.GetAttack1().name;
        _attack2Button.text = attributes.GetAttack2().name;
    }

}
