using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class TimelineControll : MonoBehaviour
{
	PlayableDirector timeline;

    void Start()
    {
		timeline = GetComponent<PlayableDirector>();
		timeline.Play();
    }

    void Update()
    {
		if(timeline.state != PlayState.Playing)
		{
			Debug.Log("Terminamos");
			Destroy(gameObject);
		}
    }
}
