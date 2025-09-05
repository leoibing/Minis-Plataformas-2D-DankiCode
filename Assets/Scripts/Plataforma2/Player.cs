using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
	Rigidbody2D rb;
	public float Speed = 2f;
	public float JumpForce = 5f;
	private bool jump = false;

    void Start()
    {
		rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
		float movement = Input.GetAxisRaw("Horizontal");
		rb.velocity = new Vector2(movement * Speed, rb.velocity.y);
		float h = UltimateJoystick.GetHorizontalAxis( "moviment" );
		rb.velocity = new Vector2(h * Speed, rb.velocity.y);

		if(movement < 0)
		{
			transform.eulerAngles = new Vector2(0, 180);
		}
		if(h < 0)
		{
			transform.eulerAngles = new Vector2(0, 180);
		}

		if(movement > 0)
		{
			transform.eulerAngles = new Vector2(0, 0);
		}

		if(h > 0)
		{
			transform.eulerAngles = new Vector2(0, 0);
		}

		//float v = UltimateJoystick.GetVerticalAxis( "moviment" );
		//rb.velocity = new Vector2(rb.velocity.x, v * Speed);

		if(Input.GetKeyDown(KeyCode.Space))//if( UltimateJoystick.GetTapCount( "jump" ) )
		{
			if (jump)
			{
				rb.AddForce(Vector2.up * JumpForce, ForceMode2D.Impulse);
				jump = false;
			}
		}
    }

	private void OnCollisionEnter2D(Collision2D col)
	{
		jump = true;
	}
}
