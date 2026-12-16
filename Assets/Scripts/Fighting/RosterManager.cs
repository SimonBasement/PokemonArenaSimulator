using UnityEngine;

public class RosterManager : MonoBehaviour
{
    [SerializeField] private FighterAttributes[] _playerFighters; 
    [SerializeField] private FighterAttributes[] _kiFighters; 

    private void Awake()
    {
        RosterInfo playerRoster = GameObject.FindGameObjectWithTag("PlayerRoster").GetComponent<RosterInfo>();
        RosterInfo kiRoster = GameObject.FindGameObjectWithTag("KIRoster").GetComponent<RosterInfo>();

        InitTeam(playerRoster, _playerFighters);
        InitTeam(kiRoster, _kiFighters);
    }

    private void InitTeam(RosterInfo roster, FighterAttributes[] fighters)
    {
        Fighter[] data = roster.Fighters;

        for (int i = 0; i < fighters.Length && i < data.Length; i++)
        {
            if (data[i] == null)
            {
                Debug.LogWarning(roster.TeamName + " has no fighter in slot " + (i + 1), roster);
                continue;
            }

            fighters[i].Data = data[i];
            fighters[i].InitData();
        }
    }
}

