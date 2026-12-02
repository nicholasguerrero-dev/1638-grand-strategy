using UnityEngine;
using UnityEngine.UIElements;

public class cameraController:MonoBehaviour
{
    public float moveSpeed;
    public float fastMoveMultiplier;

    public float zoomSpeed;
    public float minZoom;
    public float maxZoom;

    public float minX;
    public float maxX;
    public float minZ;
    public float maxZ;

    public UIDocument UiDocument;
    private Camera cam;

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        if (IsTypingInUI()) return;

        HandleMovement();

        if (!IsMouseOverUI())
        {
            HandleZoom();
        }

        ClampPosition();
    }

    bool IsTypingInUI()
    {
        if (UiDocument == null)
            return false;

        var root = UiDocument.rootVisualElement;
        var focused = root.panel.focusController.focusedElement;

        return focused is TextField;
    }

    bool IsMouseOverUI()
    {
        if (UiDocument == null)
            return false;

        var root = UiDocument.rootVisualElement;

        if (root.panel == null)
            return false;

        Vector2 mousePosition = Input.mousePosition;
        mousePosition.y = Screen.height - mousePosition.y;

        Vector2 panelPosition =
            RuntimePanelUtils.ScreenToPanel(root.panel, mousePosition);

        VisualElement element = root.panel.Pick(panelPosition);

        return element != null && element != root;
    }

    void HandleMovement()
    {
        float speed = moveSpeed;

        if (Input.GetKey(KeyCode.LeftShift))
            speed *= fastMoveMultiplier;

        Vector3 direction = Vector3.zero;

        if (Input.GetKey(KeyCode.W)) direction += transform.up;
        if (Input.GetKey(KeyCode.S)) direction -= transform.up;
        if (Input.GetKey(KeyCode.D)) direction += transform.right;
        if (Input.GetKey(KeyCode.A)) direction -= transform.right;

        transform.position += direction.normalized * speed * (transform.position.y/50) * Time.deltaTime;
    }

    void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");

        transform.position += transform.forward.normalized * zoomSpeed * (transform.position.y/25) * scroll;
    }

    void ClampPosition()
    {
        Vector3 pos = transform.position;

        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.z = Mathf.Clamp(pos.z, minZ, maxZ);
        pos.y = Mathf.Clamp(pos.y, minZoom, maxZoom);

        transform.position = pos;
    }
}
