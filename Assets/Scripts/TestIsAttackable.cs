using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// A delete, permet de testé le script de gestion de barre de vie.
/// </summary>
public class TestIsAttackable : MonoBehaviour
{
    public GameObject enemy;
    public GameObject player;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Keyboard.current.qKey.wasPressedThisFrame)
        {
            doDamage(enemy);
        }
        if(Keyboard.current.dKey.wasPressedThisFrame)
        {
            doDamage(player);
        }
    }

    void doDamage(GameObject go)
    {
        if(!go)
        {
            Debug.Log("GameObject null");
            return;
        } 

        IsAttackable isAttackable = go.GetComponent<IsAttackable>();

        if(isAttackable)
        {
            isAttackable.TakeDamage(10);
        }
    }
}
