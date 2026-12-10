using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VerticalEnemy : MonoBehaviour
{

    public GameObject explosionPrefab;
    public GameObject enemybulletPrefab;
    private GameManager gameManager;

    private float timedshot;

    // Start is called before the first frame update
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();

    }

    // Update is called once per frame
    void Update()
    {
        timedshot += Time.deltaTime;
        if (timedshot > 0.5)
        {
            timedshot = 0;
            Shoot();
        }
       
    }

    void Shoot()
    {
        Instantiate(enemybulletPrefab, transform.position + new Vector3(0, -0.5f, 0), Quaternion.identity);

    }

    private void OnTriggerEnter2D(Collider2D whatDidIHit)
    {
        if (whatDidIHit.tag == "Player")
        {
            whatDidIHit.GetComponent<PlayerController>().LoseALife();
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            Destroy(this.gameObject);
            gameManager.PlaySound(5);
        }
        else if (whatDidIHit.tag == "Weapons")
        {
            Destroy(whatDidIHit.gameObject);
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            gameManager.AddScore(10);
            Destroy(this.gameObject);
            gameManager.PlaySound(5);

        }

    }
}

