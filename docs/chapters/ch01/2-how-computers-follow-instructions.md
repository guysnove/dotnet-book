---
chapter: 1
lesson: 2
---

# How computers follow instructions

### Inside the machine: everything is a number

> **Deep down, a computer only understands two states: on and off.**
>
> We write these as 1 and 0. Each one is called a bit.

Now for one of the most fascinating ideas in computing. How does a machine made of metal and electricity actually follow instructions? Deep down, inside the processor and memory, there are billions of tiny electronic switches. Each switch can only be in one of two states: on, or off. We write these two states as one and zero. A single one or zero is called a bit, which is short for binary digit. Binary just means having two possible values. Everything a computer does, every photo, every song, every web page, is ultimately stored as long patterns of these ones and zeros.

### Bits, bytes and bigger

| Unit | Size | Roughly enough for… |
| --- | --- | --- |
| Bit | a single 1 or 0 | one yes-or-no answer |
| Byte | 8 bits | one letter, like “A” |
| Kilobyte (KB) | about 1 thousand bytes | a short paragraph of text |
| Megabyte (MB) | about 1 million bytes | a photo from a phone |
| Gigabyte (GB) | about 1 billion bytes | an hour of high-quality video |
| Terabyte (TB) | about 1 trillion bytes | hundreds of thousands of photos |

Bits are tiny, so we group them. You will see these units constantly, for example when you buy a phone or download a file. A bit is a single one or zero. Enough for one yes or no answer. A byte is a group of eight bits. One byte is enough to store a single letter, like a capital A. A kilobyte is about a thousand bytes. That’s roughly a short paragraph of text. A megabyte is about a million bytes, roughly the size of a photo taken on a phone.

A gigabyte is about a billion bytes. An hour of high quality video might be around that size. And a terabyte is about a trillion bytes. Many laptops today have storage measured in terabytes or hundreds of gigabytes, and memory measured in gigabytes.

### Even letters are stored as numbers

| Letter | Number | Bits stored in memory |
| --- | --- | --- |
| A | 65 | `01000001` |
| H | 72 | `01001000` |
| i | 105 | `01101001` |

Everyone agrees on the same list of codes, so a letter typed on one computer shows correctly on another.

But wait. If a computer can only store ones and zeros, how does it store a letter? The answer is that every letter is given a number, and the number is stored in binary. A capital A is number 65 which in bits is 01000001. A capital H is 72. And a lower case i is 105. So the word Hi is really just the numbers 72 and 105 stored as bits. The whole world agrees on the same list of codes. That is why a message typed on a phone in one country appears correctly on a laptop in another.

### Let’s ask a computer to prove it

{{code 01/LettersAreNumbers/Program.cs 1-8}}

{{output 01/LettersAreNumbers}}

You don’t have to take my word for it. Here is a small program, written in C#, that asks the computer to reveal the number behind each letter of the word Hi. You are not expected to understand the code yet. We will learn every piece of it in Part Two of the course. For now, just follow the idea. Line 1 starts with two slashes. That is a comment, a note for humans that the computer ignores.

Line 2 stores the word Hi. Line 3 says: for each letter in that word, do the steps inside the curly brackets. Inside, the program gets the letter’s number, turns that number into eight bits, and prints all three on the screen. And here is what happened when I ran this program with .NET 10. 72 and 105 exactly the numbers in our table. The computer really does store letters as numbers.

### The fetch-decode-execute cycle

{{picture 01-020-0 | Memory holds the instructions. The processor repeats four steps. 1, fetch: get the next instruction. 2, decode: work out what it means. 3, execute: do it. 4, next: move to the next instruction, and start again. A modern processor repeats this cycle billions of times every second.}}

So how does the processor actually follow a program? It repeats a simple cycle, over and over. It is called the fetch, decode, execute cycle. First, the program’s instructions are sitting in memory, each one stored as a number, one after another, like the lines of a recipe. Step one: fetch. The processor fetches the next instruction from memory. Step two: decode. The processor works out what that instruction means. For example, add two numbers, or compare two values, or store this result. Step three: execute.

The processor carries the instruction out. Step four: it moves on to the next instruction, and the whole cycle repeats. Watch one instruction travel through the cycle. Fetch it, decode it as add, execute it, and move to the next. This seems slow when we describe it, but a modern processor repeats this cycle billions of times every second. Processor speed is measured in gigahertz. Three gigahertz means about 3 billion ticks of the processor’s clock every second. That raw speed is what makes computers feel magical, even though each individual step is very simple.

### From human words to machine code

{{picture 01-021-0 | Source code, written by a person, for example in C#, goes to a translator, the compiler and runtime. The result is machine code: numbers that the processor runs.}}

Now, nobody wants to write programs as long lists of ones and zeros. Early programmers did, and it was slow and very easy to make mistakes. So we invented programming languages. A programming language lets a person write instructions using words and symbols that humans can read, like `Console.WriteLine`. Instructions written this way are called source code. C#, which you will learn in this course, is one of these languages. Then a special program called a translator turns the source code into instructions the processor understands.

For C#, this job is done by a compiler together with the .NET runtime. Don’t worry about these names yet. We will explore them properly in Chapter 5. The result is machine code: the numbers that the processor fetches, decodes, and executes. So here is the big picture. Programmers write in languages humans can read. Tools translate those words into numbers the machine can run. That is what makes programming possible.

{{ask ch1-machine}}

{{sim bits}}

## Operating systems {: data-t="1330" }

### The operating system

> **The operating system is the manager of the whole computer.**
>
> It controls the hardware and lets every other program run.

We’ve mentioned the operating system a few times. Let’s now look at it properly, because every program you write will depend on it. The operating system is the manager of the whole computer. It is the first big program that starts when you switch the computer on, and it keeps running until you switch it off. Its job is to control the hardware, and to let every other program run safely and fairly.

### Layers: who talks to whom

{{picture 01-023-0 | Four layers, from top to bottom. You: click, type, tap. Applications: browser, music app, your future programs. Operating system: Windows, macOS, Linux, Android, iOS. Hardware: processor, memory, storage, screen.}}

A good way to picture the operating system is as a set of layers, stacked on top of each other. At the top, there is you. You click, type, and tap. You interact with applications, like a browser or a music app. Later, the programs you write will live on this layer too. Applications don’t talk to the hardware directly. Instead, they ask the operating system. For example, a word processor says to the operating system: please save this file. Or a game says: please draw this picture on the screen.

And the operating system talks to the hardware, the processor, memory, storage, and screen, to make it happen. This layering is a huge help to programmers. Because the operating system handles the hardware, you don’t need to know how a particular brand of disk drive works in order to save a file. You just ask the operating system, and it takes care of the details.

### What the operating system does for us

- **Runs programs:** starts and stops apps, and shares the processor between them.
- **Manages memory:** gives each program its own space, so they don’t overwrite each other.
- **Manages files:** keeps files and folders organised in storage.
- **Talks to devices:** keyboard, screen, printer, Wi-Fi, speakers.
- **Keeps things secure:** user accounts, passwords and permissions.
- **Gives you an interface:** desktop, windows, icons, and the terminal.

Here are the main jobs an operating system does for us. It runs programs. It starts and stops applications, and it shares the processor between them. When you have music playing while you browse the web, the operating system is switching the processor between those programs so quickly that they seem to run at the same time. It manages memory, giving each program its own space so programs don’t accidentally overwrite each other’s information. It manages files, keeping everything in storage organised into files and folders. We will look at those next.

It talks to devices, like the keyboard, the screen, the printer, the speakers, and the Wi-Fi. It keeps things secure, with user accounts, passwords, and permissions that control who is allowed to do what. Security will be a big topic later in this course. And it gives you an interface, a way to interact with the computer. That could be the familiar desktop with windows and icons, or the text-based terminal that programmers love. You’ll start using the terminal in Chapter 4.

### Operating systems you may already know

| Operating system | Made by | Where you find it |
| --- | --- | --- |
| Windows | Microsoft | most desktop and laptop PCs |
| macOS | Apple | Mac computers |
| Linux | a free and open-source community | most web servers, and many developers’ laptops |
| Android | Google (based on Linux) | most smartphones in the world |
| iOS | Apple | iPhones |

Good news: .NET, the platform we’ll use, runs on Windows, macOS and Linux.

You have almost certainly used at least one of these operating systems. Windows, made by Microsoft, runs on most desktop and laptop PCs. mac OS, made by Apple, runs on Mac computers. Linux is free and open source, built by a worldwide community. You might not have seen it on a laptop, but it runs most of the web servers on the internet. So when you visit a website, there’s a good chance a Linux computer is answering you.

Android, from Google, runs on most of the world’s smartphones. Fun fact: it is built on top of Linux. And iOS, from Apple, runs on iPhones. Here’s the good news for you. `.NET`, the platform we will use to build our applications, works on Windows, mac OS, and Linux. So whatever computer you have, you can follow this course.

## Software meets hardware {: data-t="1586" }

### What happens when you open an app?

{{picture 01-026-0 | Six steps. 1: you double-click the app’s icon. 2: the operating system finds the program in storage. 3: the app’s files are read from storage. 4: the instructions are copied into memory. 5: the processor fetches, decodes and executes them. 6: the app’s window appears on the screen.}}

Let’s put all of this together and watch software and hardware working as a team. What actually happens when you open an app, say, a music player? One. You double-click the app’s icon. The mouse is an input device, and the operating system notices the click. Two. The operating system looks up where that program is kept in storage. Three. It reads the program’s files from storage. Remember, storage is the slower filing cabinet, which is why big apps sometimes take a few seconds to open. Four.

It copies the program’s instructions into memory, onto the fast desk, so the processor can reach them quickly. Five. The processor starts the fetch, decode, execute cycle on those instructions. The app is now running. And six. The app asks the operating system to draw its window, and the window appears on your screen, an output device. Notice that the app never touched the hardware directly. Software tells the hardware what to do, and the operating system acts as the go-between. Every program you write will work this way.

### What happens when you press a key?

{{picture 01-027-0 | Four steps. The keyboard sends a signal: key H. The operating system passes it to the active app. The application adds H to the document in memory. The screen shows the letter H.}}

Here’s an even smaller example. You’re typing a document and you press the letter H. What happens? The keyboard sends an electrical signal that means: the H key was pressed. The operating system receives that signal, and passes it to whichever application is active, the one whose window you are typing in. The application adds the letter H to the document. And remember what H really is: the number 72, stored as bits in memory.

Then the screen is updated to show the letter. All of this happens in a tiny fraction of a second, so fast that it feels instant. Input, process, output, once again.

### Try it: see what your computer is running

| On | Open | What you’ll see |
| --- | --- | --- |
| Windows | Ctrl + Shift + Esc opens Task Manager | apps, and how much CPU and memory each one uses |
| macOS | Spotlight (Cmd + Space), then Activity Monitor | the same: CPU and memory for every process |
| Linux | System Monitor (or the `top` command) | running processes, and what they use |

A running program is called a process. Open a few apps and watch memory use go up.

You can see all of this happening on your own computer. Every operating system has a tool that shows the programs currently running, and how much processor time and memory each one is using. On Windows, press Control, Shift, and Escape together to open Task Manager. On a Mac, press Command and Space to open Spotlight, type Activity Monitor, and press return. On Linux, open the System Monitor app, or type the command top in the terminal.

A running program is called a process. Try opening a few apps, a browser with several tabs perhaps, and watch the memory use go up. Then close them, and watch it go down. You’re watching the operating system hand out the desk space we talked about.
