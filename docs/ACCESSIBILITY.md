# Accessibility

Last updated: November 2026 (v 2.0.0)

QSMPDLE aims to be playable by as many people as possible. This page describes what the game supports today and where it still falls short, so players know what to expect and contributors know what to fix.

## At a glance

| Area | Status in 2.0.0 |
| --- | --- |
| Keyboard play | ✅ Supported. Daily, Practice, Archive and Hi-Lo can be played without a mouse. |
| Focus visibility | ✅ Mostly supported. Links and buttons show a focus outline; a few custom controls use a softer ring. |
| Screen readers | ✅ Mostly supported. Guesses, clue results and the end of a game are announced. |
| Colour and contrast | ⚠️ Partial. Every clue has an icon as well as a colour, and there is a colour-blind option, but some themes have low-contrast chips. |
| Motion | ✅ Supported. Animations follow the system "reduce motion" setting, or Profile → Settings → Motion overrides it. |
| Zoom and small screens | ✅ Supported. Layout switches to cards at narrow widths or high zoom. |
| Accounts, timers, CAPTCHAs | ✅ None. There are no time limits or sign-in steps. |

## What works

- **The guess box** is a labelled combobox ("Guess a character"). Arrow keys move through suggestions, which are announced as options. Escape closes the list, and a second Escape clears the text.
- **Clue results** carry a text alternative on every tile and chip (for example "correct", "partial match", "answer joined earlier"), and an icon for every result, so colour is never the only signal.
- **Announcements:** a status region reads out each guess and the end of the game, in both the guessing modes and Hi-Lo. Errors use `role="alert"`.
- **The win and loss window** is a modal dialog. Focus moves into it, Tab stays inside it, and Escape closes it.
- **Images:** the portrait's alt text describes it as blurred or revealed. Character heads next to names are marked decorative.
- **Charts:** the guess distribution in Player Stats is a list with a hidden text label for each bar.
- **Navigation:** the mobile menu button reports whether the menu is open, and empty placeholder rows on the board are hidden from screen readers.
- **Colour-blind clues:** Profile → Settings → Clue colours switches every theme to an orange/blue/grey set with a different texture for correct, partial and wrong.

## Known gaps

These are known problems in 2.0.0. They are listed roughly in order of impact.

### Colour and contrast

Colours are set per theme in `web/wwwroot/css/themes.css`. Most combinations pass, but these text-on-colour pairs fall below 4.5:1:

| Theme | Pair | Ratio |
| --- | --- | --- |
| Colmena | Text on a "wrong" tile | 3.4:1 ❌ |
| Ashswag | Text on a "wrong" tile | 3.6:1 ❌ |
| Mike | Text on a "wrong" tile | 3.7:1 ❌ |
| AverageHarry | Text on primary buttons and direction tiles | 3.3:1 ❌ |
| Ewronka | Text on primary buttons and direction tiles | 3.9:1 ❌ |
| Ewron (colour-blind clues on) | Text on a "wrong" tile | 3.6:1 ❌ |
| Ashswag, YoungMulti, Grayscale (colour-blind clues on) | Text on a "wrong" tile | 4.1–4.4:1 ⚠️ |

Body text, muted text and the other chip colours pass in every theme. WCAG asks for at least 4.5:1 for normal text and 3:1 for large text and interface parts.

Other colour notes:

- In several themes (Classic, Modern, Ashswag, Mike), the green "correct" and red "wrong" colours are close in brightness (about 2:1). The icons still tell them apart, and the colour-blind option fixes it.
- In the Archive calendar, won, lost and in-progress days are told apart by colour only. The date picker has no text for a day's result.
- Body text uses a light font weight (300), which can be harder to read for people with low vision.

### Gameplay

- The core of the game is a blurred portrait that becomes clearer with each guess. This clue is visual only and has no equivalent for blind players. The attribute clues can still be used to work out the answer.
- Choosing a suggestion with the mouse, a tap or Enter submits the guess straight away. There is no confirm step and no undo, so a mis-tap or mis-key uses up one of the six guesses.
- Suggestions only match character names, not nicknames or aliases.

### Connection

QSMPDLE runs on Blazor Server, so the page needs a live connection. If it drops, a "Rejoining the server..." message appears and the game cannot be played until it reconnects or the page is reloaded.

## Feedback

If something gets in your way, please let us know. Open an issue on [GitHub](https://github.com/kpgocek/QSMPDLE/issues) or mention it on [Discord](https://discord.gg/PnpeujMZg). It helps to include your device, browser, and any assistive technology you use (for example a screen reader, magnifier or voice control).

## For contributors

When changing the interface, please check:

- The game can still be played from start to finish with the keyboard alone.
- Focus is visible on every interactive element.
- New theme colours keep `--on-accent` and `--on-wrong` text at 4.5:1 on their tiles, and colour is never the only way information is shown.
- New animations are covered by the `:root[data-motion="reduced"]` rule in `web/wwwroot/app.css`.
- Icon-only buttons have an `aria-label`, and images have useful `alt` text or `alt=""` when decorative.
