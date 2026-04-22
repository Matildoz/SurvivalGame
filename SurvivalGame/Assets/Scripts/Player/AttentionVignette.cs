using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class AttentionVignette : MonoBehaviour
{
    private Volume volume;
    private Vignette vignette;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {       
        volume = GetComponent<Volume>();
        volume.profile.TryGet(out  vignette);       
    }

   

   public void ActivateVignette()
    {
        vignette.intensity.value = 0.4f;
    }
    public void DeActivateVignette()
    {
        vignette.intensity.value = 0f;
    }
}
