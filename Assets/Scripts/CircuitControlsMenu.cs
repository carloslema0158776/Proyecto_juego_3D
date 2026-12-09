using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CircuitControlsMenu : MonoBehaviour
{
    [SerializeField] private Button controlsButton;
    [SerializeField] private Button closeButton;
    [SerializeField] private GameObject guide;
    [SerializeField] private GameObject lapResult;
    [SerializeField] private FollowPlayer drivingCamera;

    private bool isOpen;
    private bool cameraWasEnabled;
    private float previousTimeScale;

    private void Awake()
    {
        guide.SetActive(false);
        controlsButton.onClick.AddListener(Open);
        closeButton.onClick.AddListener(Close);
    }

    private void Update()
    {
        bool showButton = !isOpen && !lapResult.activeSelf;
        if (controlsButton.gameObject.activeSelf != showButton)
            controlsButton.gameObject.SetActive(showButton);
        if (!Input.GetKeyDown(KeyCode.Escape))
            return;

        if (isOpen)
            Close();
        else
            Open();
    }

    private void Open()
    {
        if (isOpen || lapResult.activeSelf)
            return;

        isOpen = true;
        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        cameraWasEnabled = drivingCamera.enabled;
        drivingCamera.enabled = false;
        controlsButton.gameObject.SetActive(false);
        guide.SetActive(true);
        if (EventSystem.current)
            EventSystem.current.SetSelectedGameObject(closeButton.gameObject);
    }

    private void Close()
    {
        if (!isOpen)
            return;

        isOpen = false;
        Time.timeScale = previousTimeScale;
        if (drivingCamera)
            drivingCamera.enabled = cameraWasEnabled;
        if (guide)
            guide.SetActive(false);
        if (EventSystem.current && closeButton && EventSystem.current.currentSelectedGameObject == closeButton.gameObject)
            EventSystem.current.SetSelectedGameObject(null);
    }

    private void OnDisable()
    {
        Close();
    }

    private void OnDestroy()
    {
        if (controlsButton)
            controlsButton.onClick.RemoveListener(Open);
        if (closeButton)
            closeButton.onClick.RemoveListener(Close);
    }
}
