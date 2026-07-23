using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int curseLevel = 0;
    public int curseThreshold = 5;
    public AudioClip heartbeatClip;
    AudioSource audioSource;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        audioSource = gameObject.AddComponent<AudioSource>();
        DontDestroyOnLoad(gameObject);
    }

    public void AddCurse(int amount)
    {
        curseLevel += amount;
        Debug.Log("Curse level: " + curseLevel);

        if (curseLevel >= curseThreshold)
        {
            StartCoroutine(TriggerMajorEvent());
        }
        else
        {
            // play a short heartbeat or whisper
            if (heartbeatClip != null) audioSource.PlayOneShot(heartbeatClip, 0.7f);
        }
    }

    IEnumerator TriggerMajorEvent()
    {
        // Example: increase ambient darkness, spawn multiple apparitions, etc.
        Debug.Log("Major curse event triggered!");

        // Play stronger sound
        if (heartbeatClip != null) audioSource.PlayOneShot(heartbeatClip, 1f);

        // Reset curse to avoid repeat spam
        curseLevel = 0;

        // Add more gameplay hooks here (e.g., change lighting, distort camera, etc.)
        yield return null;
    }
}
