using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    public PlayerController player;
    EnemyScript[] enemies;
    public UIHandler uiHandler;

    public AudioClip winSound;
    AudioSource audioSource;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        enemies = FindObjectsByType<EnemyScript>(FindObjectsSortMode.None);

        player.onTalkedToNPC += HandlePlayerTalkedToNPC;
    }

    // Update is called once per frame
    void Update()
    {
        if(player.health <= 0)
        {
            uiHandler.DisplayLoseScreen();
            Invoke(nameof(ReloadScene), 3f);
        }

        //if (AllEnemiesFixed())
        //{
        //    uiHandler.DisplayWinScreen();
        //    Invoke(nameof(ReloadScene), 3f);
        //}
    }

    private bool AllEnemiesFixed()
    {
        foreach(EnemyScript enemy in enemies)
        {
            if (enemy.isBroken)
                return false;
        }

        return true;
    }

    void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void HandlePlayerTalkedToNPC()
    {
        if (AllEnemiesFixed())
        {
            audioSource.PlayOneShot(winSound);
            uiHandler.DisplayWinScreen();
            Invoke(nameof(ReloadScene), 3f);
        }
        else
        {
            UIHandler.instance.DisplayDialogue();
        }
    }
}
