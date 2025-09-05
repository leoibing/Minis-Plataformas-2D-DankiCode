using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Moviment : MonoBehaviour
{
    void Update()
    {
        if(Input.GetKeyDown("w"))
		{
			transform.Translate(0,0,1f);
		}

		if(Input.GetKeyDown("s"))
		{
			transform.Translate(0,0,-1f);
		}

		if(Input.GetKeyDown("a"))
		{
			transform.Translate(-1f,0,0);
		}

		if(Input.GetKeyDown("d"))
		{
			transform.Translate(1f,0,0);
		}

		/*GameObject[] player = GameObject.FindGameObjectsWithTag("Player");

		for(int i=0; i < player.Length; i++)
		{
			player[i].transform.Translate(0.04f,0,0);
		}*/
    }
}
