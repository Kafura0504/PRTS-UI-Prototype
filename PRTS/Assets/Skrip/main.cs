using UnityEngine;
using UnityEngine.InputSystem;

public class main : MonoBehaviour
{
    public bool start = false;
    public InputActionReference tap;
    public AudioSource sound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnEnable()
    {
        tap.action.performed += singletap;
        tap.action.Enable();
    }

    void OnDisable()
    {
        tap.action.performed -= singletap;
        tap.action.Disable();
    }
    void singletap(InputAction.CallbackContext context)
    {
        start = true;
        sound.Play();
    }
}
