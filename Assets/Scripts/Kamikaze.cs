using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class Kamikaze : MonoBehaviour
{
    [Tooltip("Stats du Kamikaze")]
    public KamikazeData data;
    public bool hasExploded = false;

    public bool testMode = true;

    private bool fuseStarted = false;


    private float fuseTimer = 0f; 

    //A modifier quand il y aura un registre de mob 
    public List<IsAttackable> enemies = new List<IsAttackable>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (testMode && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            StartFuse();
        }
        if (fuseStarted && !hasExploded)
        {
            fuseTimer += Time.deltaTime;

            if(fuseTimer >= data.fuseDuration)
            {
                Explode();
            } 
        }
    }

    void StartFuse()
    {
        if(fuseStarted || hasExploded)
            return;

        fuseStarted = true;
        fuseTimer = 0f;
        Debug.Log("Attention à la mousse");
    }
    void Explode(){
        if (hasExploded)
            return;
        
        hasExploded = true;

        Debug.Log("kaboom");


        for (int i = enemies.Count - 1;  i >= 0; i--)
        {
            IsAttackable enemy = enemies[i];

            if (enemy == null)
                continue;

            float distance = Vector3.Distance(transform.position, enemy.transform.position);

            if(distance <= data.explosionRadius)
            {
                Debug.Log("Touché : " + enemy.name);
                enemy.TakeDamage(data.explosionDamage);
            }
        }

        Destroy(gameObject);
    }
}
