using UnityEngine;

public class PlayerBullet : MonoBehaviour
{
    int ATK;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // destroy in 3 seconds
        Destroy(gameObject, 3);
    }

    // when bullet hits enemy, hurt it
    //      when bullet hits something else applicable, doesn't hurt but still disappears
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.tag == "Enemy")
        {
            // do damage here
            collision.gameObject.GetComponent<Enemy>().TakeDamage(ATK);
        }
        Destroy(gameObject, 0);
    }

    // set damage so that its damage rises when player ATK rises
    public void SetDamage(int damage)
    {
        ATK = damage;
    }
}
