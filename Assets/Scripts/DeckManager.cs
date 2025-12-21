// DeckManager.cs
// Bu script, tüm kart tanýmlarýný ve görsel varlýklarýný yükler ve yönetir.

using UnityEngine;

public class DeckManager : MonoBehaviour
{
    [Header("Kart Veri Kaynaklarý")]
    // Unity Inspector'dan atanacak 52 adet PlayingCardDefinition nesnesi
    public PlayingCardDefinition[] allCardDefinitions;

    [Header("Görsel Referanslar")]
    // Sahneye atýlacak kart prefab'ý (CardController script'ini içerir)
    public GameObject cardPrefab;

    // Tüm kartlarýn arka yüz görseli
    public Sprite globalCardBackSprite;

    // GameManager, oyun baþladýðýnda bu metodu çaðýrýr.
    public void Initialize()
    {
        if (allCardDefinitions.Length != 52)
        {
            Debug.LogError("HATA: Deste Yöneticisine 52 kart tanýmý atanmadý! Lütfen Inspector'ý kontrol edin.");
        }
        else
        {
            Debug.Log("Deste Yöneticisi baþarýyla baþlatýldý ve 52 kart hazýr.");
        }
    }
}