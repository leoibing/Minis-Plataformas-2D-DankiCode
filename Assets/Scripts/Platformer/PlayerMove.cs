using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
	private bool jump = false;
	private Rigidbody2D rb;
	[SerializeField]
	private float JumpForce = 4f;
	[SerializeField]
	private float Speed = 2f;
	/*public float distanceToCheck = 0.01f;
	public float offset = 0.2f;
	public Vector2 surfacePosition;
	ContactFilter2D filter;
	Collider2D[] results = new Collider2D[1];
	public Transform JumpPivot;
	public float radius = 0.15f;
	public LayerMask layerGround;
	private BoxCollider2D bc2d;*/

	private void Awake()
	{
		rb = GetComponent<Rigidbody2D>();
	}

	private void Start()
	{
		//bc2d = GetComponent<BoxCollider2D>();
	}

	private void Update()
	{
		/*Vector2 point = transform.position + Vector3.down * offset;
        Vector2 size = new Vector2(transform.localScale.x, transform.localScale.y);
        if (Physics2D.OverlapBox(point, size, 0, filter.NoFilter(), results) > 0)
        {
            jump = true;
            surfacePosition = Physics2D.ClosestPoint(transform.position, results[0]);
        }
        else {
            jump = false;
        }*/

		/*Vector2 point = transform.position + Vector3.down * offset;
        Vector2 size = new Vector2(transform.localScale.x, transform.localScale.y);
        jump = Physics2D.OverlapBox(point, size, 0);*/

		/*if (Physics2D.Raycast(transform.position, Vector2.down, distanceToCheck))
        {
            jump = true;
        }
        else
        {
            jump = false;
        }*/
	}

	private void FixedUpdate()
	{
		float horizontal = Input.GetAxisRaw("Horizontal");//Raw não é analogico
		rb.velocity = new Vector2(horizontal * Speed, rb.velocity.y);

		if (horizontal < 0)
		{
			transform.eulerAngles = new Vector2(0, 180);
		}
		if (horizontal > 0)
		{
			transform.eulerAngles = new Vector2(0, 0);
		}

		if (Input.GetKeyDown("up") ^ Input.GetKeyDown("space"))
		{
			if (jump)
			{
				rb.AddForce(new Vector2(0, JumpForce), ForceMode2D.Impulse);
				jump = false;
			}
		}
	}

	private void OnTriggerEnter2D(Collider2D col)
	{
		jump = true;
	}

	/*private bool isGrounded()
	{
		RaycastHit2D ground = Physics2D.BoxCast(bc2d.bounds.center, bc2d.bounds.size, 0, Vector2.down, 0.1f, layerGround);
		return ground.collider != null;
	}*/

	private void OnCollisionEnter2D(Collision2D other)
	{
		/*if (Physics2D.OverlapCircle(JumpPivot.position, radius, layerGround))
		{
			jump = true;
		}*/

		/*if(other.transform.tag == "Ground" && other.contacts[0].normal == Vector2.up)
    	{
        	jump = true;
    	}*/

		/*if (Physics2D.Raycast(transform.position, Vector2.down, distanceToCheck))
		{
			jump = true;
		}*/
	}

	/*void OnDrawGizmos()
	{
		Gizmos.DrawWireSphere(JumpPivot.position, radius);
	}*/
}
/*if (Input.GetKey("right"))
{
	rb.AddForce(new Vector2(Speed,0),ForceMode2D.Impulse);
}
if (Input.GetKey("left"))
{
	rb.AddForce(new Vector2(-Speed, 0), ForceMode2D.Impulse);
}*/
