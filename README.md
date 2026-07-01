# Console Chess
This is a simple console-based chess game implemented in .NET. The game allows two players to play chess against each other in the terminal.

**Why a console application?**<br>
Because this project is strictly for learning OOP principles and associated design patterns such as SOLID. I don't want to tango with fancy UI, database schema, authentication, bla bla bla.

**Why make a game?**<br>
Chess has a fixed set of rules, distinct entities, and complex behaviors, making it a perfect sandbox for software design.

## Console Board Representation
<pre style="background-color: white; color: black; font-family: monospace; padding: 10px; border: 1px solid #ccc;">
    A   B   C   D   E   F   G   H
  +---+---+---+---+---+---+---+---+
8 | R | N | B | Q | K | B | N | R | 8  (Black)
  +---+---+---+---+---+---+---+---+
7 | P | P | P | P | P | P | P | P | 7
  +---+---+---+---+---+---+---+---+
6 |   |   |   |   |   |   |   |   | 6
  +---+---+---+---+---+---+---+---+
5 |   |   |   |   |   |   |   |   | 5
  +---+---+---+---+---+---+---+---+
4 |   |   |   |   |   |   |   |   | 4
  +---+---+---+---+---+---+---+---+
3 |   |   |   |   |   |   |   |   | 3
  +---+---+---+---+---+---+---+---+
2 | P | P | P | P | P | P | P | P | 2
  +---+---+---+---+---+---+---+---+
1 | R | N | B | Q | K | B | N | R | 1  (White)
  +---+---+---+---+---+---+---+---+
    A   B   C   D   E   F   G   H

White's turn. Enter move (e.g., E2 E4): _
</pre>
