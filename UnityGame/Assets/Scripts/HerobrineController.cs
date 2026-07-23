using System.Collections;
using UnityEngine;

public class HerobrineController : MonoBehaviour
{
    public Transform player;
    public float appearDistance = 20f;
    public float vanishDistance = 25f;
    public float minAppearInterval = 15f;
    public float maxAppearInterval = 45f;
    public GameObject eyesObject; // assign a child object that contains the eye mesh / renderer
    public AudioClip whisperClip;
    public AudioClip screamClip;

    AudioSource audioSource;
    Renderer eyesRenderer;
    bool isVisible = false;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        if (eyesObject != null)
            eyesRenderer = eyesObject.GetComponent<Renderer>();

        SetEyes(false);
        StartCoroutine(AppearanceLoop());
    }

    IEnumerator AppearanceLoop()
    {
        yield return new WaitForSeconds(Random.Range(3f, 8f));
        while (true)
        {
            float wait = Random.Range(minAppearInterval, maxAppearInterval);
            yield return new WaitForSeconds(wait);

            // Only appear if player is nearby
            if (player == null) yield break;

            float dist = Vector3.Distance(transform.position, player.position);
            if (dist <= appearDistance)
            {
                StartCoroutine(AppearSequence());
            }
        }
    }

    IEnumerator AppearSequence()
    {
        // teleport to a position just out of sight
        Vector3 dir = (player.position - transform.position).normalized;
        Vector3 spawnPos = player.position - dir * 6f; // appears behind player
        spawnPos.y = player.position.y;

        transform.position = spawnPos;
        transform.LookAt(player);

        // flash eyes and play sound
        SetEyes(true);
        PlayOneShot(whisperClip, 0.7f);
        isVisible = true;

        // linger briefly then vanish
        yield return new WaitForSeconds(Random.Range(1.2f, 3f));

        PlayOneShot(screamClip, 1f);
        SetEyes(false);
        isVisible = false;

        // optional: apply a 'curse' event
        GameManager.Instance?.AddCurse(1);
    }

    void SetEyes(bool on)
    {
        if (eyesRenderer != null)
        {
            // if material supports emission, enable it for green glow
            if (on)
            {
                eyesRenderer.material.EnableKeyword("_EMISSION");
                eyesRenderer.material.SetColor("_EmissionColor", Color.green * 2f);
            }
            else
            {
                eyesRenderer.material.DisableKeyword("_EMISSION");
            }
        }

        if (eyesObject != null)
            eyesObject.SetActive(on);
    }

    void PlayOneShot(AudioClip clip, float volScale = 1f)
    {
        if (clip == null || audioSource == null) return;
        audioSource.PlayOneShot(clip, volScale);
    }
}
