using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BOSS_Hands : MonoBehaviour
{
    public GameManager gameManager;
    private int life = 3000;
    public float timer;
    public float timeRandom = 0;
    public int speed = 1;
    public int atack = 0; //腕の進行方向、0:停止、1:腕が迫る、-1:腕を戻す
    public bool move1 = true; //攻撃中フラグ
    public bool move2 = false;//腕戻中フラグ
    // Start is called before the first frame update
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.left * 0.010f * speed * atack);

        if (gameManager.clear)
        {
            atack = 0;
            timer += Time.deltaTime;
            if (timer + timeRandom > 0.5f)
            {
                Destroy(gameObject);
            }
        }

        else if (gameManager.boss)
        {
            if (life > 30)
            {
                life = 30;
            }

            if (move1 && !move2)
            {
                timer += Time.deltaTime;
                if (timer + timeRandom > 0.5f)
                {
                    atack = 1;
                }
            }
            if (move1 && move2)
            {
                timer += Time.deltaTime;
                if (timer + timeRandom < 0.5f)
                {
                    atack = 0;
                }
                else
                {
                    move1 = false;
                    timer = 0;
                    speed = Random.Range(1, 4);
                }
            }
            if (!move1 && move2)
            {
                timer += Time.deltaTime;
                if (timer + timeRandom > 0.5f)
                {
                    atack = -1;
                }
            }
            if (!move1 && !move2)
            {
                timer += Time.deltaTime;
                if (timer + timeRandom < 0.5f)
                {
                    atack = 0;
                }
                else
                {
                    move1 = true;
                    timer = 0;
                    speed = Random.Range(1, 4);
                }
            }
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            life--;
        }
        if (life < 0)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("GameController"))
        {
            if(move1 && !move2)
            {
                move2 = true;
                timer = 0;
                timeRandom = Random.Range(0, 3);
            }
            if (!move1 && move2)
            {
                move2 = false;
                timer = 0;
                timeRandom = Random.Range(0, 3);
            }
        }
    }
}
