using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyM : MonoBehaviour
{
    private int posZ;

    // Start is called before the first frame update
    void Start()
    {
        if (transform.position.z > 0)
        {
            posZ = 1;
        }
        if (transform.position.z < 0)
        {
            posZ = -1;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.x < 15) 
        {
//            transform.Translate(Vector3.right * 0.010f);
            transform.Translate(Vector3.back * 0.035f * posZ);
        }
    }
}
