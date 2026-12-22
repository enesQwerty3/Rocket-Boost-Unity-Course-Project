using UnityEngine;
using UnityEngine.SceneManagement;

public class CollisionHandler : MonoBehaviour
{
    [SerializeField] AudioClip HitSound;
    [SerializeField] AudioClip SuccessSound;
    AudioSource _AudioSource;

    [SerializeField] ParticleSystem SuccessParticles;
    [SerializeField] ParticleSystem CrashParticles;

    Movement PlayerMovement;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayerMovement = GetComponent<Movement>();
        _AudioSource =  GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter(Collision collision)
    {
        if(PlayerMovement && PlayerMovement.GetControlEnable())
        {
            switch (collision.gameObject.tag) {
                case "Enviroment":
                    Debug.Log("Collision with enviroment.");
                    PlayerMovement.SetControlEnable(false);
                    _AudioSource.Stop();
                    _AudioSource.PlayOneShot(HitSound);
                    CrashParticles.Play();
                    Invoke("ReloadScene", 3f);
                    break;

                case "LandingPad":
                    Debug.Log("Collision with LandingPad.");
                    PlayerMovement.SetControlEnable(false);
                    _AudioSource.Stop();
                    _AudioSource.PlayOneShot(SuccessSound);
                    SuccessParticles.Play();
                    Invoke("LoadNextScene", 3f);
                    break;

                default :
                    
                    break;
            }
        }
    }

    void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        PlayerMovement.SetControlEnable(true);
    }

    public void LoadNextScene()
    {
        SceneManager.LoadScene((SceneManager.GetActiveScene().buildIndex + 1) % SceneManager.sceneCountInBuildSettings);
    }
}
