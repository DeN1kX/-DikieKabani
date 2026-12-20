using UnityEngine;

class PlayerCondition : MonoBehaviour
{   

    [Header("Player settings: ")]
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;
    [SerializeField] private float maxOxygen = 100f;
    private float currentOxygen;
    private bool isDead;
    [SerializeField] private bool depletedZoneOxygen = false; //зона разряженного воздух типа кислород должен тратиться
    [SerializeField] private float depletedOxygenAmount = 1f; //количество затрачиваемого кислорода в зоне разряженной атмосферы
    private PlayerController playerController;
    

    public float MaxHealth{
        get{return maxHealth;}
    }

    public float CurrentHealth{
        get{return currentHealth;}
    }

    public float MaxOxygen{
        get{return maxOxygen;}
    }

    public float CurrentOxygen{
        get{return currentOxygen;}
        private set{currentOxygen = value;}
    }

    public bool IsDead{
        get{return isDead;}
        private 
        set{isDead = value;}
    } 

    
    
    private void Awake(){
        currentHealth = maxHealth;
        currentOxygen = maxOxygen;
        playerController = GetComponent<PlayerController>();
        
    }
    
    private void Update(){
        if (!isDead && depletedZoneOxygen){
             DepletedOxygen(depletedOxygenAmount);
             //Debug.Log($"Текущее кол-во кислорода: {currentOxygen}");

        } 

        if (!playerController.IsSprinting && !depletedZoneOxygen){
             RefillOxygen(2.5f);
        }

        if (playerController.IsSprinting && !isDead && playerController.IsMoving){ 
            DepletedOxygen(5f);
            
        } 

    }

    public void TakeDamage(float damage){
        if (damage > 0 && !isDead){
            currentHealth -= damage;
            if (currentHealth <= 0){
                isDead = true;
                currentHealth = 0;
            }
        }
    }

    public void DepletedOxygen(float depletedOxygenSpeed){
        if (!isDead){
            currentOxygen -= depletedOxygenSpeed * Time.deltaTime;
            if (currentOxygen < 0){
                TakeDamage(5f * Time.deltaTime);
                //Debug.Log($"Получен урон, оставшееся кол-во хп: {currentHealth}");
                currentOxygen = 0;
            }
        }
    }

    public void RefillOxygen(float RecoverySpeed){
        RecoverySpeed = RecoverySpeed * Time.deltaTime;
        currentOxygen += RecoverySpeed;
        currentOxygen = Mathf.Clamp(currentOxygen, 0f, 100f);
    }

    public void RefillOxygen()
    {
        currentOxygen = 100f;
    }
}