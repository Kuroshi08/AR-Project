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
    public Vector3 RacetrackOffset;
    bool HasRacetrack = false;
    List<ARPlane> PortalWalls = new List<ARPlane>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        APM = GetComponent<ARPlaneManager>();
        RM = GetComponent<ARRaycastManager>();
        APM.trackablesChanged.AddListener(OnPlanesChanged);
    }

    // Update is called once per frame
    void Update()
    {
        GetWall();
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
        if (!PortalWalls.Contains(wall))
        {
            PortalWalls.Add(wall);
        }
        for (int i = wall.transform.childCount - 1; i >= 0; i--)
        {
            Destroy(wall.transform.GetChild(i).gameObject);
        }
        GameObject Portal = Instantiate(PortalPrefab, wall.transform);
        Portal.transform.localScale = new Vector3(wall.size.x/10, 1f , wall.size.y/10);
        
    }
    void UpdatePortalWalls(ARPlane wall)
    {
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
        CreatePortal(wall);
        CreateRacetrack(wall);
    }
    void CreateRacetrack(ARPlane wall)
    {
        if (HasRacetrack)
        {
            return;
        }

        Vector3 offset = Quaternion.FromToRotation(Vector3.forward ,wall.normal) * RacetrackOffset;
        Vector3 NewPos = wall.transform.position + offset;
        GameObject r = Instantiate(racetrackPre);
        r.transform.position = NewPos;

    }
}
