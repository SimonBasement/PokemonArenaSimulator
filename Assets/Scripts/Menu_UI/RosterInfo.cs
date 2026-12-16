using UnityEngine;

public class RosterInfo : MonoBehaviour
{
    [SerializeField] public Fighter[] Fighters;


    public string TeamName;
    
    void Start()
    {
        DontDestroyOnLoad(this);
    }

}
