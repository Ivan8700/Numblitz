using TMPro;
using UnityEngine;

public class ProjectileScript : MonoBehaviour
{
    private int number;
    public float speed = 10f;

    [SerializeField] private TMP_Text numberText;
    void Start()
    {
        if (numberText != null)
        {
            numberText.text = number.ToString();
        }
    }

    void Update()
    {
        transform.position += transform.forward * speed * Time.deltaTime;
    }
    public void SetSpeed(float n)
    {
        speed = n;
    }
    public void SetNumber(int n)
    {
        number = n;
        // UpdateVisuals(); later, update visuals based on the number...
        // UpdateSpeed or size... depends on the implementation - different prefabs for each or generic change?

    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            EnemyController enemy = collision.gameObject.GetComponent<EnemyController>();
            if (enemy != null)
            {
                int enemyNumber = enemy.GetNumber();
                Shop s = GameManager.Instance.GetComponent<Shop>();
                if (s == null)
                {
                    Debug.Log("No shop on gamemanager!");
                    return;
                }
                // Wild/Strength projectile (-1) always destroys enemy
                if (number == -1 || GameManager.Instance.instaKill)
                {
                    enemy.PlayDirectionalDeathEffect(transform.forward);
                    Destroy(enemy.gameObject);
                    s.AddCredits(3);
                }
                switch (GameManager.Instance.CurrentGameMode)
                {
                    case GameMode.Exact:
                        // Exact mode: numbers must match exactly
                        if (enemyNumber == number)
                        {
                            Debug.Log("Hit matching enemy with number: " + number);
                            enemy.PlayDirectionalDeathEffect(transform.forward);
                            Destroy(enemy.gameObject);
                            s.AddCredits(3);
                        }
                        break;
                    case GameMode.Efficiency:
                        int newEnemyNumber = enemyNumber - number;
                        if (newEnemyNumber <= 0)
                        {
                            Debug.Log($"newEnemyNumber is below zero. Destroying enemy.");
                            enemy.PlayDirectionalDeathEffect(transform.forward);
                            Destroy(enemy.gameObject);

                            int creditRewardAmount = enemy.RewardCredits();
                            s.AddCredits(creditRewardAmount);
                        }
                        else
                        {
                            Debug.Log($"Efficiency mode: Projectile {number} reduced enemy from {enemyNumber} to {newEnemyNumber}");
                            enemy.addHitCount();
                            enemy.SetNumber(newEnemyNumber);
                        }
                        break;
                }
            }
        }
        else if (collision.gameObject.CompareTag("Boss"))
        {
            BossController boss = collision.gameObject.GetComponent<BossController>();
            if (boss != null)
            {
                int enemyNumber = boss.GetNumber();
                if (number == -1)
                {
                    boss.TakeBossDamage(GameManager.Instance.GetStrengthDamageToBoss());                    
                }
                else
                {
                    boss.TakeBossDamage(number);
                }
            }
        }
        // Destroy the projectile on impact
        Destroy(gameObject);
    }
}
