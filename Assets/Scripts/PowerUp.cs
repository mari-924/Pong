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

        var p1 = FindAnyObjectByType<Player1>();
        var p2 = FindAnyObjectByType<Player2>();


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

    void ApplyToPlayer1(Player1 p1) {
        if (p1 == null) {
            return;
        }

        if (power == Type.ReverseControls) {
            p1.ReverseControls(duration);
        }

        if (power == Type.Shrink) {
            p1.Shrink(duration, shrinkAmount);
        }
    }

    void ApplyToPlayer2(Player2 p2) {
        if (p2 == null) {
            return;
        }

        if (power == Type.ReverseControls) {
            p2.ReverseControls(duration);
        }

        if (power == Type.Shrink) {
            p2.Shrink(duration, shrinkAmount);
        }
    }


}
