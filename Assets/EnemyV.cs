using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class EnemyV : MonoBehaviour
{
    private int posZ = 0;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(transform.position.x < 10)
        {
            transform.Translate(Vector3.left * 0.010f);
            transform.Translate(Vector3.back * 0.008f * posZ);
            if (transform.position.z > 3)
            {
                posZ = 1;
            }
            if (transform.position.z < -3)
            {
                posZ = -1;
            }
        }
        else if (transform.position.x < 11)
        {
            transform.Translate(Vector3.right * 0.003f);
        }
    }
}
