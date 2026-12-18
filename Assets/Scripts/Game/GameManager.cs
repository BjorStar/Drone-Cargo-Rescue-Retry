using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Game Settings")]
    public int totalCrates = 6;

    [Header("UI")]
    public TextMeshProUGUI deliveryText;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip crateDeliveredSound;
    public AudioClip winSound;
    public AudioClip ropeBrokeSound;
    public MusicManager musicManager;

    [Header("Cheat")]
    public Transform dropZonePoint;

    public int DeliveredCount { get; private set; }
    public bool GameEnded { get; private set; }

    void Start()
    {
        if (deliveryText != null)
            deliveryText.text = "Delivered: 0 / " + totalCrates;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1))
            TeleportAllCratesToDropZone();
    }

    void LateUpdate()
    {
        // Keep win text from being overwritten
        if (GameEnded && deliveryText != null && !deliveryText.text.Contains("You win") && !deliveryText.text.Contains("broke"))
        {
            deliveryText.text = "You win!";
        }
    }

    public void RegisterDelivery(Crate crate)
    {
        if (GameEnded) return;

        DeliveredCount++;
        Debug.Log("Delivered: " + DeliveredCount + " / " + totalCrates);

        if (DeliveredCount >= totalCrates)
        {
            Win();
        }
        else
        {
            if (deliveryText != null)
                deliveryText.text = "Delivered: " + DeliveredCount + " / " + totalCrates;

            PlaySound(crateDeliveredSound);
        }
    }

    void Win()
    {
        if (GameEnded) return;

        GameEnded = true;
        Debug.Log("You win!");

        if (deliveryText != null)
        {
            deliveryText.text = "You win!";
            deliveryText.ForceMeshUpdate();
        }

        PlaySound(winSound);

        if (musicManager != null)
            musicManager.StopMusic();
    }

    public void RopeBroke()
    {
        if (GameEnded) return;

        GameEnded = true;

        if (deliveryText != null)
            deliveryText.text = "Rope broke!";

        PlaySound(ropeBrokeSound);

        if (musicManager != null)
            musicManager.StopMusic();
    }

    public void TeleportAllCratesToDropZone()
    {
        if (dropZonePoint == null) return;

        Crate[] crates = FindObjectsByType<Crate>(FindObjectsSortMode.None);
        int index = 0;

        foreach (var crate in crates)
        {
            if (crate == null || crate.isDelivered) continue;

            crate.transform.SetParent(null);
            crate.Detach();

            Rigidbody rb = crate.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = true;
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

            Vector3 pos = dropZonePoint.position + Vector3.up * 1.2f + Vector3.right * ((index - 2) * 1.5f);
            crate.transform.position = pos;
            crate.transform.rotation = Quaternion.identity;

            if (rb != null)
            {
                rb.isKinematic = false;
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

            index++;
        }
    }

    void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }
}