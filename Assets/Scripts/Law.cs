using UnityEngine;

public class Law : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    public Sprite spriteW;
    public Sprite spriteA;
    public Sprite spriteS;
    public Sprite spriteD;
    public float speed;

    // Removed [SerializeField] because we will find it automatically via code
    private GameManager gameManager;

    private KeyCode assignedKey;

    void Start()
    {
        AssignKey();

        // This is the magic line! It finds the GameManager in the scene as soon as it spawns.
        gameManager = FindObjectOfType<GameManager>();
    }

    private void Update()
    {
        Movement();
    }

    void AssignKey()
    {
        int random = Random.Range(0, 4);

        switch (random)
        {
            case 0:
                assignedKey = KeyCode.W;
                spriteRenderer.sprite = spriteW;
                break;
            case 1:
                assignedKey = KeyCode.A;
                spriteRenderer.sprite = spriteA;
                break;
            case 2:
                assignedKey = KeyCode.S;
                spriteRenderer.sprite = spriteS;
                break;
            case 3:
                assignedKey = KeyCode.D;
                spriteRenderer.sprite = spriteD;
                break;
        }
    }

    void OnMouseOver()
    {
        if (Input.GetKeyDown(assignedKey))
        {
            PaperDestruction();
        }
    }

    void PaperDestruction()
    {
        Debug.Log("Destroyed the paper with key " + assignedKey + "!");
        Destroy(gameObject);
    }

    void Movement()
    {
        transform.Translate(Vector3.left * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Limit"))
        {
            if (gameManager != null)
            {
                gameManager.TakeDamage();
            }
            Destroy(gameObject);
        }
    }
}