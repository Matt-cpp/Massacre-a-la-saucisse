using UnityEngine;

public class Move : MonoBehaviour
{
    private float speed;
    GameObject player;

    Rigidbody rigid;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        speed = 1f;
        rigid = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        rigid.linearVelocity = new Vector3(1,0,0).normalized * speed;
    }
}
