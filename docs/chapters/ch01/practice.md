---
chapter: 1
---

# Practice for chapter 1

Try each exercise in your own editor first. The answers are at the end of the page, and every one opens only when you select it.
{ .lead }

Try each exercise **before** you look at `solutions.md`. Getting something wrong and then understanding why is how you learn.

## Guided exercises (done together in the lessons)

### Exercise 1 — Hardware or software?
For each item, write **hardware** or **software**, and one sentence explaining why.

1. Keyboard
2. Web browser
3. Memory (RAM)
4. Windows
5. A game you downloaded

### Exercise 2 — Input, process, output at a cash machine
You withdraw $40 from a cash machine. Write down:
- the **input**
- the **process**
- the **output**
- **Bonus:** what gets **stored**, and why does it matter that it is stored rather than only kept in memory?

### Exercise 3 — Match the file to its type
What kind of file is each one?
`holiday.jpg` · `Program.cs` · `index.html` · `lecture.mp4` · `styles.css`

## More practice (start easy, get harder)

### Exercise 4 — Spot the input, process and output
For each situation, name the input, process and output:
1. A microwave heating food for 90 seconds.
2. A phone unlocking with your fingerprint.
3. A self-checkout machine at a supermarket.

### Exercise 5 — Memory or storage?
Which one is being described: **memory (RAM)** or **storage (disk)**?
1. Keeps your photos when the computer is switched off.
2. Holds the program you are using right now.
3. Is usually much larger.
4. Is cleared when the power goes off.
5. Is where a file goes when you click Save.

### Exercise 6 — Read a path
Look at this Windows path: `C:\Users\Ana\my-course\notes\chapter1.txt`
1. What is the file's name?
2. What is its extension, and what kind of file is it?
3. Which folder is the file directly inside?
4. List every folder you go through, from the top, to reach it.
5. Write what a similar path might look like on macOS.

## Independent practice (on your own)

### Practice A — Precise instructions
Write **8–12 precise steps** for brushing your teeth, written for a robot that has never seen a toothbrush. Then:
1. Give your steps to a friend or family member and ask them to find anything vague, missing, or in the wrong order.
2. Rewrite the steps to fix every problem they found.
3. Write one sentence about what this taught you about programming.

### Practice B — Explore your own computer
Find and write down:
1. Your operating system and its version.
   - *Windows:* Settings → System → About.
   - *macOS:* Apple menu → About This Mac.
   - *Linux:* Settings → About (or run `cat /etc/os-release` in a terminal).
2. How much **memory (RAM)** your computer has.
3. How much **storage** it has, and how much is free.
4. Turn on **file extensions**:
   - *Windows 11:* File Explorer → View → Show → File name extensions.
   - *macOS:* Finder → Settings → Advanced → Show all filename extensions.
5. Open Task Manager (Windows: Ctrl + Shift + Esc) or Activity Monitor (macOS). Which process is using the most memory?

### Practice C — Set up your course folder
Using your normal file manager (no terminal needed yet):
1. Create a folder called `my-course` inside your Documents folder.
2. Inside it, create two folders: `notes` and `code`.
3. In `notes`, create a text file called `chapter1.txt` and write five things you learned in this chapter, in your own words.
4. Write down the **full path** to `chapter1.txt`.

You will keep using this folder for the rest of the course.

## Real-world case study
Think of an app you use often (a banking app, a food delivery app, a school portal, a hospital booking site). Write a short paragraph that identifies:
- what the **frontend** shows you,
- what the **backend** probably does when you press the main button,
- what information the **database** probably stores,
- and one thing that would go wrong if the instructions were not precise.

## Answers



<details class="answer" markdown="1"><summary>Exercise 1 — Hardware or software?</summary>

| Item | Answer | Why |
|---|---|---|
| Keyboard | Hardware | A physical device you can touch |
| Web browser | Software | Instructions you can install, update or delete |
| Memory (RAM) | Hardware | Physical chips inside the computer |
| Windows | Software | The operating system: instructions that manage the computer |
| A downloaded game | Software | Only information arrived; nothing physical |

**Reasoning tip:** ask "could I drop it on my foot?" If yes, it is hardware.



</details>

<details class="answer" markdown="1"><summary>Exercise 2 — Cash machine</summary>

- **Input:** your card, your PIN, the amount ($40).
- **Process:** check the PIN is correct, check the balance is high enough, subtract $40.
- **Output:** the cash, a receipt, the new balance on screen.
- **Stored:** your new balance, in the bank's database. If it were only in memory, a power cut could "undo" the withdrawal, and the bank's records would be wrong.



</details>

<details class="answer" markdown="1"><summary>Exercise 3 — File types</summary>

`holiday.jpg` → picture · `Program.cs` → C# source code · `index.html` → web page · `lecture.mp4` → lesson · `styles.css` → web page styling (colours, fonts, layout).



</details>

<details class="answer" markdown="1"><summary>Exercise 4 — Input, process, output</summary>

1. **Microwave:** input = time (90 s) and Start button; process = counts down and runs the heater; output = hot food and a beep.
2. **Fingerprint unlock:** input = your fingerprint from the sensor; process = compares it with the stored fingerprint; output = the phone unlocks (or shows "try again").
3. **Self-checkout:** input = scanned barcodes and payment card; process = looks up prices, adds the total, takes payment; output = receipt and "thank you" screen. (The sale is also *stored* in the shop's database.)



</details>

<details class="answer" markdown="1"><summary>Exercise 5 — Memory or storage?</summary>

1. Storage 2. Memory 3. Storage 4. Memory 5. Storage



</details>

<details class="answer" markdown="1"><summary>Exercise 6 — Read a path</summary>

1. `chapter1.txt` 2. `.txt`, a plain-text file 3. `notes`
4. `C:` drive → `Users` → `Ana` → `my-course` → `notes`
5. For example: `/Users/ana/my-course/notes/chapter1.txt`



</details>

<details class="answer" markdown="1"><summary>Practice A — Model answer (brushing teeth)</summary>

1. Pick up the toothbrush by its handle with your right hand.
2. Turn on the cold tap.
3. Hold the bristles under the water for 2 seconds.
4. Turn off the tap.
5. Pick up the toothpaste tube with your left hand and remove the cap.
6. Squeeze a pea-sized amount of toothpaste onto the bristles.
7. Put the cap back on the tube and put the tube down.
8. Put the bristles against your teeth and move the brush in small circles for 2 minutes, covering every tooth.
9. Spit the toothpaste into the sink.
10. Rinse the brush under the tap and put it back in its holder.

**Common gaps people find:** which hand, how much toothpaste, how long to brush, removing and replacing the cap, turning the tap off. Each gap is like a *bug* in a program. The lesson: computers need every detail, in the right order.



</details>

<details class="answer" markdown="1"><summary>Practice B and C</summary>

Answers depend on your computer. Check: you can name your OS and version, you can see `.txt` at the end of file names, and you can write the full path of `chapter1.txt`.



</details>

All the code of this chapter is in the [code folder on GitHub](https://github.com/guysnove/dotnet-book/tree/main/code/01).
