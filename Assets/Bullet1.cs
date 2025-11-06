using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet_1 : MonoBehaviour
{
    private float time;
    private AudioSource fireSE;

    // Start is called before the first frame update
    void Start()
    {
        fireSE = GetComponent<AudioSource>();
        fireSE.Play();
    }

    // Update is called once per frame
    void Update()
    {
        //transform.Translate(Vector3.right * 0.05f);
        time += Time.deltaTime;
        if (time > Time.deltaTime * 2)
        {
            Destroy(gameObject);
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("KABE"))
        {
            Destroy(gameObject);
        }
        else if (collision.gameObject.CompareTag("ENEMY"))
        {
            Destroy(gameObject);
        }
        else if (transform.position.x > 20)
        {
            Destroy(gameObject);
        }
    }
}
