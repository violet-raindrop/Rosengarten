using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

// script that counts all enemies and counts down when enemy dies
public class EnemyCounter : MonoBehaviour
{
    int numEnemy = -1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // creates list to count how many slimes there are at the start
        List<GameObject> gos = GameObject.FindGameObjectsWithTag("Enemy").ToList<GameObject>();
        numEnemy = gos.Count();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        // if no more enemies. you win. yippee!
        if (numEnemy == 0) SceneManager.LoadScene("Win");
    }

    // for death counting
    public void decrementCounter() {
        --numEnemy;
        if (numEnemy < 0) numEnemy = 0;
    }

    // for ui
    public int getCount()
    {
        return numEnemy;
    }
}
