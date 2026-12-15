using System;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class DetectionImpact : MonoBehaviour
{

    public GameObject enemy;
    private Rigidbody rb;
    private XRGrabInteractable hand;

    [Tooltip("Laisse le choix d'une limite de dégat par coup ou non")]
    public bool limite = true;

    [Tooltip("Définit le maximum de dégats qu'on peut infliger avec l'arme mélée")]
    public int damageLimit = 30;

    [Tooltip("Intensité de la vibration, MAX: 1.0f")]
    public float vibrationIntensite = 0.3f;

    [Tooltip("Temps en secondes.")]
    public float vibrationDuree = 0.5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter(Collision collision) 
    {
        Vector3 point = collision.GetContact(0).point;
        float vitesse = rb.GetPointVelocity(point).magnitude;
        Debug.Log("vitesse du coup" + vitesse);

        int damage = (int)Math.Round(5 * vitesse);

        if (collision.gameObject.name == "Enemy")
        {
            if(limite)
            {
                if(damage > damageLimit)
                {
                    damage = damageLimit;
                }
            }
            doDamage(enemy, damage);


        }

        if (hand.firstInteractorSelecting is XRBaseInputInteractor main)
        {
            main.SendHapticImpulse(vibrationIntensite, vibrationDuree);
        }
    }

    void doDamage(GameObject go, int damage)
    {
        if (!go)
        {
            Debug.Log("GameObject null");
            return;
        }

        IsAttackable isAttackable = go.GetComponent<IsAttackable>();

        if (isAttackable)
        {
            isAttackable.TakeDamage(damage);
        }
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        hand = GetComponent<XRGrabInteractable>();
    }
}
