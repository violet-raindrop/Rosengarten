using UnityEngine;

public class MeleeAttack : MonoBehaviour
{
    public int ATK = 1;
    public float durationInSeconds = 0.3f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // destroying object quickly so slash doesnt stay in game for too long
        Destroy(gameObject, durationInSeconds);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        // on collision with an enemy, attack them and deplete their hp
        if (collision.transform.tag == "Enemy")
        {
            // do damage here
            collision.gameObject.GetComponent<Enemy>().TakeDamage(ATK);
        }
    }

    // setting the damage to do (so you can instantiate it with a player with an attack stat)
    public void SetDamage(int damage)
    {
        ATK *= damage;
    }
}