using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndingPlayer : MonoBehaviour
{
    public GameManager gameManager;
    private AudioSource audioSource;
    // Start is called before the first frame update
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        audioSource = GetComponent<AudioSource>();
        audioSource.Play();
    }

    // Update is called once per frame
    void Update()
    {
        if (gameManager.ending)
        {
            if (transform.position.y <= 4.5f)
            {
                transform.Translate(Vector3.up * 0.005f);
            }
            else if(transform.position.x <=30)
            {
                transform.Translate(Vector3.right * 0.015f);
            }
        }
    }
}
