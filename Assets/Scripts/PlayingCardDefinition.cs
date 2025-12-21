// PlayingCardDefinition.cs
// Bu dosya Assets/01_Scripts klasöründe yer almalýdýr.

using UnityEngine;

// Unity Editör'de kolayca yeni kartlar oluþturmak için bir menü öðesi ekler.
[CreateAssetMenu(fileName = "Card", menuName = "ERS Card Game/Playing Card Definition")]
public class PlayingCardDefinition : ScriptableObject
{
    [Header("ERS Kart Deðerleri")]
    public Suit cardSuit;
    public Rank cardRank;

    [Header("Görsel")]
    public Sprite artwork; // Kartýn ön yüz görseli

    // ERS Kurallarý için yardýmcý: Özel kartlarýn (A, K, Q, J) kaç meydan okuma kartý atýlacaðýný döndürür.
    public int ChallengeCount
    {
        get
        {
            switch (cardRank)
            {
                case Rank.Ace: return 4;
                case Rank.King: return 3;
                case Rank.Queen: return 2;
                case Rank.Jack: return 1;
                default: return 0; // Sayý kartlarý için Challenge hakký yok
            }
        }
    }

    // Konsol çýktýsý veya hata ayýklama için kartýn adýný döndürür.
    public string CardName => cardRank.ToString() + " of " + cardSuit.ToString();
}