using UnityEngine;

public class RosterManager : MonoBehaviour
{
    public static RosterManager Instance { get; private set; }
    
    private RosterInfo _playerRoster;
    private RosterInfo _kiRoster;

    [SerializeField] private GameObject _playerFighter;
    [SerializeField] private GameObject _kiFighter;
    void Start()
    {
        _playerRoster = GameObject.FindGameObjectWithTag("PlayerRoster").GetComponent<RosterInfo>();
        _kiRoster = GameObject.FindGameObjectWithTag("KIRoster").GetComponent<RosterInfo>();
        
        InitFighters();
    }

    private void InitFighters()
    {
        _playerFighter.GetComponent<FighterAttributes>().Data = _playerRoster.Fighter1;
        _playerFighter.GetComponent<FighterAttributes>().InitData();
        
        _kiFighter.GetComponent<FighterAttributes>().Data = _kiRoster.Fighter1;
        _kiFighter.GetComponent<FighterAttributes>().InitData();
    }
    
}
