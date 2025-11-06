using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyY : MonoBehaviour
{
    public GameManager gameManager;

    public GameObject SE_6_EB;
    // Start is called before the first frame update
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            gameManager.score++;
            Instantiate(SE_6_EB, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
        if (transform.position.x < -20)
        {
            Destroy(gameObject);
        }
    }
}
