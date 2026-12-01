using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class NewTurnmanager : MonoBehaviour
{
    [SerializeField] private GameObject[] _fighter;

    private FighterAttack _fighterAttack;
    private FighterAttributes _fighterAttributes;

    [SerializeField] private TextMeshProUGUI _announcer;
    [SerializeField] private TextMeshProUGUI _attack1Button;
    [SerializeField] private TextMeshProUGUI _attack2Button;

    public bool didExecute = false;

    private bool _fightIsRunning = true;
    private int _roundCount = 0;
    private int _fighterCount;

    private void Start()
    {
        _fighterCount = _fighter.Length;
        while (_fightIsRunning && _roundCount < 10) //iterates over rounds
        {
            _fighter = GetOrder(_fighter);
            int fighterIndex = 0;
            while (fighterIndex <= _fighterCount) //iterates over fighters
            {
                Select(_fighter[fighterIndex]);
                if (didExecute)
                {
                    fighterIndex++;
                    didExecute = false;
                    _roundCount++;
                }
                
            }
            
            Debug.Log(_fighter.Length);
            //let fighter attack
            
            
        }
    }

    public GameObject[] GetOrder(GameObject[] fighters)
    {
        GameObject[] orderedList = fighters;

        //Debug.Log(fighters[0].GetComponent<FighterAttributes>().GetName());
        //Debug.Log(fighters[1].GetComponent<FighterAttributes>().GetName());

        for (int i = 0; i < _fighter.Length; i++) //bubble sort
        {
            for (int j = i + 1; j < _fighter.Length; j++)
            {
                int SpeedI = _fighter[i].GetComponent<FighterAttributes>().GetSpeed();
                int SpeedJ = _fighter[j].GetComponent<FighterAttributes>().GetSpeed();
                if (SpeedJ < SpeedI)
                {
                    GameObject temp = _fighter[i];
                    _fighter[i] = _fighter[j];
                    _fighter[j] = temp;
                }
            }
        }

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
