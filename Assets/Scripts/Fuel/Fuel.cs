using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;

public class Fuel : MonoBehaviour
{
    [SerializeField] public float fuelValue = 20f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void FixedUpdate()
    {
        transform.Rotate(0f, 1f, 0f);
    }

    void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            Movement _Movement =  other.gameObject.GetComponent<Movement>();
            if (_Movement)
            {
                _Movement.AddFuel(fuelValue);
                Destroy(gameObject);    
            }
        }
    }
}
