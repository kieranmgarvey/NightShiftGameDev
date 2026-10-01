using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;

    public Vector3 offset = new Vector3(0f, 0f, -10f);

    void LateUpdate()
    {
        if (player != null)
        {
            float newXPosition = player.position.x + offset.x;
            
            transform.position = new Vector3(newXPosition, transform.position.y, transform.position.z);
        }
    }
}