using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movimento : MonoBehaviour
{
	public Animator animation;
	public float timer;
	//public float angle = 0;

    void Update()
    {
		timer += Time.deltaTime;
		if(timer >= 10f)
		{
			animation.Rebind();
		}else if(timer >= 3f)
		{
			animation.Play("PlayerRunning");
		}

		/*angle++;
		if(angle > 360)
			angle = 0;
		GameObject inimigo = GameObject.Find("Inimigo");
		//transform.Translate(0.02f,0.02f,0.02f);
		transform.rotation = Quaternion.Euler(angle,angle,angle);
		transform.localScale = new Vector3(2f,2f,2f);
		inimigo.transform.rotation = Quaternion.Euler(angle,angle,angle);
		transform.position = new Vector3(0,1,-1);*/
    }
}
