using UnityEngine;

public class CardGameManager_Student : MonoBehaviour
{
    [Header("몬스터 덱")]
    public int[] monsterDeck = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

    bool isShuffled = false;

    void Update()
    {


        // W - 첫 카드 <-> 마지막 카드 교체
        if (Input.GetKeyDown(KeyCode.W))
        {
            if (monsterDeck == null || monsterDeck.Length < 2) return;

            SwapAt(0, monsterDeck.Length - 1);
            isShuffled = false;

            Debug.Log("첫 번째 카드와 마지막 카드를 교체했습니다.");


        }

        // S - 카드 섞기
        if (Input.GetKeyDown(KeyCode.S)) ShuffleFisherYates();






        // Space - 대결
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (!isShuffled)
            {
                Debug.Log("대결 전에 S를 눌러 덱을 섞으세요.");
                return;
            }

            if (monsterDeck == null || monsterDeck.Length == 0) return;




            int myPower = monsterDeck[0];
            int bossPower = Random.Range(1, 11);



            Debug.Log("내 카드 : " + myPower + "\n보스 공격력 : " + bossPower);



            if (myPower > bossPower) Debug.Log("승리!");
            else if (myPower < bossPower) Debug.Log("패배!");
            else Debug.Log("무승부!");


        }



    }

    void SwapAt(int i, int j)
    {
        if (monsterDeck == null) return;


        if (i < 0 || i >= monsterDeck.Length) return;
        if (j < 0 || j >= monsterDeck.Length) return;
        if (i == j) return;


        int temp = monsterDeck[i];
        monsterDeck[i] = monsterDeck[j];
        monsterDeck[j] = temp;



    }

    void ShuffleFisherYates()
    {


        if (monsterDeck == null || monsterDeck.Length < 2) return;


        for (int i = monsterDeck.Length - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            SwapAt(i, randomIndex);


        }


        isShuffled = true;
        Debug.Log("덱을 섞었습니다!");
    }
}