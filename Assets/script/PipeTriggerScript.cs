using UnityEngine;

public class PipeTriggerScript : MonoBehaviour
{
    void Start()
    {
        Debug.Log("Pipe aktif");
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Kena trigger: " + other.name);
        }
        if (other.CompareTag("Player"))
        {
            Debug.Log("GAME OVER 💀");

            Time.timeScale = 0f; // stop game
        }
    }


}