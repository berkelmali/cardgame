// CardEnums.cs
// Bu dosya Assets/01_Scripts klasöründe yer almalýdýr.

// Kartýn Türleri (Cinsleri)
public enum Suit
{
    Clubs,    // Sinek
    Diamonds, // Karo
    Hearts,   // Kupa
    Spades    // Maça
}

// Kartýn Deðerleri (Sýralamasý)
// ERS Challenge kurallarý için özel deðerleri not ettik.
public enum Rank
{
    Ace = 1,  // As (4 Challenge kartý)
    Two = 2,
    Three = 3,
    Four = 4,
    Five = 5,
    Six = 6,
    Seven = 7,
    Eight = 8,
    Nine = 9,
    Ten = 10,
    Jack = 11, // Vale (1 Challenge kartý)
    Queen = 12, // Kýz (2 Challenge kartý)
    King = 13  // Papaz (3 Challenge kartý)
}