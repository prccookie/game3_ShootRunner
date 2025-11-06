using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class mutekiYUKA : MonoBehaviour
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
        
    }
}
