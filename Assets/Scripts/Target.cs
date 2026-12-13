using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class Target : MonoBehaviour
{
	public float minHeight = 12;
	public float maxHeight = 18;
	public float torqueRange = 10;
	public float xRange = 4;
	public float spawnPositionY = -6;
	private Rigidbody targetRigidbody;
	
    // Start is called before the first frame update
    void Start()
    {
       targetRigidbody = GetComponent<Rigidbody>();
       
       targetRigidbody.AddForce(RandomForce(),ForceMode.Impulse);
       targetRigidbody.AddTorque(RandomTorque(),RandomTorque(),RandomTorque(),ForceMode.Impulse);
       transform.position = RandomSpawnPosition();
    }

    private void Update()
    {
	    if (Input.GetMouseButtonDown(0))
	    {
		   
		    Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
		    Debug.DrawRay(ray.origin,ray.direction * 100,Color.green,2);
		    if (Physics.Raycast(ray, out RaycastHit hit))
		    {
			    if (hit.transform == transform)
			    {
				    Destroy(gameObject);
			    }
		    }
	    }
    }

    private Vector3 RandomForce()
    {
	    return Vector3.up * Random.Range(minHeight, maxHeight);
    }

    private float RandomTorque()
    {
	    return Random.Range(-torqueRange, torqueRange);
    }

    private Vector3 RandomSpawnPosition()
    {
	    return new Vector3(Random.Range(-xRange, xRange), spawnPositionY);
    }

    private void OnTriggerEnter(Collider other)
    {
	    if (other.TryGetComponent(out DeathZone deathZone))
	    {
		   Destroy (gameObject);  
	    }
    }
}
