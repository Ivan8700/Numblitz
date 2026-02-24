using UnityEngine;

public class DestroyOutOfBounds : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // check if GameManager exists
        if (GameManager.Instance == null)
            return;
        // check if object is outside the play area
        if (GameManager.Instance.IsOutOfBounds(transform.position))
            Destroy(gameObject);
        
    }
}
