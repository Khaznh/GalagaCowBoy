using UnityEngine;

public class BackgroundSlide : MonoBehaviour
{
    [SerializeField] private MeshRenderer meshRenderer;
    [SerializeField] private float slideSpeed = 5f;

    private void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        MoveBackground();
    }

    private void MoveBackground()
    {
        Vector2 moveBackground = meshRenderer.material.mainTextureOffset;
        moveBackground.y += slideSpeed * Time.deltaTime;

        meshRenderer.material.mainTextureOffset = moveBackground;
    }
}
