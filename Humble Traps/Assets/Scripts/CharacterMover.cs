using UnityEngine;

public class CharacterMover : MonoBehaviour, ICharacterMover
{
    private const float MovementSpeedScale = 0.002f;
    private CharacterController characterController;
    private float verticalVelocity;

    [SerializeField]
    private bool isPlayer;
    [SerializeField]
    private float speed = 5f;
    [SerializeField]
    private bool hasProtection;
    [SerializeField]
    private float launchForce = 8f;
    public bool IsPlayer => isPlayer;
    public int Health { get; set;}
    public float Speed
    {
        get => speed;
        set => speed = value;
    }
    public bool HasProtection
    {
        get => hasProtection;
        set => hasProtection = value;
    }

    public void Launch()
    {
        verticalVelocity = launchForce;
    }

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
    }
    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        if (characterController.isGrounded && verticalVelocity < 0)
            verticalVelocity = 0;

        verticalVelocity += Physics.gravity.y * Time.deltaTime;
        characterController.Move(new Vector3(horizontal * speed * MovementSpeedScale,
            verticalVelocity * Time.deltaTime, vertical * speed * MovementSpeedScale));
    }
}
