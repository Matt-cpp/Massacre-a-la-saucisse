using UnityEngine;

public class HurtZone : MonoBehaviour
{
    //temps en seconde avant de prendre des degats
    [SerializeField, Min(0f)] private float damageDelay = 5f;
    //Degats de la plateforme par intervalles
    [SerializeField, Min(0f)] private float damageAmount = 10f;
    // temps en seconde entre chaque degats
    [SerializeField, Min(0.01f)] private float damageInterval = 1f;
    // temps en seconde hors des plateformes avant que le chrono soit remis a zero
    [SerializeField, Min(0f)] private float resetGracePeriod = 1.5f;

    private PlayerHealth player;
    private int colliderCount;      // nombre de colliders (plateformes/parties du joueur) en contact
    private float timeOnPlatform;
    private float nextDamageTime;
    private float timeOutside;

    private void Update()
    {
        if (player == null)
            return;

        // Le joueur n'est sur aucune plateforme : chrono gele, on attend le delai de grace
        if (colliderCount <= 0)
        {
            timeOutside += Time.deltaTime;
            if (timeOutside >= resetGracePeriod)
                player = null; // reset complet
            return;
        }

        timeOutside = 0f;
        timeOnPlatform += Time.deltaTime;

        if (timeOnPlatform >= nextDamageTime)
        {
            player.TakeDamage(damageAmount);
            nextDamageTime = timeOnPlatform + damageInterval;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerHealth enteringPlayer = other.GetComponentInParent<PlayerHealth>();
        if (enteringPlayer == null)
            return;

        // Un autre joueur est deja suivi : on l'ignore
        if (player != null && player != enteringPlayer)
            return;

        // Nouveau joueur : on demarre un chrono tout neuf
        if (player == null)
        {
            player = enteringPlayer;
            colliderCount = 0;
            timeOnPlatform = 0f;
            nextDamageTime = damageDelay;
        }

        colliderCount++;
        timeOutside = 0f;
    }

    private void OnTriggerExit(Collider other)
    {
        PlayerHealth leavingPlayer = other.GetComponentInParent<PlayerHealth>();
        if (leavingPlayer == null || leavingPlayer != player)
            return;

        colliderCount = Mathf.Max(0, colliderCount - 1);
        // Pas de reset ici : c'est Update qui s'en charge apres le delai de grace
    }

    private void OnDisable()
    {
        player = null;
        colliderCount = 0;
    }
}