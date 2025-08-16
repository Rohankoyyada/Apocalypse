using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerController : MonoBehaviour
{
    public float movespeed;
    Rigidbody2D rb;
    public int range = 100;
    public GameObject BulletLineprefab;
    public Transform BulletSpawnPoint;
    public float BulletDuration = 0.05f;
    public float damage = 100f;
    public TextMeshProUGUI ScoreText;
    private int score = 0;
    public GameObject LosePanel;
    //public GameObject PausePanel;
    public GameObject PauseButton;
  
    public static PlayerController Instance;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {

       
            // Only respond to touches that are NOT over UI
            if (Input.GetMouseButton(0))
            {

            if (EventSystem.current.IsPointerOverGameObject())
                return;

            Vector2 touchPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

                if (touchPos.x < 0)
                {
                    rb.AddForce(Vector2.left * movespeed);
                    Shoot();
                    // ✅ Play shooting sound
                    SFX.Instance?.PlayShoot();
                }
                else
                {
                    rb.AddForce(Vector2.right * movespeed);
                    Shoot();
                    // ✅ Play shooting sound
                    SFX.Instance?.PlayShoot();
                }
            }
            else
            {
                rb.linearVelocity = Vector2.zero;
               
            }
        
    }

    public void Shoot()
    {
        Debug.DrawRay(BulletSpawnPoint.position, Vector2.up * range, Color.red, 1f);
        RaycastHit2D hit = Physics2D.Raycast(BulletSpawnPoint.position, Vector2.up, range);

        

        Vector3 endPosition = BulletSpawnPoint.position + Vector3.up * range;

        if (hit.collider != null)
        {
            endPosition = hit.point;

            if (hit.collider.CompareTag("Zombie"))
            {
                ZombieController zombie = hit.transform.GetComponent<ZombieController>();
                if (zombie != null)
                {
                    zombie.TakeDamage(damage);
                    Debug.Log("Hit: " + hit.transform.name);
                    score++;
                    ScoreText.text = score.ToString();
                }
            }
        }

        GameObject BulletLine = Instantiate(BulletLineprefab);
        LineRenderer lr = BulletLine.GetComponent<LineRenderer>();
        lr.SetPosition(0, BulletSpawnPoint.position);
        lr.SetPosition(1, endPosition);

        Destroy(BulletLine, BulletDuration);
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Zombie")
        {
            LosePanel.SetActive(true);

            Time.timeScale = 0f;
            PauseButton.SetActive(false);
            Destroy(ScoreText);
            
        }
    }
}
