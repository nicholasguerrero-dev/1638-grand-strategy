using UnityEngine;
using UnityEngine.UIElements;

public class interfaceHandler : MonoBehaviour
{
    public Button createButton;
    public Button stateButton;
    public VisualElement editorMenu;
    public Label messageLabel;
    public TextField nameField;
    public EnumField provinceTypeEnum;

    public Coroutine messageCoroutine;

    public pixelPainter pixelPainter;
    public StatePainter statePainter;

    void Start()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        createButton = root.Q<Button>("createButton");
        createButton.clicked += pixelPainter.handleProvinceEditing;

        stateButton = root.Q<Button>("stateButton");
        stateButton.clicked += statePainter.toggleStateCreation;

        editorMenu = root.Q<VisualElement>("editorMenu");

        messageLabel = root.Q<Label>("messageLabel");

        nameField = root.Q<TextField>("nameField");

        provinceTypeEnum = root.Q<EnumField>("provinceTypeEnum");
        provinceTypeEnum.Init(province.provinceTypes.County);
    }

    public System.Collections.IEnumerator setMessage(string message, int seconds)
    {
        messageLabel.visible = true;
        messageLabel.text = message;

        yield return new WaitForSeconds(seconds);

        messageLabel.visible = false;
    }

    public void showMessage(string message, int seconds)
    {
        if (messageCoroutine != null)
        {
            StopCoroutine(messageCoroutine);
        }

        messageCoroutine = StartCoroutine(setMessage(message, seconds));
    }

    public bool isMouseOverUI()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        Vector2 mousePosition = Input.mousePosition;

        // Convert screen coordinates to UI Toolkit coordinates
        mousePosition.y = Screen.height - mousePosition.y;

        Vector2 panelPosition = RuntimePanelUtils.ScreenToPanel(root.panel, mousePosition);

        VisualElement element = root.panel.Pick(panelPosition);

        return element != null && element != root;
    }
}
