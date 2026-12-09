using System.Collections;
using UnityEngine;

public class RockfallSpawner : MonoBehaviour
{
    [SerializeField] private Rigidbody player;
    [SerializeField] private CircuitRoute route;
    [SerializeField] private Collider road;
    [SerializeField] private GameObject rockPrefab;
    [SerializeField] private Material warningMaterial;
    [SerializeField] private Material imminentMaterial;
    [SerializeField, Min(0.5f)] private float warningTime = 1.6f;
    [SerializeField, Min(0.5f)] private float minimumInterval = 1.5f;
    [SerializeField, Min(0.5f)] private float maximumInterval = 3.3f;

    private const float MarkerRadius = 2.45f;
    private Mesh ringMesh;
    private GameObject warning;

    private void OnEnable()
    {
        if (!player || !route || !road || !rockPrefab || !warningMaterial || !imminentMaterial)
            return;

        if (!ringMesh)
            ringMesh = CreateRingMesh();
        StartCoroutine(SpawnRocks());
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        ClearWarning();
    }

    private void OnDestroy()
    {
        if (ringMesh)
            Destroy(ringMesh);
    }

    private IEnumerator SpawnRocks()
    {
        yield return new WaitForSeconds(1.2f);
        while (true)
        {
            float height = Mathf.Max(6f, transform.position.y - player.position.y);
            if (TryChooseTarget(height, out Vector3 landing))
                yield return WarnAndDrop(landing, height);

            yield return new WaitForSeconds(Random.Range(minimumInterval, Mathf.Max(minimumInterval, maximumInterval)));
        }
    }

    private bool TryChooseTarget(float height, out Vector3 target)
    {
        Vector3 velocity = Vector3.ProjectOnPlane(player.linearVelocity, Vector3.up);
        float speed = velocity.magnitude;
        Vector3 heading = speed > 0.8f ? velocity.normalized : player.transform.forward;
        float lead = Mathf.Max(15f, speed * (warningTime + Mathf.Sqrt(2f * height / Physics.gravity.magnitude)));
        for (int attempt = 0; attempt < 5; attempt++)
        {
            float distance = lead + Random.Range(0f, 8f);
            float laneOffset = Random.Range(-3.45f, 3.45f);
            if (!route.TryPointAhead(player.position, heading, distance, laneOffset, out Vector3 candidate))
                continue;

            var ray = new Ray(candidate + Vector3.up * 4f, Vector3.down);
            if (road.Raycast(ray, out RaycastHit hit, 8f))
            {
                target = hit.point;
                return true;
            }
        }

        target = default;
        return false;
    }

    private IEnumerator WarnAndDrop(Vector3 target, float height)
    {
        warning = new GameObject("Rockfall Warning");
        warning.transform.position = target + Vector3.up * 0.032f;
        CreateRing("Warning Ring", warningMaterial, MarkerRadius);
        MeshRenderer countdown = CreateRing("Countdown Ring", imminentMaterial, MarkerRadius * 0.78f);
        float dropAt = Time.time + warningTime;
        while (Time.time < dropAt)
        {
            float remaining = (dropAt - Time.time) / warningTime;
            countdown.transform.localScale = Vector3.one * (MarkerRadius * Mathf.Lerp(0.32f, 0.79f, remaining));
            yield return null;
        }

        var rock = Instantiate(rockPrefab, target + Vector3.up * height, Random.rotation);
        rock.name = "Falling Boulder";
        float size = Random.Range(0.82f, 1.19f);
        rock.transform.localScale *= size;
        if (!rock.TryGetComponent<Rigidbody>(out var body))
            body = rock.AddComponent<Rigidbody>();
        body.mass = 33f * size;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.angularVelocity = Random.onUnitSphere * 1.3f;
        Destroy(rock, 8f);

        var rockCollider = rock.GetComponentInChildren<Collider>();
        float warningEnds = Time.time + Mathf.Sqrt(2f * height / Physics.gravity.magnitude) + 0.6f;
        while (rock && Time.time < warningEnds && rockCollider.bounds.min.y > target.y + 0.12f)
        {
            countdown.enabled = Mathf.FloorToInt(Time.time * 8f) % 2 == 0;
            yield return null;
        }

        ClearWarning();
    }

    private MeshRenderer CreateRing(string name, Material material, float radius)
    {
        var ring = new GameObject(name);
        ring.transform.SetParent(warning.transform, false);
        ring.transform.localScale = Vector3.one * radius;
        ring.AddComponent<MeshFilter>().sharedMesh = ringMesh;
        var renderer = ring.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        return renderer;
    }

    private void ClearWarning()
    {
        if (warning)
            Destroy(warning);
        warning = null;
    }

    private static Mesh CreateRingMesh()
    {
        const int sides = 48;
        var vertices = new Vector3[sides * 2];
        var triangles = new int[sides * 6];
        for (int side = 0; side < sides; side++)
        {
            float angle = side * Mathf.PI * 2f / sides;
            var edge = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
            int outer = side * 2;
            int next = (outer + 2) % vertices.Length;
            vertices[outer] = edge;
            vertices[outer + 1] = edge * 0.84f;
            int face = side * 6;
            triangles[face] = outer;
            triangles[face + 1] = outer + 1;
            triangles[face + 2] = next;
            triangles[face + 3] = outer + 1;
            triangles[face + 4] = next + 1;
            triangles[face + 5] = next;
        }

        var mesh = new Mesh { name = "Rockfall Warning Ring", vertices = vertices, triangles = triangles };
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }
}
