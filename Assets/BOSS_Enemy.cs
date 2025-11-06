using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BOSS_Enemy : MonoBehaviour
{
    public GameManager gameManager;
    private int life = 30;
    public GameObject wall;
    public float timer;
    public float timeRandom = 0;
    private AudioSource hitSE;
    private int speed = -1;

    // Start is called before the first frame update
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        hitSE = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (gameManager.clear)
        {
            timer += Time.deltaTime;
            transform.Translate(Vector3.forward * 0.5f * speed);
            if (timer > 3)
            {
                Destroy(gameObject);
            }
            else if (transform.position.z >= 2.5)
            {
                speed = -1;
            }
            else if (transform.position.z <= -2.5) 
            { 
                speed = 1; 
            }
        }
        if (gameManager.boss && life > 0)
        {
            timer += Time.deltaTime;
        }
        if (timer > 3 + timeRandom && life > 0)
        {
            Instantiate(wall, transform.position + Vector3.left * 0.4f + Vector3.down * 0.5f, Quaternion.Euler(90, 0, 0));
            timer = 0;
            timeRandom = Random.Range(0, 3);
        }
        if (life < 0 && !gameManager.clear)
        {
            gameManager.clear = true;
            timer = 0;
            gameManager.score += 5000;
            gameManager.score -= gameManager.damaged*50;
            transform.Translate(Vector3.forward * 2.5f);
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            hitSE.Play();
            life--;
            gameManager.score++;
        }
    }
}
