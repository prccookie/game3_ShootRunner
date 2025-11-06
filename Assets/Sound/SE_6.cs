using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SE_6 : MonoBehaviour
{
    public GameManager gameManager;
    private AudioSource SE1;
    //private bool SEon = false;
    private float timer;

    // Start is called before the first frame update
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        SE1 = GetComponent<AudioSource>();
        SE1.Play();
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= 0.4f)
        {
            Destroy(gameObject);
        }
    }
}
