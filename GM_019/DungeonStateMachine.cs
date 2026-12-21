using System.Collections.Generic;
using UnityEngine;

public class DungeonStateMachine : MonoBehaviour
{

    public enum GameState
    {
        Title,      // 시작 화면
        Town,       // 마을
        Shop,       // 상점
        Inventory,  // 인벤토리
        QuestBoard, // 퀘스트 게시판
        Rest,       // 휴식
        Dungeon,    // 던전
        Battle,     // 전투
        Reward,     // 보상
        GameOver    // 게임 종료
    }


    public enum Command
    {
        Start,         //게임 시작
        GoShop,        //상점으로 이동
        GoInventory,   //인벤토리로 이동
        GoQuestBoard,  //퀘스트 게시판으로 이동
        GoRest,        //휴식으로 이동
        GoDungeon,     //던전으로 이동
        AcceptQuest,   //퀘스트 수락
        CancelQuest,   //퀘스트 취소
        Sleep,         //휴식
        Back,          //이전 상태로 복귀
        Enter,         //전투 진입
        Attack,        //공격
        Claim          //보상 받기
    }




    [SerializeField]
    Command[] commandSequence =
    {
        Command.Start,          // 게임 시작
        Command.GoQuestBoard,   // 퀘스트 게시판으로 이동
        Command.AcceptQuest,    // 퀘스트 수락
        Command.Back,           // 이전 상태로 복귀
        Command.GoDungeon,      // 던전으로 이동
        Command.Enter,          // 전투 진입
        Command.Attack,         // 공격
        Command.Attack,         // 공격
        Command.Attack,         // 공격
        Command.Claim           // 보상 받기
    };

    Queue<Command> commands = new Queue<Command>();
    Stack<GameState> history = new Stack<GameState>();



    GameState state = GameState.Title;
    int hp = 12;
    int maxHp = 30;
    int gold = 10;
    bool hasQuest = false;




    int[] dungeonWaves = { 10, 15, 20 };
    int currentWaveIndex = 0;
    int enemyHp;




    // 인스펙터 명령설정 하나씩 넣기
    void Start()
    {

        foreach (Command command in commandSequence) commands.Enqueue(command);


    }






    // Space로 명령하나 실행
    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Space)) return;




        if (commands.Count == 0)
        {
            Debug.Log("남은 명령이 없습니다.");
            return;
        }




        Command command = commands.Dequeue();

        Debug.Log("[" + state + "] " + command);


        Handle(command);
        Debug.Log("[상태] " + state + " / HP " + hp + "/" + maxHp + " / 골드 " + gold);


    }






    void Handle(Command command)
    {
        if (command == Command.Back)
        {
            GoBack();
            return;
        }

        switch (state)
        {



            case GameState.Title:
                if (command == Command.Start)
                {
                    state = GameState.Town;
                    return;
                }
                break;



            case GameState.Town:
                switch (command)
                {
                    case Command.GoShop: Open(GameState.Shop); return;
                    case Command.GoInventory: Open(GameState.Inventory); return;
                    case Command.GoQuestBoard: Open(GameState.QuestBoard); return;
                    case Command.GoRest: Open(GameState.Rest); return;
                    case Command.GoDungeon: Open(GameState.Dungeon); return;
                }
                break;




            case GameState.QuestBoard:
                if (command == Command.AcceptQuest)
                {
                    hasQuest = true;
                    Debug.Log("퀘스트를 수락했습니다.");
                    return;
                }

                if (command == Command.CancelQuest)
                {
                    hasQuest = false;
                    Debug.Log("퀘스트를 취소했습니다.");
                    return;
                }
                break;




            case GameState.Rest:
                if (command == Command.Sleep)
                {
                    Sleep();
                    return;
                }
                break;




            case GameState.Dungeon:
                if (command == Command.Enter)
                {
                    if (currentWaveIndex >= dungeonWaves.Length)
                    {
                        Debug.Log("모든 웨이브를 클리어했습니다.");
                        return;
                    }

                    enemyHp = dungeonWaves[currentWaveIndex];
                    state = GameState.Battle;
                    Debug.Log((currentWaveIndex + 1) + "웨이브 시작 / 적 HP " + enemyHp);
                    return;
                }
                break;




            case GameState.Battle:
                if (command == Command.Attack)
                {
                    Attack();
                    return;
                }

                break;

            case GameState.Reward:
                if (command == Command.Claim)
                {

                    int bonus = hasQuest ? 10 : 0;
                    gold += 15 + bonus;
                    Debug.Log("보상 골드 +" + (15 + bonus) + " (기본 15 + 퀘스트 " + bonus + ")");
                    state = GameState.Dungeon;
                    return;
                }

                break;
        }



        Debug.Log("현재 상태에서 사용할 수 없는 명령입니다.");



    }




    // 스택에 저장 후 다음으로 이동
    void Open(GameState next)
    {

        history.Push(state);
        state = next;
    }




    // 뒤로가기가 가능하면 돌아가기
    void GoBack()
    {



        switch (state)
        {
            case GameState.Shop:
            case GameState.Inventory:
            case GameState.QuestBoard:
            case GameState.Rest:
            case GameState.Dungeon:



                if (history.Count > 0)
                {
                    state = history.Pop();
                    Debug.Log(state + "로 돌아갑니다.");
                }
                else
                {
                    Debug.Log("돌아갈 곳이 없습니다.");
                }
                break;

            default:
                Debug.Log("현재 상태에서는 Back을 사용할 수 없습니다.");
                break;
        }



    }



    // 3골드 8회복
    void Sleep()
    {
        if (gold < 3)
        {
            Debug.Log("휴식 실패: 골드가 부족합니다.");
            return;
        }

        gold -= 3;
        hp = Mathf.Clamp(hp + 8, 0, maxHp);
        Debug.Log("휴식 완료 : 현재 HP: " + hp);
    }




    // 공격, 승리, 반격, 게임 오버
    void Attack()
    {
        enemyHp -= 4;

        if (enemyHp <= 0)
        {
            currentWaveIndex++;
            state = GameState.Reward;

            Debug.Log(currentWaveIndex + "웨이브 승리!");

            if (currentWaveIndex == 2)
            {
                Debug.Log("[CLEAR] 오늘의 과제 목표 달성!");
            }
            return;
        }






        hp -= 2;
        Debug.Log("적 HP: " + enemyHp + " / 반격 피해: 2");



        if (hp <= 0)
        {
            hp = 0;
            state = GameState.GameOver;
            Debug.Log("게임 오버");
        }


    }




}