---
chapter: 1
lesson: 1
---

# Why computers matter

## A real-world example {: data-t="261" }

### One tap on “Order”... and about one second later:

{{picture 01-005-0 | Six steps. 1: your phone reads your tap. 2: your phone packages up the order. 3: the internet carries it to another computer. 4: that computer checks the menu and charges your card. 5: the restaurant gets the order on its screen. 6: your phone shows “Order confirmed”. Every step is a computer following instructions that a person wrote.}}

Let’s start with something you have probably done. You open a food delivery app on your phone, choose a meal, and tap the button that says Order. It feels like one simple tap. But in the next second or so, a surprising amount of work happens. First, your phone notices your finger and works out which button you pressed. Then it packages up your order: what you chose, where you live, and how you want to pay.

It sends that package across the internet, to a computer that belongs to the delivery company. That computer might be in a building hundreds of miles away. That distant computer checks that the restaurant is open, checks the prices, and charges your card. It tells the restaurant, so the order appears on a screen in their kitchen. And finally, it sends a message back to your phone, which shows you: order confirmed. Every single one of those steps is a computer following instructions that a person wrote. By the end of this course, you will be able to write instructions like these yourself. In fact, you will build an application that works in a very similar way.

## What is a computer? {: data-t="345" }

> **A computer is a machine that follows instructions to work with information.**
>
> It takes information in, works on it, and gives a result. It can also keep information for later.

So, what exactly is a computer? You might think of a laptop or a desktop machine on a desk. But let’s find a definition that covers every kind of computer. Here is the simplest honest answer. A computer is a machine that follows instructions to work with information. It takes information in. It works on that information by following instructions. It gives you a result. And it can keep information for later. Those four ideas are the heart of every computer that has ever been built.

### Computers are everywhere

| Computer | What it does |
| --- | --- |
| Laptop or desktop | writing, browsing, programming |
| Smartphone | a powerful computer in your pocket |
| Smartwatch | counts steps, shows messages |
| Car | dozens of small computers control the engine and the brakes |
| Washing machine | follows a program for each wash cycle |
| Server | a computer that serves websites to others |

With that definition in mind, look around. Computers are everywhere. Laptops and desktop computers are the obvious ones. Your smartphone is a computer too. In fact, a modern phone is more powerful than the computers that guided astronauts to the Moon. A smartwatch is a computer. It takes in information from its sensors, like your heartbeat and your movement, and shows you a result. A modern car contains dozens of small computers. They control the engine, the brakes, and the screen on the dashboard. Even a washing machine has a small computer inside, following a program for each wash cycle. That is why the cycles are literally called programs.

And then there are servers. A server is a computer whose job is to serve information to other computers. When you visit a website, a server somewhere sends it to you. Servers will be very important in this course, because web applications run on them.

### Input > Process > Output

{{picture 01-008-0 | Input leads to process, and process leads to output. Input: information goes in. Process: instructions work on it. Output: a result comes out. Storage is connected to process, in both directions, and keeps information for later. For example: keyboard, mouse or touch, then the processor, then the screen, speaker or printer.}}

Computer scientists describe this with a simple pattern called input, process, output. Input is information going into the computer. Pressing a key, clicking a mouse, touching a screen, or speaking into a microphone are all input. Process means the computer works on that information by following instructions. Output is the result coming back out: text on a screen, sound from a speaker, or a page from a printer. And storage is where the computer keeps information so it is still there later, like your photos and documents. Let’s watch one piece of information travel through.

You type two plus two. The computer works it out. And the screen shows four. Once you notice this pattern, you will see it in every program you ever write. Your programs will take input, process it, and produce output.

### Input, process, output in everyday life

| Situation | Input | Process | Output |
| --- | --- | --- | --- |
| Calculator | you press 7 × 6 | multiplies the numbers | shows 42 |
| Cash machine | card, PIN, amount | checks the PIN and the balance | cash and a receipt |
| Music app | you tap a song | finds and decodes the file | music from the speaker |
| Online shop | you click Buy | checks the stock, takes the payment | an “Order confirmed” page |

Here are a few everyday examples, so the pattern really sinks in. A calculator. The input is the buttons you press, seven times six. The process is the multiplication. The output is 42 on the display. A cash machine at the bank. The input is your card, your PIN number, and the amount you want. The process is checking your PIN and your balance. The output is cash and a receipt. A music app. The input is you tapping a song.

The process is finding the music file and turning it into sound. The output is music from your speaker. And an online shop. The input is clicking Buy. The process is checking the stock and taking the payment. The output is a page that says your order is confirmed. Notice that this last one is a web application, exactly the kind of thing you will learn to build.

## An analogy {: data-t="593" }

### Analogy: a cook in a kitchen

| In the kitchen | In the computer |
| --- | --- |
| Ingredients | input |
| Recipe | instructions (software) |
| The cook | processor (CPU) |
| Pantry | storage |
| Finished dish | output |

Computers are fast, not clever: they do exactly what the instructions say.

If that still feels abstract, think of a cook in a kitchen. The ingredients are the input. The recipe is the list of instructions. The cook, who follows the recipe step by step, is the processor. You will often hear the processor called the CPU, which stands for central processing unit. The pantry, where things are kept for later, is storage. And the finished dish is the output. Notice one very important thing. This cook does exactly what the recipe says. Nothing more, nothing less.

If the recipe says add salt, but forgets to say how much, the cook does not guess sensibly. Computers are the same. They are incredibly fast, but they are not clever. They only do what the instructions tell them, and that is why programmers must be so precise.

{{ask ch1-parts}}

## Hardware {: data-t="656" }

> **Hardware is the physical part of a computer: the parts you could touch.**
>
> If you could drop it on your foot, it’s hardware.

Now we can look at two words you will hear constantly: hardware and software. Let’s start with hardware. Hardware is the physical part of a computer. The parts you could actually touch. A silly but useful way to remember it: if you could drop it on your foot, it’s hardware.

### The main parts of a computer

| Part | What it does |
| --- | --- |
| Processor (CPU) | the “brain” that follows instructions |
| Memory (RAM) | a fast, short-term workspace; cleared when the power goes off |
| Storage (disk) | slower and long-term; keeps files when the power is off |
| Input devices | keyboard, mouse, touchscreen, microphone, camera |
| Output devices | screen, speakers, printer |
| Motherboard | the board that connects all the parts together |

Every computer, from a phone to a giant server, has the same main parts. Let’s meet them one at a time. The processor, or CPU. This is the part that actually follows instructions. People often call it the brain of the computer. It is a small chip, but it can carry out billions of simple instructions every second. Memory, also called RAM. This is the computer’s short-term workspace. When you open a program, it is loaded into memory so the processor can reach it quickly. Memory is very fast, but it is temporary.

When the power goes off, everything in memory is cleared. Storage, sometimes called the disk or the drive. This is long-term. Your files, photos, and installed programs live here, and they stay there even when the computer is switched off. Storage is much bigger than memory, but slower. Input devices let information come in: the keyboard, the mouse, a touchscreen, a microphone, a camera. Output devices let results come out: the screen, the speakers, a printer.

And the motherboard is the large circuit board that connects all of these parts together, so they can pass information to each other.

### Memory vs storage: a desk and a filing cabinet

| What to compare | Memory (RAM) | Storage (disk) |
| --- | --- | --- |
| It is like | the top of your desk | a filing cabinet |
| Speed | very fast to reach | slower to reach |
| Size | small | large |
| It holds | what you are working on now | everything you have saved |
| Power off | cleared | your files stay |

Forgot to save, and the power went out? Your work was only in memory.

Beginners often mix up memory and storage, so here is an analogy that makes the difference clear. Memory is like the top of your desk. It is right in front of you, so it is very quick to grab things. But it is small, so you only keep what you are working on right now. And at the end of the day, the desk is cleared. Storage is like a filing cabinet in the corner. It is slower to walk over and find something, but it holds a lot, and things stay there until you remove them.

This explains a very common experience. If you were typing a document, forgot to save, and the power went out, your work is gone. That is because it was only in memory, on the desk, and had not yet been filed away into storage. Saving a file means copying it from memory into storage.

Memory or storage? Decide for each one.

{{ask ch1-memory}}

## Software {: data-t="832" }

### Hardware and software

| Hardware: the physical parts | Software: the instructions |
| --- | --- |
| You can touch it | You can’t touch it |
| Keyboard and screen | Web browser |
| Memory chips | Music app |
| Processor (CPU) | Operating system |
| Storage drive | Games |

A piano is hardware. The sheet music is software.

Now, software. If hardware is the part you can touch, software is the part you can’t. Software is a set of instructions that tells the hardware what to do. Your web browser, your music app, your games, and the operating system itself are all software. You can install software, update it, and delete it, but you can never pick it up. Here is a helpful way to remember it. A piano is hardware. The sheet music is software.

The same piano can play thousands of different songs, just by changing the sheet music. In the same way, the same computer can be a calculator one minute and a video player the next, just by running different software.

### Two big families of software

| Family | What it does | Examples |
| --- | --- | --- |
| System software | runs the computer itself | the operating system: Windows, macOS, Linux, Android, iOS |
| Application software | helps you do a task | a browser, a word processor, a game, a banking app |

In this course, you will write application software.

Software comes in two big families. System software runs the computer itself. The most important example is the operating system, like Windows, mac OS, Linux, Android, or iOS. We will look at operating systems closely in a few minutes. Application software, often just called apps, helps you do a particular task. A web browser, a word processor, a game, and a banking app are all applications. In this course, you will be writing application software. Specifically, web applications: programs that people use through a web browser.
