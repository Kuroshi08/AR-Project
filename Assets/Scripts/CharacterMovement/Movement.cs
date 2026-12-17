using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class Movement : MonoBehaviour
{
    CharacterController CC;
    Animator anim;
    public List<AudioClip> c = new List<AudioClip>();
    AudioSource AS;
    public Vector3 StartPoint;
    public float Speed;
    public float MaxSpeed;
    public float Accel;
    public Vector3 EndPoint;
    bool isrunning = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AS = GetComponent<AudioSource>();;
        CC = GetComponent<CharacterController>();
        anim = GetComponent<Animator>();
        StartCoroutine(InitCharacter());
    }

    // Update is called once per frame
    void Update()
    {
        UpdateAnimation();
        if (isrunning)
        {
            accelerate();
        }
        else
        {
            Speed = 0;
        }
    }
    void accelerate()
    {
        if(MaxSpeed - Speed > Accel * Time.deltaTime)
        {
            Speed += Accel * Time.deltaTime;
        }
        else
        {
            Speed = MaxSpeed;
        }
        
        
    }
    IEnumerator InitCharacter()
    {
        for(int i = 0; i < 5; i++)
        {
            yield return null;
        }
        transform.localPosition = StartPoint;
        StartCoroutine(TravelStraight(250f));;
    }
    IEnumerator TravelStraight(float distance)
    {
        
        float travelled = 0;
        isrunning = true;
        while(travelled < distance)
        {
            if(Speed * Time.deltaTime < distance - travelled)
            {
                CC.Move(transform.forward * Speed * Time.deltaTime);
                travelled += Speed * Time.deltaTime;
            }
            else
            {
                CC.Move(transform.forward * (distance - travelled));
                travelled = distance;
            }
            yield return null;
        }
        isrunning = false;
        
    }
    void UpdateAnimation()
    {
        anim.SetBool("IsRunning",Speed > 0);
    }
    public void Footsteps()
    {
        
        AS.pitch = Random.Range(0.8f,1.2f);
        AS.PlayOneShot(c[Random.Range(0,c.Count-1)]);
    }
}
