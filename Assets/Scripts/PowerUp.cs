using UnityEngine;

public class PowerUps : MonoBehaviour
{
    public enum Type{ReverseControls, Shrink};
    public Type power;

    public float duration = 5f;
    public float shrinkAmount = 0.5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnTriggerEnter(Collider other){
        Pong ball = other.GetComponent<Pong>();
        if(ball == null){return;}

        ApplyToNearestPaddle(ball.transform.position);
        Destroy(gameObject);
    }

    // Update is called once per frame
    void ApplyToNearestPaddle(Vector3 ballPosition){
        GameObject[] paddles = GameObject.FindGameObjectsWithTag("Paddle");

        GameObject closest = null;
        float minDist = Mathf.Infinity;

        foreach (GameObject paddle in paddles){
            float dist = Vector3.Distance(ballPosition, paddle.transform.position);
            if(dist < minDist){
                minDist = dist;
                closest = paddle;
            }
        }

        if(closest == null){return;} 

        var paddleScript = closest.GetComponent<Player1>();

        if(paddleScript == null){return;} 

        if(power == Type.ReverseControls){
            paddleScript.ReverseControls(duration);
        }

        if(power == Type.Shrink){
            paddleScript.Shrink(duration, shrinkAmount);
        }
    
    }
}
