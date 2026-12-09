using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CircuitLap : MonoBehaviour
{
    [SerializeField] private Rigidbody player;
    [SerializeField] private FollowPlayer drivingCamera;
    [SerializeField] private Transform finishLine;
    [SerializeField] private Transform[] checkpoints;
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private Text timeLabel;
    [SerializeField] private Button restartButton;

    private const float GateHalfWidth = 7.4f;
    private Vector3 previousPosition;
    private bool started;
    private bool finished;
    private bool restarting;
    private int nextCheckpoint;
    private float lapTime;
    private float previousTimeScale;

    private void Awake()
    {
        previousPosition = player.position;
        resultPanel.SetActive(false);
        restartButton.onClick.AddListener(Restart);
    }

    private void FixedUpdate()
    {
        if (finished)
            return;

        if (started)
            lapTime += Time.fixedDeltaTime;

        Vector3 current = player.position;
        Transform gate = !started || nextCheckpoint == checkpoints.Length
            ? finishLine
            : checkpoints[nextCheckpoint];
        bool crossed = CrossedGate(gate, previousPosition, current);
        previousPosition = current;
        if (!crossed)
            return;

        if (!started)
        {
            started = true;
            return;
        }

        if (nextCheckpoint < checkpoints.Length)
        {
            nextCheckpoint++;
            return;
        }

        CompleteLap();
    }

    private void Update()
    {
        if (finished && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)))
            Restart();
    }

    private static bool CrossedGate(Transform gate, Vector3 previous, Vector3 current)
    {
        Vector3 origin = gate.position;
        Vector3 forward = gate.forward;
        float before = Vector3.Dot(previous - origin, forward);
        float after = Vector3.Dot(current - origin, forward);
        if (before >= 0f || after < 0f)
            return false;

        Vector3 crossing = Vector3.Lerp(previous, current, -before / (after - before));
        Vector3 offset = crossing - origin;
        return Mathf.Abs(Vector3.Dot(offset, gate.right)) <= GateHalfWidth && Mathf.Abs(offset.y) <= 4f;
    }

    private void CompleteLap()
    {
        finished = true;
        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        if (drivingCamera)
            drivingCamera.enabled = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        var time = System.TimeSpan.FromSeconds(lapTime);
        timeLabel.text = $"TIEMPO DE VUELTA  {(int)time.TotalMinutes:00}:{time.Seconds:00}.{time.Milliseconds / 10:00}";
        resultPanel.SetActive(true);
        if (EventSystem.current)
            EventSystem.current.SetSelectedGameObject(restartButton.gameObject);
    }

    private void Restart()
    {
        if (!finished || restarting)
            return;

        restarting = true;
        Time.timeScale = previousTimeScale;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnDestroy()
    {
        if (restartButton)
            restartButton.onClick.RemoveListener(Restart);
        if (finished && !restarting)
            Time.timeScale = previousTimeScale;
    }
}
