using UnityEngine;

public class OverheatSystem : MonoBehaviour
{
    const float MaxHeat = 100f;
    const float HeatRate = 30f;
    const float CoolRate = 25f;
    const float OverheatThreshold = 80f;
    const float RecoveryThreshold = 20f;
    const float OverheatDelay = 2f;

    float heat = 0f;
    bool isOverheated = false;
    float overheatTime = 0f;






    Material playerMaterial;
    Vector3 originalScale;
    Quaternion originalRotation;





    void Start()
    {
        Renderer playerRenderer = GetComponent<Renderer>();

        if (playerRenderer == null)
        {

            Debug.LogError("OverheatSystem을 렌더러가 있는 도형에 붙이세요.");
            enabled = false;
            return;


        }


        playerMaterial = playerRenderer.material;
        originalScale = transform.localScale;
        originalRotation = transform.localRotation;

        UpdateVisuals(false);


    }

    void Update()
    {
        float previousHeat = heat;

        if (isOverheated)
        {
            if (overheatTime < OverheatDelay) overheatTime += Time.deltaTime;
            else heat -= CoolRate * Time.deltaTime;

        }
        else if (Input.GetKey(KeyCode.Space)) heat += HeatRate * Time.deltaTime;

        else heat -= CoolRate * Time.deltaTime;


        heat = Mathf.Clamp(heat, 0f, MaxHeat);


        if (!isOverheated && heat >= OverheatThreshold)
        {
            isOverheated = true;
            overheatTime = 0f;

            Debug.Log("과열되었습니다! 2초 뒤 자동으로 냉각됩니다.");


        }
        else if (isOverheated && heat <= RecoveryThreshold)
        {
            isOverheated = false;

            Debug.Log("과열상태 해제!");

        }

        UpdateVisuals(heat > previousHeat);




    }

    void UpdateVisuals(bool isHeating)
    {
        if (heat >= 80f) playerMaterial.color = Color.red;
        else if (heat >= 40f) playerMaterial.color = Color.yellow;
        else playerMaterial.color = Color.blue;




        float scaleMultiplier = Mathf.Lerp(1f, 1.4f, heat / MaxHeat);
        transform.localScale = originalScale * scaleMultiplier;



        if (isHeating)
        {

            float angle = Mathf.Sin(Time.time * 20f) * 5f;
            transform.localRotation = originalRotation * Quaternion.Euler(0f, angle, 0f);


        }
        else
        {
            transform.localRotation = originalRotation;



        }
    }
}