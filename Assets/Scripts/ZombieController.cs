using UnityEngine;

public class ZombieController : MonoBehaviour
{
    public float moveSpeed = 2f; // vertical speed
    public float followSpeed = 2f; // horizontal follow speed
    public float health = 100f;
    public string moveAnimationName = "Moving"; // assign per prefab in Inspector
    public GameObject Blood_Splash;

    private Animator anim;
    private Transform player;

    void Start()
    {
        player = FindFirstObjectByType<PlayerController>()?.transform;
        anim = GetComponent<Animator>();

        if (player == null)
        {
            Debug.LogError("ZombieController: No Player found!");
        }
    }

    void Update()
    {
        if (player != null)
        {
            Vector3 zombiePos = transform.position;

            // Move down on Y
            zombiePos.y -= moveSpeed * Time.deltaTime;

            // Trigger move animation if available
            if (anim != null && !string.IsNullOrEmpty(moveAnimationName))
            {
                if (!anim.GetCurrentAnimatorStateInfo(0).IsName(moveAnimationName))
                {
                    anim.Play(moveAnimationName);
                }
            }

            // Follow player on X
            zombiePos.x = Mathf.Lerp(zombiePos.x, player.position.x, followSpeed * Time.deltaTime);

            transform.position = zombiePos;
        }

        // Destroy if far off-screen
        if (transform.position.y < -50f)
        {
            Destroy(gameObject);
        }
    }

    public void TakeDamage(float damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Instantiate(Blood_Splash, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}
