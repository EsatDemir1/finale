using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HeroPlayer : MonoBehaviour
{
    public Animator animController;
    public int heroHealth = 100;
    public bool isDead = false;
    public bool isPlayer = false; // sadece oyuncuda işaretli
    public Slider healthBar;
    public TextMeshProUGUI healthText;
    public GameObject hitEffectPrefab;
    public GameObject hitEffect2Prefab;
    public HeroPlayer enemy;
    public GameObject gameOverPanel;
    public float attackRange = 2f;
    public GameObject fireProjectile;

    void Start()
    {
        if (healthBar != null)
        {
            healthBar.maxValue = heroHealth;
            healthBar.value = heroHealth;
        }
    }

    void Update()
    {
        if (!isPlayer || isDead) return;

        if (Keyboard.current.aKey.isPressed)
        {
            transform.Translate(Vector3.left * 5 * Time.deltaTime);
            GetComponent<SpriteRenderer>().flipX = true;
            animController.SetBool("Run", true);
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            transform.Translate(Vector3.right * 5 * Time.deltaTime);
            GetComponent<SpriteRenderer>().flipX = false;
            animController.SetBool("Run", true);
        }
        else
        {
            animController.SetBool("Run", false);
        }

        if (Keyboard.current.wKey.wasPressedThisFrame)
        {
            animController.SetTrigger("Jump");
            GetComponent<Rigidbody2D>().AddForce(Vector2.up * 5, ForceMode2D.Impulse);
        }

        if (Keyboard.current.qKey.wasPressedThisFrame) AttackButton();
        if (Keyboard.current.eKey.wasPressedThisFrame) Attack2Button();
    }

    public void TakeDamage(int damage, GameObject effectPrefab)
    {
        if (isDead) return;

        heroHealth = Mathf.Max(heroHealth - damage, 0);
        if (healthBar != null) healthBar.value = heroHealth;
        if (healthText != null) healthText.text = "Health: " + heroHealth;

        if (effectPrefab != null)
        {
            GameObject effect = Instantiate(effectPrefab, transform.position, Quaternion.identity);
            Destroy(effect, 2f);
        }

        if (heroHealth <= 0) GameOver();
        else animController.SetTrigger("Hurt");
    }

    public void GameOver()
    {
        isDead = true;
        animController.SetBool("Run", false);
        animController.SetBool("Death", true);
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
    }

    // Q: yakın saldırı
    public void AttackButton()
    {
        if (isDead || enemy.isDead) return;

        animController.SetTrigger("Attack");
        if (Vector2.Distance(transform.position, enemy.transform.position) <= attackRange)
            enemy.TakeDamage(20, enemy.hitEffectPrefab);
    }

    // E: hero'nun ateş topu
    public void Attack2Button()
    {
        if (isDead) return;

        animController.SetTrigger("Attack2");
        GameObject ball = Instantiate(fireProjectile, transform.position + new Vector3(0, 1, 0), Quaternion.identity);
        Projectile p = ball.GetComponent<Projectile>();
        p.direction = GetComponent<SpriteRenderer>().flipX ? -1f : 1f;
        p.targetTag = "Enemy";
        p.damage = 25;
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
