using UnityEngine;

public class TeleportVirtual1 : MonoBehaviour
{
    [Header("Grid Ayarları")]
    public float gridUnit = 1f;

    [Header("Engel Layer")]
    public LayerMask obstacleLayer;

    [Header("Çift Hareket")]
    public bool isDoubleMovementUnlocked = false;

    private Rigidbody2D rb;
    private Collider2D col;
    private KickbackEffect kickback;
    private SpriteRenderer spriteRenderer; 

    // YENİ EKLENTİ: Son bakılan yatay yönü tutar.
    private Vector2 lastDirection = Vector2.right; 

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        kickback = GetComponent<KickbackEffect>();
        
        // SpriteRenderer'ı al
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (col == null)
            Debug.LogError("HATA: Oyuncuda Collider2D yok!");
        if (rb == null)
            Debug.LogError("HATA: Oyuncuda Rigidbody2D yok!");
        if (spriteRenderer == null)
            Debug.LogWarning("UYARI: SpriteRenderer bulunamadı. Karakterin yatay yönü değişmeyecektir.");

        // Layer kontrolü
        if (obstacleLayer.value == 0)
        {
            obstacleLayer = LayerMask.GetMask("TeleportBlock");
            if (obstacleLayer.value == 0)
                Debug.LogError("HATA: Unity'de 'TeleportBlock' layer'ı oluşturulmalı ve engellere atanmalıdır!");
        }
    }

    public void UnlockDoubleMovement()
    {
        isDoubleMovementUnlocked = true;
        Debug.Log("Çift hareket açıldı!");
    }

    void Update()
    {
        int step = 1;

        if (isDoubleMovementUnlocked && Input.GetKey(KeyCode.LeftShift))
            step = 2;

        // ⬆️ YUKARI: W veya Up Arrow
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) 
            TryMove(Vector2.up, step);

        // ⬇️ AŞAĞI: S veya Down Arrow
        if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow)) 
            TryMove(Vector2.down, step);

        // ⬅️ SOL: A veya Left Arrow
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)) 
            TryMove(Vector2.left, step);

        // ➡️ SAĞ: D veya Right Arrow
        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) 
            TryMove(Vector2.right, step);
    }

    void TryMove(Vector2 dir, int step)
    {
        // YÖN SABİTLEME: Sadece yatay hareket denemelerinde yönü kaydet
        if (dir.x != 0)
        {
            lastDirection = dir;
            FlipCharacter(); // Yönü hemen güncelle
        }
        
        Vector2 start = SnapToGrid(rb.position);
        int finalStep = step;

        // Engel Kontrol Mantığı
        if (IsBlocked(start + dir * gridUnit))
        {
            finalStep = 0; // 1. adımda engel var
        }
        else if (step == 2)
        {
            if (IsBlocked(start + dir * (gridUnit * 2f)))
            {
                finalStep = 1; // 2. adımda engel var, 1 adım git
            }
        }

        // --- HAREKET VE EFECT ÇAĞRISI ---

        if (finalStep > 0)
        {
            // Başarılı Hareket: Işınlanma
            Vector2 finalTarget = start + dir * (gridUnit * finalStep);

            rb.position = finalTarget;
            
            // Hareketi durdur
            rb.linearVelocity = Vector2.zero; 
            rb.angularVelocity = 0f;
        }
        
        // Duvara Çarptığında Titreme Mantığı
        if (finalStep == 0) 
        {
            // Karşısında duvar varsa (hareket edemediyse) titret.
            if (kickback != null)
            {
                kickback.ApplyEffect();
            }
        }
    }
    
    // SpriteRenderer kullanarak karakteri çevirir.
    private void FlipCharacter()
    {
        if (spriteRenderer == null) return;

        // lastDirection.x < 0 (Sola) ise flipX=true (Çevir)
        spriteRenderer.flipX = lastDirection.x < 0;
    }

    // Hedefte engel var mı? (Karakter Collider boyutunu kullanır)
    bool IsBlocked(Vector2 targetPos)
    {
        if (col == null) return false;
        
        // Karakterin Collider boyutunun %5'i kadar boşluk bırakarak kontrol et
        Vector2 size = col.bounds.size * 0.95f;

        RaycastHit2D hit = Physics2D.BoxCast(
            targetPos,
            size,
            0f,
            Vector2.zero,
            0f,
            obstacleLayer
        );

        return hit.collider != null;
    }

    // Grid hizalama
    Vector2 SnapToGrid(Vector2 pos)
    {
        float x = Mathf.Round(pos.x / gridUnit) * gridUnit;
        float y = Mathf.Round(pos.y / gridUnit) * gridUnit;
        return new Vector2(x, y);
    }
}