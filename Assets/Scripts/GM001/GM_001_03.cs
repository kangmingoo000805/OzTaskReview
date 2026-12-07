using UnityEngine;

public class GM_001_03 : MonoBehaviour
{
    void Start()
    {
        int a = 10;
        int b = 20;

        Swap(a, b);
        Debug.Log($"콜 바이 밸류 a = {a}, b = {b}"); 

        Swap(ref a, ref b);
        Debug.Log($"콜 바이 레퍼런스 a = {a}, b = {b}"); 
    }

    // 콜 바이 밸류
    void Swap(int a, int b)
    {
        int temp = a;
        a = b;
        b = temp;

        Debug.Log($"값 전달 함수 내부 a = {a}, b = {b}"); 
    }

    // 콜 바이 레퍼런스
    void Swap(ref int a, ref int b)
    {
        int temp = a;
        a = b;
        b = temp;
    }
}