using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;

public class Movement : MonoBehaviour
{
    [SerializeField] private PlayerData playerData;
    [SerializeField] private CharacterController characterController;
    [SerializeField] private float speed;
    [SerializeField] private bool isGrounded;
    [SerializeField] private Vector3 velocity;

    [SerializeField] private readonly float gravity = -9.81f;
    private void Awake()
    {
        if (characterController == null)
            characterController = GetComponent<CharacterController>();

    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        PlayerMove();
        
    }


    private void PlayerMove()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 move = transform.right * horizontal +
                       transform.forward * vertical;

        // Yer çekimi
        if (characterController.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        velocity.y += gravity * Time.deltaTime;

        // Yatay ve dikey hareketi birleştir
        Vector3 finalMove = move * playerData.speed;
        finalMove.y = velocity.y;

        characterController.Move(finalMove * Time.deltaTime);
    }
    





}
