using UnityEngine;

public class Tree: MonoBehaviour, IInteractable
{
    [SerializeField] ItemInstance item;
    [SerializeField] int interactionsLeft;
 
    string requiredItem;
    [SerializeField] GameObject DestroyOnHarvest;
    [SerializeField] ParticleSystem particleSystem;
    [SerializeField] GameObject log;
    GameObject player;

   // public TreeFall treeFall;
   
    public bool CanInteract(GameObject player)
    {
       return true;
    }

    public string GetDescription()
    {
        return item.itemData.actionName;
    }

    public void Interact(GameObject player)
    {
        //Skada träd
        Debug.Log("Interacting");
        TakeDamage(1);
        Inventory inventory = player.GetComponent<Inventory>();
        inventory.AddItem(item);
        
        // Effekter från träd
        particleSystem.Play();
    }
    public void TakeDamage(int amount)
    {

         interactionsLeft -= amount;
        if(interactionsLeft <= 0)
        {                    
            if(DestroyOnHarvest != null)
            {
                Destroy(DestroyOnHarvest);
            }
         //treeFall.ActivateFallAnimation();
          // SpawnLogsAndSticks();
            Destroy(gameObject);
           // FellTree();
        }
    }


    public void SpawnLogsAndSticks()
    {
        Vector3 logOffset = transform.up * 0.3f;
        Instantiate(log, transform.position + logOffset, Quaternion.Euler(Random.Range(-4f, 2f), Random.Range(-2f, 2f), Random.Range(-2f, 2f)));
    }

 

}
