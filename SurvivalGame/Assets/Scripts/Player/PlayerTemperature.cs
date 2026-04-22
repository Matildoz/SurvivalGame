using UnityEngine;

public class PlayerTemperature : MonoBehaviour
{
    public PlayerStats playerStats;
    public int neededTemperature;
    float playerTemperature;
    int biomeTemp;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        UpdateTemperature();
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Snow")
        {
           biomeTemp = other.gameObject.GetComponent<Temperature>().currentTemperature;           
           playerTemperature = biomeTemp;
        }
        else if(other.tag == "biome")
        {
           playerTemperature = neededTemperature;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Snow")
        {
            playerTemperature = neededTemperature;
        }

    }

    public void UpdateTemperature()
    {
        if (playerTemperature < neededTemperature)
        {
            playerStats.currentHealth += playerTemperature/10;
        }
      
      
    }
}
