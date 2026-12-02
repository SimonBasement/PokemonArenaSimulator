using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class TurnExecute : MonoBehaviour
{
    private Fighter _currentFighter;
    private Fighter _target;
    [SerializeField] private Button _attack1;
    [SerializeField] private Button _attack2;

    
    private Attacks ChooseAttack()
    {
        _attack1.onClick.AddListener(()=>_currentFighter.GetComponent<FighterAttributes>().GetAttack1());
        _attack2.onClick.AddListener(() => _currentFighter.GetComponent<FighterAttributes>().GetAttack2());
    }

    private Fighter ChooseTarget()
    {

    }

    public void ExecuteAttack()
    {

    }
}
