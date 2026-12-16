using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] private RosterInfo _kiRoster;
    [SerializeField] private GameObject _kiFighter1;
    [SerializeField] private GameObject _kiFighter2;
    [SerializeField] private GameObject _kiFighter3;
    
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
        _playerFighter[0].GetComponent<FighterAttributes>().Data = _playerRoster.Fighter1;
        _playerFighter[1].GetComponent<FighterAttributes>().Data = _playerRoster.Fighter2;
        _playerFighter[2].GetComponent<FighterAttributes>().Data = _playerRoster.Fighter3;

        for (int i = 0; i < _playerFighter.Length; i++)
        {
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
        _kiFighter1.GetComponent<FighterAttributes>().Data = _kiRoster.Fighter1;
        _kiFighter1.GetComponent<FighterAttributes>().InitData();
        _kiFighter2.GetComponent<FighterAttributes>().Data = _kiRoster.Fighter2;
        _kiFighter2.GetComponent<FighterAttributes>().InitData();
        _kiFighter3.GetComponent<FighterAttributes>().Data = _kiRoster.Fighter3;
        _kiFighter3.GetComponent<FighterAttributes>().InitData();
    }
}
