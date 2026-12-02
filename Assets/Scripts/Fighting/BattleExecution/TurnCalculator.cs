using UnityEngine;

public class TurnCalculator : MonoBehaviour
{

    public GameObject[] CalculateOrder(GameObject[] Fighters)
    {
        for (int i = 0;  i < Fighters.Length; i++)
        {
            for (int j = i + 1; j < Fighters.Length; j++)
            {
                if (Fighters[j].GetComponent<FighterAttributes>().GetSpeed() < Fighters[i].GetComponent<FighterAttributes>().GetSpeed())
                {
                    GameObject temp = Fighters[j];
                    Fighters[i] = Fighters[j];
                    Fighters[j] = temp;
                }
            }
        }
        return Fighters;
    }
}
