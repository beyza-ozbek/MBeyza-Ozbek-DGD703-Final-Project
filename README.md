README TEMPLATE
STARRY
A fun 2D star-catching game with a charming style.
Name: Medine Beyza Özbek – Student No: 240404014 – GitHub: beyza-ozbek 
Unity Version: 6000.3.11f1 LTS
Figma Board:  https://www.figma.com/design/pVy8XO5XzekJN6SLX85yPn/STARRY---UI-Design?node-id=8-2&t=V6JzloaOEwetZnRn-1
1. Concept
“Starry”  is a simple 2D casual game where the player controls a character to collect falling stars. The goal is to collect as many stars as possible before losing all three lives. Every collected star increases the player's score, while missing a star causes the player to lose one life.
2. Core Mechanic
The player: Moves left and right to collect falling stars.
Win when: All stars have finished falling and the player has at least 1 life remaining.
Lose when: The player misses 3 stars and loses all 3 lives.
3. Controls
| Key / Input | Action |
|---|---|
| Left Arrow (←) | Move Left |
| Right Arrow (→) | Move Right |
| ESC | Pause |
4. UI Vision
UI Feel: The interface should feel playful and cute using soft pastel colours.
Inspirations: Inspired by the simple and colourful interfaces of casual games, especially their rounded buttons, cute icons and clear layouts.
Player Experience: The UI helps players easily understand their score, remaining lives and game progress. All buttons and information should be clear and easy to access.



5. Style Guide
Colour Palette:
+----------------+----------+---------------------------------------------+
| Colour         | Hex Code | Usage                                       |
+----------------+----------+---------------------------------------------+
| Soft Lavender  | #E8D8FF  | Main background                             |
+----------------+----------+---------------------------------------------+
| Pastel Purple  | #C9B5F5  | Primary buttons and UI elements             |
+----------------+----------+---------------------------------------------+
| Pastel Pink    | #F6BFD5  | Secondary elements and life indicators      |
+----------------+----------+---------------------------------------------+
| Soft Yellow    | #FFE39A  | Stars and score highlights                  |
+----------------+----------+---------------------------------------------+
| Dark Purple    | #51466B  | Text and outlines                           |
+----------------+----------+---------------------------------------------+
Typography:
•	Headings: Fredoka
•	Body Text: Nunito
Button Style:
•	Rounded corners.
•	Soft pastel colours.
•	Clear and readable labels.
•	Subtle shadows.
•	Punch scale animation when clicked.
Game UI Elements:
•	Stars will use a soft yellow colour to make collectible objects easy to recognize.
•	Lives will be represented by heart icons.
•	The score will be displayed clearly during gameplay.
•	The game interface will show the collected star count out of 15.
•	The same visual style will be used across all screens.
General Style: The overall design will be cute, playful and friendly, using soft pastel colours, rounded shapes and simple layouts.


6. Screen List
+----------------+------------------------------------------------------+--------------------------+
| Screen         | Main Elements                                        | Navigation               |
+----------------+------------------------------------------------------+--------------------------+
| Splash Screen  | STARRY logo, loading bar                             | Main Menu                |
+----------------+------------------------------------------------------+--------------------------+
| Main Menu      | Game title, Play, Settings, Quit buttons             | Game, Settings            |
+----------------+------------------------------------------------------+--------------------------+
| Settings       | Volume slider, Music toggle, Quality dropdown, Back  | Main Menu                |
+----------------+------------------------------------------------------+--------------------------+
| Game HUD       | Player, falling stars, score (0/15), lives (3/3),    | Pause, Win / Game Over   |
|                | Pause button                                         |                          |
+----------------+------------------------------------------------------+--------------------------+
| Pause Menu     | Resume, Settings, Main Menu buttons                  | Game, Settings, Main Menu|
+----------------+------------------------------------------------------+--------------------------+
| Win / Game     | Result message, final score, Restart, Main Menu      | Game, Main Menu          |
| Over            | buttons                                              |                          |
+----------------+------------------------------------------------------+--------------------------+
Screen Details:
•	Splash Screen: Displays the STARRY logo and a loading animation before opening the Main Menu.
•	Main Menu: Allows the player to start the game, open Settings or quit.
•	Settings: Allows the player to adjust music and sound effects.
•	Game HUD: Displays the current score and remaining lives. The player collects 15 falling stars by moving left and right.
•	Pause Menu: Allows the player to resume the game, open Settings or return to the Main Menu.
•	Win / Game Over: Displays the final result. The player wins when all 15 stars have finished falling and at least one life remains. The player loses when all three lives are lost.





7. Project Structure
The Unity project will be organized into the following folders:
Assets/
├── Scenes/
│   ├── Splash
│   ├── MainMenu
│   └── Game
│
├── Scripts/
├── Art/
│   └── UI/
├── Fonts/
├── Prefabs/
└── Audio/
Naming Rules:
•	Use clear and consistent names for files and folders.
•	Avoid spaces and Turkish characters in file names.
•	Use PascalCase for script and class names.
•	Keep each class in its own script file.
•	Make sure the script file name matches its class name.
•	Use clear and descriptive names for UI elements in the Unity Hierarchy.
•	Use the UI_ prefix for UI image files, for example: UI_Button_Play.png.
Import Settings:
•	Import UI images as Sprite (2D and UI).
•	Use PNG files when transparency is needed.
•	Use 9-slicing for stretchable buttons and panels.
•	Set appropriate maximum texture sizes.
•	Create TextMeshPro font assets with the required characters.
8. Juice List
The following animations will make STARRY more playful and responsive.
+----------------------------+----------------------------------+------------------------------+-----------------------------+----------+
| Element                    | Effect                           | Trigger                      | DOTween Method              | Status   |
+----------------------------+----------------------------------+------------------------------+-----------------------------+----------+
| Main Menu Buttons          | Punch Scale                      | When clicked                 | DOPunchScale()              | Done     |
| Main Menu Title            | Breathing Animation              | Continuous loop              | DOScale() + SetLoops()      | Done     |
| Falling Stars               | Small Rotation and Scale         | While falling                 | DORotate() + DOScale()      | Planned  |
| Star Collection Feedback   | Pop Animation                    | When a star is collected     | DOPunchScale()              | Planned  |
| Life Indicator             | Shake Animation                  | When a star is missed        | DOShakePosition()           | Planned  |
| Score Text                 | Pop Animation                    | When the score increases     | DOPunchScale()              | Planned  |
| Win / Game Over Panel      | Scale and Fade In                | When the game ends           | DOScale() + DOFade()        | Planned  |
+----------------------------+----------------------------------+------------------------------+-----------------------------+----------+
Animation Details:
•	Main Menu Buttons: Buttons will slightly punch when clicked to provide visual feedback.
•	Main Menu Title: The STARRY title will slowly scale up and down in a continuous breathing animation.
•	Falling Stars: Stars will have subtle rotation and scale animations while falling.
•	Star Collection: A pop animation will provide feedback when the player collects a star.
•	Life Indicator: The heart icons will shake when the player misses a star and loses a life.
•	Score Text: The score will briefly pop when it increases.
•	Win / Game Over Panel: The result panel will appear with scale and fade animations.
The main menu button and title animations will be implemented during Milestone 1. The remaining effects are planned for later development.
9. Playtest
(Filled in class on 17 December.)
- Tester: [name]
- What confused them:
- What they liked:
- What I changed after the test:
10. AI Use
ChatGPT was used as a support tool during the development process. It helped with understanding certain features in Unity and resolving technical issues.
11. Credits & Licences
Fonts
Fredoka – Google Fonts: https://fonts.google.com/specimen/Fredoka
Nunito – Google Fonts: https://fonts.google.com/specimen/Nunito
Both fonts are licensed under the SIL Open Font License 1.1.
Plugin
DOTween by Demigiant – Used for UI animations.
Website: https://dotween.demigiant.com/
License: https://dotween.demigiant.com/license.php

