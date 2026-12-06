using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ABShooting : MonoBehaviour
{
    public KeyCode Return;
    public Transform shootingPoint;
    public GameObject bullet;
    public SpriteRenderer sr;
    private Animator anim;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    public float shotDelay = 0.20f;

    void Update()
    {
    if (Input.GetKeyDown(Return))
    {
        anim.SetTrigger("Attack");
        StartCoroutine(ShootAfterDelay());
    }
    }

    IEnumerator ShootAfterDelay()
    {
    yield return new WaitForSeconds(shotDelay);
    Instantiate(bullet, shootingPoint.position, shootingPoint.rotation);
    }
}
