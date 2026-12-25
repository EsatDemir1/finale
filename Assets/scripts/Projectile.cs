using UnityEngine;

public class Projectile : MonoBehaviour
{
    public bool hitSomething = false;
    public float direction = 1f;
    public string targetTag;
    public int damage;

    void Update()
    {
        if (hitSomething == false)
        {
            transform.Translate(Vector3.right * direction * 5 * Time.deltaTime);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hitSomething) return;

        if (collision.CompareTag("Wall") || collision.CompareTag(targetTag))
        {
            if (collision.CompareTag(targetTag))
            {
                HeroPlayer target = collision.GetComponent<HeroPlayer>();
                target.TakeDamage(damage, target.hitEffect2Prefab);
            }

            hitSomething = true;
            transform.GetChild(0).gameObject.SetActive(false);
            transform.GetChild(1).gameObject.SetActive(true);
            Invoke("DestroyProjectile", 1f);
        }
    }

    void DestroyProjectile()
    {
        Destroy(gameObject);
    }
}