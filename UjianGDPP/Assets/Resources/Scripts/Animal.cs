using UnityEngine;

public class Animal : MonoBehaviour
{
    [SerializeField] public GameManager GManager;
    [SerializeField] private int Speed = 10;
    [SerializeField] private int captured_value = 1;
    [SerializeField] private int escaped_value = -3;
    private Vector3 direction = new Vector3(0, 0, -1).normalized;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (GManager.paused || GManager.isRunning == false)
        {
            return;
        }
        transform.Translate(direction * Speed * Time.deltaTime, Space.World);
    }

    public void Captured()
    {
        GManager.ModifyScore(captured_value);
        Destroy(gameObject);
    }

    public void Escaped()
    {
        if (GManager.paused == false && GManager.isRunning == true)
        {
            GManager.ModifyScore(escaped_value);
        }
        Destroy(gameObject);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Fud"))
        {
            Captured();
            Destroy(other.gameObject);
            // Debug.Log("yayayaya");
        }
        else if (other.gameObject.CompareTag("ded"))
        {
            Escaped();
        }        
    }

    // void OnCollisionEnter(Collision collision)
    // {
    //     if (collision.gameObject.CompareTag("Fud"))
    //     {
    //         Captured();
    //         Debug.Log("yayayaya");
    //     }           
    // }
}
