using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class EnemyR : MonoBehaviour
{
    private int posX = 1;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(transform.position.x < 11)
        {
            transform.Translate(Vector3.left * 0.030f * posX);
        }
        else if (transform.position.x < -15)
        {
            posX = -2;
        }
        else if (transform.position.x > 11 && posX == -2)
        {
            Destroy(gameObject);
        }
    }
}
