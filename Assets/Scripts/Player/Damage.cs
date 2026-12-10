using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Damage : MonoBehaviour
{
    public Animator damage;

    public void OnCollosionWithEnemy()
    {
       Invincible();
    }

    public void Invincible()
    {
        StartCoroutine("IdleAgain");
    }



    IEnumerator IdleAgain()
    {
        yield return new WaitForSeconds(0.1f);
        AudioCreater.Instance.PlayAhh();
        damage.SetBool("damaging", true);
        gameObject.layer = Layers.Invincible;
        yield return new WaitForSeconds(1);
        gameObject.layer = Layers.Player;
        damage.SetBool("damaging", false);
    }
}
