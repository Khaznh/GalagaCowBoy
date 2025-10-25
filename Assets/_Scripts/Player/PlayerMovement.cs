using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private PlayerInput inputs;
    private Vector2 moveVectorInput;
    private float xBarriersPos;
    private float xBarriersNeg;
    private float yBarriersPos;
    private float yBarriersNeg;

    [SerializeField] private float playerSpeed = 5f;
    [SerializeField] private Rigidbody2D rb;

    private void Awake()
    {
        inputs = new PlayerInput();
        rb = transform.parent.GetComponent<Rigidbody2D>();
        GetHorizontalBarrier();
        GetVerticalBarrier();
    }

    private void OnEnable()
    {
        inputs.Enable();
    }

    private void OnDisable()
    {
        inputs.Disable();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        GetMoveVector();
    }

    private void FixedUpdate()
    {
        MovePlayer();
    }

    private void GetHorizontalBarrier()
    {
        xBarriersPos = Camera.main.ViewportToWorldPoint(new Vector2(1,1)).x;
        xBarriersNeg = Camera.main.ViewportToWorldPoint(new Vector2(0,0)).x;
    }

    private void GetVerticalBarrier()
    {
        yBarriersNeg = Camera.main.ViewportToWorldPoint(new Vector2(0,0)).y;
        yBarriersPos = Camera.main.ViewportToWorldPoint(new Vector2(1,1)).y;
    }

    private void GetMoveVector()
    {
        moveVectorInput = inputs.Movement.Move.ReadValue<Vector2>();
    }

    private void MovePlayer()
    {
        Vector2 movePos = rb.position + moveVectorInput * Time.deltaTime * playerSpeed;
        movePos.x = Mathf.Clamp(movePos.x, xBarriersNeg, xBarriersPos);
        movePos.y = Mathf.Clamp(movePos.y, yBarriersNeg, yBarriersPos);
        rb.MovePosition(movePos);
    }
}
