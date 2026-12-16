using UnityEngine;

[CreateAssetMenu(fileName = "KamikazeData", menuName = "ScriptableObjects/KamikazeData")]
public class KamikazeData : ScriptableObject
{
    [Tooltip("Points de vie maximum du kamikaze")]
    public int maxHealth = 30;

    [Tooltip("Rayon de l'explosion, en mètres")]
    public float explosionRadius = 3f;

    [Tooltip("Dégâts infligés à tout ce qui se trouve dans le rayon de l'explosion")]
    public int explosionDamage = 30;

    [Tooltip("Distance au joueur, en mètres, à partir de laquelle le kamikaze le détecte et accélère")]
    public float detectionRadius = 8f;

    [Tooltip("Distance au joueur, en mètres, à partir de laquelle la mèche s'allume")]
    public float fuseDistance = 2f;

    [Tooltip("Durée de la mèche avant l'explosion, en secondes")]
    public float fuseDuration = 2f;

    [Tooltip("Vitesse loin du joueur, en mètres par seconde")]
    public float minSpeed = 2f;

    [Tooltip("Vitesse au plus près du joueur, en mètres par seconde")]
    public float maxSpeed = 4f;
}
