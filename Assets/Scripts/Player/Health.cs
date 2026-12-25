using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    public int health = 100;
    [SerializeField] GameObject dieMessagePrefab;
    ScoreManager player;
    bool isDying = false;

    void Start()
    {
        player = GetComponent<ScoreManager>();
        health = PlayerPrefs.GetInt("Health", health);
    }

    void Update()
    {
        if (health <= 0 && !isDying)
        {
            Broke();
        }

        player.UpdateHealth(health);
    }

    public void takeDamage(int damage)
    {
        if (isDying)
            return;
        health -= damage;
        if (health <= 0)
        {
            OnDie.Invoke();
            DisableShoot();
            Instantiate(dieMessagePrefab);
            health = 0;
            Timer.Begin(Timer.Lives);
        }
    }

    public void DisableShoot()
    {
        GunManager shoot = GetComponent<GunManager>();

        if (shoot)
        {
            shoot.isShooting = false;
            shoot.shootCanvas.SetActive(false);
        }
    }

    public void takelife(int power)
    {
        health += power;
        if (health > 100)
            health = 100;
    }

    public void Broke()
    {
        if (isDying)
            return;
        isDying = true;
        StartCoroutine(Die());
    }

    IEnumerator Die()
    {
        yield return new WaitForSeconds(2);
        AudioCreater.Instance.ResumeTheme();
        SceneManager.LoadScene(SceneIndex.AllLevels);
    }


    [Header("Events")]

    public UnityEvent OnDie;
    public class BoolEvent : UnityEvent<bool> { }
}
