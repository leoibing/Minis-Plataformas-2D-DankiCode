using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tiro : MonoBehaviour
{
	public GameObject bullet;
    void Start()
    {
		for(int i=0; i < 3; i++)
		{
			//Instantiate(bullet, new Vector3(0,i,i), bullet.transform.rotation);
			GameObject obj = Instantiate(bullet, new Vector3(0,i,i), Quaternion.Euler(0,20,20));
			Destroy(obj,5);
		}
    }
}
