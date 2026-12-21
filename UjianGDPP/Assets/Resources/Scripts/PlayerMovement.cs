using System.Threading.Tasks;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 10;
    [SerializeField] private GameObject food;
    [SerializeField] private int food_cooldown = 3;
    private bool Ready = true;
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
        else if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            if (Ready){
                ThrowFood();
            }
        }
    }

    private void ThrowFood()
    {
        setCooldown();
        Instantiate(food, (transform.position + new Vector3(0,2,1)), Quaternion.identity);
    }

    async Task setCooldown()
    {
        Ready = false;
        await Task.Delay(food_cooldown * 1000);
        Ready = true;
    }
}
