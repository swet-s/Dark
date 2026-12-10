using UnityEngine;
using UnityEngine.Events;

public class FindLight : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject lightSource;
    public GameObject equipedLight;
    public Vector2 Speed;
    void Start()
    {
        lightSource.SetActive(true);
        equipedLight.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        OnTrigger.Invoke();
        AudioCreater.Instance.PlayEquip();
        Rigidbody2D player = collision.attachedRigidbody;
        if (player == null || !player.CompareTag("Player"))
            player = GameObject.FindGameObjectWithTag("Player").GetComponent<Rigidbody2D>();
        player.linearVelocity = Speed;
    }

    [Header("Events")]

    public UnityEvent OnTrigger;
    public class BoolEvent : UnityEvent<bool> { }
}
