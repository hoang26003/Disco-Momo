using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerProgress : MonoBehaviour
{
    public Sprite completedSprite; // Tham chiếu sprite mới cho đối tượng "Complete"
    private SpriteRenderer spriteRenderer;

    private void Start()
    {
        spriteRenderer = GameObject.FindWithTag("Complete").GetComponent<SpriteRenderer>(); // Lấy SpriteRenderer của GameObject có tag "Complete"
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Complete"))
        {
            // Đổi sprite của GameObject "Complete"
            if (spriteRenderer != null)
            {
                spriteRenderer.sprite = completedSprite;
            }

            // Lấy tên cấp độ hiện tại và cấp độ tiếp theo
            string currentLevel = SceneManager.GetActiveScene().name;
            string nextLevel = GetNextLevel(currentLevel);

            // Lưu thông tin về cấp độ đã hoàn thành
            if (!string.IsNullOrEmpty(nextLevel))
            {
                PlayerPrefs.SetInt(nextLevel, 1);
                PlayerPrefs.Save();
            }

            if (currentLevel == "Level1")
            {
                PlayerPrefs.SetInt("Level1", 1);
                PlayerPrefs.Save();
            }

            // Chờ 2 giây trước khi chuyển qua scene MenuLevel
            StartCoroutine(WaitAndLoadMenu());
        }
    }

    private string GetNextLevel(string currentLevel)
    {
        switch (currentLevel)
        {
            case "Level1": return "Level2";
            case "Level2": return "Level3";
            case "Level3": return "Level4";
            case "Level4": return "Level5";
            case "Level5": return "Level6";
            case "Level6": return "Level7";
            case "Level7": return "Level8";
            case "Level8": return "Level9";
            default: return null;
        }
    }

    // Coroutine để chờ 2 giây trước khi chuyển qua MenuLevel
    private IEnumerator WaitAndLoadMenu()
    {
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene("MenuLevel");
    }
}
