using UnityEngine;

public class HealthBarUpdater : MonoBehaviour
{
    [SerializeField] private FighterBars _barsPrefab;
    [SerializeField] private Vector3 _offset = new Vector3(0f, 1.5f, 0f); // position above the fighter

    private FighterAttributes _fighter;
    private FighterBars _bars;

    private void Awake()
    {
        _fighter = GetComponent<FighterAttributes>();

        if (_barsPrefab == null)
        {
            Debug.LogError(name + ": Bars Prefab is empty!", this);
            return;
        }

        _bars = Instantiate(_barsPrefab, transform);
        _bars.transform.localPosition = _offset;
    }

    public void ValueChange()
    {
        _bars.HealthSlider.value = (float)_fighter.GetHealth() / _fighter.GetStartHealth();
        _bars.StaminaSlider.value = (float)_fighter.GetStamina() / _fighter.GetStartStamina();
    }
}