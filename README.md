\# STARRY



> A cute 2D star-catching game where you catch falling stars with a little basket under a dreamy pastel sky.



\*\*Name:\*\* Medine Beyza Özbek · \*\*Student No:\*\* 240404014 · \*\*GitHub:\*\* beyza-ozbek  

\*\*Unity version:\*\* 6000.3.11f1 LTS  

\*\*Figma board:\*\* https://www.figma.com/design/pVy8XO5XzekJN6SLX85yPn/STARRY---UI-Design?node-id=8-2\&t=V6JzloaOEwetZnRn-1  

\*\*Gameplay video:\*\* `Video/Beyza-Ozbek-Gameplay.mp4`



\---



\## 1. Concept



STARRY is a simple 2D casual game. The player moves a basket left and right to catch stars falling from the sky. Every star caught adds to the score; every star missed costs one of three lives. The goal is to catch as many of the 15 stars as possible without losing all your lives.



\## 2. Core Mechanic



\- \*\*The player:\*\* moves the basket left and right to catch falling stars.

\- \*\*Win when:\*\* all 15 stars have finished falling and the player still has at least 1 life.

\- \*\*Lose when:\*\* the player misses 3 stars and all 3 lives are gone.



\## 3. Controls



| Key / Input | Action |

|---|---|

| Left Arrow (←) / A | Move left |

| Right Arrow (→) / D | Move right |

| ESC | Pause / Resume |

| Mouse click | Use UI buttons, slider, toggle and dropdown |



\## 4. UI Vision



\- \*\*Feel:\*\* playful, cute and soft, with pastel colours, rounded shapes and bouncy animations.

\- \*\*Inspirations:\*\* simple, colourful casual mobile games. From them I took rounded candy-like buttons, cute icons (pixel hearts for lives, jelly stars for collectibles), a dreamy sky background and clear, centred layouts.

\- \*\*How it helps the player:\*\* the score (with a star icon) is always at the top-left and the lives are shown as hearts at the top-right, so the player can see their progress at a glance. When a heart breaks and the screen shakes, the player knows straight away that a star was missed. Every button reacts on hover and click and has its own sound, so it is always clear what can be pressed.



\## 5. Style Guide



| Item | Value |

|---|---|

| Font(s) | Fredoka SemiBold (titles, headings), Nunito Bold (body text, buttons) |

| Colours | #E8D8FF Soft Lavender (background, panels) · #C9B5F5 Pastel Purple (primary buttons) · #F6BFD5 Pastel Pink (secondary buttons, Game Over panel) · #FFE39A Soft Yellow (stars, highlights, Win panel) · #51466B Dark Purple (text, outlines) |

| Button style | Rounded, 9-sliced, pastel fill with a soft darker bottom edge; scales up on hover, squashes on press and punches on click |

| Panels | Rounded 9-sliced panels with a soft border, shadow and little sparkle corners |

| Game UI elements | Jelly pastel stars (collectibles), pixel heart icons (lives), star-shaped slider handle, star checkmark in the toggle |

| Reference resolution | 1920 × 1080 |



\## 6. Project Structure



```

Assets/

&#x20; Scenes/        Splash, MainMenu, Game

&#x20; Scripts/       Game scripts (ScoreManager, PlayerMovement, PauseController ...)

&#x20;   Juice/       DOTween juice scripts (UIJuice, StarJuice, JuiceFX, SceneDecor ...)

&#x20;     Editor/    Font asset setup tool

&#x20; Art/

&#x20;   Sprites/     Stars, basket, hearts, buttons, panels, background

&#x20;   UI/

&#x20; Fonts/         Fredoka, Nunito (TTF + TextMeshPro font assets)

&#x20; Prefabs/       Star, DreamyBackground

&#x20; Audio/         Background music

&#x20;   SFX/         Button and gameplay sound effects

&#x20; Resources/     JuiceSettings (sounds, sprites, colours, fonts), DOTweenSettings

&#x20; Plugins/       DOTween

Video/           Beyza-Ozbek-Gameplay.mp4

```



\- \*\*Scenes in Build order:\*\* 0 Splash · 1 MainMenu · 2 Game

\- \*\*Naming:\*\* PascalCase, no spaces, no Turkish characters. Each class is in its own script file with a matching name. Asset files are grouped by prefix, e.g. `Star\_Pink.png`, `Button\_Rounded.png`, `UI\_Play.wav`, `Game\_StarCatch.wav`.

\- \*\*Import settings:\*\* UI images are imported as Sprite (2D and UI) PNGs; buttons and panels use 9-slicing; TextMeshPro font assets are made from static Fredoka SemiBold / Nunito Bold fonts, including Turkish characters.



\## 7. Screen List



| # | Screen | What's on it | Goes to | Status |

|---|---|---|---|---|

| 1 | Splash | STARRY logo (the "A" is a star), loading bar with a star and percentage | Main Menu (auto) | Done |

| 2 | Main Menu | Title, Play, Settings, Quit, floating decorative stars | Game Play, Settings | Done |

| 3 | Settings | Volume slider, music toggle, quality dropdown, Back | Main Menu / Pause | Done |

| 4 | Game Play | Basket, falling stars, score, heart lives, Pause button | Pause, Game Over / Win | Done |

| 5 | Pause | Resume, Settings, Main Menu | Game Play, Settings, Main Menu | Done |

| 6 | Game Over / Win | Result title, 3-star rating, final score, Restart, Main Menu | Game Play, Main Menu | Done |



Settings (volume, music on/off, quality) are saved, so they are the same in the menu and in the game.



\## 8. Juice List



| # | Where | Effect | Trigger | DOTween | Status |

|---|---|---|---|---|---|

| 1 | All buttons | Grow on hover, squash on press, punch on click + unique sound per button | Hover / click | DOScale, DOPunchScale, DOPunchRotation | Done |

| 2 | Main Menu title | Drops in with a bounce, then breathes and sways | Scene start / loop | DOAnchorPos, DOScale + Yoyo, DORotate | Done |

| 3 | Main Menu buttons | Pop in one after another | Scene start | DOAnchorPos, DOScale (OutBack) | Done |

| 4 | Splash logo | Elastic scale-in, then punch | Scene start | DOScale, DOFade, DOPunchScale | Done |

| 5 | Splash loading bar | Bar grows with a spinning star riding its edge, sparkle trail, percentage text | During loading | DOVirtual.Float, DORotate, DOPunchScale | Done |

| 6 | Title letter "A" | Replaced by a twinkling star | Always (loop) | DOScale, DORotate + Yoyo | Done |

| 7 | Scene change | Pastel fade with a spinning star | Play, Restart, Main Menu | DOFade, DOScale, DORotate | Done |

| 8 | Falling stars | Pop in, wobble and pulse while falling | Spawn / loop | DOScale, DORotate + Yoyo | Done |

| 9 | Star collect | Sparkle burst, "+1" pop-up, star flies to the score | Star caught | DOMove, DOScale, DOFade, Sequence | Done |

| 10 | Score text | Punch + colour flash, combo pitch rises | Score changes | DOPunchScale, DOTween.To (colour) | Done |

| 11 | Heart lives | Heart shakes, punches and turns empty; camera shakes | Star missed | DOShakeRotation, DOPunchScale, DOShakePosition | Done |

| 12 | Basket | Leans into movement and squashes when changing direction | Moving | DOPunchScale | Done |

| 13 | Settings / Pause panels | Fade + pop in, children appear one by one | Panel opens | DOFade, DOScale, StaggerIn | Done |

| 14 | Game Over / Win panel | Scale in + fade, score counts up, 3-star rating fills in | Game ends | DOScale, DOFade, DOVirtual.Int | Done |

| 15 | Decorations | Floating and twinkling stars and sparkles on every screen | Always (loop) | DOAnchorPos, DOFade, DOScale | Done |



\## 9. Playtest



(Filled in class on 17 December.)



\- \*\*Testers:\*\* Miraç Kahraman, Feyza Ergün, Sıla Yalçın

\- \*\*What confused them:\*\* They said the game could be more challenging and that the animations needed to be improved.

\- \*\*What they liked:\*\* The colours of the game.

\- \*\*What I changed after the test:\*\* Since my priority is the UI, I focused on the animations and feedback instead of difficulty. I added juice almost everywhere: collectible stars with sparkle bursts and a fly-to-score effect, breaking heart icons with a camera shake, a star loading bar, a scene transition, a unique sound for every button, a 3-star result rating, and decorative stars on every screen. I also replaced the rectangle player with a cute basket, restyled the Settings and result panels, and fixed the fonts so they use the correct weight.



\## 10. AI Use



\- \*\*ChatGPT:\*\* helped me understand certain Unity features and resolve technical issues during development.

\- \*\*Claude (Anthropic):\*\* used after the playtest, as planned, to improve the animations and polish. It helped write the DOTween juice scripts (button, star, heart, panel and scene-transition effects), create the star, basket, panel and background sprites and the button/gameplay sound effects (generated with code), fix the TextMeshPro font weights, and fix button bugs (Play and Quit buttons, music toggle, saved settings).



\## 11. Credits \& Licences



\- \*\*Fonts:\*\* Fredoka – Google Fonts (https://fonts.google.com/specimen/Fredoka), Nunito – Google Fonts (https://fonts.google.com/specimen/Nunito). Both are licensed under the SIL Open Font License 1.1.

\- \*\*Plugin:\*\* DOTween by Demigiant – used for all animations. Website: https://dotween.demigiant.com/ · Licence: https://dotween.demigiant.com/license.php

\- \*\*Background music:\*\* "Puzzle \& Casual Game Music" by sounovamusic – Pixabay (track 460543), Pixabay Content License.

\- \*\*Sprites and sound effects:\*\* the star, basket, heart, button, panel and background sprites and all sound effects in `Audio/SFX` were made for this project with AI help (see section 10). No third-party sprites or sound effects were used.

