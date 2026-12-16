using System.Collections.Generic;
using UnityEngine;

public class CardDeckManager : MonoBehaviour
{
    readonly string[] masterCards = { "용사", "마법사", "궁수", "도둑", "기사", "힐러", "드래곤", "슬라임", "골렘", "암살자" };
    List<string> playerDeck = new List<string>();



    void Start()
    {
        RefillDeck();
        ShuffleDeck();
        PrintDeck();
    }

    void Update()
    {
        // Space  - 카드 뽑기
        if (Input.GetKeyDown(KeyCode.Space))
        {


            if (playerDeck.Count > 0)
            {


                string drawnCard = playerDeck[0];
                Debug.Log("뽑은 카드 : " + drawnCard);

                playerDeck.RemoveAt(0);
                Debug.Log("덱에 남은 카드 : " + playerDeck.Count + "장");

            }

            else Debug.Log("덱이 비어 카드를 뽑을 수 없습니다. R을 눌러 리필하세요.");




        }








        // B - 슬라임 모두 버리기
        if (Input.GetKeyDown(KeyCode.B))
        {

            int removedCount = 0;

            for (int i = playerDeck.Count - 1; i >= 0; i--)
            {

                if (playerDeck[i] == "슬라임")
                {

                    playerDeck.RemoveAt(i);
                    removedCount++;



                }

            }



            Debug.Log("버린 슬라임 : " + removedCount + "장 / 남은 카드 : " + playerDeck.Count + "장");


        }





        // I - 긴급 카드 밑장빼기
        if (Input.GetKeyDown(KeyCode.I))
        {
            playerDeck.Insert(0, "EmergencyHeal");
            Debug.Log("EmergencyHeal 추가! 현재 카드 : " + playerDeck.Count + "장");

        }






        // R - 리필
        if (Input.GetKeyDown(KeyCode.R))
        {

            if (playerDeck.Count == 0)
            {
                RefillDeck();
                ShuffleDeck();
                PrintDeck();
            }
            else Debug.Log("덱에 카드가 아직 남아있습니다.");



        }



    }

    void RefillDeck()
    {

        playerDeck.Clear();

        while (playerDeck.Count < masterCards.Length)
        {

            int index = playerDeck.Count;
            playerDeck.Add(masterCards[index]);

        }


    }

    void ShuffleDeck()
    {

        for (int i = playerDeck.Count - 1; i >= 1; i--)
        {


            int j = Random.Range(0, i + 1);
            Swap(playerDeck, i, j);
        }



    }

    void Swap(List<string> list, int a, int b)
    {
        string temp = list[a];
        list[a] = list[b];
        list[b] = temp;
    }




    void PrintDeck()
    {
        Debug.Log("=== 현재 덱 (" + playerDeck.Count + "장) ===");

        int number = 1;

        foreach (string card in playerDeck)
        {
            Debug.Log(number + ". " + card);
            number++;

        }




    }






}
