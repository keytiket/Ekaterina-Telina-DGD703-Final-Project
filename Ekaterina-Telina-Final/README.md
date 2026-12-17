# Ekaterina-Telina-DGD703-Final-Project

DZEN

Absolutely calm and slow game that hypnotizes you from the beginning to infinity.

Name: [Ekaterina Telina] · Student No: [2504040205] · GitHub: [keytiket]

Unity version: 6000.3.11f1

Figma board: \ https://www.figma.com/design/OxXwrS8JP5Ozk6ZaH2NQEO/Untitled?node-id=0-1&t=ERsEgMQRRDyHdpS9-1

1. Concept

What is the game? 2–4 sentences.

What does the player do and what is the goal?

This game is very classic. The main goal is merge 12 cubes in one line. Looks like 1010 but its calmer.

2. Core Mechanic

- The player: Choose 1 of 3 forms. Think where to put it in. Merges the line.

- Win when: 12 cubes merged, but no winning.

- Lose when: No space to put any forms.

3. Controls

Touch and drug.

4. UI Vision

- What should the UI feel like?

playful, calm and clean

- Which games inspired your UI and what did you take from each?

I took it from 1010!

- How does your UI help the player? What can they understand at a glance?

UI can help the player to clearly understand what he/she need to tap for the gameplay.

5. Style Guide

Font(s) | Anton SDF

Colours | e.g. #2CDBB6 (title), white and grey (buttons), #FFFFFF |

Button style |

Reference resolution | Free Aspect, Match 0.5 |

6. Project Structure

Assets/

Scenes/ MainMenu (SampleScene)

Scripts/ ButtonAction

Sprites/ Button sprites

Fonts/ Anton sdf

Settings/

unity/

- Scenes in Build order: 0 MainMenu · 1 (Sample)

- Naming: PascalCase, no spaces, no Turkish characters (e.g. UI\\\_Button\\\_Play.png, PauseMenu.cs)

7. Screen List

Update the Status column as you work.

| # | Screen | What's on it | Goes to | Status |

|---|------------------|------------|----------|----------|

| 1 | Splash | Logo, loading bar | Main Menu (auto) | Done |

| 2 | Main Menu | Title, Play, Settings, Quit | Game, Settings | Done |

| 3 | Settings | Volume slider, music toggle, quality dropdown, Back | Main Menu  | In Unity |

| 4 | Game HUD | Score,  Pause button | Pause, Game Over | Planned |

| 5 | Pause | Resume, Mute, Main Menu | Game,  Main Menu | In Unity |

| 6 | Game Over | Restart, Main Menu | Game, Main Menu | In Unity |

Status: Planned / Wireframed / In Unity / Done

8. Juice List

At least 5 different effects across the project.

| # | Where | Effect | Trigger | DOTween | Status |

|---|----------|---------|-----------|---------------|----------|

| 1 | Main Menu buttons | Punch scale | Click | DOPunchScale | Done |

| 2 | Title | Breathing | Always (loop) | DOScale + Yoyo | Done |

| 3 | Splash bar | Fill, then punch | Scene start | DOFillAmount, DOPunchScale | Done |

| 4 | Score text | Pop | Score changes | DOPunchScale | Planned |

| 5 | Game Over panel | Scale in + fade | Game ends | DOScale, DOFade | Planned |

9. Playtest

(Filled in class on 17 December.)

- Tester: [Harun]

- What confused them: I could not find a pause button

- What they liked: Everything is clear with good aesthetics, you know what to do

- What I changed after the test: I added a button for pause menu to the gameplay scene and the player is able to mute the music, return to the menu and quit the pause menu and resume with buttons

10. AI Use

Which AI tools did you use and for what? (e.g. "ChatGPT for a DOTween error", "Midjourney for the background")

Write "None" if you didn't use any.

11. Credits & Licences

Every font, image, icon, sound or asset you didn't make yourself, with its link and licence.