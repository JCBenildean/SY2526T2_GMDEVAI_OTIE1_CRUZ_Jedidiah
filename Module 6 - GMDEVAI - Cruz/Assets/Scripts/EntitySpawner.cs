using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EntitySpawner : MonoBehaviour
{
    public GameObject monster;
    public GameObject celebrity;
    GameObject[] agents;

    float despawnTime = 5f;

    // Start is called before the first frame update
    void Start()
    {
        agents = GameObject.FindGameObjectsWithTag("Agent");
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("Monster Spawned");

            RaycastHit hit;
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray.origin, ray.direction, out hit))
            {
                GameObject m = Instantiate(monster, hit.point, monster.transform.rotation);
                Destroy(m, despawnTime);

                foreach (GameObject a in agents)
                {
                    a.GetComponent<AIControl>().DetectNewMonster(hit.point);
                }
            }
        }

        if (Input.GetMouseButtonDown(1))
        {
            Debug.Log("Celebrity Spawned");

            RaycastHit hit;
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray.origin, ray.direction, out hit))
            {
                GameObject m = Instantiate(celebrity, hit.point, celebrity.transform.rotation);
                Destroy(m, despawnTime);

                foreach (GameObject a in agents)
                {
                    a.GetComponent<AIControl>().DetectNewCelebrity(hit.point);
                }
            }
        }
    }
}
