using UnityEngine;

public class TruckController : MonoBehaviour
{
    public HingeJoint2D leftWheel;
    public HingeJoint2D rightWheel;

    public float truckSpeed = 1000f;
   public  Rigidbody2D rb;
    public float jumpforce = 100f;
    void Update()
    {
        float motorSpeed = 0f;

        if (Input.GetKey(KeyCode.RightArrow))
            motorSpeed = truckSpeed;  

        if (Input.GetKey(KeyCode.LeftArrow))
            motorSpeed = -truckSpeed;   

        SetMotor(leftWheel, motorSpeed);
        SetMotor(rightWheel, motorSpeed);
        if(Input.GetKey(KeyCode.Space))
        {
            rb.AddForce(Vector3.up * jumpforce, ForceMode2D.Impulse);

        }
    }

    void SetMotor(HingeJoint2D wheel, float speed)
    {
        if (wheel == null) return;

        JointMotor2D motor = wheel.motor;
        motor.motorSpeed = speed;
      

        wheel.motor = motor;
        wheel.useMotor = speed != 0;

    }
}
