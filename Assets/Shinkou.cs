using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shinkou : MonoBehaviour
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
        if (transform.position.x < 0)
        {
            gameManager.missile++;
            Destroy(gameObject);
        }

    }
}
