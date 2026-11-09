using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    [SerializeField] private PlayerCondition playerConditionHud;
    [SerializeField] private Image healthFill;
    [SerializeField] private Image oxygenFill;
    
    void Update()
    {
        healthFill.fillAmount = playerConditionHud.CurrentHealth / playerConditionHud.MaxHealth;
        oxygenFill.fillAmount = playerConditionHud.CurrentOxygen / playerConditionHud.MaxOxygen;
    }
}
