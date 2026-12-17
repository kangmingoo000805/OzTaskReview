using System.Collections.Generic;
using UnityEngine;

public class WeightedLootSystem : MonoBehaviour
{
    string[] monsterPool = { "킬리네사", " 발리나크", "카멘", "어둠군단장 카멘" };
    string[] roomPool = { "파멸을 노래하는 대성당", "종말의 여울", "어둠의 바라트론", "바라트론의 핵" };

    Queue<string> monsterQueue = new Queue<string>();
    Stack<string> travelHistory = new Stack<string>();

    string[] itemNames = { "세공가능한 팔찌", "군단장 카드", "유물 각인서", "에스더의 기운" };
    int[] weights = { 700, 200, 90, 10 };

    Stack<string> lootHistory = new Stack<string>();
    int undoLeft = 3;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.S)) Scout();
        if (Input.GetKeyDown(KeyCode.A)) Fight();
        if (Input.GetKeyDown(KeyCode.M)) Move();
        if (Input.GetKeyDown(KeyCode.B)) Retreat();

        if (Input.GetKeyDown(KeyCode.D)) Draw();
        if (Input.GetKeyDown(KeyCode.U)) Undo();
    }

    void Scout()
    {

        int index = Random.Range(0, monsterPool.Length);
        string monster = monsterPool[index];



        monsterQueue.Enqueue(monster);
        Debug.Log("[조우] 멀리서 " + monster + "이(가) 나타났습니다!");


    }

    void Fight()
    {
        if (monsterQueue.Count == 0)
        {
            Debug.Log("[전투] 발견한 몬스터가 없습니다.");
            return;

        }


        string monster = monsterQueue.Dequeue();

        Debug.Log("[전투] " + monster + "을(를) 처치했습니다! 남은 적: " + monsterQueue.Count + "마리");


    }

    void Move()
    {

        int index = Random.Range(0, roomPool.Length);


        string room = roomPool[index];


        travelHistory.Push(room);
        Debug.Log("[이동] " + room + "에 진입했습니다. (총 이동 거리: " + travelHistory.Count + ")");


    }

    void Retreat()
    {


        if (travelHistory.Count > 0) travelHistory.Pop();
        if (travelHistory.Count == 0)
        {
            Debug.Log("던전 입구까지 돌아왔습니다. 더 이상 퇴각할 수 없습니다.");
            return;
        }



        string previousRoom = travelHistory.Peek();
        Debug.Log("[퇴각] " + previousRoom + "으로 돌아왔습니다.");



    }

    void Draw()
    {
        int totalWeight = 0;

        for (int i = 0; i < weights.Length; i++) totalWeight += weights[i];






        int random = Random.Range(0, totalWeight);
        int cumulativeWeight = 0;


        for (int i = 0; i < weights.Length; i++)
        {


            cumulativeWeight += weights[i];


            if (cumulativeWeight > random)
            {

                string item = itemNames[i];
                lootHistory.Push(item);
                Debug.Log("획득: " + item + " (random=" + random + ")");
                break;


            }

        }



    }



    void Undo()
    {

        if (lootHistory.Count == 0)
        {
            Debug.Log("취소할 아이템이 없습니다.");
            return;
        }



        if (undoLeft == 0)
        {
            Debug.Log("Undo 횟수를 모두 사용했습니다.");
            return;
        }

        string removedItem = lootHistory.Pop();
        undoLeft--;

        Debug.Log("취소: " + removedItem + " / 남은 Undo: " + undoLeft);

        Draw();

    }


}