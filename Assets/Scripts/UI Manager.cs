using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public EnemyCounter enemyCounter;
    public PlayerController player;
    int seconds;
    int timer;
    int enemyCount;
    public GameObject reloadText;
    public GameObject dashCooldownText;
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI countText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // time tracker
        timer = 60;
        seconds = 0;

        // setting the indicators to the bool value they represent from the player
        reloadText.SetActive(player.gunReady());
        dashCooldownText.SetActive(player.dashReady());
    }

    // Update is called once per frame
    void Update()
    {
        // getting the count from the ui
        if (enemyCounter != null)
            enemyCount = enemyCounter.getCount();

        // setting the indicators to the bool value they represent from the player
        reloadText.SetActive(!player.gunReady());   
        dashCooldownText.SetActive(!player.dashReady());

        // setting timer and enemy count text 
        if (countText != null) countText.SetText(enemyCount.ToString());
        if (timeText  != null) timeText.SetText(seconds.ToString());
    }

    void FixedUpdate()
    {
        // very fixed frame, decrement timer. if timer == 0, a second has lapsed
        --timer;
        if (timer <= 0)
        {
            ++seconds;
            timer = 60;
        }
    }

    // simple getter
    public int timeLapsed() { 
        return seconds; 
    }
}
