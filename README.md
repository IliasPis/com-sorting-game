# COM

**A browser game that teaches pupils how to separate organic waste, built with Unity and C#.** Pupils sort the waste of a home, choose the right place for the bins of a school and clean up a park. At the end they receive a report with advice, which they can save as a picture. I designed and developed the game in eight languages for Innovation Hive, as part of the European project Circular Organic Management.

<p align="center">
  <picture>
    <source media="(prefers-reduced-motion: reduce)" srcset="docs/images/sorting-at-home.webp">
    <img src="docs/images/recording.webp" width="100%" alt="The sorting exercise in the kitchen: ten objects are dragged one after the other to the bins for garbage, recycling and compost, and the score appears at the end">
  </picture>
</p>
<p align="center"><sub>The sorting exercise of the first stage</sub></p>

**[Play the game on com-euproject.eu](https://com-euproject.eu/COM%20game/index.html)** (no account required)

[My contribution](#my-programming-contribution) · [Architecture](#architecture) · [Code sample in C#](#code-sample)

<table>
  <tr><th align="left" scope="row">Role</th><td>Game Developer, for Innovation Hive</td></tr>
  <tr><th align="left" scope="row">Built with</th><td>Unity 2022.3, C#, JavaScript, WebGL</td></tr>
  <tr><th align="left" scope="row">Languages</th><td>Eight</td></tr>
  <tr><th align="left" scope="row">Status</th><td>Completed, available on the platform of the project, with a guide for schools</td></tr>
</table>

> [!NOTE]
> This repository is a case study with a separate [code sample in C#](code-sample). The source code of the game is not included, because the game was developed for Innovation Hive and the Unity project contains commercial packs that may not be passed on. The code in `code-sample` was written for this repository, is not part of the game and contains no code from it.

## The game

| Stage | Task | Form of the exercise |
|---|---|---|
| Home | Sort ten objects from the kitchen into garbage, recycling and compost | Objects into bins |
| School | Complete sentences about recycling and decide which bin belongs in the cafeteria, the garden, the hallway or the playground | Words into sentences, bins into places |
| Park | Collect ten pieces of litter and sort them | Objects into bins |

Each stage opens when the previous one has been completed, and one timer runs through the whole game.

At home the pupil chooses the right bin for each object. At school the task is reversed: the bins are given, and the pupil decides where each one belongs. The first exercise practises the sorting rules, while the second asks for a decision about the whole school.

<p align="center">
  <img src="docs/images/sentence-at-school.webp" width="49%" alt="Exercise in the classroom: three words to drag into a sentence about recycled aluminium">
  <img src="docs/images/sorting-in-the-park.webp" width="49%" alt="Ten pieces of litter in a park, to be dragged to the right bin">
</p>

## My programming contribution

| Part of the game | What I developed | Technical implementation |
|---|---|---|
| Stages | The three stages: home, school and park | Each stage opens when the previous one has been completed, and one timer runs through the whole game |
| Exercises | Drag and drop with objects, places and words | The drag events of the Unity interface system. An object that is dropped outside every target returns to its place |
| Evaluation | A score for each stage, and advice based on it | Each score is compared with a threshold, which selects one of two texts |
| Report | The report, which the pupil can download as a picture | A coroutine waits for the end of the frame, reads the screen and creates a PNG picture. A JavaScript function of the web page receives it as Base64 and starts the download |
| Languages and browser | The game in eight languages and the version for the browser | Localised texts and a WebGL build |

The educational content belongs to the partners of COM. Most of the interface graphics come from commercial packs.

## Architecture

```mermaid
flowchart LR
    home["Home"] --> school["School"] --> park["Park"] --> report["Report with the<br>name of the pupil"] --> picture["Picture on the<br>computer"]
    home -. score .-> advice["Advice for<br>each stage"]
    school -. score .-> advice
    park -. score .-> advice
    advice --> report
```

Each stage keeps its own score. At the end the game compares each score with a threshold and selects one of two pieces of advice for that stage. A pupil who did well at home may therefore still receive advice about the school.

## One exercise in three forms

Objects into bins, bins into places and words into sentences are three forms of the same drag-and-drop exercise, with the same rules:

- An object that is dropped outside every target returns to its place.
- A target answers with a sound and a highlight when it receives an object.
- The result appears only after the last object has been placed. The pupil then sees the score and can try again or continue.

## Saving the report without an account

```mermaid
sequenceDiagram
    actor Pupil
    participant G as Game (C#35;)
    participant J as Web page (JavaScript)
    participant B as Browser
    Pupil->>G: Save the report
    G->>G: Wait until the frame is complete
    G->>G: Read the screen, create a PNG picture
    G->>J: Pass on the picture as text (Base64)
    J->>B: Start the download
    B-->>Pupil: The report as a file
```

A WebGL game runs inside a web page and cannot write files directly to the computer. I solved this by connecting C# with JavaScript. The game waits until the current frame is complete, reads its own screen and converts it to a picture. It then calls a JavaScript function of the page, and the browser downloads the picture like any other file. While a picture is being created, a second click has no effect.

**No account and no server are required**, which is important when the players are children.

The option to play again deletes the name and all the other saved data and reloads the game. The next pupil at the same computer starts without the data of the previous one.

<p align="center">
  <img src="docs/images/places-at-school.webp" width="49%" alt="Short lesson that links three waste bins with the cafeteria, the playground, the garden and the hallway">
  <img src="docs/images/stages.webp" width="49%" alt="Stage selection: Home is open, School and Park are still locked">
</p>

## Code sample

[![Code sample](https://github.com/IliasPis/com-sorting-game/actions/workflows/code-sample.yml/badge.svg)](https://github.com/IliasPis/com-sorting-game/actions/workflows/code-sample.yml)

The folder [`code-sample`](code-sample) contains a small C# library in which **one class covers all three forms of the exercise**, and a JavaScript function that saves a picture from the browser. It has 35 tests in C# and 2 in JavaScript.

| Topic | Code | Tests |
|---|---|---|
| A generic exercise with a rule from outside | [`Exercise`](code-sample/src/ExerciseEngine/Exercises/Exercise.cs) | [`ExerciseTests`](code-sample/tests/ExerciseEngine.Tests/ExerciseTests.cs) |
| A sentence with gaps, written as plain text | [`GapText`](code-sample/src/ExerciseEngine/Forms/GapText.cs) | [`FormsTests`](code-sample/tests/ExerciseEngine.Tests/FormsTests.cs) |
| A safe file name from whatever the player types | [`SafeFileName`](code-sample/src/ExerciseEngine/Saving/SafeFileName.cs) | [`SafeFileNameTests`](code-sample/tests/ExerciseEngine.Tests/SafeFileNameTests.cs) |
| A picture that is saved once, also after an error | [`ReportSaver`](code-sample/src/ExerciseEngine/Saving/ReportSaver.cs) | [`ReportSaverTests`](code-sample/tests/ExerciseEngine.Tests/ReportSaverTests.cs) |
| The download in the browser | [`download.js`](code-sample/web/download.js) | [`download.test.js`](code-sample/web/download.test.js) |

```bash
cd code-sample
dotnet test
dotnet run --project demo
```

The [documentation of the sample](code-sample/README.md) explains the structure, the decisions and the limits.

## Credits and funding

- **Development of the game:** [Innovation Hive](https://innovationhive.eu/innohive-projects/com/), as a partner in COM
- **Educational content:** the partners of COM, which are the University of the Basque Country (Spain), Innovation Hive and InCommon (Greece), MIITR (Slovenia), Exeo Lab (Italy), Innomate (Türkiye) and GAL Napoca Porolissum (Romania)
- **Interface graphics:** GUI Pro by Layer Lab
- **Localisation tool:** I2 Localization by Inter Illusion

COM: Circular Organic Management, October 2022 to September 2024, co-funded by the European Union (Erasmus+ 2022-1-ES01-KA220-SCH-000086157).

Funded by the European Union. Views and opinions expressed are however those of the author(s) only and do not necessarily reflect those of the European Union or the European Education and Culture Executive Agency (EACEA). Neither the European Union nor EACEA can be held responsible for them.

Text © 2026 Ilias Pisanos. The game, its content, its graphics and the logos belong to their respective owners. The code sample has [its own licence](code-sample/LICENSE).
