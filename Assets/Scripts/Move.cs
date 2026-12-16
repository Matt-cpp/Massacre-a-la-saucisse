using UnityEngine;

public class Move : MonoBehaviour
{
    public float speed;
    public GameObject player;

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
        Vector3 selfPos = transform.position;
        Vector3 playerPos = player.transform.position;
        rigid.linearVelocity = new Vector3(playerPos.x-selfPos.x,0,playerPos.z-selfPos.z).normalized * speed;
    }
}
