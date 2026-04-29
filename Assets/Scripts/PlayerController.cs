using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public float horizontalmoveSpeed;
    private float moveHorizontal;
    private float jump;
    public Rigidbody rb;
    private Animator anim;
    public float speed;
    public float jumpspeed;
    public Text scoretext;
    public Text bigscoretext;
    public Text gameOverText;
    private int score;
    public static PlayerController obj;
    public AudioSource jumpSound;
    public AudioSource gruntSound;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        anim = GetComponentInChildren<Animator>();
        gameOverText.enabled = false;
        score = 0;
    }

    void FixedUpdate()
    {
        if (!gameOverText.enabled)
        {
            moveHorizontal = Input.GetAxisRaw("Horizontal");

            if (Input.GetKeyDown(KeyCode.Space))
            {
                jump = 1;
                jumpSound.Play();
            }

            float Horizontal = moveHorizontal * horizontalmoveSpeed;

            transform.position = new Vector3(
                transform.position.x + Horizontal,
                transform.position.y,
                transform.position.z + speed
            );

            anim.SetBool("isRunning", true);

            if (transform.position.y < 0.2f && jump == 1)
            {
                rb.AddForce(new Vector3(0, jumpspeed, 0), ForceMode.Impulse);
            }

            ShowScore();
            jump = 0;
        }
    }

    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.tag == "ColideWith")
        {
            gruntSound.Play();
            anim.SetTrigger("Die");
            anim.SetBool("isRunning", false);
            gameOverText.enabled = true;
            bigscoretext.text = scoretext.text;
            scoretext.enabled = false;
            StartCoroutine(ReturnToMenu());
            return;
        }

        string collidedName = other.gameObject.name.ToLower();
        if (collidedName.Contains("coin") || collidedName.Contains("diamond"))
        {
            other.gameObject.SetActive(false);
        }
    }

    IEnumerator ReturnToMenu()
    {
        yield return new WaitForSeconds(4);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
    }

    void ShowScore()
    {
        scoretext.text = "SCORE: " + score.ToString();
        score++;
    }

    void Awake()
    {
        obj = this;
    }
}