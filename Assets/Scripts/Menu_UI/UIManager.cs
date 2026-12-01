using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _playerRosterOverview;
    [SerializeField] private RosterInfo rosterInfo;
    public void LoadFight()
    {
        SceneManager.LoadScene("Fight");
    }
    private void Start()
    {
        SetOverview();
    }

    private void SetOverview()
    {
        _playerRosterOverview.text = rosterInfo.Fighter1.GetName() + " " + rosterInfo.Fighter1.GetHealth() + "\n" +
            rosterInfo.Fighter2.GetName() + rosterInfo.Fighter2.GetHealth() + "\n" +
            rosterInfo.Fighter3.GetName() + rosterInfo.Fighter3.GetHealth() + "\n" +
            rosterInfo.Fighter4.GetName() + rosterInfo.Fighter4.GetHealth() + "\n" +
            rosterInfo.Fighter5.GetName() + rosterInfo.Fighter5.GetHealth() + "\n";
    }
}
