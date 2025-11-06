using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SE_7 : MonoBehaviour
{
    public GameManager gameManager;
    private AudioSource SE1;
    private bool SEon = false;

    // Start is called before the first frame update
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        SE1 = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (gameManager.boss)
        {
            Destroy(gameObject);
        }
        if (gameManager.missile < 6)
        {
            SEon = false;
        }
        if (gameManager.missile >= 6 && !SEon)
        {
            SEon = true;
            SE1.Play();
        }
    }
}
