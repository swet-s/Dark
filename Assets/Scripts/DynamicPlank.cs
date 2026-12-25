using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DynamicPlank : MonoBehaviour
{
    public float speed = 0f;
    public bool isVertical = false;
    public bool isFlipped = false;
    Rigidbody2D rb;
    bool flipAvail = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (isVertical)
        rb.linearVelocity = transform.up * -speed;
        else
        rb.linearVelocity = transform.right * -speed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Ground always flips the plank; only walls respect the cooldown. The levels rely on this.
        if (collision.gameObject.layer == Layers.Ground || (collision.gameObject.layer == Layers.Wall && flipAvail))
        {
            flipAvail = false;
            if (isVertical)
                transform.Rotate(180f, 0f, 0f);
            else
                transform.Rotate(0f, 180f, 0f);

            if (isFlipped)
                isFlipped = false;
            else if (!isFlipped)
                isFlipped = true;
            StartCoroutine("wait");
        }
    }

    IEnumerator wait()
    {
        yield return new WaitForSeconds(1f);
        flipAvail = true;

    }
}
