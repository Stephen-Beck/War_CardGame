// War() likely continues with no input until somebody "wins"
// Look at adding a need for the user to press a button to proceed at each draw (excluding the "face down" card)
// Maybe try to adjust a PadLeft on "Turn #" to keep it centered against the other components? Probably base it on console width?
// I moved the while loop to WeOutHereGaming() so I could move the user input to SetPlayArea() in order to require an input in the War() method when back-to-back wars occur; not sure if this was the best way to do it
// suits: ♥ ♠ ♣ ♦

bool exit = false;
bool playerWin = false;
bool wartime = false;
bool gameover = false; // Can I just replace this with exit?
string[] deck = new string[52];
string[] deckRank = ["2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K", "A"];
List<string> playerDeck = new List<string> { };
List<string> npcDeck = new List<string> { };
List<string> warSpoils = new List<string> { };
string clubs = "♣";
string diamonds = "♦";
string hearts = "♥";
string spades = "♠";
string[] suits = [clubs, diamonds, hearts, spades];
string playerCard = "";
string npcCard = "";
int playerValue = 0;
int npcValue = 0;
int turn = 0;

BuildDeck();
InitializeGame();
WeOutHereGaming();
Console.Clear();

void WeOutHereGaming()
{
    while (!exit && !gameover)
    {
        Play();
        Bookkeeping();
        SetPlayArea();
        warSpoils.Clear();
    }
}

void InitializeGame()
{
    // Reset turn counter, gameover flag, reshuffle and deal out the deck
    turn = 0;
    gameover = false;
    ShuffleDeck();
    DealCards();
}

void Play()
{
    DrawCards();

    // If card values match, war!
    if (playerValue == npcValue)
    {
        wartime = true;
        War();
    }

    // Check if player won; if gameover was set to true in War(), this is skipped
    if (!gameover)
    {
        if (playerValue > npcValue)
            playerWin = true;
        else
            playerWin = false;
    }
}

void Bookkeeping()
{
    // Give warSpoils to the winning player
    if (playerWin)
        playerDeck.AddRange(warSpoils);
    else
        npcDeck.AddRange(warSpoils);

    // Make sure both players have > 0 cards
    if (playerDeck.Count == 0)
    {
        playerWin = false;
        gameover = true;
    }
    else if (npcDeck.Count == 0)
    {
        playerWin = true;
        gameover = true;
    }

    // Increase turn counter unless the game is over
    if (!gameover)
        turn++;
}

void War()
{
    // Stay in the War() method until there is a winner or somebody runs out of cards
    while (wartime)
    {
        // Break the loop if the players cards no longer match, otherwise repeat War()
        if (playerValue != npcValue)
        {
            wartime = false;
            break;
        }
        else
        {
            // Call SetPlayArea() so user can see that a war resulted
            SetPlayArea();
        }

        // This simulates the "place one 'face down' card and one 'face up' card" part of War
        // 1st iteration moves the "face down" player cards to warSpoils
        // 2nd iteration moves the last "face up" player cards to warSpoils; these are the cards used to check who won
        for (int i = 0; i < 2; i++)
        {
            // If either player runs out of cards, set gameover to true, reset wartime, exit War() method
            if (playerDeck.Count == 0 || npcDeck.Count == 0)
            {
                if (playerDeck.Count == 0)
                    playerWin = false;
                else
                    playerWin = true;

                gameover = true;
                wartime = false;
                return;
            }

            DrawCards();
        }
    }
}

void DrawCards()
{
    // "Draw" cards
    playerCard = playerDeck[0];
    npcCard = npcDeck[0];

    // Convert to playerValue/npcValue
    playerValue = CardValue(playerCard);
    npcValue = CardValue(npcCard);

    // Move current cards to warSpoils
    warSpoils.Add(playerDeck[0]);
    playerDeck.RemoveAt(0);

    warSpoils.Add(npcDeck[0]);
    npcDeck.RemoveAt(0);
}

int CardValue(string card)
{
    int intCardValue = 0;
    string temp = card.Remove(card.Length - 2);

    switch (temp)
    {
        case "J":
            intCardValue = 11;
            break;

        case "Q":
            intCardValue = 12;
            break;

        case "K":
            intCardValue = 13;
            break;

        case "A":
            intCardValue = 14;
            break;

        default:
            intCardValue = int.Parse(temp);
            break;
    }

    return intCardValue;
}

void SetPlayArea()
{
    // Clear Console then begin drawing layout
    Console.Clear();
    CenterText("Turn " + turn);
    Console.WriteLine();

    // Set emoticons based on game status
    if (turn > 0)
    {
        if (wartime)
        {
            CenterText("(╬▔皿▔)╯   ╰(▔皿▔╬)");
        }
        else if (gameover)
        {
            if (playerWin)
                CenterText("o(^▽ ^)o     (#ಥ﹏ಥ)");
            else
                CenterText("(ಥ﹏ಥ#)     o(^▽ ^)o");
        }
        else // Normal gameplay
        {
            if (playerWin)
                CenterText("(╯ˋ□ˊ)╯︵ ┻━┻ (╬>﹏<)");
            else
                CenterText("(>﹏<╬) ┻━┻ ︵╰(ˋ□ˊ╰)");
        }
    }

    // Display player cards
    CenterText($"  Player [{playerCard}] [{npcCard}] Computer");
    CenterText($"Cards left | {playerDeck.Count}   {npcDeck.Count} | Cards left");
    Console.WriteLine();


    if (turn > 0)
    {
        if (gameover) // Game Over
        {
            CenterText($"You " + (playerWin ? "won!!" : "lost."));
            CenterText("Press any key to play again or Escape to exit the game.");
        }
        else
        {
            if (wartime)
            {
                CenterText(warSpoils.Count <= 6 ? "**WAR**" : "**ANOTHER WAR**");
                CenterText($"War spoils to be won: {warSpoils.Count} cards");
                Console.WriteLine();
                CenterText("Press any key to engage in combat or Escape to forfeit and exit the game.");
            }
            else
            {
                CenterText($"You {(playerWin ? "won! You gained" : "lost! Computer gains")} {warSpoils.Count} cards.");
                CenterText("Press any key to continue playing or Escape to exit the game.");
            }
        }
    }
    else
        CenterText("Press any key to play or press Escape to exit the game.");

    // Auto-play for testing
    //if (!gameover)
    //{
    //    Thread.Sleep(50);
    //}
    //else
    {
        // User presses Escape to exit or any key to continue/start a game
        if (Console.ReadKey(true).Key == ConsoleKey.Escape)
        {
            exit = true;
            return;
        }
        else if (gameover)
            InitializeGame();
    }
}

void BuildDeck()
{
    int count = 0;
    for (int i = 0; i < suits.Length; i++)
    {
        for (int j = 0; j < deckRank.Length; j++)
        {
            deck[count] = deckRank[j] + " " + suits[i];
            count++;
        }
    }
}

void ShuffleDeck()
{
    // Make sure player decks are empty when starting a new game
    playerDeck.Clear();
    npcDeck.Clear();

    // Shuffle deck using Fisher-Yates Shuffle Algorithm
    for (int i = 0; i < deck.Length; i++)
    {
        string temp = "";
        int index = 0;
        Random shuffle = new Random();

        index = shuffle.Next(i, deck.Length);
        temp = deck[index];
        deck[index] = deck[i];
        deck[i] = temp;
    }
}

void DealCards()
{
    // Deal cards to both players, one at a time, starting with Player
    for (int i = 0; i < deck.Length; i++)
    {
        playerDeck.Add(deck[i]);
        i++;
        npcDeck.Add(deck[i]);
    }

    // Alternatively, I could have simply split the shuffled deck (using LINQ):
    // playerDeck.AddRange(deck.Take(26)); //or playerDeck = deck.Take(26).ToList();
    // npcDeck.AddRange(deck.Skip(26)); //or npcDeck = deck.Skip(26).ToList();
}

void CenterText(string text)
{
    int padding = (Console.WindowWidth - text.Length) / 2;
    Console.WriteLine(text.PadLeft(padding + text.Length));
}