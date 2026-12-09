using UnityEngine;

public class CharacterMover : MonoBehaviour, ICharacterMover
{
    private const float MovementSpeedScale = 0.002f;
    private CharacterController characterController;

    [SerializeField]
    private bool isPlayer;
    [SerializeField]
    private float speed = 5f;
    public bool IsPlayer => isPlayer;
    public int Health { get; set;}
    public float Speed
    {
        get => speed;
        set => speed = value;
    }
    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
    }
    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        characterController.Move(new Vector3(horizontal * speed * MovementSpeedScale, 0,
            vertical * speed * MovementSpeedScale));
    }
}
