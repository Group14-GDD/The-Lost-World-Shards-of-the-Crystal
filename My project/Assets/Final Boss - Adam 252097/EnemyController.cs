using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public int health=7;
	public float maxSpeed = 2;
    public int damage = 1;
    [HideInInspector]
    public SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

	public void Flip()
	{
		sr.flipX =!sr.flipX;
	}
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            FindObjectOfType<HunterStats>().TakeDamage(damage);
            Flip();
        }
        else if (other.tag == "Wall")
        {
            Flip();
        }
    }

    public void EnemyTakeDamage(int damage)
	{
		health -= damage;

		if (health <= 0)
		{
			health = 0;
		}

		
		if (health == 0)
		{
			Debug.Log("Enemy Finished"); 
			Destroy(gameObject);
		}
	}
}
