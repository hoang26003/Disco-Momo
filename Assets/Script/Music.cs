using UnityEngine;

public class Music : MonoBehaviour
{
    private static Music instance; // Biến singleton để tham chiếu AudioManager

    void Awake()
    {
        // Kiểm tra xem instance đã tồn tại chưa
        if (instance == null)
        {
            instance = this; // Nếu chưa có instance, gán instance là đối tượng hiện tại
            DontDestroyOnLoad(gameObject); // Giữ đối tượng này khi chuyển scene
        }
        else
        {
            Destroy(gameObject); // Nếu đã có instance, hủy đối tượng mới tạo để tránh trùng lặp
        }
    }
}
