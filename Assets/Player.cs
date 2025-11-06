using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public GameManager gameManager;
    private bool isGround = false;//接地フラグ
    //isFalled 落下フラグ gameManagerが所持
    //private bool isDameged = false;//被弾フラグ gameManagerが所持
    private bool wasDameged = false;//ダメージ処理フラグ
    //private bool muteki = false;//無敵フラグ gameManagerが所持
    private Rigidbody playerRb; //Rigitbodyを代入するための変数
    private AudioSource jumpSE;

    public int speed = 1000;

    public GameObject Bullet;
    public GameObject Missile;

    //各種タイマー、被弾すると行動不能、respawnTime秒後復帰
    //復帰後respawnTime秒間無敵
    private float timer;
    private float damegedtimer;
    private float mutekitimer;
    private float respawnTime = 2.0f;

    // Start is called before the first frame update
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        playerRb = GetComponent<Rigidbody>();
        playerRb.AddForce(Vector3.right * speed);
        jumpSE = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (gameManager.ending) 
        {
            Destroy(gameObject);
        }
        else if (gameManager.exit && isGround)
        {
            //x=-9 z=0へ移動
            if (transform.position.x > -9.011f && transform.position.x < -8.989f && transform.position.z > -0.01f && transform.position.z < 0.01f)
            {
                if (timer <= 1.0f)
                {
                    transform.position = new Vector3(-9, 0.01f, 0);
                    timer += Time.deltaTime;
                }
                else if (timer > 1.0f)
                {
                    gameManager.ending = true;
                }

            }
            if (transform.position.x <= -9.01f)
            {
                transform.Translate(Vector3.right * 0.01f);
            }
            if (transform.position.x >= -8.99f)
            {
                transform.Translate(Vector3.left * 0.01f);
            }
            if (transform.position.z <= -0.01f)
            {
                transform.Translate(Vector3.forward * 0.01f);
            }
            if (transform.position.z >= 0.01f)
            {
                transform.Translate(Vector3.back * 0.01f);
            }

        }
        if (gameManager.clear && !gameManager.exit)//クリアフラグが立った10秒後にexitフラグが立つ
        {
            transform.rotation = Quaternion.identity;
            timer += Time.deltaTime;
            if (timer > 8f)
            {
                timer = 0;
                gameManager.exit = true;
            }
        }
        if (gameManager.isDameged)//被弾フラグが立った3秒後にダメージ処理フラグが立つ
        {
            damegedtimer += Time.deltaTime;
            if (damegedtimer > respawnTime)
            {
                damegedtimer = 0;
                wasDameged = true;
            }
        }
        if (gameManager.muteki)//無敵フラグが立った3秒後にフラグを下す
        {
            mutekitimer += Time.deltaTime;
            if (mutekitimer > respawnTime)
            {
                mutekitimer = 0;
                gameManager.muteki = false;
            }
        }
        if (!gameManager.exit || !isGround)
        {
            //移動可能範囲
            //x-10+10 z-4.5+4.5
            if (Input.GetKeyDown(KeyCode.Space) && isGround && !gameManager.isDameged)
            {
                transform.rotation = Quaternion.identity;
                jumpSE.Play();
                playerRb.AddForce(Vector3.up * 200);
            }
            if (Input.GetKey(KeyCode.UpArrow) && transform.position.z < 4.5f && transform.position.x > -14 && !gameManager.isDameged)
            {
                //playerRb.AddForce(Vector3.forward * speed);
                transform.rotation = Quaternion.identity;
                transform.Translate(Vector3.forward * 0.02f);
            }
            if (Input.GetKey(KeyCode.DownArrow) && transform.position.z > -4.5f && transform.position.x > -14 && !gameManager.isDameged)
            {
                //playerRb.AddForce(Vector3.back * speed);
                transform.rotation = Quaternion.identity;
                transform.Translate(Vector3.back * 0.02f);
            }
            if (Input.GetKey(KeyCode.RightArrow) && transform.position.x < 14 && !gameManager.isDameged)
            {
                // playerRb.AddForce(Vector3.right * speed);
                transform.rotation = Quaternion.identity;
                transform.Translate(Vector3.right * 0.02f);
            }
            if (Input.GetKey(KeyCode.LeftArrow) && transform.position.x > -14 && !gameManager.isDameged)
            {
                //playerRb.AddForce(Vector3.left * speed);
                transform.rotation = Quaternion.identity;
                transform.Translate(Vector3.left * 0.02f);
            }
            if (transform.position.z > 4.5f && isGround)
            {
                transform.Translate(Vector3.back * 0.02f);
            }
            if (transform.position.z < -4.5f && isGround)
            {
                transform.Translate(Vector3.forward * 0.02f);
            }
            if (transform.position.x > 14 && isGround)
            {
                transform.Translate(Vector3.left * 0.02f);
            }
            if (transform.position.x < -14 && isGround)
            {
                transform.Translate(Vector3.right * 0.02f);
            }
            //y-10未満または被弾で再配置
            if (transform.position.y < -10 || wasDameged || Input.GetKey(KeyCode.Return))
            {
                gameManager.isDameged = false;
                gameManager.damaged++;
                transform.position = new Vector3(-8, 1.2f, 0);
                playerRb.AddForce(Vector3.down * 0);
                transform.rotation = Quaternion.identity;
                gameManager.muteki = true;
                mutekitimer = 0;
                wasDameged = false;
                gameManager.isFalled = false;
                //Instantiate(player,transform.position,Quaternion.identity);
                //Destroy(gameObject);
            }
            //y-0.5未満で落下と判定
            if (transform.position.y < -0.5f)
            {
                gameManager.isFalled = true;
            }
            //無敵開始0.2秒以内にy-0.1未満で連続落下と判定して緊急上昇
            if (transform.position.y < -0.1f && gameManager.muteki && mutekitimer > 0.2f)
            {
                transform.Translate(Vector3.up * 0.14f);
                transform.rotation = Quaternion.identity;
                //transform.position = new Vector3(-8, 0.125f, 0);
                wasDameged = false;
                gameManager.isFalled = false;
            }
            //弾丸発射
            if (Input.GetKeyDown(KeyCode.Z) && isGround && !gameManager.isDameged)
            {
                transform.rotation = Quaternion.identity;
                Instantiate(Bullet, transform.position + Vector3.right * 0.4f, Quaternion.identity);
                if (gameManager.missile >= 3)
                {
                    Instantiate(Missile, transform.position + Vector3.forward * 0.8f + Vector3.up * 0.5f, Quaternion.identity);
                    Instantiate(Missile, transform.position + Vector3.back * 0.8f + Vector3.up * 0.5f, Quaternion.identity);
                }
            }

        }
    }

    //private void OnTriggerEnter(Collider other)
    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("YUKA"))
        {
            transform.rotation = Quaternion.identity;
            isGround = true;
            gameManager.isFalled = false;
        }
        if (collision.gameObject.CompareTag("ENEMY"))
        {
            if (!gameManager.muteki)
            {
                gameManager.isDameged = true;
            }
            else
            {
                transform.rotation = Quaternion.identity;
            }
        }
        if (collision.gameObject.CompareTag("KABE"))
        {
            if (!gameManager.muteki)
            {
                gameManager.isDameged = true;
            }
            else
            {
                transform.rotation = Quaternion.identity;
            }
        }
    }
    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("YUKA"))
        {
            isGround = false;
        }
        if (collision.gameObject.CompareTag("ENEMY"))
        {
//            isDameged = false;
            wasDameged = false;
        }
        if (collision.gameObject.CompareTag("KABE"))
        {
//            isDameged = false;
            wasDameged = false;
        }
    }
}
