using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("--- REFERANSLAR ---")]
    public DeckManager deckManager;
    public Transform playPileLocation;
    
    [Header("--- OYUN UI (TEXT NESNELERİ) ---")]
    // Listeyle uğraşma, bunları tek tek Inspector'a sürükle
    public TextMeshProUGUI gameLogText;
    public TextMeshProUGUI turnIndicatorText;
    public TextMeshProUGUI player0NameText; // Siz
    public TextMeshProUGUI player1NameText; // Sol
    public TextMeshProUGUI player2NameText; // Üst
    public TextMeshProUGUI player3NameText; // Sağ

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
    private int challengeCount = 0;
    private int challengeOriginator = -1;
    
    public bool isSlapPending = false;
    private string activeSlapRule = null;
    private List<int> eliminatedPlayers = new List<int>();

    // --- BAŞLANGIÇ (SADECE MENÜYÜ AÇAR) ---
    void Start()
    {
        // 1. Menüyü Aç
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);

        // 2. Oyun UI'larını Gizle
        ActivateGameUI(false);

        // 3. Mesaj
        if (gameLogText != null) gameLogText.text = "Lütfen isminizi girin...";
    }

    // --- BUTONUN ÇAĞIRACAĞI METOT ---
    public void StartGameFromButton()
    {
        Debug.Log("Start Butonuna Basıldı.");

        // 1. Menüyü Kapat
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);

        // 2. Oyun UI'larını Aç (İsimler, Log, Sıra)
        ActivateGameUI(true);

        // 3. Oyunu Başlat
        InitializeGame();
    }

    // --- UI AÇMA/KAPAMA (GARANTİ YÖNTEM) ---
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
        if (gameLogText != null) gameLogText.text = ""; // Eski yazıları sil
        //Oyun Durumunu Sıfırla ---
        isSlapPending = false;
        activeSlapRule = null;
        challengeCount = 0;
        challengeOriginator = -1;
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

        // İsimleri Ekrana Yaz
        UpdatePlayerNamesUI();

        LogGameEvent($"--- Oyun Başladı! {playerNames[0]} Başlıyor ---");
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
        if (currentPlayerIndex != 0 && !isSlapPending && !IsInvoking("BotTurnAction"))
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
            GoToNextPlayer(); // Kartı yoksa pas geç
        }
    }

    // --- KART OYNAMA ---
    public void PlayCard()
    {
        CancelInvoke("BotTurnAction");

        if (playerDecks[currentPlayerIndex].Count == 0)
        {
            EliminatePlayer(currentPlayerIndex);
            GoToNextPlayer();
            return;
        }

        // 1. Kartı çek
        PlayingCardDefinition cardToPlay = playerDecks[currentPlayerIndex].Dequeue();
        playPileDefinitions.Add(cardToPlay);

        // 2. UI Güncelle
        UpdatePlayerNamesUI();

        // 3. Görsel Yarat
        CreateCardVisual(cardToPlay);

        LogGameEvent($"{playerNames[currentPlayerIndex]} attı: {cardToPlay.CardName}");

        // 4. Slap Kontrolü
        activeSlapRule = GameRules.CheckForSlap(playPileDefinitions);
        if (activeSlapRule != null)
        {
            isSlapPending = true;
            LogGameEvent($"SLAP FIRSATI: {activeSlapRule}!");
            CheckBotSlapOpportunity(); // Botlar da vurmaya çalışsın
        }

        // 5. Challenge Kontrolü
        CheckForChallengeRule(cardToPlay);
    }

    private void CheckForChallengeRule(PlayingCardDefinition cardPlayed)
    {
        if (cardPlayed == null) return;

        if (cardPlayed.ChallengeCount > 0)
        {
            challengeCount = cardPlayed.ChallengeCount;
            challengeOriginator = currentPlayerIndex;
            GoToNextPlayer();
        }
        else if (challengeCount > 0)
        {
            challengeCount--;
            if (challengeCount == 0)
            {
                LogGameEvent($"{playerNames[challengeOriginator]} kazandı!");
                AwardPile(challengeOriginator);
                currentPlayerIndex = challengeOriginator;
                challengeOriginator = -1;
                UpdateTurnIndicator();
            }
            else
            {
                GoToNextPlayer();
            }
        }
        else
        {
            GoToNextPlayer();
        }
    }

    // --- GÖRSEL YARATMA (DÜZELTİLMİŞ) ---
    private void CreateCardVisual(PlayingCardDefinition cardDef)
    {
        if (deckManager == null || deckManager.cardPrefab == null || playPileLocation == null)
        {
            Debug.LogError("HATA: CardPrefab veya Location eksik!"); 
            return; 
        }

        GameObject newCardGO = Instantiate(deckManager.cardPrefab, playPileLocation.position, Quaternion.identity);
        newCardGO.transform.parent = playPileLocation;

        CardController cardController = newCardGO.GetComponent<CardController>();
        if (cardController != null)
        {
            cardController.Initialize(cardDef, deckManager.globalCardBackSprite);
            cardController.FlipToFront();
        }

        playPileVisuals.Add(newCardGO);
        
        // Kartları biraz kaydırarak üst üste koy
        float offset = playPileVisuals.Count * 0.02f;
        newCardGO.transform.position = playPileLocation.position + new Vector3(offset, offset, -offset);
        
        // Sorting Order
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
        
        currentPlayerIndex = playerIndex;
        challengeCount = 0;
        activeSlapRule = null;
        isSlapPending = false;
        
        CancelInvoke(); // Bot slaplarını iptal et
        UpdateTurnIndicator();
        
        // Kazanan hemen kart atsın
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
            playerDecks[playerIndex].Dequeue();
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
        // Slap hala geçerliyse vur
        if (isSlapPending && activeSlapRule != null)
        {
            HandleSlap(botIndex);
        }
    }
}