using UnityEngine;

public class ZoneTrigger : MonoBehaviour
{
    [SerializeField] string stateKey;
    [SerializeField] int setValue = 1;
    [SerializeField] bool triggerOnce = true;

    bool triggered;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered && triggerOnce) return;

        if (other.CompareTag("Player"))
        {
            GameState.Set(stateKey, setValue);
            triggered = true;
        }
    }
}