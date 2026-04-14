using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Drive : MonoBehaviour 
{
    public GameObject bullet;
    public GameObject turret;
    Health health;

    Collider tankCollider;

    public float speed = 10.0F;
    public float rotationSpeed = 100.0F;

    private void Start()
    {
        health = GetComponent<Health>();
    }

    void Update() 
    {
        float translation = Input.GetAxis("Vertical") * speed;
        float rotation = Input.GetAxis("Horizontal") * rotationSpeed;
        translation *= Time.deltaTime;
        rotation *= Time.deltaTime;
        transform.Translate(0, 0, translation);
        transform.Rotate(0, rotation, 0);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Fire();
        }
    }
    void Fire()
    {
        GameObject b = Instantiate(bullet, turret.transform.position, turret.transform.rotation);
        Rigidbody rb = b.GetComponent<Rigidbody>();

        tankCollider = GetComponent<Collider>();
        Collider bulletCollider = b.GetComponent<Collider>();
        Physics.IgnoreCollision(bulletCollider, tankCollider);

        rb.AddForce(turret.transform.forward * 500);
    }

    private void OnCollisionEnter(Collision collision)
    {
        
    }
}
