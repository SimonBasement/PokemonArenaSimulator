using UnityEngine;

public class RosterInfo : MonoBehaviour
{
    public Fighter[] Fighters;


    public string TeamName;
    
    void Start()
    {
        DontDestroyOnLoad(this);
    }

}
