using UnityEngine;

public class GM_001_02 : MonoBehaviour
{
    void Start()
    {
        int currentGold = 0;

        for(int i = 0; i < 10; i++)
        {
            MiningGold(ref currentGold);
            Debug.Log(currentGold);
        }
    }

    void MiningGold(ref int gold)
    {
        if(gold >= 500) gold += 150;
        else gold += 100;
    }

    void Update()
    {

    }
}
