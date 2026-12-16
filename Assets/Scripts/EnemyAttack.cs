using System.Threading;
using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [Tooltip("Dégat infligé par l'entité")]
    public int damage = 10;
    [Tooltip("Temps de recharge entre chaque attack de l'entité")]
    public float cooldown = 1f;
    private bool playerIsPresent=false;
    private IsAttackable isAttackable;
    private float timer;
    void Awake(){
        float timer = Time.time;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsPresent = true;
            isAttackable = other.GetComponent<IsAttackable>();
        }
    }

        void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsPresent = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
        if (playerIsPresent&&timer<=Time.time)
        {
            isAttackable.TakeDamage(damage);
            timer = Time.time + cooldown;
        }
    }
}
