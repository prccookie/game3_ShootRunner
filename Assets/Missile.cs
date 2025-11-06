using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Missile : MonoBehaviour
{
    private Rigidbody missileRb;
    private float time;
    // Start is called before the first frame update
    void Start()
    {
        //transform.Translate(Vector3.up * 0.03f);
        missileRb = GetComponent<Rigidbody>();
        missileRb.AddForce(Vector3.up * 200);
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.right * 0.02f);
        time += Time.deltaTime;
        if (time > 2)
        {
            Destroy(gameObject);
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (transform.position.y < -10)
        {
            Destroy(gameObject);
        }
        else if (collision.gameObject.CompareTag("ENEMY"))
        {
            Destroy(gameObject);
        }
        else if (collision.gameObject.CompareTag("KABE"))
        {  
            Destroy(gameObject);
        }
        else if (collision.gameObject.CompareTag("YUKA"))
        {
            Destroy(gameObject);
        }
        else if (transform.position.x > 20)
        {
            Destroy(gameObject);
        }
    }
}
