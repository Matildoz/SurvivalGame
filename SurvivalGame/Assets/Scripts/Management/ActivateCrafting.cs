using UnityEngine;

public class ActivateCrafting : MonoBehaviour
{
    bool isEnabled;
    public GameObject craftingUI;
    void Start()
    {
        isEnabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ManageUI()
    {
        if (!isEnabled)
        {
            craftingUI.SetActive(true);
            isEnabled = true;
        }
        else
        {
            craftingUI.SetActive(false);
            isEnabled = false;
        }
    }
}
