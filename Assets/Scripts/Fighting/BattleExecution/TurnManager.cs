using UnityEngine;

public class TurnManager : MonoBehaviour
{
    private GameObject[] _aliveFighters;
    private int _rounds;

    private void GetAliveFighters()
    {
        int listSize = 0;
        GameObject[] AliveFightersTemp = GameObject.FindGameObjectsWithTag("Fighter"); //Get All fighters in the scene
        for (int i = 0; i < AliveFightersTemp.Length; i++) 
        {
            if (_aliveFighters[i].GetComponent<FighterAttributes>().GetHealth() > 0) //Check for dead fighters
            {
                _aliveFighters[listSize] = AliveFightersTemp[i];
                listSize++;
            }

        }
    }
}
