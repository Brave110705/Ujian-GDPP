using UnityEngine;

public class Food : MonoBehaviour
{
    [SerializeField] private int Speed = 5;
    private Vector3 direction = new Vector3(0, 0, 1).normalized;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(direction * Speed * Time.deltaTime, Space.World);
    }
    // void OnTriggerEnter(Collider other)
    // {
    //     Destroy(other.gameObject);
    // }

    // void OnCollisionEnter(Collision collision)
    // {
    //     Debug.Log("yayayaya");       
    // }
}
