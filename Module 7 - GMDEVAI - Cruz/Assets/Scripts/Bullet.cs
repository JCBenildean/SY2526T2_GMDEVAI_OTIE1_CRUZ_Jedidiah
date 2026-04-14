using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour {

	public GameObject explosion;
    public int damage = 10;

    void OnCollisionEnter(Collision col)
    {
    	GameObject e = Instantiate(explosion, this.transform.position, Quaternion.identity);

        Health hp = col.gameObject.GetComponent<Health>();
        if (hp != null)
        {
            hp.TakeDamage(damage);
        }

        Destroy(e,1.5f);
    	Destroy(this.gameObject);
    }
}
