// CardController.cs
// Bu dosya Assets/01_Scripts klasöründe yer almalýdýr ve PlayingCard_Prefab'a eklenmelidir.

using UnityEngine;

public class CardController : MonoBehaviour
{
    // DeckManager tarafýndan atanacak kart verisinin referansý.
    // [HideInInspector] ile Inspector'da gizlenir, kodla atanacaðý için.
    [HideInInspector] public PlayingCardDefinition definition;

    [Header("Görseller")]
    // Kartýn arka yüz görseli, Prefab üzerinde Inspector'dan atanmalýdýr.
    public Sprite cardBackSprite;

    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        // SpriteRenderer bileþenini otomatik olarak alýr.
        spriteRenderer = GetComponent<SpriteRenderer>();

        // Baþlangýçta arka yüzünü göstermek isterseniz burayý etkinleþtirebilirsiniz,
        // ancak ERS'de kartlar genellikle kapalý olarak hareket eder.
        // FlipToBack(); 
    }

    // Kart ilk yaratýldýðýnda GameManager tarafýndan çaðrýlýr.
    public void Initialize(PlayingCardDefinition cardDef, Sprite backSprite)
    {
        definition = cardDef;
        cardBackSprite = backSprite;

        // Baþlangýçta kartý arka yüzü dönük hale getirir.
        FlipToBack();
    }

    // Kartý ön yüze (artwork) çevirir. (Ortaya atýldýðýnda kullanýlýr)
    public void FlipToFront()
    {
        if (definition != null && definition.artwork != null)
        {
            spriteRenderer.sprite = definition.artwork;
            // Sýralama katmanýný yükseltmek, kartýn yýðýnýn üstünde görünmesini saðlar.
            // Bu kýsým GameManager'da yönetiliyor olabilir, sadece bir örnek:
            // spriteRenderer.sortingOrder = 100; 
        }
    }

    // Kartý arka yüze çevirir.
    public void FlipToBack()
    {
        if (cardBackSprite != null)
        {
            spriteRenderer.sprite = cardBackSprite;
            // spriteRenderer.sortingOrder = 0; 
        }
    }
}