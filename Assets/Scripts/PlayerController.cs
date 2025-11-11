using UnityEngine;

//Check if there is Rigidbody on GameObject
[RequireComponent(typeof(Rigidbody))]

//rbt von MonoBehaviour (standard Script for Gameobjects)
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveAcceleration = 20f;    // wie schnell Kraft angewendet wird
    public float maxSpeed = 6f;             // horizontale Max-Geschwindigkeit (m/s)
    public float groundDrag = 1.5f;         // Luftwiderstand am Boden (bremst)
    public float airDrag = 0.1f;            // Luftwiderstand in der Luft

    [Header("Jump")]
    public float jumpForce = 6f;            // Sprungkraft (anpassbar)
    public float groundCheckRadius = 0.15f; // Radius für Bodencheck
    public Transform groundCheckPoint;      // Transform etwas unter der Kugel
    public LayerMask groundMask;            // welche Layer zählen als Boden
    public int maxJumps = 1;                // 1 = kein Doppelsprung, 2 = ein Doppelsprung

	[Header("UI")]
	public GameObject gameOverText;

	public Transform cameraTransform;

    private Rigidbody rb;
    private Camera cam;
    private int jumpsLeft;
    private bool isGrounded;

    void Awake() //Referenzen & Constraints
    {
        rb = GetComponent<Rigidbody>(); //getter fuer rigidbody object
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;	//Rotation nur um Y-Achse
        cam = Camera.main;
		if (cameraTransform == null && Camera.main != null)
			cameraTransform = Camera.main.transform;
    }

    void Start()
    {
        jumpsLeft = maxJumps;
        if (groundCheckPoint == null)
        {
            // Erstelle automatisch einen GroundCheck-Punkt falls keiner gesetzt ist
            GameObject g = new GameObject("GroundCheck");
            g.transform.SetParent(transform);
            g.transform.localPosition = new Vector3(0f, -0.5f, 0f); // unterhalb der Kugel
            groundCheckPoint = g.transform;
        }
    }

    void Update()
    {
        // Groundcheck
        isGrounded = Physics.CheckSphere(groundCheckPoint.position, groundCheckRadius, groundMask, QueryTriggerInteraction.Ignore);

        if (isGrounded)
        {
            jumpsLeft = maxJumps;
        }

        // Jump input (Space)
        if (Input.GetButtonDown("Jump") && jumpsLeft > 0)
        {
            Jump();
        }

        // Set drag je nach Boden/Luft
        rb.linearDamping = isGrounded ? groundDrag : airDrag;

		// Falls der Spieler zu tief fällt (unter die Plattformen)
		if (transform.position.y < -0.1f)
		{
			GameOver();
			// Debug.Log("Game Over");
			// Destroy(gameObject); // zerstört den Player
		}
    }

    void FixedUpdate()
    {
        // Input (unterstützt WASD / Pfeiltasten automatisch durch Input.GetAxis)
        float inputX = Input.GetAxis("Horizontal"); // A/D or Left/Right
        float inputZ = Input.GetAxis("Vertical");   // W/S or Up/Down (Z/Q on DE keyboards mapping handled by Unity axes)

        // Kamera-relative Bewegung: berechne forward/right auf XZ-Ebene
        Vector3 camForward = cam.transform.forward;
        camForward.y = 0f;
        camForward.Normalize();
        Vector3 camRight = cam.transform.right;
        camRight.y = 0f;
        camRight.Normalize();

        Vector3 desiredDir = camRight * inputX + camForward * inputZ;
        if (desiredDir.sqrMagnitude > 1f) desiredDir.Normalize();

        // Kraft an den Rigidbody (Acceleration), so rollt die Kugel natürlich
        Vector3 horizontalVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        if (horizontalVelocity.magnitude < maxSpeed || Vector3.Dot(horizontalVelocity.normalized, desiredDir) < 0f)
        {
            rb.AddForce(desiredDir * moveAcceleration, ForceMode.Acceleration);
        }

        // Clamp horizontale Geschwindigkeit
        Vector3 v = rb.linearVelocity;
        Vector3 horizontal = new Vector3(v.x, 0f, v.z);
        if (horizontal.magnitude > maxSpeed)
        {
            horizontal = horizontal.normalized * maxSpeed;
            rb.linearVelocity = new Vector3(horizontal.x, v.y, horizontal.z);
        }
    }

    void Jump()
    {
        // Setze vertikale Geschwindigkeit kurz zurück, damit Sprung konsistent ist
        Vector3 v = rb.linearVelocity;
        v.y = 0f;
        rb.linearVelocity = v;

        rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
        jumpsLeft--;
    }

	void OnCollisionEnter(Collision collision)
	{
		if (collision.gameObject.CompareTag("Lava"))
		{
			GameOver();
			// Debug.Log("Game Over");
			// Destroy(gameObject);
		}
	}


	void GameOver()
	{
		if (cameraTransform != null)
		{
			cameraTransform.SetParent(null);
		}
		
		if(gameOverText != null)
			gameOverText.SetActive(true);

		// Player zerstören
		Destroy(gameObject);

		// Optional: Debug in Console
		Debug.Log("Game Over");
	}

    // Hilfs-Funktion: zum Debuggen GroundCheck sichtbar machen
    void OnDrawGizmosSelected()
    {
        if (groundCheckPoint != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(groundCheckPoint.position, groundCheckRadius);
        }
    }
}
