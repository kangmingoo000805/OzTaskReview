using UnityEngine;

public class PatternMemoryGame : MonoBehaviour
{
    enum GameState
    {
        ShowingPattern,     // 패턴 보여주기
        WaitingForInput,    // 입력 기다리기
        RoundClear,         // 라운드 성공
        Finished            // 게임 종료

    }


    Color[] colors = { Color.red, Color.green, Color.blue, Color.yellow };
    int[] pattern = { 0, 1, 2, 3 };
    float[] showTimes = { 1.5f, 1f, 0.5f };






    Material cubeMaterial;
    GameState state;
    int roundIndex;
    int showIndex;
    int inputIndex;
    float timer;




    void Start()
    {
        Renderer cubeRenderer = GetComponent<Renderer>();

        if (cubeRenderer == null)
        {

            Debug.LogError("PatternMemoryGame을 Cube에 붙이세요.");
            enabled = false;
            return;


        }


        cubeMaterial = cubeRenderer.material;
        StartRound();


    }



    void Update()
    {

        switch (state)
        {
            case GameState.ShowingPattern:
                ShowPattern();
                break;


            case GameState.WaitingForInput:
                CheckInput();
                break;

            case GameState.RoundClear:
                timer -= Time.deltaTime;

                if (timer <= 0f)
                {
                    roundIndex++;
                    StartRound();
                }
                break;


            case GameState.Finished:
                if (Input.GetKeyDown(KeyCode.R))
                {
                    roundIndex = 0;
                    StartRound();
                }
                else if (Input.GetKeyDown(KeyCode.Q)) QuitGame();

                break;

        }



    }




    // 섞고 첫 번째 색을 표시
    void StartRound()
    {

        // 피셔 예이츠로 섞기
        for (int i = pattern.Length - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            int temp = pattern[i];
            pattern[i] = pattern[j];
            pattern[j] = temp;
        }




        showIndex = 0;
        inputIndex = 0;
        timer = showTimes[roundIndex];
        cubeMaterial.color = colors[pattern[showIndex]];
        state = GameState.ShowingPattern;


        Debug.Log((roundIndex + 1) + "라운드 시작! 색 순서를 기억하세요.");


    }

    // 타이머 끝나고 다음색 표시하기
    void ShowPattern()
    {
        timer -= Time.deltaTime;


        if (timer > 0f) return;


        showIndex++;


        if (showIndex >= pattern.Length)
        {

            cubeMaterial.color = Color.gray;
            state = GameState.WaitingForInput;
            Debug.Log("1~4 키로 기억한 순서를 입력하세요.");
            return;


        }


        cubeMaterial.color = colors[pattern[showIndex]];
        timer = showTimes[roundIndex];


    }

    // 입력하나 비교
    void CheckInput()
    {
        int selected;


        if (Input.GetKeyDown(KeyCode.Alpha1)) selected = 0;
        else if (Input.GetKeyDown(KeyCode.Alpha2)) selected = 1;
        else if (Input.GetKeyDown(KeyCode.Alpha3)) selected = 2;
        else if (Input.GetKeyDown(KeyCode.Alpha4)) selected = 3;
        else return;


        if (selected != pattern[inputIndex])
        {
            FinishGame(false);
            return;

        }


        cubeMaterial.color = colors[selected];
        inputIndex++;


        if (inputIndex < pattern.Length) return;


        if (roundIndex == showTimes.Length - 1)
        {
            FinishGame(true);
            return;


        }

        cubeMaterial.color = Color.green;
        Debug.Log((roundIndex + 1) + "라운드 성공!");
        timer = 1f;
        state = GameState.RoundClear;



    }




    void FinishGame(bool success)
    {

        state = GameState.Finished;


        if (success)
        {

            cubeMaterial.color = Color.green;
            Debug.Log("3라운드 모두 성공! R: 재시작 / Q: 종료");

        }
        else
        {
            cubeMaterial.color = Color.red;
            Debug.Log((roundIndex + 1) + "라운드 실패. R: 재시작 / Q: 종료");


        }



    }


    void QuitGame()
    {
        Application.Quit();
    }



}