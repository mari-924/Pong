using UnityEngine;
using TMPro;

public class Pong : MonoBehaviour
{
    private Vector3 direction;
    public Vector3 spawn;
    public float speed;

    public TMP_Text playerOneText;
    public TMP_Text playerTwoText;

    public GameObject PointEffect;

    public AudioClip paddleHitSound;
    private AudioSource audioSource;
    public float positionPitchAmount = 0.15f;

    public int lastHitter = 0;

    [SerializeField]
    private int playerOneScore;
    [SerializeField]
    private int playerTwoScore;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        playerOneScore = 0;
        playerTwoScore = 0;

        this.direction = new Vector3(1f, 0f, 1f);
    }

    // Update is called once per frame
    void Update()
    {
        this.transform.position += direction * speed * Time.deltaTime;
        playerOneText.text = playerOneScore.ToString();
        playerTwoText.text = playerTwoScore.ToString();
    }

    void OnCollisionEnter(Collision c)
    {
        
        if (c.gameObject.CompareTag("PowerUp"))
        {
            return;
        }

        if (c.gameObject.name == "Player 1") {lastHitter = 1;}
        if (c.gameObject.name == "Player 2") {lastHitter = 2;}


        if(c.gameObject.CompareTag("Paddle")){
            Vector3 hitPoint = c.GetContact(0).point;
            float halfSize = c.collider.bounds.extents.z;
            float temp = 0f;

            if(halfSize > 0.0001f)
            {
                temp = Mathf.Clamp((hitPoint.z - c.transform.position.z)/halfSize, -1f, 1f);
            }

            float positionPitch = 1f + temp * positionPitchAmount;
            audioSource.pitch = positionPitch;
            audioSource.PlayOneShot(paddleHitSound);
        }

        Vector3 normal = c.contacts[0].normal;
        direction = Vector3.Reflect(direction, normal).normalized;

        if(c.gameObject.name == "Left Wall"){
            playerTwoScore++;

            playerTwoText.color = Color.green;
            Invoke(nameof(ResetP2Color), 0.5f);

            Instantiate(PointEffect, this.transform.position, Quaternion.identity);
            transform.position = spawn;
        } else if(c.gameObject.name == "Right Wall"){
            playerOneScore++;

            playerOneText.color = Color.green;
            Invoke(nameof(ResetP1Color), 0.5f);

            Instantiate(PointEffect, this.transform.position, Quaternion.identity);
            transform.position = spawn;
        }
    }

    void ResetP1Color(){
        playerOneText.color = Color.white;
    }

    void ResetP2Color(){
        playerTwoText.color = Color.white;
    }

}
