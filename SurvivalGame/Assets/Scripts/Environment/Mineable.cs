using UnityEngine;

public class Mineable : MonoBehaviour, IInteractable
{    
    [SerializeField] ItemInstance itemInstance;
    [SerializeField] int interactionsLeft;

    [SerializeField] ParticleSystem particleSystem;
    [SerializeField] int resourcesLeft;
    void Start()
    {
        resourcesLeft = interactionsLeft;
    }

    // Update is called once per frame
    void Update()
    {

    }
    public bool CanInteract(GameObject player)
    {
        return true;
    }

    public string GetDescription()
    {
        return itemInstance.itemData.actionName;     
    }

    public void Interact(GameObject player)
    {
        if(itemInstance.itemData.type == ItemData.ItemTypes.food)
        {
            Inventory inventory = player.GetComponent<Inventory>();
            inventory.AddItem(itemInstance);            
            //player.GetComponent<PlayerStats>().ReduceHealth(-10);
            Destroy(gameObject);
        }    
        else
        {
            //Get resource
            TakeDamage(1);
            Inventory inventory = player.GetComponent<Inventory>();
            inventory.AddItem(itemInstance);
            //Play effects
            if (particleSystem != null)
            {
                particleSystem.Play();
            }
        }
        
   
    }
    public void TakeDamage(int amount)
    {
        resourcesLeft -= amount;
        if (resourcesLeft <= 0)
        {            
            Destroy(gameObject);            
        }
    }
   
}
