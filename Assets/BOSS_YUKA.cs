using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class BOSS_YUKA : MonoBehaviour
{
    public GameManager gameManager;
    // Start is called before the first frame update
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.x <= 3)
        {
            gameManager.boss = true;
        }
        if (!gameManager.boss)
        {
            transform.Translate(Vector3.left * 0.010f);
        }
        if (gameManager.exit)
        {
            //Destroy(gameObject);
        }
    }
}
