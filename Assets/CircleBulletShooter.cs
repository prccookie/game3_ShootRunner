using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CircleBulletShooter : MonoBehaviour
{
    private float time;
    public GameObject Bullet;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        time += Time.deltaTime;
        if (time > 2 * Time.deltaTime)
        {
            Instantiate(Bullet, transform.position, Quaternion.identity);
            time = 0;
        }
    }
}
