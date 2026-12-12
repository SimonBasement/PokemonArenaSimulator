using UnityEngine;

[CreateAssetMenu(fileName = "Attacks", menuName = "Scriptable Objects/Attacks")]
public class Attacks : ScriptableObject
{
    public string AttackName;
    public int Damage;
    public int AttackPrecision;
    public int StaminaCost;
    [SerializeField] public AttackType AttackType;
    
    public string GetDescription()
    {
        return 
               "Type: " + AttackType + "\n" +
               "Power: " + Damage + "\n" +
               "Precision: " + AttackPrecision + "\n" +
               "Stamina: " + StaminaCost;
    }
}
