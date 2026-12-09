using UnityEngine;

public class TeamUpdater : MonoBehaviour
{
    [SerializeField] private Teams[] _team;

    [SerializeField] private RosterInfo _enemyroster;

    private int _teamindex;

    public void NextTeam()
    {
        _enemyroster.Fighter1 = _team[_teamindex].GetFighter1();
        _enemyroster.Fighter2 = _team[_teamindex].GetFighter2();
        _enemyroster.Fighter3 = _team[_teamindex].GetFighter3();
        _enemyroster.Fighter4 = _team[_teamindex].GetFighter4();
        _enemyroster.Fighter5 = _team[_teamindex].GetFighter5();
        _teamindex++;
    }
}
