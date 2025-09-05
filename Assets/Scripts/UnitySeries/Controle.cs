using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Controle : MonoBehaviour
{
    public bool bateu = false;

    void Update()
    {
        if(bateu)
		{
			Debug.Log("foi");
		}
    }
}
