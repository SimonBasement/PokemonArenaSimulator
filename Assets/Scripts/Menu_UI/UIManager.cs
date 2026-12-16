using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] private RosterInfo _kiRoster;
    [SerializeField] private GameObject[] _kiFighter;
    
    [SerializeField] private GameObject[] _possibleFighterObjects;
    [SerializeField] private Fighter[] _possibleFighters;

    [SerializeField] private RosterInfo _playerRoster;
    [SerializeField] private GameObject[] _playerFighter;
    public void LoadFight()
    {
        SceneManager.LoadScene("Fight");
    }
    private void Start()
    {
        SetTeam();
        SetEnemyOverview();
        SetPossibleFighters();
    }

    private void SetTeam()
    {
        for (int i = 0; i < _playerFighter.Length; i++)
        {
            _playerFighter[i].GetComponent<FighterAttributes>().Data = _playerRoster.Fighters[i];
            _playerFighter[i].GetComponent<FighterAttributes>().InitData();
        }
    }

    private void SetPossibleFighters()
    {
        for (int i = 0; i < _possibleFighterObjects.Length; i++)
        {
            _possibleFighterObjects[i].GetComponent<FighterAttributes>().Data = _possibleFighters[i];
            _possibleFighterObjects[i].GetComponent<FighterAttributes>().InitData();
        }
    }

    private void SetEnemyOverview()
    {
        for (int i = 0; i < _kiFighter.Length; i++)
        {
            _kiFighter[i].GetComponent<FighterAttributes>().Data = _kiRoster.Fighters[i];
            _kiFighter[i].GetComponent<FighterAttributes>().InitData();
        }

    }
}
