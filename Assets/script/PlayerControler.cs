using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerControler : MonoBehaviour
{
    public float jumpForce = 5f;
    public float speed = 5f;

    private bool isGrounded;
    private Rigidbody rb;

    private int cotJum;
    private int cotSpe;
    private int count;

    public ParticleSystem deathEffect;

    public TextMeshProUGUI countText;
    public TextMeshProUGUI resultText;
    public GameObject panel;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        cotJum = 0;
        cotSpe = 0;
        count = 0;

        SetCountText();

        resultText.gameObject.SetActive(false);

        panel.SetActive(true);
        StartCoroutine(ClosePanelAfterTime());
    }

    IEnumerator ClosePanelAfterTime()
    {
        yield return new WaitForSeconds(5f);
        panel.SetActive(false);
    }

    void SetCountText()
    {
        countText.text = "Velocidad: " + cotSpe + "\nSalto: " + cotJum;

        if (count >= 1)
        {
            resultText.text = "YOU WIN!";
            resultText.gameObject.SetActive(true);
        }
    }

    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
        {
            rb.AddForce(Vector3.up * (jumpForce + cotJum), ForceMode.Impulse);
            isGrounded = false;
        }
    }

    void FixedUpdate()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(moveX, 0, moveZ);

        rb.AddForce(movement * (speed + cotSpe));
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("pickUp"))
        {
            other.gameObject.SetActive(false);
            count++;
            SetCountText();
        }
        else if (other.CompareTag("pickup_Spe"))
        {
            other.gameObject.SetActive(false);
            cotSpe++;
            SetCountText();
        }
        else if (other.CompareTag("pickup_Jum"))
        {
            other.gameObject.SetActive(false);
            cotJum++;
            SetCountText();
        }
        else if (other.CompareTag("Trampas") || other.CompareTag("Trapas"))
        {
            StartCoroutine(Muerte());
        }
    }

    private IEnumerator Muerte()
    {
        if (deathEffect != null)
        {
            deathEffect.Play();
        }

        resultText.text = "YOU LOSE!";
        resultText.gameObject.SetActive(true);

        rb.isKinematic = true;

        yield return new WaitForSeconds(2f);

        gameObject.SetActive(false);
    }
}