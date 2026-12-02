using UnityEngine;

public class Goal : MonoBehaviour
{
    [Tooltip("On: touching the pole ends the level. Off: it only plays the sound.")]
    [SerializeField] private bool endsLevel = true;
    [SerializeField] private AudioClip reachedClip;

    private bool reached;   // the pole reacts once, even if the player walks back through it

    void OnTriggerEnter2D(Collider2D other)
    {
        if (reached || !other.CompareTag("Player")) return;
        reached = true;

        if (endsLevel)
        {
            GameManager.Instance.LevelComplete();
        }
        else
        {
            AudioManager.Instance.PlaySfx(reachedClip);
        }
    }
}
