using Unity.VisualScripting;
using Unity.Multiplayer.Center.Common.Analytics;
using UnityEngine;
using UnityEngine.InputSystem.XR;
using UnityEngine.InputSystem;
using System.Numerics;

public class PlayerInteract : MonoBehaviour
{
    
    [SerializeField]
    private float interactDistance = 3f;

    [SerializeField]
    private LayerMask mask;
    private VoltUI playerUI;
    private Input input;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerUI = GetComponent<VoltUI>();
        input = GetComponent<Input>();
    }

    // Update is called once per frame
    
}
