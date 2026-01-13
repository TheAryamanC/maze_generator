## My game:
This is a maze escape game. You (the red dot) are at the center of the maze (you spawn in a 2x2 block) and you have to use WASD or the arrow keys to reach the exit. Once you escape the maze (as in fully exit the confines of the maze), you win!

## How it uses declarative programming:
- The maze generation is done non-deterministically.

## The code I wrote:
- CellScript - this is for a cell in the maze. All it does is contain 4 game objects for the 4 walls that I can modify in Unity.
- Player - this controls the player's movement throughout the maze and the win condition.
- MazeGenerator - this generates the maze you have to escape from.

## Credits:
- Inspiration for my game: https://www.youtube.com/watch?v=yGidpBVWPx0&ab_channel=TannerCrow
- Maze generation help: https://www.youtube.com/watch?v=_aeYq5BmDMg&ab_channel=KetraGames
- Ian :)
- VS and GitHub Copilot for debugging

## Other information:
There are still a couple of bugs I haven't been able to remove. My main goal was to get the maze generation working, and it did, but at the cost of making the actual game completely (heh, if that's even possible) bug free. One other slight issue is that sometimes, the maze generated it too simple to solve, but nothing can be done about that until I actually code in pathfinding (the tradeoffs of randomization alas). I also hard coded in the size, which definitely isn't best practice, but that can be easily updated.