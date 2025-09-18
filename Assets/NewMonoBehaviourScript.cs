using UnityEngine;

public class PlayerControllerWithTimer : MonoBehaviour
{
    public float moveSpeed = 5f;          
    private float timer = 0f;             

    void Update()
    {
        
        float moveX = Input.GetAxis("Horizontal");  
        float moveZ = Input.GetAxis("Vertical");    

        Vector3 move = new Vector3(moveX, 0, moveZ) * moveSpeed * Time.deltaTime;
        transform.Translate(move, Space.World);     

        
        timer += Time.deltaTime;

        
        if (Mathf.FloorToInt(timer) % 1 == 0)
        {
            Debug.Log("Time: " + Mathf.FloorToInt(timer) + " seconds");
        }
    }
}

