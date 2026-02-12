using UnityEngine;

public class PowerUps : MonoBehaviour
{
    public enum Type{ReverseControls, Shrink};
    public Type power;

    public float duration = 5f;
    public float shrinkAmount = 0.5f;


    void OnTriggerEnter(Collider other){
        Pong ball = other.GetComponent<Pong>();
        if(ball == null){return;}

        var p1 = FindObjectOfType<Player1>();
        var p2 = FindObjectOfType<Player2>();

        if(ball.lastHitter == 1) {
            ApplyToPlayer2(p2);
        }else if(ball.lastHitter == 2) {
            ApplyToPlayer1(p1);
        }else{
            if (Random.value < 0.5f) {
                ApplyToPlayer1(p1);
            }else {
                ApplyToPlayer2(p2);}
            }
            Destroy(gameObject);
    }
}
