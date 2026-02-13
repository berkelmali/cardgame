using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; // UI Scaling
using System.Linq;
using TMPro;

public enum GameState
{
    Normal,
    Challenge
}

public class GameManager : MonoBehaviour
{
    [Header("--- REFERANSLAR ---")]
    public DeckManager deckManager;
    public Transform playPileLocation;
    
    [Header("--- OYUN UI (TEXT NESNELERİ) ---")]
    public TextMeshProUGUI gameLogText;
    public TextMeshProUGUI turnIndicatorText;
    public TextMeshProUGUI player0NameText; // Siz (Bottom)
    public TextMeshProUGUI player1NameText; // Sol (Left)
    public TextMeshProUGUI player2NameText; // Üst (Top)
    public TextMeshProUGUI player3NameText; // Sağ (Right)

    [Header("--- MENÜ UI ---")]
    public GameObject mainMenuPanel;
    public TMP_InputField usernameInput;

    [Header("--- BOT AYARLARI ---")]
    public float botPlayDelay = 1.0f;
    public float minSlapReaction = 0.5f;
    public float maxSlapReaction = 1.5f;

    // İsimler
    private List<string> playerNames = new List<string>();
    public string defaultBotName1 = "Mike";
    public string defaultBotName2 = "Gordon";
    public string defaultBotName3 = "Ramsey";

    // Oyun Verileri
    private List<Queue<PlayingCardDefinition>> playerDecks = new List<Queue<PlayingCardDefinition>>();
    private List<PlayingCardDefinition> playPileDefinitions = new List<PlayingCardDefinition>();
    private List<GameObject> playPileVisuals = new List<GameObject>();
    
    private int currentPlayerIndex = 0;
    
    // --- STATE MACHINE FIELDS ---
    public GameState currentState = GameState.Normal;
    private int challengeAttacker = -1; // Who played the face card
    private int challengeChancesLeft = 0; // How many chances the defender has left

    public bool isSlapPending = false;
    private string activeSlapRule = null;
    private List<int> eliminatedPlayers = new List<int>();

    // --- BAŞLANGIÇ ---
    void Start()
    {
        // 1. Professional UI Setup
        SetupProfessionalUI();

        // 2. Menüyü Aç
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);

        // 3. Oyun UI'larını Gizle
        ActivateGameUI(false);

        // 4. Mesaj
        if (gameLogText != null) gameLogText.text = "Lütfen isminizi girin...";
    }

    // --- BUTONUN ÇAĞIRACAĞI METOT ---
    public void StartGameFromButton()
    {
        Debug.Log("Start Butonuna Basıldı.");

        // 1. Menüyü Kapat
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);

        // 2. Oyun UI'larını Aç
        ActivateGameUI(true);

        // 3. Oyunu Başlat
        InitializeGame();
    }

    // --- UI SCALING & SETUP ---
    private void SetupProfessionalUI()
    {
        // Find Canvas
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas != null)
        {
            // Add/Configure Canvas Scaler
            CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
            if (scaler == null) scaler = canvas.gameObject.AddComponent<CanvasScaler>();

            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
        }

        // Configure Anchors & Pivots for Players
        SetRectTransform(player0NameText, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 150)); // Bottom Center
        SetRectTransform(player1NameText, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(150, 0)); // Left Center
        SetRectTransform(player2NameText, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -150)); // Top Center
        SetRectTransform(player3NameText, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-150, 0)); // Right Center

        // Ensure Turn Indicator is visible somewhere top-left or similar
        SetRectTransform(turnIndicatorText, new Vector2(0, 1), new Vector2(0, 1), new Vector2(200, -50));
    }

    private void SetRectTransform(TextMeshProUGUI textComp, Vector2 anchor, Vector2 pivot, Vector2 anchoredPos)
    {
        if (textComp != null)
        {
            RectTransform rect = textComp.rectTransform;
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = pivot;
            rect.anchoredPosition = anchoredPos;
        }
    }

    private void ActivateGameUI(bool isActive)
    {
        if (gameLogText != null) gameLogText.gameObject.SetActive(isActive);
        if (turnIndicatorText != null) turnIndicatorText.gameObject.SetActive(isActive);
        if (player0NameText != null) player0NameText.gameObject.SetActive(isActive);
        if (player1NameText != null) player1NameText.gameObject.SetActive(isActive);
        if (player2NameText != null) player2NameText.gameObject.SetActive(isActive);
        if (player3NameText != null) player3NameText.gameObject.SetActive(isActive);
    }

    private string GetPlayerUsername()
    {
        if (usernameInput != null && !string.IsNullOrEmpty(usernameInput.text))
            return usernameInput.text;
        return "Siz";
    }

    // --- OYUN KURULUMU ---
    private void InitializeGame()
    {
        if (deckManager == null) { Debug.LogError("HATA: DeckManager atanmamış!"); return; }
        if (gameLogText != null) gameLogText.text = "";

        // Oyun Durumunu Sıfırla
        currentState = GameState.Normal;
        isSlapPending = false;
        activeSlapRule = null;
        challengeAttacker = -1;
        challengeChancesLeft = 0;
        eliminatedPlayers.Clear();

        // İsim Listesini Doldur
        playerNames.Clear();
        playerNames.Add(GetPlayerUsername());
        playerNames.Add(defaultBotName1);
        playerNames.Add(defaultBotName2);
        playerNames.Add(defaultBotName3);

        deckManager.Initialize();

        // Desteleri Hazırla
        playerDecks.Clear();
        for (int i = 0; i < 4; i++) playerDecks.Add(new Queue<PlayingCardDefinition>());

        // Kartları Dağıt
        List<PlayingCardDefinition> fullDeck = deckManager.allCardDefinitions
            .Where(c => c != null).OrderBy(x => Random.value).ToList();

        if (fullDeck.Count == 0) { Debug.LogError("HATA: Kartlar yüklenemedi!"); return; }

        for (int i = 0; i < fullDeck.Count; i++)
        {
            playerDecks[i % 4].Enqueue(fullDeck[i]);
        }

        UpdatePlayerNamesUI();
        LogGameEvent($"--- Oyun Başladı! {playerNames[0]} Başlıyor ---");

        currentPlayerIndex = 0;
        UpdateTurnIndicator();

        // *** İLK KARTI OTOMATİK AT (GÖRSEL BAŞLASIN DİYE) ***
        PlayCard(); 
    }

    // --- OYUN DÖNGÜSÜ ---
    void Update()
    {
        // P0 (Siz) Kart Atma
        if (Input.GetKeyDown(KeyCode.Space) && currentPlayerIndex == 0)
        {
            PlayCard();
        }
        // Slap
        if (Input.GetKeyDown(KeyCode.S))
        {
            HandleSlap(0);
        }

        // Bot Sırası
        // REMOVED !isSlapPending to allow game flow. Bots play unless logic prevents it.
        // Logic: Only play if it's bot's turn.
        if (currentPlayerIndex != 0 && !IsInvoking("BotTurnAction"))
        {
            Invoke("BotTurnAction", botPlayDelay);
        }
    }

    private void BotTurnAction()
    {
        if (currentPlayerIndex != 0 && playerDecks[currentPlayerIndex].Count > 0)
        {
            PlayCard();
        }
        else if (currentPlayerIndex != 0)
        {
            // If bot has no cards, handle logic (usually handled in PlayCard checks, but safe guard here)
             if (playerDecks[currentPlayerIndex].Count == 0)
             {
                 EliminatePlayer(currentPlayerIndex);
                 GoToNextPlayer();
             }
        }
    }

    // --- KART OYNAMA (CORE LOGIC REFACTORED) ---
    public void PlayCard()
    {
        CancelInvoke("BotTurnAction");

        // 0. Check Elimination / End Game Condition
        if (playerDecks[currentPlayerIndex].Count == 0)
        {
            EliminatePlayer(currentPlayerIndex);

            // If defender runs out of cards during a challenge, they lose immediately.
            if (currentState == GameState.Challenge)
            {
                LogGameEvent($"{playerNames[currentPlayerIndex]} kartı bitti! Challenge'ı kaybetti.");
                WinChallenge(challengeAttacker);
                return;
            }

            GoToNextPlayer();
            return;
        }

        // 1. Play Card
        PlayingCardDefinition cardToPlay = playerDecks[currentPlayerIndex].Dequeue();
        playPileDefinitions.Add(cardToPlay);

        UpdatePlayerNamesUI();
        CreateCardVisual(cardToPlay);
        LogGameEvent($"{playerNames[currentPlayerIndex]} attı: {cardToPlay.CardName}");

        // 2. Slap Check (Runs every card)
        activeSlapRule = GameRules.CheckForSlap(playPileDefinitions);
        if (activeSlapRule != null)
        {
            isSlapPending = true;
            LogGameEvent($"SLAP FIRSATI: {activeSlapRule}!");
            CheckBotSlapOpportunity();
        }

        // 3. Challenge Logic (State Machine)
        bool isFaceCard = (cardToPlay.ChallengeCount > 0);

        if (currentState == GameState.Normal)
        {
            if (isFaceCard)
            {
                // Start Challenge
                StartChallenge(currentPlayerIndex, cardToPlay.ChallengeCount);
                // Turn passes to next player to defend
                GoToNextPlayer();
            }
            else
            {
                // Normal Play
                GoToNextPlayer();
            }
        }
        else if (currentState == GameState.Challenge)
        {
            if (isFaceCard)
            {
                // Counter-Attack (Passing the Challenge)
                LogGameEvent($"{playerNames[currentPlayerIndex]} karşılık verdi! Challenge devrediyor.");
                StartChallenge(currentPlayerIndex, cardToPlay.ChallengeCount);
                // Turn passes to next player to defend
                GoToNextPlayer();
            }
            else
            {
                // Defense Attempt
                challengeChancesLeft--;
                LogGameEvent($"{playerNames[currentPlayerIndex]} savunuyor... {challengeChancesLeft} hak kaldı.");

                if (challengeChancesLeft <= 0)
                {
                    // Defense Failed -> Attacker Wins
                    LogGameEvent($"{playerNames[currentPlayerIndex]} savunmayı başaramadı!");
                    WinChallenge(challengeAttacker);
                }
                else
                {
                    // Continue Defending
                    // IMPORTANT: Do NOT change currentPlayerIndex.
                    // Bot will play again automatically via Update -> BotTurnAction
                    // Human player must press Space again.
                }
            }
        }
    }

    private void StartChallenge(int attackerIndex, int chances)
    {
        currentState = GameState.Challenge;
        challengeAttacker = attackerIndex;
        challengeChancesLeft = chances; // Example: King = 3
        LogGameEvent($"CHALLENGE BAŞLADI! {playerNames[attackerIndex]} saldırdı. Sıradaki oyuncunun {chances} hakkı var.");
    }

    private void WinChallenge(int winnerIndex)
    {
        LogGameEvent($"{playerNames[winnerIndex]} KAZANDI!");
        AwardPile(winnerIndex);

        // Winner starts the next round
        currentPlayerIndex = winnerIndex;

        // Reset State
        currentState = GameState.Normal;
        challengeAttacker = -1;
        challengeChancesLeft = 0;

        UpdateTurnIndicator();

        // If winner is bot, play immediately
        if (currentPlayerIndex != 0) Invoke("BotTurnAction", 1.0f);
    }

    // --- GÖRSEL YARATMA ---
    private void CreateCardVisual(PlayingCardDefinition cardDef)
    {
        if (deckManager == null || deckManager.cardPrefab == null || playPileLocation == null) return;

        GameObject newCardGO = Instantiate(deckManager.cardPrefab, playPileLocation.position, Quaternion.identity);
        newCardGO.transform.parent = playPileLocation;

        CardController cardController = newCardGO.GetComponent<CardController>();
        if (cardController != null)
        {
            cardController.Initialize(cardDef, deckManager.globalCardBackSprite);
            cardController.FlipToFront();
        }

        playPileVisuals.Add(newCardGO);
        
        float offset = playPileVisuals.Count * 0.02f;
        newCardGO.transform.position = playPileLocation.position + new Vector3(offset, offset, -offset);
        
        SpriteRenderer sr = newCardGO.GetComponent<SpriteRenderer>();
        if (sr != null) sr.sortingOrder = playPileVisuals.Count + 5;
    }

    // --- YARDIMCI METOTLAR ---
    private void GoToNextPlayer()
    {
        int safeGuard = 0;
        do
        {
            currentPlayerIndex = (currentPlayerIndex + 1) % 4;
            safeGuard++;
        } while (eliminatedPlayers.Contains(currentPlayerIndex) && safeGuard < 5);

        UpdateTurnIndicator();
    }

    public void HandleSlap(int playerIndex)
    {
        if (activeSlapRule == null)
        {
            BurnCard(playerIndex);
            return;
        }
        LogGameEvent($"{playerNames[playerIndex]} SLAP YAPTI!");
        AwardPile(playerIndex);
        
        // Reset everything on successful Slap
        currentPlayerIndex = playerIndex;
        currentState = GameState.Normal;
        challengeAttacker = -1;
        challengeChancesLeft = 0;

        activeSlapRule = null;
        isSlapPending = false;
        
        CancelInvoke();
        UpdateTurnIndicator();
        
        Invoke("PlayCard", 1.0f);
    }

    private void AwardPile(int winnerIndex)
    {
        foreach (var card in playPileDefinitions) playerDecks[winnerIndex].Enqueue(card);
        foreach (var visual in playPileVisuals) Destroy(visual);
        
        playPileDefinitions.Clear();
        playPileVisuals.Clear();
        UpdatePlayerNamesUI();
    }

    private void BurnCard(int playerIndex)
    {
        if (playerDecks[playerIndex].Count > 0)
        {
            playerDecks[playerIndex].Dequeue(); // Lose a card
            LogGameEvent($"{playerNames[playerIndex]} hatalı slap yaptı, kart yandı.");
            UpdatePlayerNamesUI();
        }
    }

    private void EliminatePlayer(int index)
    {
        if (!eliminatedPlayers.Contains(index)) eliminatedPlayers.Add(index);
    }

    // --- UI GÜNCELLEME ---
    private void UpdatePlayerNamesUI()
    {
        if (playerNames.Count < 4) return;
        if (player0NameText != null) player0NameText.text = $"{playerNames[0]}\n({playerDecks[0].Count})";
        if (player1NameText != null) player1NameText.text = $"{playerNames[1]}\n({playerDecks[1].Count})";
        if (player2NameText != null) player2NameText.text = $"{playerNames[2]}\n({playerDecks[2].Count})";
        if (player3NameText != null) player3NameText.text = $"{playerNames[3]}\n({playerDecks[3].Count})";
    }

    public void LogGameEvent(string msg)
    {
        Debug.Log(msg);
        if (gameLogText != null) gameLogText.text = msg + "\n" + gameLogText.text;
    }

    private void UpdateTurnIndicator()
    {
        if (turnIndicatorText != null)
            turnIndicatorText.text = $"SIRA: {playerNames[currentPlayerIndex]}";

        if (currentState == GameState.Challenge)
        {
             if (turnIndicatorText != null)
                turnIndicatorText.text += $" (SAVUNMA: {challengeChancesLeft})";
        }
    }

    // --- BOT SLAP AI ---
    private void CheckBotSlapOpportunity()
    {
        for (int i = 1; i < 4; i++)
        {
            if (!eliminatedPlayers.Contains(i))
            {
                float reaction = Random.Range(minSlapReaction, maxSlapReaction);
                StartCoroutine(BotSlapCoroutine(i, reaction));
            }
        }
    }

    private System.Collections.IEnumerator BotSlapCoroutine(int botIndex, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (isSlapPending && activeSlapRule != null)
        {
            HandleSlap(botIndex);
        }
    }
}
