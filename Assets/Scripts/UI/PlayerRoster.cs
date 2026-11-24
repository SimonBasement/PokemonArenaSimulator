using UnityEngine;

public class PlayerRoster : MonoBehaviour
{
    [SerializeField] public Fighter Fighter1;
    [SerializeField] public Fighter Fighter2;
    [SerializeField] public Fighter Fighter3;
    [SerializeField] public Fighter Fighter4;
    [SerializeField] public Fighter Fighter5;

    [SerializeField] private Tex
    void Start()
    {
        DontDestroyOnLoad(this);
    }

}
