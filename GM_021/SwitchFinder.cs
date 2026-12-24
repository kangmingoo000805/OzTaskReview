using UnityEngine;

public class SwitchFinder : MonoBehaviour
{
    [SerializeField] Renderer[] switches = new Renderer[3];

    const int TotalRounds = 10;
    const float ResultTime = 1f;

    int round = 0;
    int correctIndex;
    int correctCount = 0;
    bool canSelect = false;

    void Start()
    {
        if (switches == null || switches.Length != 3)
        {

            Debug.LogError("Switches 배열에 스위치 3개를 등록하세요.");
            enabled = false;
            return;

        }


        for (int i = 0; i < switches.Length; i++)
        {

            if (switches[i] == null)
            {

                Debug.LogError((i + 1) + "번 스위치를 등록하세요.");
                enabled = false;
                return;

            }
        }

        StartRound();

    }

    void Update()
    {
        if (!canSelect) return;

        if (Input.GetKeyDown(KeyCode.C)) Debug.Log("[치트] 정답 인덱스: " + correctIndex + " / 누를 키: " + (correctIndex + 1));


        if (Input.GetKeyDown(KeyCode.Alpha1)) SelectSwitch(0);
        else if (Input.GetKeyDown(KeyCode.Alpha2)) SelectSwitch(1);
        else if (Input.GetKeyDown(KeyCode.Alpha3)) SelectSwitch(2);


    }

    
    void StartRound()
    {

        round++;
        correctIndex = Random.Range(0, switches.Length);

        for (int i = 0; i < switches.Length; i++) switches[i].material.color = Color.gray;


        canSelect = true;
        Debug.Log("[" + round + "/" + TotalRounds + "] 1, 2, 3 중 하나를 누르세요.");


    }

    
    void SelectSwitch(int selectedIndex)
    {

        canSelect = false;
        bool isCorrect = selectedIndex == correctIndex;


        Color resultColor;


        if (isCorrect)
        {

            correctCount++;
            resultColor = Color.green;
            Debug.Log("정답!");



        }

        else
        {
            resultColor = Color.red;
            Debug.Log("틀렸습니다!");


        }

        Renderer selectedSwitch = switches[selectedIndex];
        selectedSwitch.material.color = resultColor;


        Vector3 lineStart = transform.position + Vector3.up * 2f;
        Vector3 lineEnd = selectedSwitch.transform.position;
        Debug.DrawLine(lineStart, lineEnd, resultColor, ResultTime, false);


        if (round == TotalRounds)
        {
            int accuracy = correctCount * 100 / TotalRounds;
            Debug.Log("게임 종료! 정답: " + correctCount + "/" + TotalRounds + " / 정답률: " + accuracy + "%");

            return;

        }

        Invoke(nameof(StartRound), ResultTime);

    }
}