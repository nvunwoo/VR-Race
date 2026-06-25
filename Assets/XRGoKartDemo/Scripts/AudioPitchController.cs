using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioPitchController : MonoBehaviour
{
    //Vehicle's rigidbody
    public Rigidbody _rigidBody;

    //You have to assign in a sound
    public AudioSource kartAudio;
    float EngineAcceleration = 10f;
    float minEngineSound = 1f;
    float maxEngineSound = 5f;


    private void Start()
    {
      
    }


    private void Update()
    {
        //simply we divide Rigidbody speed to ourAcceleration
        kartAudio.pitch = Mathf.Clamp(_rigidBody.linearVelocity.magnitude /
        EngineAcceleration,
        minEngineSound, maxEngineSound);
    }

}
