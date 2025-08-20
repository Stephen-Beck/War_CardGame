# War (C# Console Game)

A simple implementation of the classic card game **War**, written in C# as a console application.  
This project was created in early 2025 as my first C# project.

⚠️ **Note:** The current implementation is entirely contained within a single file and does not follow object-oriented principles. It works, but the code is messy and in need of **major refactoring**. I'm keeping it here both as a reference point for my learning journey and as a starting point for any future improvements.

---

## How the Game Works
- A standard deck of 52 cards is split evenly between two players.  
- Each player reveals the top card of their deck; the higher card wins and takes both cards.  
- If there’s a tie, “war” occurs:
  - Each player places down one card face-down and then another card face-up.  
  - The higher card wins all cards in play.
  - If another "war" occurs, repeat this process.
- The game continues until one player has all the cards or the program is stopped.

---

## Current Limitations
- All logic is implemented inside **one file** in a single class.
- No separation of concerns (deck, player, card, game loop, etc.).  
- No unit tests.  
- Console-only interface (no GUI).  
- Some game edge cases may not be fully covered.

---

## Future Improvements
This project would serve as a baseline for practicing **refactoring and applying OOP principles**. When time permits, planned improvements include:
- Splitting code into multiple classes (`Card`, `Deck`, `Player`, `Game`).
- Replacing the `List<string>` with `Queue<Card>` for player card hands.
- Improving readability and maintainability.  
- Adding unit tests.  
- Potentially adding a graphical interface or multiplayer support.

---

## Lessons Learned
This project represents my early attempts at coding in C#. While the code isn’t clean, it marks an important step in my learning journey back when I did not understand OOP principles. Future iterations will showcase improved design and best practices.

In this project, I learned how to:
- Manipulate arrays and lists;
- Write and call methods;
- Use Switch-Case statements;
- How to randomize data working with the Random class and the Fisher-Yates shuffle algorithm;
- Manipulate Console outputs and center text with a custom method;
- Design a crude game loop and manage game states;
- And so much more!

---

## Contributing
This is primarily a personal learning project, so I’m not accepting pull requests at this time. 

---

## Gameplay Screenshots
#### Player Wins Hand
![Player Wins Hand](Screenshots/PlayerWinHand.png)

#### Player Loses Hand
![Player Loses Hand](Screenshots/PlayerLoseHand.png)

#### War!
![War!](Screenshots/WarEngage.png)
