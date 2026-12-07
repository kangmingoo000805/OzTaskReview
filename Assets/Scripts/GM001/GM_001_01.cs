using UnityEngine;

public class GM_001_01 : MonoBehaviour
{
    void Start()
    {
        int currentGold = 0;

        MiningGold(ref currentGold);
        Debug.Log(currentGold);

        MiningGold(ref currentGold);
        Debug.Log(currentGold);
    }

    void MiningGold(ref int gold)
    {
        gold += 100;
    }

    void Update()
    {

    }
}
