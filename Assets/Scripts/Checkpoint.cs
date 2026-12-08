using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (GameManager.Instance.communicatedGrounded == false)
        {
            return;
        }
        if (other.GetComponentInParent<PlayerController>() != null)
        {
            GameManager.Instance.ReachCheckpoint(this);
        }
    }
}
