using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

public class PlayerManager : MonoBehaviour
{
    [SerializeField] private float grappleLength;
    [SerializeField] private LayerMask grappleLayer;
    [SerializeField] private LineRenderer rope;
    [SerializeField] private Camera mainCamera; // Thêm tham chiếu đến camera chính
    [SerializeField] private float grappleCooldown = 0.5f; // Thời gian hồi giữa các lần bắn (giây)
    [SerializeField] private float grappleSpeed = 10f; // Tốc độ kéo dây

    private Vector3 grapplePoint;
    private DistanceJoint2D joint;
    private Touchscreen touchscreen; // Sử dụng Touchscreen thay cho Mouse

    private float lastGrappleTime = 0f; // Thời điểm lần bắn cuối cùng

    private int starCount = 0; // Số lượng sao đã bị phá
    private Collider2D barCollider; // Collider của đối tượng "Bar"
    private Tilemap barTilemap; // Tilemap của đối tượng "Bar"

    private void Start()
    {
        joint = gameObject.GetComponent<DistanceJoint2D>();
        joint.enabled = false;
        touchscreen = Touchscreen.current; // Khởi tạo đầu vào cảm ứng (touch).
        rope.enabled = false;

        if (mainCamera == null)
        {
            mainCamera = Camera.main; // Nếu không có tham chiếu, lấy camera chính
        }

        // Tìm collider và Tilemap của đối tượng "Bar"
        barCollider = GameObject.FindGameObjectWithTag("Bar")?.GetComponent<Collider2D>();
        barTilemap = GameObject.FindGameObjectWithTag("Bar")?.GetComponent<Tilemap>();
    }

    private void Update()
    {
        // Kiểm tra nếu có sự kiện chạm đầu tiên trên màn hình và đủ thời gian hồi
        if (touchscreen.primaryTouch.press.wasPressedThisFrame && Time.time >= lastGrappleTime + grappleCooldown)
        {
            Vector2 touchPosition = touchscreen.primaryTouch.position.ReadValue();
            ShootGrappleRay(touchPosition);
            lastGrappleTime = Time.time; // Cập nhật thời điểm bắn
        }

        // Kiểm tra nếu nút chạm đầu tiên trên màn hình được thả ra
        if (touchscreen.primaryTouch.press.wasReleasedThisFrame)
        {
            joint.enabled = false;
            rope.enabled = false;
        }

        // Kéo người chơi đến điểm grapple với tốc độ được điều chỉnh
        if (joint.enabled)
        {
            transform.position = Vector3.MoveTowards(transform.position, grapplePoint, grappleSpeed * Time.deltaTime); // Kéo người chơi đến grapple point
            rope.SetPosition(1, transform.position); // Cập nhật đầu dây còn lại với vị trí của người chơi
        }

        // Giới hạn vị trí của người chơi không đi ra ngoài camera
        ConstrainPlayerWithinCameraBounds();
    }

    private void ShootGrappleRay(Vector2 inputPosition)
    {
        // Bắn raycast từ vị trí người chơi hoặc vị trí cảm ứng
        RaycastHit2D hit = Physics2D.Raycast(
            origin: Camera.main.ScreenToWorldPoint(inputPosition),
            direction: Vector2.zero,
            distance: Mathf.Infinity,
            layerMask: grappleLayer);

        if (hit.collider != null) // Nếu raycast trúng vào đối tượng hợp lệ
        {
            grapplePoint = hit.point;
            grapplePoint.z = 0;
            joint.connectedAnchor = grapplePoint;
            joint.enabled = true;
            joint.distance = grappleLength;
            rope.SetPosition(0, grapplePoint); // Đầu tiên của dây luôn ở điểm kéo
            rope.enabled = true;
        }
    }

    private void ConstrainPlayerWithinCameraBounds()
    {
        // Lấy các giới hạn của camera trong không gian thế giới
        float camHeight = mainCamera.orthographicSize;
        float camWidth = camHeight * mainCamera.aspect;

        // Lấy vị trí của người chơi
        Vector3 playerPosition = transform.position;

        // Giới hạn vị trí của người chơi không đi ra ngoài camera
        playerPosition.x = Mathf.Clamp(playerPosition.x, -camWidth, camWidth);
        playerPosition.y = Mathf.Clamp(playerPosition.y, -camHeight, camHeight);

        // Cập nhật lại vị trí của người chơi
        transform.position = playerPosition;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Kiểm tra nếu đối tượng có tag "Star"
        if (collision.gameObject.CompareTag("Star"))
        {
            Destroy(collision.gameObject); // Xoá đối tượng khi va chạm
            starCount++; // Tăng số lượng sao đã phá

            // Nếu đã phá 3 sao, cho phép đi qua "Bar" và xoá tilemap
            if (starCount >= 3 && barCollider != null)
            {
                barCollider.isTrigger = true; // Đặt collider của "Bar" thành trigger
                if (barTilemap != null)
                {
                    Destroy(barTilemap.gameObject); // Xoá toàn bộ tilemap của "Bar"
                }
            }
        }
    }
}
