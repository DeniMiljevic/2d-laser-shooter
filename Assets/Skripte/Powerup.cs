using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class Powerup : MonoBehaviour
{
    [SerializeField]
    private const int _speed = 3;
    private const float topPixel = 6.19f;
    Vector3 direction;
    float x;
    float y;
    float z;
    [SerializeField]
    private int PowerupID;
    [SerializeField]
    private AudioClip _audioClip;

    void Start()
    {
        x = Random.Range(-9.267156f, 9.267156f);
        y = 6.19f;
        z = 0;
        direction = new Vector3(x, y, z);
        transform.position = direction; 
    }

    void Update()
    {
        y = topPixel;
        x = Random.Range(-9.267156f, 9.267156f);
        transform.Translate(Vector3.down * _speed * Time.deltaTime);
        if (transform.position.y <= -5f)
        {
            Destroy(this.gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            Player player = other.transform.GetComponent<Player>();

            AudioSource.PlayClipAtPoint(_audioClip, transform.position);

            if (player != null)
            {
                switch(PowerupID)
                {
                    case 0:
                        player.TripleShotActive();
                        break;
                    case 1:
                        player.SpeedBoostActive();
                        break;
                    case 2:
                        player.ShieldBoostActive();
                        break;
                    default:
                        Debug.Log("Default Value");
                        break;
                }   
            }
            Destroy(this.gameObject);
        }
    }
}
