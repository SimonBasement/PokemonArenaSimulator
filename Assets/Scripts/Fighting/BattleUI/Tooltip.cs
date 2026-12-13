using TMPro;
using UnityEngine;
using UnityEngine.UI;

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
        LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)transform); //for scaling
        transform.position = screenPosition;
        gameObject.SetActive(true);
    }

    public void Move(Vector2 screenPosition)
    {
        if (screenPosition.y > 300)
        {
            screenPosition.y = 300;
        }
        transform.position = screenPosition;
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
