# 🃏 Egyptian Rat Screw (ERS) Card Game  
![Unity](https://img.shields.io/badge/Unity-6000.x-000000?style=flat&logo=unity)
![C#](https://img.shields.io/badge/Language-C%23-239120?style=flat&logo=c-sharp)
![License](https://img.shields.io/badge/License-Proprietary-red)

A professional **Unity-based card game implementation** of the classic reflex game  
**Egyptian Rat Screw (ERS)**.  
This project emphasizes **clean game rule architecture**, **ScriptableObject-driven card design**, and **centralized rule validation** for maintainable and extensible gameplay systems.

---

## 📸 Preview

<img width="1006" height="566" alt="image" src="https://github.com/user-attachments/assets/9891c023-f53f-4a0a-b19a-3cbd2858f5b2" />


---

## 🌟 Key Features

* **Authentic ERS Rule Set:**  
  Implements core slap rules including **Doubles**, **Sandwich**, **Tens**, and **Marriage** patterns.

* **Face Card Challenge System:**  
  Fully supports ERS challenge mechanics for **Ace, King, Queen, and Jack** with correct draw counts.

* **ScriptableObject Card Architecture:**  
  Cards are defined using Unity `ScriptableObject`s for clean data separation and editor-friendly workflows.

* **Centralized Rule Engine:**  
  All slap detection logic is isolated in a static `GameRules` class for clarity and reusability.

* **Strongly Typed Design:**  
  Uses enums for `Suit` and `Rank` to eliminate invalid card states and improve code safety.

---

## 🛠 Technical Implementation

### 1. Card Definitions (ScriptableObject)

Each card in the deck is represented as a **ScriptableObject**, allowing new cards to be created directly from the Unity Editor.

```csharp
[CreateAssetMenu(
    fileName = "Card",
    menuName = "ERS Card Game/Playing Card Definition"
)]
public class PlayingCardDefinition : ScriptableObject
{
    public Suit cardSuit;
    public Rank cardRank;
    public Sprite artwork;
}
```
### 2. Card Enums
Suit Enum
```csharp
public enum Suit
{
    Clubs,
    Diamonds,
    Hearts,
    Spades
}
```
Rank Enum (ERS-Aware)
```csharp
public enum Rank
{
    Ace = 1,
    Two = 2,
    Three = 3,
    Four = 4,
    Five = 5,
    Six = 6,
    Seven = 7,
    Eight = 8,
    Nine = 9,
    Ten = 10,
    Jack = 11,
    Queen = 12,
    King = 13
}
```
### 3. Face Card Challenge Logic
Face cards automatically define their challenge behavior using a computed property.
```csharp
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
            default: return 0;
        }
    }
}
```
### 4. Slap Rule Engine
All slap detection is handled by a centralized static rule checker.
```csharp
public static string CheckForSlap(List<PlayingCardDefinition> pile)
```
## Implemented Rules
Doubles – Top two cards share the same rank
Tens – Two numeric cards sum to 10 (2–10 only)
Marriage – King and Queen in any order
Sandwich – Top and third card share the same rank
The method returns a rule identifier string or null if no rule is active.

### 🚀 How to Run
Clone this repository
Open the project in Unity 6 (6000.x) or later
Open the main scene
Press Play
The project is committed without the Library folder, following Unity version control best practices.

### ⚖️ License & Rights
⚠️ PROPRIETARY LICENSE – ALL RIGHTS RESERVED
This software and its associated documentation are the exclusive property of Berk Elmalı.
No commercial use
No modification
No redistribution
Written permission is required for any form of reuse.

### 👨‍💻 Author Berk Elmalı
Unity Game Development · Rule-Based System Design
