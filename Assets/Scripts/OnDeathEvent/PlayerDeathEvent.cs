using UnityEngine;

/// <summary>
/// Événement de mort du joueur, pour le moment, fait rien
/// </summary>
public class PlayerDeathEvent : MonoBehaviour
{
    public void OnDeath()
    {
        // TODO: Afficher l'écran de Game Over
        Debug.Log("Le joueur est mort !");
    }
}
