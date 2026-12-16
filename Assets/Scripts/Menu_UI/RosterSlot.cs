using UnityEngine;

public class RosterSlot : MonoBehaviour, IDropTarget
{
    [SerializeField] private int _slotIndex; // 0, 1 or 2, same order as in UIManager's Player Fighter list

    private RosterInfo _roster;
    private FighterAttributes _attributes;

    private void Awake()
    {
        _attributes = GetComponent<FighterAttributes>();
        _roster = GameObject.FindGameObjectWithTag("PlayerRoster").GetComponent<RosterInfo>();
    }

    public void Receive(GameObject dropped)
    {
        if (!dropped.TryGetComponent(out FighterAttributes source)) return;

        _roster.Fighters[_slotIndex] = source.Data; // replace the fighter in the roster
        _attributes.Data = source.Data;             // replace the fighter on this object
        _attributes.InitData();                     // refreshes name, stats and sprite
    }
}
