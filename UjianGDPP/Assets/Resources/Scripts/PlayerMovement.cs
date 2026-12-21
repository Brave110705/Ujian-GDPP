using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 10;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.A))
        {
            Vector3 direction = new Vector3(-1, 0, 0).normalized;
            transform.Translate(direction * speed * Time.deltaTime, Space.World);
        }
        else if (Input.GetKey(KeyCode.D)) {
            Vector3 direction = new Vector3(1, 0, 0).normalized;
            transform.Translate(direction * speed * Time.deltaTime, Space.World);            
        }
    }
}
