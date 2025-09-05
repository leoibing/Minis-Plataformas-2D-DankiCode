using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using Photon.Realtime;

public class MovePlayer : MonoBehaviourPun
{
    void Update()
    {
		if(photonView.IsMine)
		{ // Este é meu player.
			if(Input.GetKey("right"))
			{
				transform.position += new Vector3(0.02f,0,0);
			}
			if(Input.GetKey("left"))
			{
				transform.position -= new Vector3(0.02f,0,0);
			}

			if(Input.GetKeyUp("space"))
			{
				GetComponent<Rigidbody2D>().AddForce(new Vector2(0,3f), ForceMode2D.Impulse);
			}

			if(Input.GetKeyUp("z"))
			{
				PhotonNetwork.InstantiateSceneObject("Bullet", transform.position, Quaternion.identity);
			}

			if(Input.GetKeyUp("n"))
			{
				photonView.RPC("changeColour", RpcTarget.AllBuffered/*, r, g, b*/);
			}
		}
    }

	[PunRPC]
	void changeColour()
	{
		GetComponent<SpriteRenderer>().color = new Color(1,1,1);
	}

	/*[PunRPC]
	void changeColour(float r, float g, float b)
	{
		cube.GetComponent<Renderer>().material.color = new Color(r, g, b, 1f);
	}*/
}
