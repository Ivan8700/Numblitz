using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Rotation Settings")]
    public float rotationSpeed = 10f;

    [Header("Shooting Settings")]
    [SerializeField] float shoot_delay = 0.25f;
    private float shootTimer = 0f;
    [SerializeField] GameObject projectilePrefab;
    [SerializeField] float spawnOffset = 2f; // Adjust spawn location
    [SerializeField] float projectileSpeed = 10f;

    void Update()
    {
        if (shootTimer > 0f)
            shootTimer -= Time.deltaTime;
        // Rotate left around world Y direction
        if (Input.GetKey(KeyCode.A))
        {
            transform.Rotate(Vector3.up, -rotationSpeed * Time.deltaTime, Space.World);
        }

        // Rotate right around world Y
        if (Input.GetKey(KeyCode.D))
        {
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);
        }

        // Shoot projectile if cd passed
        if (Input.GetKey(KeyCode.Space) && shootTimer <= 0f)
        {
            ShootProjectile();
            shootTimer = shoot_delay;  // reset cooldown
        }
    }

    //instantiates a projectile with offset from the player to fly forward
    void ShootProjectile() 
    {
        if (projectilePrefab == null)
        {
            Debug.LogError("No projectile prefab assigned!");
            return;
        }

        // store location with offset in the direction of the Local Y (updated later based on the new tower model)
        Vector3 spawnPosition = transform.position + transform.TransformDirection(Vector3.up) * spawnOffset;
        // Get the rotation of the player in Y direction.
        Quaternion yRotation = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
        // Instantiate projectile with Y rotation on the offset position
        GameObject projectile = Instantiate(projectilePrefab, spawnPosition, yRotation);
        Debug.Log("SHOOT called by: " + gameObject.name);

        // Modify his default speed to the player's serialized field value
        ProjectileScript mover = projectile.GetComponent<ProjectileScript>();
        mover?.SetSpeed(projectileSpeed);

        // SET THE PROJECTILE NUMBER
        GameManager g = GameManager.Instance;
        if (!g.HasProjectiles())
        {
            Debug.Log("No projectiles left!");
            return;
        }
        
        int proj_num = g.GetTopProjectile();
        mover.SetNumber(proj_num);
        g.PopTopProjectile();
        g.PushRandomProjectile();
        Debug.Log("Launched projectile " + proj_num);

    }
}
