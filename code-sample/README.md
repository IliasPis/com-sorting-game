# Code sample: one exercise in three forms

A small C# library for drag-and-drop exercises, with its tests and a demo. One class sorts objects into groups, assigns groups to places and puts words into sentences. A second part saves the result as a picture on the computer of the player, through a JavaScript function of the web page.

> [!NOTE]
> This code was written for this repository in December 2026. It is not part of COM and contains no code from the game. It is a general solution for problems that the game also has: several exercises with the same rules, and a report that is saved from the browser.

## What it shows

| Topic | Code | Tests |
|---|---|---|
| A generic exercise with a rule and with places for a limited number of items | [`Exercise`](src/ExerciseEngine/Exercises/Exercise.cs) | [`ExerciseTests`](tests/ExerciseEngine.Tests/ExerciseTests.cs) |
| The three forms, and a sentence with gaps written as `A [violin] has four [strings]` | [`GapText`](src/ExerciseEngine/Forms/GapText.cs) | [`FormsTests`](tests/ExerciseEngine.Tests/FormsTests.cs) |
| A safe file name from whatever the player types | [`SafeFileName`](src/ExerciseEngine/Saving/SafeFileName.cs) | [`SafeFileNameTests`](tests/ExerciseEngine.Tests/SafeFileNameTests.cs) |
| Saving a picture once, also after impatient clicks and after an error | [`ReportSaver`](src/ExerciseEngine/Saving/ReportSaver.cs) | [`ReportSaverTests`](tests/ExerciseEngine.Tests/ReportSaverTests.cs) |
| The download in the browser, in JavaScript | [`download.js`](web/download.js) | [`download.test.js`](web/download.test.js) |

## How it works

```mermaid
flowchart LR
    subgraph forms["Three forms"]
        direction TB
        groups["Objects<br>into groups"]
        places["Groups<br>into places"]
        words["Words<br>into sentences"]
    end
    forms --> exercise["Exercise<br>items, places, rule"] --> result["Result<br>and advice"] --> saver["ReportSaver<br>picture as Base64"] --> page["download.js<br>file for the player"]
```

1. **The rule comes from outside.** `Exercise<TItem, TPlace>` does not know what an item is. It receives a function that decides whether an item belongs to a place.
2. **A place can be limited.** A bin accepts any number of objects, a gap only one word. If a place is full, the item returns to where it was.
3. **The result comes last.** `Result` stays empty until the last item has been placed, so the player cannot find the solution by trying every place. It then contains every single placement, so the game can show the mistakes.
4. **An impossible exercise cannot be created.** The constructor refuses equal items, and places without enough room for all the items.

## Decisions

- **Allowed characters instead of forbidden ones.** A name like `../../secret` or `CON` must not become a file name. A list of forbidden characters is never complete, so the function keeps only letters and digits, of every alphabet, and replaces the rest.
- **Text between C# and JavaScript.** Base64 makes the picture one third larger. In return, no memory addresses are shared between the two languages, and the function in the web page stays simple.
- **The button works again after an error.** The lock is released in a `finally` block. Without it, a single failed picture would block the button until the game is loaded again.

## Run it

```bash
cd code-sample
dotnet test
dotnet run --project demo
cd web && npm test
```

You need the .NET SDK, version 10 or newer, and Node.js 22 or newer for the JavaScript test. Neither part has any dependencies. The library targets .NET Standard 2.1 and C# 9, which are the versions that Unity 2022.3 supports.

<details>
<summary>Output of the demo</summary>

```text
1. Objects into groups: every instrument belongs to a family
   violin     to strings     Placed
   harp       to wind        Placed
   flute      to wind        Placed
   trumpet    to wind        Placed
   drum       to percussion  Placed
   4 of 5 right. Mistakes: harp. Well done.

2. Groups into places: every row of the orchestra has room for one family
   strings    to 1           Placed
   wind       to 1           TargetIsFull
   wind       to 2           Placed
   percussion to 3           Placed
   3 of 3 right. Mistakes: none. Well done.

3. Words into a sentence
   The ____ has four ____ and is played with a ____.
   violin     to 0           Placed
   bow        to 1           Placed
   strings    to 2           Placed
   1 of 3 right. Mistakes: strings, bow. Listen to the instruments again.

4. What a player types, and the name of the file
   "Μαρία / 4β"     Μαρία-4β.png
   "../../secret"   secret.png
   "🎻 Ada"         Ada.png
   "CON"            report.png
   ""               report.png
```

</details>
