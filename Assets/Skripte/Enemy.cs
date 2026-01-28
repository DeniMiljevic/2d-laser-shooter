using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Transactions;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField]
    private int speed = 4;
    private const float topPixel = 6.19f;
    Vector3 direction;
    float x;
    float y;
    float z;
    private Player _player;
    private Animator _anim;
    private AudioSource _audioSource;
    [SerializeField]
    private GameObject _laserPrefab;

    private float _canFire = -1f;
    private float _fireRate = 3f;

    void Start()
    {
        _player = GameObject.Find("Player").GetComponent<Player>();
        _audioSource = GetComponent<AudioSource>();

        x = Random.Range(-9.267156f, 9.267156f);
        y = 6.19f;
        z = 0;
        direction = new Vector3(x, y, z);
        transform.position = direction;

        if (_player == null)
        {
            Debug.LogError("The Player is NULL,");

        }

        _anim = GetComponent<Animator>();

        if (_anim == null)
        {
            Debug.LogError("The animator is NULL.");
        }
    }

    void Update()
    {
        CalculateMovement();

        if (Time.time > _canFire)
        {
            _fireRate = Random.Range(3f, 7f);
            _canFire = Time.time + _fireRate;
            GameObject enemyLaser = Instantiate(_laserPrefab, transform.position, Quaternion.identity);
            Laser[] lasers = enemyLaser.GetComponentsInChildren<Laser>();
            
            for (int i = 0; i < lasers.Length; i++)
            {
                lasers[i].AssignEnemyLaser();
            }
        }
    }

    void CalculateMovement()
    {
        y = topPixel;
        x = Random.Range(-9.267156f, 9.267156f);
        transform.Translate(Vector3.down * speed * Time.deltaTime);
        if (transform.position.y <= -5f)
        {
            transform.position = new Vector3(x, y, z);
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            Player player = other.transform.GetComponent<Player>();
            if (player != null)
            {
                player.Damage();
            }

            gameObject.GetComponent<BoxCollider2D>().enabled = false;
            _anim.SetTrigger("OnEnemyDeath");
            speed = 0;
            _audioSource.Play();
            Destroy(this.gameObject, 2.5f);
        }
        if (other.tag == "Laser")
        {
            Destroy(other.gameObject);
            if (_player != null)
            {
                _player.AddScore(10);
            }

            gameObject.GetComponent<BoxCollider2D>().enabled = false;
            _anim.SetTrigger("OnEnemyDeath");
            speed = 0;
            _audioSource.Play();
            Destroy(this.gameObject, 2.5f);
        }
    }
}




