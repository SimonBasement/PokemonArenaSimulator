using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _playerRosterOverview;
    [SerializeField] private PlayerRoster _playerRoster;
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
        _playerRosterOverview.text = _playerRoster.Fighter1.GetName() + " " + _playerRoster.Fighter1.GetHealth() + "\n" +
            _playerRoster.Fighter2.GetName() + _playerRoster.Fighter2.GetHealth() + "\n" +
            _playerRoster.Fighter3.GetName() + _playerRoster.Fighter3.GetHealth() + "\n" +
            _playerRoster.Fighter4.GetName() + _playerRoster.Fighter4.GetHealth() + "\n" +
            _playerRoster.Fighter5.GetName() + _playerRoster.Fighter5.GetHealth() + "\n";
    }
}
