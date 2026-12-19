using Unity.VisualScripting;
using Unity.Multiplayer.Center.Common.Analytics;
using UnityEngine;
using UnityEngine.InputSystem.XR;
using UnityEngine.InputSystem;
using System.Numerics;
using System;
using UnityEditor.Experimental.GraphView;

public class PlayerInteract : MonoBehaviour
{
    public Camera cam;
    public float interactDistance = 3.5f;

    void Start()
    {
        
    }

    void Update()
    {
        Ray ray new ray(cam.transform.position, cam.transform.Direction, )
    }
    
}
