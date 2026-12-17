using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class SelectWall : MonoBehaviour
{
    public GameObject PortalPrefab;
    public GameObject racetrackPre;
    ARRaycastManager RM;
    ARPlaneManager APM;
    AudioSource AS;
    public Vector3 RacetrackOffset;
    public Vector3 RotationOffset;
    GameObject Racetrack = null;
    List<ARPlane> PortalWalls = new List<ARPlane>();
    public AudioClip correct;
    public AudioClip wrong;
    public GameObject indicatorprefab;
    GameObject indicator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        APM = GetComponent<ARPlaneManager>();
        RM = GetComponent<ARRaycastManager>();
        AS = GetComponent<AudioSource>();
        APM.trackablesChanged.AddListener(OnPlanesChanged);
    }

    // Update is called once per frame
    void Update()
    {
        showIndicator();
    }
    void showIndicator()
    {
        ARPlane wall = GetWall();
        if(wall == null)
        {
            Destroy(indicator);
            return;
        }
        if(wall.alignment != PlaneAlignment.Vertical)
        {
            Destroy(indicator);
            return;
        }
        if(indicator == null)
        {
            indicator = Instantiate(indicatorprefab,wall.transform);
            indicator.transform.localScale = new Vector3(wall.size.x/10, 1f , wall.size.y/10);
        }
        else
        {
            indicator.transform.SetParent(wall.transform);
            indicator.transform.localPosition = Vector3.zero;
            indicator.transform.localRotation = Quaternion.Euler(Vector3.zero);
            indicator.transform.localScale = new Vector3(wall.size.x/10, 1f , wall.size.y/10);
        }
    }
    ARPlane GetWall()
    {
        Vector2 screenCenter = Camera.main.ViewportToScreenPoint(new Vector3(0.5f, 0.5f));
        List<ARRaycastHit> hits = new List<ARRaycastHit>();
        if(RM.Raycast(screenCenter, hits, TrackableType.PlaneWithinBounds))
        {
            Debug.Log(hits[0].trackable);
            return (ARPlane)hits[0].trackable;
        }
        
        return null;
    }
    void CreatePortal(ARPlane wall)
    {
        if(wall.alignment != PlaneAlignment.Vertical)
        {
            return;
        }
        for (int i = wall.transform.childCount - 1; i >= 0; i--)
        {
            Destroy(wall.transform.GetChild(i).gameObject);
        }
        if (PortalWalls.Contains(wall))
        {
            PortalWalls.Remove(wall);
            return;
        }
        if (!PortalWalls.Contains(wall))
        {
            PortalWalls.Add(wall);
        }
        
        
        GameObject Portal = Instantiate(PortalPrefab, wall.transform);
        Portal.transform.localScale = new Vector3(wall.size.x/10, 1f , wall.size.y/10);;
        
    }
    void UpdatePortalWalls(ARPlane wall)
    {
        if(Racetrack == null)
        {
            foreach(ARPlane w in PortalWalls)
            {
                for (int i = w.transform.childCount - 1; i >= 0; i--)
                {
                    Destroy(w.transform.GetChild(i).gameObject);
                }
            }
        }
        if(PortalWalls.Contains(wall)){
            Transform Portal = wall.transform.GetChild(0);
            Portal.transform.localScale = new Vector3(wall.size.x/10, 1f , wall.size.y/10);
        }
    }
    void OnPlanesChanged(ARTrackablesChangedEventArgs<ARPlane> args)
    {
        foreach (ARPlane plane in args.updated)
        {
            UpdatePortalWalls(plane);
        }
    }
    public void OnButtonPress()
    {
        ARPlane wall = GetWall();
        if(wall != null)
        {
            if(wall.alignment == PlaneAlignment.Vertical)
            {
                CreatePortal(wall);
                CreateRacetrack(wall);
            }
            PlayAudio(wall.alignment == PlaneAlignment.Vertical);
        }
        else
        {
            PlayAudio(false);
        }
        
    }
    void CreateRacetrack(ARPlane wall)
    {
        if (Racetrack != null)
        {
            return;;
        }
        
        Vector3 offset = Quaternion.FromToRotation(Vector3.forward ,wall.normal) * RacetrackOffset;
        Vector3 NewPos = wall.transform.position + offset;
        Racetrack = Instantiate(racetrackPre,wall.transform,true);
        Racetrack.transform.position = NewPos;
        Racetrack.transform.rotation = Quaternion.FromToRotation(Vector3.forward ,wall.normal) * Quaternion.Euler(RotationOffset);

    }
    void PlayAudio(bool p)
    {
        if (p)
        {
            AS.PlayOneShot(correct);
        }
        else
        {
            AS.PlayOneShot(wrong);
        }
    }
}
