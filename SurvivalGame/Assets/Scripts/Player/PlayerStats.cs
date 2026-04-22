using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerStats : MonoBehaviour
{
    [SerializeField] AttentionVignette attentionVignette;
    [Header ("Hunger")]
    [SerializeField] Image hungerBar;
    public float maxHunger;
   [SerializeField] float currentHunger;
    public float CurrentHunger {get { return currentHunger; } set { currentHunger = value; } }
    [SerializeField] float hungerDrain;
    [SerializeField] float sprintHungerDrain;
   
    [Header("Thirst")]
    [SerializeField] Image thirstBar;
    public float maxThirst;   
    public float CurrentThirst { get { return currentThirst; } set { currentThirst = value; } }
    [SerializeField] float currentThirst;
    [SerializeField] float thirstDrain;
    [SerializeField] float sprintThirstDrain = 2;

    [Header("Health")]
    [SerializeField] Image healthBar;
    [SerializeField] float maxHealth;
    public float currentHealth;
    [SerializeField] float healthDrain;
    private PlayerMovement player;
    [SerializeField] UnityEvent playerDied;
    public float HealthPercent
    {
        get { return currentHealth / maxHealth; }
    }
    void Start()
    {       
        ResetStats();
        player = GameObject.FindWithTag("Player").GetComponent<PlayerMovement>();
    }

    // Update is called once per frame
    void Update()
    {       
        UpdateVignette();    
        UpdateHealthBar();
        DrainStats();
    }

    public void DrainHunger()
    {
        currentHunger -= Time.deltaTime * hungerDrain;        
    }
    public void UpdateHealthBar()
    {
        healthBar.fillAmount = currentHealth/maxHealth;
    }

    public void DrainStats()
    {       
        if (player.isSprinting) // Om spelaren springer ska hunger och törst gå ner snabbare
        {           
            currentThirst -= sprintThirstDrain * Time.deltaTime;
           
            currentHunger -= sprintHungerDrain * Time.deltaTime;
        }
        else
        {
            currentThirst -= thirstDrain * Time.deltaTime;
         
            currentHunger -= Time.deltaTime * hungerDrain;
        }

        if(currentHunger <= 0)
        {
            ReduceHealth(0.1f);
        }
        thirstBar.fillAmount = currentThirst / maxThirst;  // uppdaterar törst-baren
        hungerBar.fillAmount = currentHunger / maxHunger;
    }

    public void ResetStats()
    {
        currentHunger = maxHunger;
        currentThirst = maxThirst;
    }
    public void AddFullness(int amount)
    {
        currentHunger += amount;
        if(currentHunger >= maxHunger)
        {
            AddHealth(amount);
            currentHunger = maxHunger;
        }
    }

    public void AddHealth(int amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
    }
    public void ReduceHealth(float amount)
    {
        currentHealth-= amount;
        if (currentHealth < 0)
        {
            //Invoke player died
            playerDied.Invoke();
        }
    }
    public void DecreaseThirst(int amount)
    {
       currentThirst += amount;
        if (currentThirst > maxThirst)
        {
           currentThirst = maxThirst;
        }
    }
    public void UpdateVignette()
    {
        if (currentHealth <= maxHealth / 4)
        {
            attentionVignette.ActivateVignette();
        }
        else
        {
            attentionVignette.DeActivateVignette();
        }
    }
}
