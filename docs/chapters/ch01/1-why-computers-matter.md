---
chapter: 1
lesson: 1
---

# Why computers matter

## A real-world example {: data-t="261" }

### One tap on “Order”... and about one second later:

{{picture 01-005-0 | One tap on “Order”... and about one second later:. 3. The internet 1. Your phone 2. Your phone carries it to another reads your tap packages up the order computer 6. Your phone 5. The restaurant 4. That computer checks the menu, charges shows 'Order confirmed' gets the order on its screen your card}}

Let’s start with something you have probably done. You open a food delivery app on your phone, choose a meal, and tap the button that says Order. It feels like one simple tap. But in the next second or so, a surprising amount of work happens. First, your phone notices your finger and works out which button you pressed. Then it packages up your order: what you chose, where you live, and how you want to pay.

It sends that package across the internet, to a computer that belongs to the delivery company. That computer might be in a building hundreds of miles away. That distant computer checks that the restaurant is open, checks the prices, and charges your card. It tells the restaurant, so the order appears on a screen in their kitchen. And finally, it sends a message back to your phone, which shows you: order confirmed. Every single one of those steps is a computer following instructions that a person wrote. By the end of this course, you will be able to write instructions like these yourself. In fact, you will build an application that works in a very similar way.

## What is a computer? {: data-t="345" }

{{picture 01-006-0 | What is a computer?. A computer is a machine that follows instructions to work with information. It takes information in, works on it, and gives a result. It can also keep information for later.}}

So, what exactly is a computer? You might think of a laptop or a desktop machine on a desk. But let’s find a definition that covers every kind of computer. Here is the simplest honest answer. A computer is a machine that follows instructions to work with information. It takes information in. It works on that information by following instructions. It gives you a result. And it can keep information for later. Those four ideas are the heart of every computer that has ever been built.

### Computers are everywhere

{{picture 01-007-0 | Computers are everywhere. Laptop & desktop Smartphone Smartwatch Writing, browsing, A powerful computer in Counts steps, shows programming your pocket messages Car Washing machine Server Dozens of small computers Follows a program for each A computer that serves control the engine and wash cycle websites to others brakes}}

With that definition in mind, look around. Computers are everywhere. Laptops and desktop computers are the obvious ones. Your smartphone is a computer too. In fact, a modern phone is more powerful than the computers that guided astronauts to the Moon. A smartwatch is a computer. It takes in information from its sensors, like your heartbeat and your movement, and shows you a result. A modern car contains dozens of small computers. They control the engine, the brakes, and the screen on the dashboard. Even a washing machine has a small computer inside, following a program for each wash cycle. That is why the cycles are literally called programs.

And then there are servers. A server is a computer whose job is to serve information to other computers. When you visit a website, a server somewhere sends it to you. Servers will be very important in this course, because web applications run on them.

### Input > Process > Output

{{picture 01-008-0 | Input > Process > Output. INPUT PROCESS OUTPUT Information goes in Instructions work on it A result comes out iT STORAGE Kept for later}}

Computer scientists describe this with a simple pattern called input, process, output. Input is information going into the computer. Pressing a key, clicking a mouse, touching a screen, or speaking into a microphone are all input. Process means the computer works on that information by following instructions. Output is the result coming back out: text on a screen, sound from a speaker, or a page from a printer. And storage is where the computer keeps information so it is still there later, like your photos and documents. Let’s watch one piece of information travel through.

You type two plus two. The computer works it out. And the screen shows four. Once you notice this pattern, you will see it in every program you ever write. Your programs will take input, process it, and produce output.

### Input, process, output in everyday life

{{picture 01-009-0 | Input, process, output in everyday life. Situation Input Process Output Calculator You press 7 x 6 Multiplies the numbers Shows 42 Cash machine Card, PIN, amount Checks PIN and balance Cash and a receipt Music from the Music app You tap a song Finds and decodes the file speaker 'Order confirmed' Online shop You click Buy Checks stock, takes payment page}}

Here are a few everyday examples, so the pattern really sinks in. A calculator. The input is the buttons you press, seven times six. The process is the multiplication. The output is 42 on the display. A cash machine at the bank. The input is your card, your PIN number, and the amount you want. The process is checking your PIN and your balance. The output is cash and a receipt. A music app. The input is you tapping a song.

The process is finding the music file and turning it into sound. The output is music from your speaker. And an online shop. The input is clicking Buy. The process is checking the stock and taking the payment. The output is a page that says your order is confirmed. Notice that this last one is a web application, exactly the kind of thing you will learn to build.

## An analogy {: data-t="593" }

### Analogy: a cook in a kitchen

{{picture 01-010-0 | Analogy: a cook in a kitchen. Ingredients Input Recipe Instructions (software) The cook Processor (CPU) Pantry Storage Finished dish Output Computers are fast, not cleve do exactly wh the instructions say}}

If that still feels abstract, think of a cook in a kitchen. The ingredients are the input. The recipe is the list of instructions. The cook, who follows the recipe step by step, is the processor. You will often hear the processor called the CPU, which stands for central processing unit. The pantry, where things are kept for later, is storage. And the finished dish is the output. Notice one very important thing. This cook does exactly what the recipe says. Nothing more, nothing less.

If the recipe says add salt, but forgets to say how much, the cook does not guess sensibly. Computers are the same. They are incredibly fast, but they are not clever. They only do what the instructions tell them, and that is why programmers must be so precise.

## Hardware {: data-t="656" }

{{picture 01-011-0 | Hardware. Hardware is the physical part of a computer: the parts you could touch. If you could drop it on your foot, it's hardware.}}

Now we can look at two words you will hear constantly: hardware and software. Let’s start with hardware. Hardware is the physical part of a computer. The parts you could actually touch. A silly but useful way to remember it: if you could drop it on your foot, it’s hardware.

### The main parts of a computer

{{picture 01-012-0 | The main parts of a computer. Processor (CPU) Memory (RAM) Storage (disk) The 'brain' that follows Fast, short-term workspace. cleared when Slower, long-term. Keeps instructions files when power is off. power goes off. Input devices Output devices Motherboard Keyboard, mouse, The board that connects all touchscreen, microphone, Screen, speakers, printer the parts together camera}}

Every computer, from a phone to a giant server, has the same main parts. Let’s meet them one at a time. The processor, or CPU. This is the part that actually follows instructions. People often call it the brain of the computer. It is a small chip, but it can carry out billions of simple instructions every second. Memory, also called RAM. This is the computer’s short-term workspace. When you open a program, it is loaded into memory so the processor can reach it quickly. Memory is very fast, but it is temporary.

When the power goes off, everything in memory is cleared. Storage, sometimes called the disk or the drive. This is long-term. Your files, photos, and installed programs live here, and they stay there even when the computer is switched off. Storage is much bigger than memory, but slower. Input devices let information come in: the keyboard, the mouse, a touchscreen, a microphone, a camera. Output devices let results come out: the screen, the speakers, a printer.

And the motherboard is the large circuit board that connects all of these parts together, so they can pass information to each other.

### Memory vs storage: a desk and a filing cabinet

{{picture 01-013-0 | Memory vs storage: a desk and a filing cabinet. Memory (RAM) Storage (disk) Like the top of your desk Like a filing cabinet e Very fast to reach e@ Slower to reach @ Small e Large e Holds what you're working on now e Holds everything you've saved @ cleared when the power goes off e Keeps files when power is off Forgot to save, and the power went out? Your work was only in me ry:}}

Beginners often mix up memory and storage, so here is an analogy that makes the difference clear. Memory is like the top of your desk. It is right in front of you, so it is very quick to grab things. But it is small, so you only keep what you are working on right now. And at the end of the day, the desk is cleared. Storage is like a filing cabinet in the corner. It is slower to walk over and find something, but it holds a lot, and things stay there until you remove them.

This explains a very common experience. If you were typing a document, forgot to save, and the power went out, your work is gone. That is because it was only in memory, on the desk, and had not yet been filed away into storage. Saving a file means copying it from memory into storage.

## Software {: data-t="832" }

### Hardware and software

{{picture 01-014-0 | Hardware and software. Hardware Software The physical parts you can touch Instructions. You can't touch it e@ Web browser e Keyboard and screen e Memory chips e Music app e@ Processor (CPU) @ Operating system e Storage drive e Games}}

Now, software. If hardware is the part you can touch, software is the part you can’t. Software is a set of instructions that tells the hardware what to do. Your web browser, your music app, your games, and the operating system itself are all software. You can install software, update it, and delete it, but you can never pick it up. Here is a helpful way to remember it. A piano is hardware. The sheet music is software.

The same piano can play thousands of different songs, just by changing the sheet music. In the same way, the same computer can be a calculator one minute and a video player the next, just by running different software.

### Two big families of software

{{picture 01-015-0 | Two big families of software. System software Application software Runs the computer itself. Example: the Helps you do a task. Examples: a browser, operating system (Windows, macOS, Linux, Android, iOS). a word processor, a game, a banking app.}}

Software comes in two big families. System software runs the computer itself. The most important example is the operating system, like Windows, mac OS, Linux, Android, or iOS. We will look at operating systems closely in a few minutes. Application software, often just called apps, helps you do a particular task. A web browser, a word processor, a game, and a banking app are all applications. In this course, you will be writing application software. Specifically, web applications: programs that people use through a web browser.
