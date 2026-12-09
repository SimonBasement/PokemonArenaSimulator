using UnityEngine;

[CreateAssetMenu(fileName = "Teams", menuName = "Scriptable Objects/Teams")]
public class Teams : ScriptableObject
{
    [SerializeField] private string _name;

    [SerializeField] private Fighter _fighter1;
    [SerializeField] private Fighter _fighter2;
    [SerializeField] private Fighter _fighter3;
    [SerializeField] private Fighter _fighter4;
    [SerializeField] private Fighter _fighter5;

    public Fighter GetFighter1() {  return _fighter1; }
    public Fighter GetFighter2() { return _fighter2; }
    public Fighter GetFighter3() { return _fighter3; }
    public Fighter GetFighter4() { return _fighter4; }
    public Fighter GetFighter5() { return _fighter5; }


}
