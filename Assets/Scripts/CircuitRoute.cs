using UnityEngine;

public class CircuitRoute : MonoBehaviour
{
    [SerializeField] private Vector3[] centerline;

    public Vector3 Constrain(Vector3 position, float limit)
    {
        if (!TryProject(position, out Vector3 nearest, out _))
            return position;

        Vector3 flatPosition = new Vector3(position.x, 0f, position.z);
        Vector3 constrained = nearest + Vector3.ClampMagnitude(flatPosition - nearest, limit);
        return new Vector3(constrained.x, position.y, constrained.z);
    }

    public bool TryPointAhead(Vector3 position, Vector3 heading, float distance, float laneOffset, out Vector3 point)
    {
        point = position;
        if (!TryProject(position, out Vector3 current, out int segment))
            return false;

        int count = centerline.Length;
        int following = (segment + 1) % count;
        int direction = Vector3.Dot(centerline[following] - centerline[segment], heading) >= 0f ? 1 : -1;
        int next = direction > 0 ? following : segment;
        for (int index = 0; index <= count; index++)
        {
            Vector3 span = centerline[next] - current;
            float length = span.magnitude;
            if (length > 0.0001f && distance <= length)
            {
                Vector3 tangent = span / length;
                point = current + tangent * distance + Vector3.Cross(Vector3.up, tangent) * laneOffset;
                return true;
            }
            distance -= length;
            current = centerline[next];
            next = (next + direction + count) % count;
        }

        return false;
    }

    private bool TryProject(Vector3 position, out Vector3 nearest, out int segment)
    {
        nearest = new Vector3(position.x, 0f, position.z);
        segment = -1;
        if (centerline == null || centerline.Length < 2)
            return false;

        Vector3 query = nearest;
        float bestDistance = float.PositiveInfinity;
        for (int index = 0; index < centerline.Length; index++)
        {
            Vector3 start = centerline[index];
            Vector3 direction = centerline[(index + 1) % centerline.Length] - start;
            float lengthSquared = direction.sqrMagnitude;
            if (lengthSquared < 0.000001f)
                continue;
            float fraction = Mathf.Clamp01(Vector3.Dot(query - start, direction) / lengthSquared);
            Vector3 point = start + direction * fraction;
            float distance = (query - point).sqrMagnitude;
            if (distance < bestDistance)
            {
                bestDistance = distance;
                nearest = point;
                segment = index;
            }
        }

        return segment >= 0;
    }
}
