using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Colisao : MonoBehaviour
{
	void OnCollisionEnter(Collision colisao)
	{
		//Debug.Log("colisao");
		GameObject obj = colisao.gameObject;
		if(obj.tag == "Inimigo")
		{
			Destroy(obj,1);
		}
		//colisao.transform.Translate(0.4f,0,0);
		//colisao.gameObject.GetComponent<Controle>().bateu = true;
	}
}
