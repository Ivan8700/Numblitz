using UnityEngine;

public class Billboard : MonoBehaviour
{
    private Transform cam;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = Camera.main.transform;
    }

    void LateUpdate()
    {
        Vector3 cameraEuler = cam.rotation.eulerAngles;

        transform.rotation = Quaternion.Euler(cameraEuler.x, 0, 0);
    }
}
