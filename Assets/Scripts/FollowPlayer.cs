using UnityEngine;

[RequireComponent(typeof(Camera))]
public class FollowPlayer : MonoBehaviour
{
    public Transform player;
    public Vector3 offset = new Vector3(0f, 5f, -8f);

    [SerializeField] private Vector3 driverOffset = new Vector3(0f, 2.65f, 0.9f);
    [SerializeField, Range(1f, 179f)] private float driverFieldOfView = 70f;
    [SerializeField, Min(0f)] private float lookAhead;
    [SerializeField, Min(0f)] private float smoothing;
    [SerializeField] private Transform overview;
    [SerializeField] private Vector2 overviewExtents;
    [SerializeField, Min(0.1f)] private float orbitSensitivity = 5f;

    private Camera followCamera;
    private float rearFieldOfView;
    private bool driverView;
    private bool aerialView;
    private bool lookingBack;
    private bool snap = true;
    private bool orbiting;
    private float orbitYaw;
    private float orbitPitch;
    private float zoom = 1f;
    private Vector3 cameraVelocity;

    private void Awake()
    {
        followCamera = GetComponent<Camera>();
        rearFieldOfView = followCamera.fieldOfView;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.X))
            ToggleView();
        if (overview && Input.GetKeyDown(KeyCode.V))
            ToggleOverview();

        SetLookBack(Input.GetKey(KeyCode.C));
        if (lookingBack || driverView || aerialView)
            return;

        if (Input.GetKeyDown(KeyCode.F))
            ResetOrbit();
        if (Input.GetMouseButtonDown(1))
        {
            orbiting = true;
            Cursor.lockState = CursorLockMode.Locked;
        }
        if (orbiting && (!Input.GetMouseButton(1) || Cursor.lockState != CursorLockMode.Locked))
            ReleaseOrbit();

        Vector2 drag = orbiting
            ? new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y"))
            : Vector2.zero;
        ApplyOrbitInput(drag, Input.mouseScrollDelta.y);
    }

    private void OnDisable()
    {
        SetLookBack(false);
        ReleaseOrbit();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
        {
            SetLookBack(false);
            ReleaseOrbit();
        }
    }

    private void SetLookBack(bool held)
    {
        if (lookingBack == held)
            return;

        lookingBack = held;
        snap = true;
        if (held)
            ReleaseOrbit();
    }

    private void ApplyOrbitInput(Vector2 drag, float wheel)
    {
        orbitYaw = Mathf.Repeat(orbitYaw + drag.x * orbitSensitivity + 180f, 360f) - 180f;
        orbitPitch = Mathf.Clamp(orbitPitch + drag.y * orbitSensitivity, -12f, 54f);
        zoom = Mathf.Clamp(zoom - wheel * 0.10f, 0.65f, 1.9f);
    }

    private void ReleaseOrbit()
    {
        if (!orbiting)
            return;

        orbiting = false;
        if (Cursor.lockState == CursorLockMode.Locked)
            Cursor.lockState = CursorLockMode.None;
    }

    private void ResetOrbit()
    {
        orbitYaw = 0f;
        orbitPitch = 0f;
        zoom = 1f;
        snap = true;
    }

    private void ToggleView()
    {
        ReleaseOrbit();
        aerialView = false;
        driverView = !driverView;
        snap = true;
    }

    private void ToggleOverview()
    {
        ReleaseOrbit();
        aerialView = !aerialView;
        snap = true;
    }

    private void LateUpdate()
    {
        if (!player)
            return;

        if (lookingBack)
        {
            followCamera.orthographic = false;
            followCamera.fieldOfView = rearFieldOfView;
            transform.position = player.TransformPoint(new Vector3(offset.x, offset.y, -offset.z));
            transform.LookAt(player.position - player.forward * lookAhead + Vector3.up * 1.5f);
            return;
        }

        followCamera.orthographic = aerialView;
        if (aerialView)
        {
            followCamera.orthographicSize = Mathf.Max(overviewExtents.y, overviewExtents.x / followCamera.aspect);
            transform.SetPositionAndRotation(overview.position, Quaternion.Euler(90f, 0f, 0f));
            return;
        }

        followCamera.fieldOfView = driverView ? driverFieldOfView : rearFieldOfView;
        if (driverView)
        {
            transform.SetPositionAndRotation(
                player.TransformPoint(driverOffset),
                player.rotation * Quaternion.Euler(4f, 0f, 0f));
            return;
        }

        Vector3 orbitOffset = Quaternion.Euler(orbitPitch, orbitYaw, 0f) * (offset * zoom);
        Vector3 desired = player.position + player.rotation * orbitOffset;
        if (snap || smoothing == 0f || orbiting)
        {
            transform.position = desired;
            cameraVelocity = Vector3.zero;
            snap = false;
        }
        else
        {
            transform.position = Vector3.SmoothDamp(transform.position, desired, ref cameraVelocity, smoothing);
        }
        float ahead = lookAhead * Mathf.Clamp01(1f - Mathf.Abs(orbitYaw) / 90f);
        transform.LookAt(player.position + player.forward * ahead + Vector3.up * 1.5f);
    }
}
