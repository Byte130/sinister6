using UnityEngine;

public class rotateKitsuneMask : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.localRotation = Quaternion.Euler(-90, 0, 0);
    }
}
