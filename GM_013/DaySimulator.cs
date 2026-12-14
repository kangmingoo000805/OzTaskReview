using UnityEngine;

public class DaySimulator : MonoBehaviour
{
    int playerHP = 100;
    int playerAtk = 10;
    int gold = 0;
    int trainingCount = 0;
    bool isBossDefeated = false;
    int explorationProgress = 0;

    void Update()
    {
        
        // spcae - 아침훈련 3번까지만.
        if (Input.GetKeyDown(KeyCode.Space) && playerHP > 0)
        {
            if (trainingCount < 3)
            {
                for (int i = 1; i <= 10; i++)
                {
                    Debug.Log("칼을 휘두릅니다! (" + i + "회)");
                }

                playerAtk += 5;
                trainingCount++;

                Debug.Log("아침 훈련 " + trainingCount + "/3 완료! 현재 공격력 : " + playerAtk);
            }
            else
            {
                Debug.Log("오늘 훈련 가능 횟수를 모두 소진했습니다.");
            }
        }





        // H - 황야 탐험
        if (Input.GetKeyDown(KeyCode.H) && playerHP > 0)
        {
            explorationProgress = 0;
            Debug.Log("황야 탐험을 시작합니다. 20%확률로 함정에 걸릴 수 있습니다.");

            while (explorationProgress < 100)
            {
                explorationProgress += 20;
                Debug.Log("탐험 진행도 : " + explorationProgress + "%");

                
                if (Random.Range(0, 10) < 2)
                {
                    playerHP -= 10;
                    Debug.Log("함정에 걸렸습니다! 10의 데미지를 입습니다!");
                    Debug.Log("현재 HP : " + playerHP);
                }

                if (playerHP <= 0)
                {
                    playerHP = 0;
                    Debug.Log("탐험 실패! 플레이어가 쓰러졌습니다.");
                    break;
                }
            }

            if (playerHP > 0)
            {
                gold += 50;
                Debug.Log("탐험 성공! 50골드를 획득했습니다.");
            }
        }

        // B - 보스전
        if (Input.GetKeyDown(KeyCode.B) && playerHP > 0)
        {
            if (isBossDefeated)
            {
                Debug.Log("이미 보스를 처치하여 처치할 보스가 없습니다.");
            }
            else
            {
                int bossHP = 100;
                bool isFirstAttack = true;

                Debug.Log("보스전을 시작합니다!");

                do
                {
                    bossHP -= playerAtk;
                    Debug.Log("보스에게 " + playerAtk + "의 피해를 입혔습니다!");



                    //최소 1번이니까 bool로 관리해서 한번은 살아있도록.
                    if (isFirstAttack && bossHP <= 0)
                    {
                        bossHP = 1;
                        Debug.Log("보스가 GM-013Task의 가호를 받아 즉사 위기에서 한번 버텨냅니다!");
                    }

                    isFirstAttack = false;

                    Debug.Log("보스가 반격합니다!");
                    playerHP -= 20;

                    if (playerHP < 0) playerHP = 0;
                    if (bossHP < 0) bossHP = 0;

                    Debug.Log("플레이어 HP : " + playerHP + "\n보스 HP : " + bossHP);
                }
                while (bossHP > 0 && playerHP > 0);

                if (bossHP == 0)
                {
                    isBossDefeated = true;
                    Debug.Log("보스를 처치했습니다!");
                }

                if (playerHP == 0)
                {
                    Debug.Log("플레이어가 쓰러졌습니다!");
                }
            }
        }

        // R - 현재 상태 확인
        if (Input.GetKeyDown(KeyCode.R))
        {
            Debug.Log(
                "현재 HP : " + playerHP +
                " / 공격력 : " + playerAtk +
                " / 골드 : " + gold +
                "\n오늘의 트레이닝 횟수 : (" + trainingCount + "/3)"
            );

            if (playerHP <= 20)
            {
                Debug.LogWarning("<color=red>휴식이 절실합니다.....</color>");
            }
        }
    }
}