using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    // reference ke playernya
    public Transform playerTarget;

    // batas kamera alias offsetnya
    public Vector3 offset;

    // kecepata gerak kameranya
    public float camSpeed;

    private void LateUpdate()
    {
        // pake lerp biar halus pergerakannya
        transform.position = Vector3.Lerp(transform.position, playerTarget.position + offset, camSpeed * Time.deltaTime);
    }
}
