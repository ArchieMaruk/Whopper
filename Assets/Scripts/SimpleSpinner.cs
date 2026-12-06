using UnityEngine;

public class SimpleSpinner : MonoBehaviour
{
    public float speed = 90f;
    void Update()
    {
        transform.Rotate(Vector3.up, speed * Time.deltaTime, Space.World);   // world up, so a coin turned on its side still spins
    }
}