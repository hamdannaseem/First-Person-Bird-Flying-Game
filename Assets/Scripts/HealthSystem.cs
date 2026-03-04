using UnityEngine;
using UnityEngine.UI;

public class HealthSystem : MonoBehaviour
{

    public int PlayerHealth = 100;
    public static HealthSystem Instance;
    public Slider HealthUI;
    public Animator Wings,Legs;
    void Awake()
    {
        Instance = this;
    }
    public void DecreaseHealth(int Decrement)
    {
        PlayerHealth -= Decrement;
        UpdateUI();
        if (PlayerHealth < 1)
        {
            Die();
        }
    }
    public void HealthPickup()
    {
        PlayerHealth = 100;
        UpdateUI();
    }
    void UpdateUI()
    {
        HealthUI.value = PlayerHealth / 100;
    }
    void Die()
    {
        PlayerController.Instance.enabled = false;
        Wings.SetBool("Dead", true);
        Legs.SetBool("Dead", true);
    }
}
