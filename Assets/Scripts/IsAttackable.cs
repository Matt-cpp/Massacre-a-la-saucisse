using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Script de gestion des points de vie d'une entité quelconque.
/// </summary>
public class IsAttackable : MonoBehaviour
{
    [Tooltip("Point de vie initial de l'entité")]
    public int maxHealth = 100;   
    private int currentHealth;

    [Tooltip("Evénement à exécuté lors de la mort de l'entité")]
    public UnityEvent onDeath;

    /// <summary>
    /// Effectuer des dommages a l'entité, si son nombre de point de vie déscends en dessous de zéro, exécute l'événement de mort.
    /// </summary>
    /// <param name="amount">Nombre de dommage effectuer a l'entité</param>
    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            onDeath.Invoke();
        }
    }

    void Start()
    {
        currentHealth = maxHealth;
    }
}
