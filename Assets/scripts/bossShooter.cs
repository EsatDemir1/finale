using UnityEngine;

public class BossShooter : MonoBehaviour
{
    public HeroPlayer boss;
    public HeroPlayer player;
    public GameObject fireProjectile;
    public float fireDelay = 0.2f; // animasyon başladıktan kaç saniye sonra top çıksın

    void Start()
    {
        InvokeRepeating(nameof(Shoot), 2f, 2f);
    }

    void Shoot()
    {
        if (boss.isDead || player.isDead) return;

        boss.animController.SetTrigger("Attack");
        Invoke(nameof(SpawnBall), fireDelay);
    }

    void SpawnBall()
    {
        if (boss.isDead || player.isDead) return;

        GameObject ball = Instantiate(fireProjectile, transform.position + new Vector3(0, 1, 0), Quaternion.identity);
        Projectile p = ball.GetComponent<Projectile>();
        p.direction = Mathf.Sign(player.transform.position.x - transform.position.x);
        p.targetTag = "Player";
        p.damage = 50;
    }
}
