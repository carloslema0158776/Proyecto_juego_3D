using UnityEngine;

[RequireComponent(typeof(PlayerController), typeof(Rigidbody))]
public class CircuitAudio : MonoBehaviour
{
    [SerializeField] private AudioClip engineClip;
    [SerializeField] private AudioClip[] birdCalls = System.Array.Empty<AudioClip>();
    [SerializeField] private AudioClip[] impactClips = System.Array.Empty<AudioClip>();

    private const float IdleVolume = 0.18f;
    private const float IdlePitch = 0.91f;

    private PlayerController driver;
    private Rigidbody body;
    private AudioSource engine;
    private AudioSource birds;
    private AudioSource impacts;
    private float nextBirdAt;
    private float nextImpactAt;
    private int lastBird = -1;
    private int lastImpact = -1;

    private void Awake()
    {
        driver = GetComponent<PlayerController>();
        body = GetComponent<Rigidbody>();
        engine = AddSource(engineClip, loop: true, volume: IdleVolume);
        engine.pitch = IdlePitch;
        birds = AddSource(null, loop: false, volume: 1f);
        impacts = AddSource(null, loop: false, volume: 1f);
    }

    private void OnEnable()
    {
        if (engine.clip)
            engine.Play();
        nextBirdAt = Time.unscaledTime + Random.Range(2.5f, 6f);
        nextImpactAt = 0f;
    }

    private void OnDisable()
    {
        engine.Stop();
        birds.Stop();
        impacts.Stop();
    }

    private void Update()
    {
        UpdateEngine();
        if (birdCalls.Length == 0 || Time.unscaledTime < nextBirdAt)
            return;

        lastBird = PickClip(birdCalls.Length, lastBird);
        birds.pitch = Random.Range(0.89f, 1.1f);
        birds.panStereo = Random.Range(-0.65f, 0.65f);
        birds.PlayOneShot(birdCalls[lastBird], Random.Range(0.16f, 0.3f));
        nextBirdAt = Time.unscaledTime + Random.Range(6f, 18f);
    }

    private void UpdateEngine()
    {
        bool paused = Time.timeScale == 0f;
        float throttle = paused ? 0f : driver.Throttle;
        float roadSpeed = paused ? 0f : Vector3.ProjectOnPlane(body.linearVelocity, Vector3.up).magnitude;
        float speedRatio = Mathf.Clamp01(roadSpeed / Mathf.Max(1f, driver.speed));
        float revs = Mathf.Clamp01(speedRatio * 0.8f + throttle * 0.29f);
        float glide = 1f - Mathf.Exp(-6f * Time.unscaledDeltaTime);
        engine.pitch = Mathf.Lerp(engine.pitch, Mathf.Lerp(IdlePitch, 1.8f, revs), glide);
        float volume = paused ? 0.04f : Mathf.Lerp(IdleVolume, 0.52f, Mathf.Max(revs * 0.8f, throttle));
        engine.volume = Mathf.Lerp(engine.volume, volume, glide);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!isActiveAndEnabled || impactClips.Length == 0 || Time.unscaledTime < nextImpactAt)
            return;

        Rigidbody obstacle = collision.rigidbody;
        bool movable = obstacle && !obstacle.isKinematic;
        float hitSpeed = 0f;
        for (int i = 0; i < collision.contactCount; i++)
        {
            Vector3 normal = collision.GetContact(i).normal;
            if (movable || Mathf.Abs(normal.y) < 0.65f)
                hitSpeed = Mathf.Max(hitSpeed, Mathf.Abs(Vector3.Dot(collision.relativeVelocity, normal)));
        }

        if (hitSpeed < 1.2f)
            return;

        lastImpact = PickClip(impactClips.Length, lastImpact);
        float strength = Mathf.InverseLerp(1.2f, Mathf.Max(8f, driver.speed), hitSpeed);
        impacts.pitch = Random.Range(0.91f, 1.08f);
        impacts.PlayOneShot(impactClips[lastImpact], Mathf.Lerp(0.28f, 0.86f, strength));
        nextImpactAt = Time.unscaledTime + 0.2f;
    }

    private AudioSource AddSource(AudioClip clip, bool loop, float volume)
    {
        var source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.clip = clip;
        source.loop = loop;
        source.volume = volume;
        source.spatialBlend = 0f;
        return source;
    }

    private static int PickClip(int count, int previous)
    {
        if (previous < 0 || count == 1)
            return Random.Range(0, count);

        int index = Random.Range(0, count - 1);
        return index >= previous ? index + 1 : index;
    }
}
