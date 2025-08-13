using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Linq;

public class LevelManager : MonoBehaviour
{
    public Button[] levelButtons;  // Mảng các button màn chơi
    public string[] levelNames;    // Mảng tên các màn chơi ("Level1", "Level2", ...)

    public static LevelManager instance;

    void Awake()
    {
        // Đảm bảo chỉ có một instance của LevelManager
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);  // Nếu đã có instance, xóa đối tượng này
        }
    }

    void Start()
    {
        //PlayerPrefs.DeleteAll();
        //PlayerPrefs.Save();
        for (int i = 0; i < levelButtons.Length && i < levelNames.Length; i++)
        {
            Button btn = levelButtons[i];
            if (btn == null) continue;

            int index = i;
            string levelName = levelNames[i];

            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => OnLevelButtonClick(index));

            bool unlocked = IsLevelUnlocked(levelName);

            btn.interactable = unlocked;
        }
    }


    // Kiểm tra xem level đã được mở khóa hay chưa
    public bool IsLevelUnlocked(string levelName)
    {
        // Level1 luôn luôn mở
        if (levelName == "Level1")
        {
            return true;
        }

        // Kiểm tra các level còn lại trong PlayerPrefs
        return PlayerPrefs.GetInt(levelName, 0) == 1;  // Nếu giá trị là 1, nghĩa là level đã mở khóa
    }

    public void UnlockLevel(string levelName)
    {
        PlayerPrefs.SetInt(levelName, 1);  // Đặt giá trị là 1 để mở khóa level
        PlayerPrefs.Save(); // Lưu lại thay đổi
        Debug.Log("Mở khóa level: " + levelName);
    }



    // Phương thức này được gọi khi nhấn vào button level
    public void OnLevelButtonClick(int index)
    {
        string levelName = levelNames[index];
        if (IsLevelUnlocked(levelName))
        {
            Debug.Log("Mở màn chơi " + levelName);
            // Chuyển đến scene tương ứng (ví dụ: Level1, Level2, ...)
            SceneManager.LoadScene(levelName);
        }
        else
        {
            Debug.Log("Màn chơi này chưa mở khóa");
        }
    }
}
