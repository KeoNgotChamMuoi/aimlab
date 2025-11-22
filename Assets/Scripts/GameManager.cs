using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Cài đặt Game")]
    [SerializeField] private GameObject bubblePrefab;
    [SerializeField] private float thoiGianSinhRa = 1.0f;
    [SerializeField] private float viTriY = -6.0f;
    [SerializeField] private float gioiHanX = 8.0f;
    [SerializeField] private float tongThoiGian = 60f;

    [Header("Giao diện (UI)")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI resultText;
    private int diemSo = 0;
    private float thoiGianConLai;
    private bool isGameOver = false;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void Start()
    {
        thoiGianConLai = tongThoiGian;
        diemSo = 0;
        CapNhatUI();
        resultText.text = "";
        InvokeRepeating(nameof(SpawnBubble), 0f, thoiGianSinhRa);
    }

    private void Update()
    {
        if (isGameOver) return;

        if (thoiGianConLai > 0)
        {
            thoiGianConLai -= Time.deltaTime;
            CapNhatUI();
        }
        else
        {
            KetThucGame();
        }
    }

    private void FixedUpdate() { }
    private void SpawnBubble()
    {
        if (isGameOver) return;

        float randomX = Random.Range(-gioiHanX, gioiHanX);
        Vector3 spawnPos = new Vector3(randomX, viTriY, 0);
        Instantiate(bubblePrefab, spawnPos, Quaternion.identity);
    }

    public void CongDiem()
    {
        if (isGameOver) return;

        diemSo++;
        CapNhatUI();
    }

    private void CapNhatUI()
    {
        scoreText.text = "Score: " + diemSo;
        timerText.text = "Time: " + Mathf.RoundToInt(thoiGianConLai).ToString();
    }

    private void KetThucGame()
    {
        isGameOver = true;
        thoiGianConLai = 0;
        CancelInvoke(nameof(SpawnBubble));
        resultText.text = "GAME OVER\nFinal Score: " + diemSo;
    }
}