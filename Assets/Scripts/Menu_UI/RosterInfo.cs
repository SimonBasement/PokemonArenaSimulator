using UnityEngine;

public class RosterInfo : MonoBehaviour
{
    [SerializeField] public Fighter Fighter1;
    [SerializeField] public Fighter Fighter2;
    [SerializeField] public Fighter Fighter3;
    [SerializeField] public Fighter Fighter4;
    [SerializeField] public Fighter Fighter5;

    public string TeamName;
    
    void Start()
    {
        DontDestroyOnLoad(this);
    }

}
