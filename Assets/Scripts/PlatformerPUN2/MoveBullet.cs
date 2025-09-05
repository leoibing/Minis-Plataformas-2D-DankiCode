using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using Photon.Realtime;

public class MoveBullet : MonoBehaviour
{
    void Update()
    {
        transform.position += new Vector3(0.05f,0,0);
    }
}
