using UnityEngine;

public class ShootingController : MonoBehaviour
{
    private Camera mainCamera;
    [SerializeField] private float tamBan = 100f;
    private void Awake()
    {
        mainCamera = Camera.main;
    }

    private void Start()
    {}
    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Fire();
        }
    }

    private void FixedUpdate()
    {}

    private void Fire()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hitInfo;

        if (Physics.Raycast(ray, out hitInfo, tamBan))
        {
            if (hitInfo.collider.CompareTag("Bubble"))
            {
                BubbleMovement bongBong = hitInfo.collider.GetComponent<BubbleMovement>();
                if (bongBong != null)
                {
                    bongBong.BiBanTrung();
                }
            }
        }
    }
}