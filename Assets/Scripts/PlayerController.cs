using UnityEngine;

public class PlayerController : MonoBehaviour
{

    public float speed = 5.0f;
    public float turnSpeed;
    public float horizontalInput;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // get the horizontal input
        horizontalInput = Input.GetAxis("Horizontal");
        // move forweard
        transform.Translate(Vector3.forward * Time.deltaTime * speed);  
        transform.Rotate(Vector3.right, Time.deltaTime * turnSpeed * horizontalInput);
    }
}
