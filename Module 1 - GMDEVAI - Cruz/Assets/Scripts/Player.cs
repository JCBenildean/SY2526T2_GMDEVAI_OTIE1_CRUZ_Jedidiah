using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

public class Player : MonoBehaviour
{
    private IA_Player controls;
    private Vector2 moveInput;
    private Vector2 lookInput;
    public float speed = 5f;
    public float sensitivity = 2f;
    private CinemachineVirtualCamera playerCamera;

    void Awake()
    {
        controls = new IA_Player();
        playerCamera = GetComponentInChildren<CinemachineVirtualCamera>();
    }

    void OnEnable()
    {
        controls.PlayerMove.Move.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        controls.PlayerMove.Move.canceled += ctx => moveInput = Vector2.zero;

        controls.PlayerLook.Look.performed += ctx => lookInput = ctx.ReadValue<Vector2>();
        controls.PlayerLook.Look.canceled += ctx => lookInput = Vector2.zero;

        controls.Enable();
    }

    void OnDisable() => controls.Disable();

    void Update()
    {
        Vector3 move = new Vector3(moveInput.x, 0, moveInput.y);
        transform.Translate(move * speed * Time.deltaTime);

        transform.Rotate(Vector3.up * lookInput.x * sensitivity);
        playerCamera.transform.Rotate(Vector3.left * lookInput.y * sensitivity);
    }
}
