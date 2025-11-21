Snake Game: written and designed by Sam Allan and Winston Rogers

    This project implements a multiplayer snake game inspired by snake.io. Players join by connecting 
to the server and providing a name for their snake. (The server accepts empty names, and duplicate
names are allowed since each snake is assigned a unique ID.)

    Once connected, players control a snake and move around the map collecting power-ups 
(represented as fireballs) to increase their score. The world also contains walls and other
player-controlled snakes. A snake dies if its head collides with a wall or another snake. When
a snake dies, its body turns white and its head becomes a skull. It then respawns in a safe location
away from other snakes with its score reset to zero.

Movement controls are:

W — up

A — left

S — down

D — right


    Each snake is assigned a random color, with the first eight guaranteed to be unique. These colors 
are stored in an array, enabling quick lookup via each snake’s ID. If a connection attempt throws
an exception, the GUI detects this and displays an error message so the user can try again. This
logic runs inside the HandleConnection thread, which exits when an exception occurs and sets a boolean
flag to trigger the error display. All in-game images (background, snake head, skull head, power-up) use
element references for efficient access. The game loop uses a straightforward while loop: it copies the
world model, then draws all sprites. Before drawing snakes, it checks whether any exist to avoid errors.
The network controller processes early server messages after sending the player’s name, initializes the
world model, and then enters an infinite receive loop. Incoming messages are deserialized into model
objects using default constructors compatible with the JSON library. The world model stores snakes, walls,
and power-ups in three separate dictionaries—prioritizing fast access over memory efficiency due to the
number of objects in the game. Additional utility methods support GUI operations. Additional Notes User
input is handled with a switch statement to validate commands and optimize performance. One known issue
is that the “Connect” button can behave inconsistently if clicked too quickly; waiting a few seconds
improves reliability. When running in multiple browser tabs, only the first opened tab renders the game
world, although all snakes still function correctly on the server. Similar behavior occurs with AI
clients: if the web client connects after the AI server starts, rendering may fail, but connecting
beforehand avoids the issue.