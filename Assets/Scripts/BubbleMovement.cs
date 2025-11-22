using UnityEngine;
using System.Collections;
public class BubbleMovement : MonoBehaviour
{
    [Header("Cài đặt Di chuyển")]
    [SerializeField] private float tocDo = 2.0f;
    [SerializeField] private float thoiGianTuHuy = 10.0f;

    [Header("Cài đặt Hiệu ứng")]
    [SerializeField] private Color mauKhiNo = Color.red;
    private Renderer bongBongRenderer;
    private bool daBiBan = false;

    private void Awake()
    {
        bongBongRenderer = GetComponent<Renderer>();
    }

    private void Start()
    {
        Destroy(gameObject, thoiGianTuHuy);
    }

    private void Update()
    {
        if (daBiBan) return;
        transform.Translate(Vector3.up * tocDo * Time.deltaTime);
    }

    private void FixedUpdate()
    {}
    public void BiBanTrung()
    {
        if (daBiBan) return;
        daBiBan = true;
        StartCoroutine(QuyTrinhNo());
    }

    private IEnumerator QuyTrinhNo()
    {
        if (GameManager.instance != null)
        {
            GameManager.instance.CongDiem();
        }
        if (bongBongRenderer != null)
        {
            bongBongRenderer.material.color = mauKhiNo;
        }
        yield return new WaitForSeconds(1.0f);
        Destroy(gameObject);
    }
}