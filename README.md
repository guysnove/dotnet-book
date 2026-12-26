# C# and ASP.NET Core: From Zero to a Real Web App

A free interactive book. Readers learn C# from the first line, run it on the page, and follow TaskFlow, a task list app, until it is a complete web application.

**Read it here: https://guysnove.github.io/dotnet-book/**

## What is inside

| Folder or file | What it holds |
|---|---|
| `docs/chapters/` | The text of the 30 chapters, one file per lesson |
| `code/` | All the code of the course, one folder per chapter |
| `data/` | Quizzes, word list, video links and how TaskFlow grows |
| `docs/assets/` | Pictures, fonts, styles, and the tools that run code on the page |
| `tools/browser-csharp/` | How the C# compiler for the browser is built |
| `hooks.py` | Joins the text, the code and the quizzes when the book is built |

## Publish it for the first time

1. Open **Settings**, then **Pages**.
2. Under **Source**, choose **GitHub Actions**.
3. Open **Actions**, choose the last run, and select **Re-run all jobs**.

After that, every change to the `main` branch publishes the book again.

## Change something

- **A sentence:** open the lesson in `docs/chapters/`, select the pencil, and save.
- **A piece of code:** change the file in `code/`. A line such as `{{code 07/AgeCheck/Program.cs 1-14}}` in a lesson shows lines 1 to 14 of that file.
- **A video link:** open `data/videos.yml` and paste the YouTube address after the chapter number.
- **A quiz question:** open `data/quizzes.yml`.
- **An exercise that checks itself:** open `data/exercises.yml`.
- **A question inside a lesson:** open `data/questions.yml`.
- **An idea on the learning graph:** open `data/learning-graph.txt`.

## See the book on your own computer

You need Python 3.

```
pip install -r requirements.txt
mkdocs serve
```

Then open http://127.0.0.1:8000/dotnet-book/ in your browser.

## Learning graph: thanks to Dan McCreary

The [learning graph](https://guysnove.github.io/dotnet-book/learning-graph/) uses the method, the file format and the Concept Impact Score of Dan McCreary: [Building Intelligent Textbooks With AI](https://github.com/dmccreary/intelligent-textbooks) and [Agent Skills for Intelligent Textbooks](https://github.com/dmccreary/ibook-skills). His work has the licence [CC BY-NC-SA 4.0](https://creativecommons.org/licenses/by-nc-sa/4.0/). `data/learning-graph.txt`, `docs/learning-graph.md`, `docs/assets/js/graph.js` and the graph files made from them have the same licence.

## Tools used

[MkDocs](https://www.mkdocs.org/) and [Material for MkDocs](https://squidfunk.github.io/mkdocs-material/) build the pages. [.NET](https://github.com/dotnet/runtime) and [Roslyn](https://github.com/dotnet/roslyn) (MIT licence) run C# in the browser. [sql.js](https://github.com/sql-js/sql.js) (MIT licence) runs SQLite. The fonts are Literata, Schibsted Grotesk and Cascadia Code (SIL Open Font License).
