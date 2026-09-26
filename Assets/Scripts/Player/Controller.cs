using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;


public class Controller : MonoBehaviour
{

	public float speed = 5f;
	public Vector2 jumpSpeed = new Vector2(5f, 9f);
	public bool jumpAvailable = false;
	public bool isUnderWater = false;
	public UnityEngine.Rendering.Universal.Light2D lightCircle;
	public UnityEngine.Rendering.Universal.Light2D pointLight;
	[SerializeField] GameObject canvasPrefab;
	[SerializeField] GameObject bowPrefab;
	[SerializeField] GameObject divePrefab;
	[SerializeField] Sprite normalPlayerSprite;
	[SerializeField] Sprite bluePlayerSprite;
	[SerializeField] Sprite bowPlayerSprite;
	[HideInInspector]
	public float movementX = 0f;
	[HideInInspector]
	public float movementY = 0f;
	private Joystick joy;
	private Rigidbody2D rb;

	public void IsUnderWater(bool say)
    {
		isUnderWater = say;
    }

	private void Awake()
	{
		GameObject clone = Instantiate(canvasPrefab);
		Button jumpButton = clone.GetComponentInChildren<Button>();

		//jumpButton.onClick.AddListener(() => { Jump(false); });

		// Better for touch inputs
		EventTrigger trigger = clone.GetComponentInChildren<EventTrigger>();
		EventTrigger.Entry entry = new EventTrigger.Entry();
		entry.eventID = EventTriggerType.PointerDown;
		entry.callback.AddListener((data) => { Jump(); });
		trigger.triggers.Add(entry);

		joy = clone.GetComponentInChildren<Joystick>();

	}

    void Start()
	{
		lightCircle.intensity = 2;
		int playerIndex = PlayerPrefs.GetInt("PlayerIndex", 1);
		rb = GetComponent<Rigidbody2D>();
		PlayerSprite.ChangeSprite(gameObject, playerIndex, normalPlayerSprite, bluePlayerSprite, bowPlayerSprite);
		if (playerIndex == 0)
		{
			lightCircle.color = new Color(0.5f, 0.5f, 0.2f, 1.0f);
			pointLight.color = new Color(0.5f, 0.5f, 0.2f, 1.0f);
		}
		if (playerIndex == 1)
		{
			lightCircle.color = new Color(0.2f, 0.3f, 1.0f, 1.0f);
			pointLight.color = new Color(0.2f, 0.5f, 1.0f, 1.0f);
		}
		else if (playerIndex == 2)
		{
			GameObject bowCopy = Instantiate(bowPrefab, transform.position, Quaternion.identity);
			bowCopy.GetComponent<Bow>().player = transform;
			lightCircle.color = new Color(0.5f, 0.2f, 1.0f, 1.0f);
			pointLight.color = new Color(0.5f, 0.2f, 1.0f, 1.0f);
		}
		if (isUnderWater)
        {
			GameObject diveCopy = Instantiate(divePrefab, transform.position, Quaternion.identity);
			diveCopy.GetComponent<Dive>().player = transform;
		}
	}


	void Update()
	{
		movementX = joy.Horizontal;
		movementY = joy.Vertical;
		if (movementX != 0f)
		{
			rb.linearVelocity = new Vector2(movementX * speed, rb.linearVelocity.y);
		}
		if (rb.gravityScale == 0 || isUnderWater)
        {
			if (movementY != 0f)
			{
				rb.linearVelocity = new Vector2(rb.linearVelocity.x, movementY * speed);
			}
			rb.linearVelocity = new Vector2(rb.linearVelocity.x, movementY * speed);
		}

		if (joy.Vertical > 0.4f)
		{
			Jump();
		}

		//if (joy.Vertical < -0.8f)
		//{
		//	rb.linearVelocity = new Vector2(rb.linearVelocity.x, movementY * speed);
		//}

	}

    private void FixedUpdate()
	{
		if (rb.linearVelocity.y < 0)
		{
			rb.gravityScale = 2.5f;
		}
		else if (rb.linearVelocity.y > 0)
		{
			rb.gravityScale = 2.0f;
		}
        else
        {
			rb.gravityScale = 1f;
        }
	}

    public void Jump()
    {
		if (jumpAvailable)
		{
			FindAnyObjectByType<AudioCreater>().PlayJump();
			rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpSpeed.y*1.4f);
			//rb.AddForce(Vector2.up * jumpSpeed.y, ForceMode2D.Impulse);
			jumpAvailable = false;
		}
	}

    private void OnCollisionEnter2D(Collision2D collision)
    {
		if (collision.gameObject.layer == 8)
		{
			jumpAvailable = true;
		}
	}

}
