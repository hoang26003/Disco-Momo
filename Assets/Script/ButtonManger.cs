using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ButtonManger : MonoBehaviour
{
    public Sprite musicOnSprite;  // Sprite khi nhạc bật
    public Sprite musicOffSprite; // Sprite khi nhạc tắt
    public Image musicButtonImage; // Image của button để thay đổi sprite

    private bool isMusicOn = true; // Trạng thái nhạc, mặc định là bật

    public void StartPress()
    {
        SceneManager.LoadScene("MenuLevel");
    }
    public void Lv1Press()
    {
        SceneManager.LoadScene("Level1");
    }
    public void Lv2Press()
    {
        SceneManager.LoadScene("Level2");
    }
    public void Lv3Press()
    {
        SceneManager.LoadScene("Level3");
    }
    public void Lv4Press()
    {
        SceneManager.LoadScene("Level4");
    }
    public void Lv5Press()
    {
        SceneManager.LoadScene("Level5");
    }
    public void Lv6Press()
    {
        SceneManager.LoadScene("Level6");
    }
    public void Lv7Press()
    {
        SceneManager.LoadScene("Level7");
    }
    public void Lv8Press()
    {
        SceneManager.LoadScene("Level8");
    }
    public void Lv9Press()
    {
        SceneManager.LoadScene("Level9");
    }
    public void BackPress()
    {
        SceneManager.LoadScene("MenuLevel");
    }
    public void HomePress()
    {
        SceneManager.LoadScene("Menu");
    }
    public void RestartPress() 
    {        
        string currentSceneName = SceneManager.GetActiveScene().name;

        SceneManager.LoadScene(currentSceneName);
    }
    public void ToggleMusic()
    {
        if (isMusicOn)
        {
            AudioListener.volume = 0; 
            musicButtonImage.sprite = musicOffSprite; 
        }
        else
        {
            AudioListener.volume = 1; 
            musicButtonImage.sprite = musicOnSprite; 
        }

        isMusicOn = !isMusicOn; 
    }
}
