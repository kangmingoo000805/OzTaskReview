using UnityEngine;

public class GM_001_04 : MonoBehaviour
{
    void Start()
    {
        int currentHealth = 80;
        int maxHealth = 100;

        if (TryUsePotion(currentHealth, maxHealth, out int healedAmount))
        {
            currentHealth += healedAmount;
            Debug.Log($"회복량 : {healedAmount} / 현재 체력 : {currentHealth}");
        }
        else Debug.Log("이미 최대체력입니다.");
    }

    bool TryUsePotion(int currentHealth, int maxHealth, out int healAmount)
    {
        int missingHealth = maxHealth - currentHealth;

        if (missingHealth <= 0)
        {
            healAmount = 0;
            return false;
        }

        healAmount = Mathf.Min(30, missingHealth);
        return true;
    }
}