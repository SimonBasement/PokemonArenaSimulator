using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OldTurnManager : MonoBehaviour
{
    [SerializeField] private GameObject _playerFighter;
    [SerializeField] private GameObject _enemyFighter;
    [SerializeField] private TextMeshProUGUI _announcer;

    private FighterAttack _fighterFighterAttack;
    private FighterAttack _enemyFighterAttack;

    private FighterAttributes _playerFighterAttributes;
    private FighterAttributes _enemyFighterAttributes;

    [SerializeField] private TextMeshProUGUI _attack1Button;
    [SerializeField] private TextMeshProUGUI _attack2Button;


    void Start()
    {
        _fighterFighterAttack = _playerFighter.GetComponent<FighterAttack>();
        _enemyFighterAttack = _enemyFighter.GetComponent<FighterAttack>();

        _playerFighterAttributes = _playerFighter.GetComponent<FighterAttributes>();
        _enemyFighterAttributes = _enemyFighter.GetComponent<FighterAttributes>();

        _fighterFighterAttack.HasTurn = true;

        _announcer.text = "Fight started!";

        _attack1Button.text = _playerFighterAttributes.GetAttack1().name;
        _attack2Button.text = _playerFighterAttributes.GetAttack2().name;

    }

    private void Update()
    {

        if (!_fighterFighterAttack.HasTurn)
        {
            _enemyFighterAttack.HasTurn = true;
            StartCoroutine(ExecuteTurn());
        }
    }

    IEnumerator ExecuteTurn()
    {
        yield return new WaitForSeconds(1);

        _enemyFighterAttack.Attack1();
        _fighterFighterAttack.HasTurn = true;
    }

}
