using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class YUKA : MonoBehaviour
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
        transform.Translate(Vector3.left * 0.010f);
        if (transform.position.x < -50)
        {
            Destroy(gameObject);
        }
        if (gameManager.exit)
        {
            Destroy(gameObject);
        }
    }
}
