using TMPro;
using UnityEngine;

public class Tooltip : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _text;

    private void Start()
    {
        Hide();
    }

    public void Show(string message, Vector2 screenPosition)
    {
        _text.text = message;
        transform.position = screenPosition;
        gameObject.SetActive(true);
    }

    public void Move(Vector2 screenPosition)
    {
        transform.position = screenPosition;
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
