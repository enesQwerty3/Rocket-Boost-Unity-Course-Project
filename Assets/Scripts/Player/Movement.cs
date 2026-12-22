using System.Data.Common;
using System.Runtime.Serialization;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Movement : MonoBehaviour
{
    
    [SerializeField] InputAction Thrust;
    [SerializeField] InputAction Rotation;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    Rigidbody Rb;
    AudioSource _AudioSource;
    [SerializeField] AudioClip ThrustSound;
    [SerializeField] ParticleSystem ThrustParticles;
    [SerializeField] ParticleSystem ThrustLeftParticles;
    [SerializeField] ParticleSystem ThrustRightParticles;
    [SerializeField] float thrustStrenght = 500f;
    [SerializeField] float rotationStrenght = 100f;
    [SerializeField] float fuel = 100f;
    [SerializeField] float fuelReductionRate = 5f;
    [SerializeField] bool controlEnable = true;

    void OnEnable()
    {
        Thrust.Enable();
        Rotation.Enable();
    }

    void Start()
    {
        Rb = GetComponent<Rigidbody>();
        _AudioSource = GetComponent<AudioSource>();
        controlEnable = true;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void FixedUpdate()
    {
        ProcessRotation(); 
        ProcessThrust();
    }

    private void OnCollisionEnter(Collision collision)
    {
        
    }

    void ProcessThrust()
    {
        if (Thrust.IsPressed() && fuel > 1f && controlEnable)
        {
            Rb.AddRelativeForce(0f, thrustStrenght * Time.deltaTime * 10, 0f);
            ThrustParticles.Play();
            if (!_AudioSource.isPlaying)
                _AudioSource.PlayOneShot(ThrustSound);
       
            LowerFuel(Time.deltaTime * fuelReductionRate);
        }

        else
        {
            ThrustParticles.Stop();
            if(!Thrust.IsPressed() && !Rotation.IsPressed() && controlEnable && _AudioSource.isPlaying)
            {           
                _AudioSource.Stop();
            }
        }
    }

    void ProcessRotation() //side thrust
    {
        Vector2 RotationVector =  Rotation.ReadValue<Vector2>();   
        if (RotationVector.magnitude !=0 && controlEnable && fuel > 1f)
        {
            Rb.freezeRotation = true;
            gameObject.transform.Rotate(RotationVector.y * 1f * rotationStrenght * Time.deltaTime, 0f, RotationVector.x * -1f * rotationStrenght * Time.deltaTime);
            LowerFuel(Time.deltaTime * fuelReductionRate);
            
            if(RotationVector == Vector2.left)
            {
                ThrustRightParticles.Play();
            }
            
            else if(RotationVector == Vector2.right)
            {
                ThrustLeftParticles.Play();
                
            }

            if(!_AudioSource.isPlaying && !Thrust.IsPressed())
            {
                _AudioSource.PlayOneShot(ThrustSound);
                Debug.Log("_AudioSource.PlayOneShot(ThrustSound);");
            }
            
            Rb.freezeRotation = false;    
        }

        else if (RotationVector.magnitude == 0 && controlEnable)  
        {
            if (!Rotation.IsPressed() && !Thrust.IsPressed() && _AudioSource.isPlaying)
            {
                _AudioSource.Stop();
                Debug.Log("_AudioSource.Stop();");
            }
        }
    }

    public void AddFuel(float value)
    {
        if (value > 0f)
        {
            fuel+=value;
        }
    }

    public void LowerFuel(float value)
    {
        if(value <= fuel)
        {
            fuel-=value;
        }
    }

    public void SetControlEnable(bool value)
    {
        controlEnable = value;
    }

    public bool GetControlEnable()
    {
        return controlEnable;
    }
   
}

