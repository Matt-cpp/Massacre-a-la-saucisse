using System.Threading;
using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    public int damage = 10;
    public float cooldown = 1f;
    private bool playerIsPresent=false;
    private IsAttackable isAttackable;
    private float timer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake(){
        float timer = Time.time;
    }

    void Start()
    {
        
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
