using UnityEngine;

/// <summary>
/// Événement de mort d'un enemie, détruis son instance.
/// </summary>
public class EnemiesDeathEvent : MonoBehaviour
{
    public void OnDeath()
    {
        Destroy(gameObject);
    }
}
