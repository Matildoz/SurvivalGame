using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] float interactionCooldown = 1f;
    public float coolDownTimer;
    [SerializeField] GameObject playerHead;
    [SerializeField] LayerMask interactableLayer;
    [SerializeField] float pickUpRange;
    public IInteractable interactable;
    bool isTryingToInteract;

    [SerializeField] TextMeshProUGUI tooltipText;
    void Start()
    {
        coolDownTimer = interactionCooldown;
    }

    // Update is called once per frame
    void Update()
    {
       
    }

    private void FixedUpdate()
    {
        coolDownTimer-=Time.deltaTime;
        CheckForItem();
        if (isTryingToInteract)
        {          
            if(interactable!= null)
            {
                tooltipText.text = interactable.GetDescription();
                tooltipText.enabled = true;
                Debug.Log(interactable.GetDescription());
                if (interactable.CanInteract(gameObject) && coolDownTimer <= 0)
                {
                    interactable.Interact(gameObject);
                    coolDownTimer = interactionCooldown;
                    interactable = null;
                }
            }
           
          
        }
        else
        {
            interactable = null;
            tooltipText.enabled = false;
        }
    }
    void CheckForItem()
    {
        RaycastHit hit;
        if (Physics.Raycast(playerHead.transform.position, playerHead.transform.forward, out hit, pickUpRange, interactableLayer))
        {
            interactable = hit.collider.GetComponent<IInteractable>();
            Debug.Log("Tittar på ett föremål");    
     
        }
  
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if(context.started)
        {
            isTryingToInteract = true;         
        }
        else if(context.canceled)
        {
            isTryingToInteract = false;
        }
    }
 
}
