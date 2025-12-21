// GameRules.cs
// ERS Vurma (Slap) Kurallarýný Kontrol Eden Statik Sýnýf.

using System.Collections.Generic;
using UnityEngine;

public static class GameRules
{
    // GameManager'dan gelen kart yýðýnýný (pile) kontrol eder.
    public static string CheckForSlap(List<PlayingCardDefinition> pile)
    {
        // Yeterli kart yoksa kontrol etme.
        if (pile == null || pile.Count < 2)
        {
            return null;
        }

        // Son iki kartý al.
        PlayingCardDefinition card1 = pile[pile.Count - 1]; // En üstteki
        PlayingCardDefinition card2 = pile[pile.Count - 2]; // Ondan önceki

        // --- 1. Doubles (x, x) ---
        if (card1.cardRank == card2.cardRank)
        {
            return "Doubles";
        }

        // --- 2. Tens (x + y = 10) ---
        int rankValue1 = (int)card1.cardRank;
        int rankValue2 = (int)card2.cardRank;

        // J(11), Q(12), K(13) ise ve A(1) ise 10 toplama kuralý için 0 kabul et.
        // Sadece 2-9 arasýndaki sayý kartlarý toplama dahildir.
        if (rankValue1 < 2 || rankValue1 > 10) rankValue1 = 0;
        if (rankValue2 < 2 || rankValue2 > 10) rankValue2 = 0;

        if (rankValue1 != 0 && rankValue2 != 0 && rankValue1 + rankValue2 == 10)
        {
            return "Tens";
        }

        // --- 3. Marriage (K, Q veya Q, K) ---
        bool isK_Q = (card1.cardRank == Rank.Queen && card2.cardRank == Rank.King);
        bool isQ_K = (card1.cardRank == Rank.King && card2.cardRank == Rank.Queen);

        if (isK_Q || isQ_K)
        {
            return "Marriage";
        }

        // --- 4. Sandwich (x, y, x) ---
        if (pile.Count >= 3)
        {
            PlayingCardDefinition card3 = pile[pile.Count - 3]; // Ýki önceki

            // card1 (En üstteki) ve card3 (En alttaki) ayný deðere sahip mi?
            if (card1.cardRank == card3.cardRank)
            {
                return "Sandwich";
            }
        }

        return null; // Hiçbir kural aktif deðil
    }
}