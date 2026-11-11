using UnityEngine;
using UnityEngine.UI;

public class VolumeManager : MonoBehaviour
{
    public Slider volumeSlider;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (!PlayerPrefs.HasKey("savedVolume"))
        {
            PlayerPrefs.SetFloat("savedVolume", 1);
            Load();
        }
        else
        {
            Load();
        }
    }

    public void ChangeVolume()
    {
        AudioListener.volume = volumeSlider.value;
        Save();
    }

    void Load()
    {
        volumeSlider.value = PlayerPrefs.GetFloat("savedVolume");
        AudioListener.volume = volumeSlider.value;
    }

    void Save()
    {
        PlayerPrefs.SetFloat("savedVolume", volumeSlider.value);
    }
}
