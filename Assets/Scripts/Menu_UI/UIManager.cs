using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _playerRosterOverview;
    [SerializeField] private TextMeshProUGUI _enemyRosterOverview;
    [SerializeField] private RosterInfo playerRosterInfo;
    [SerializeField] private RosterInfo enemyRosterInfo;
    public void LoadFight()
    {
        SceneManager.LoadScene("Fight");
    }
    private void Start()
    {
        SetOverview();
        SetEnemyOverview();
    }

    private void SetOverview()
    {
        _playerRosterOverview.text = 
            "Your lineup: \n" +
            playerRosterInfo.Fighter1.GetName() + " " + playerRosterInfo.Fighter1.GetHealth() + "\n" +
            playerRosterInfo.Fighter2.GetName() + playerRosterInfo.Fighter2.GetHealth() + "\n" +
            playerRosterInfo.Fighter3.GetName() + playerRosterInfo.Fighter3.GetHealth() + "\n" +
            playerRosterInfo.Fighter4.GetName() + playerRosterInfo.Fighter4.GetHealth() + "\n" +
            playerRosterInfo.Fighter5.GetName() + playerRosterInfo.Fighter5.GetHealth() + "\n";
    }

    private void SetEnemyOverview()
    {
        _enemyRosterOverview.text =
            enemyRosterInfo.TeamName + ": \n" +
            enemyRosterInfo.Fighter1.GetName() + " " + enemyRosterInfo.Fighter1.GetHealth() + "\n" +
            enemyRosterInfo.Fighter2.GetName() + enemyRosterInfo.Fighter2.GetHealth() + "\n" +
            enemyRosterInfo.Fighter3.GetName() + enemyRosterInfo.Fighter3.GetHealth() + "\n" +
            enemyRosterInfo.Fighter4.GetName() + enemyRosterInfo.Fighter4.GetHealth() + "\n" +
            enemyRosterInfo.Fighter5.GetName() + enemyRosterInfo.Fighter5.GetHealth() + "\n";
    }
}
