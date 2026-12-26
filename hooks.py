"""Small helpers that MkDocs runs while it builds the book.
In the pages you will find marks such as {{code 07/AgeCheck/Program.cs 1-14}}. This file turns them into code boxes,
pictures, quizzes and lesson lists. The code itself always comes from the "code" folder, so the book and the code cannot disagree."""
import html, json, re, shutil
from functools import lru_cache
from pathlib import Path
from urllib.parse import urlparse
import yaml
from pygments import lexers, token as T

ROOT = Path(__file__).parent
CODE = ROOT / "code"
esc = html.escape
S = {}
PARTS = [("Foundations", 1, 4), ("C# from zero", 5, 10), ("Web pages", 11, 15), ("ASP.NET Core", 16, 21), ("Data", 22, 24), ("Users, APIs and security", 25, 27), ("Testing, publishing and the capstone", 28, 30)]
KIND = [(T.Comment, "c"), (T.Keyword, "k"), (T.Name.Tag, "k"), (T.Name.Attribute, "a"), (T.Literal.String, "s"), (T.Literal.Number, "n"), (T.Name.Class, "t"), (T.Name.Function, "f"), (T.Name.Builtin, "f")]
LEXER = {".cs": "csharp", ".cshtml": "html", ".html": "html", ".css": "css", ".js": "javascript", ".mjs": "javascript", ".json": "json", ".sql": "sql", ".csproj": "xml", ".slnx": "xml", ".yml": "yaml", ".conf": "nginx", ".sh": "bash", ".service": "ini", ".py": "python"}


def load(name):
    return yaml.safe_load((ROOT / "data" / name).read_text(encoding="utf-8"))


@lru_cache(None)
def lines(path):
    """The lines of one code file, with colours."""
    p = CODE / path
    text = p.read_text(encoding="utf-8-sig").replace("\r", "")
    lex = lexers.get_lexer_by_name(LEXER.get(p.suffix, "docker" if p.name == "Dockerfile" else "text"), stripnl=False, ensurenl=False)
    out = [""]
    for kind, value in lex.get_tokens(text):
        cls = next((c for t, c in KIND if kind in t), "")
        for i, part in enumerate(value.split("\n")):
            if i: out.append("")
            if part: out[-1] += f'<i class="{cls}">{esc(part)}</i>' if cls else esc(part)
    return out


def lab(path):
    """Which kind of lab can open this file: "cs", "web", "js", "sql" or nothing."""
    ch, top = path.split("/")[:2]
    if f"{ch}/{top}" in S["runs"]: return "cs"
    if path.startswith("22/Sql/") and path.endswith(".sql"): return "sql"
    if ch in ("11", "12", "13", "14", "15") and path.endswith((".html", ".css", ".js")):
        d = web_root(path)
        if d: return "web"
        if path.endswith(".js"): return "js"
    return ""


def web_root(path):
    """The folder that holds the web page a file belongs to."""
    d = (CODE / path).parent
    while d != CODE and len(d.relative_to(CODE).parts) >= 2:
        if any(d.glob("*.html")): return d
        d = d.parent
    return None


def code(arg):
    path, _, span = arg.strip().rpartition(" ")
    a, b = (int(x) for x in span.split("-"))
    ls = lines(path); whole = a == 1 and b >= len([x for x in ls if x]) - 1
    kind = lab(path); S["used"].add(path)
    body = "".join(f'<span class="l" data-n="{n}">{ls[n-1]}\n</span>' for n in range(a, min(b, len(ls)) + 1))
    shown = path.split("/", 1)[1]
    btn = {"cs": '<button type="button" data-act="run">Run this program</button><button type="button" data-act="step">Step through it</button>',
           "web": '<button type="button" data-act="web">Open this page and change it</button>', "js": '<button type="button" data-act="js">Run this script</button>',
           "sql": '<button type="button" data-act="sql">Try it in the SQL box</button>'}.get(kind, "")
    where = "" if whole else f'<span class="span">lines {a} to {b}</span>'
    return (f'<figure class="code" data-path="{esc(path)}" data-from="{a}" data-to="{b}"><figcaption><span class="path">{esc(shown)}</span>{where}'
            f'<button type="button" class="copy" data-act="copy">Copy</button></figcaption><pre tabindex="0" style="--w:{len(str(b))}"><code>{body}</code></pre>' + (f'<div class="acts">{btn}</div>' if btn else "") + "</figure>")


def output(arg):
    text = S["outputs"][arg.strip()]
    return f'<figure class="out"><figcaption>What the program prints</figcaption><pre tabindex="0">{esc(text.rstrip())}</pre></figure>'


def picture(arg, up):
    i, _, alt = arg.partition("|"); i = i.strip(); w, h = S["pictures"][i]
    return f'<figure class="pic"><img src="{up}assets/pic/{i[:2]}/{i}.webp" width="{w}" height="{h}" loading="lazy" alt="{esc(alt.strip(), True)}"></figure>'


def video(n):
    v = (S["videos"].get(n) or "").strip()
    return v if urlparse(v).scheme in ("http", "https") else ""


def lessons(n, up):
    b = S["book"][n]; rows = "".join(f'<li><a href="{f[:-3]}/"><strong>{esc(t)}</strong> <span>{m} minutes</span></a></li>' for f, t, m in b["lessons"])
    extra = f'<li><a href="practice/"><strong>Practice</strong> <span>exercises with answers</span></a></li><li><a href="quiz/"><strong>Quiz and summary</strong> <span>check what you remember</span></a></li>'
    v = video(n); watch = f'<p><a class="btn alt" href="{esc(v, True)}">Watch the video lesson</a></p>' if v else ""
    grows = S["taskflow"].get(n)
    tf = f'<div class="grows"><h2 id="taskflow">TaskFlow after this chapter</h2><p>{esc(grows["now"])}</p><p><a href="{up}taskflow/#ch{n}">See how TaskFlow grows</a></p></div>' if grows else ""
    return f'<h2 id="lessons">Lessons</h2><ol class="lessons" data-chapter="{n}">{rows}</ol><ul class="lessons more">{extra}</ul>{watch}<p><a href="{up}learning-graph/#ch-{n}">See the ideas of this chapter on the learning graph</a></p>{tf}'


def quiz(n):
    out = [f'<div class="quiz" data-chapter="{n}">']
    for k, q in enumerate(S["quizzes"][n], 1):
        read = f' data-read="{q["read"][0][:-3]}/" data-title="{esc(q["read"][1], True)}"' if q.get("read") else ""
        code_ = f'<pre>{esc(q["code"])}</pre>' if q.get("code") else ""
        if "options" in q:
            opts = "".join(f'<label><input type="radio" name="q{k}"{" data-right" if i == q["right"] else ""}><span>{inline(o)}</span></label>' for i, o in enumerate(q["options"]))
            out.append(f'<fieldset data-q="{n}-{k}"{read}><legend>{k}. {inline(q["question"])}</legend>{code_}{opts}<div class="why" aria-live="polite" hidden data-why="{esc(inline(q.get("why", "")), True)}"></div></fieldset>')
        else:
            out.append(f'<fieldset data-q="{n}-{k}" class="open"{read}><legend>{k}. {inline(q["question"])}</legend>{code_}<details><summary>Show the answer</summary><p>{inline(q["answer"])}</p><p class="self">Did you know it? <button type="button" data-know="ok">Yes</button> <button type="button" data-know="miss">Not yet</button></p></details></fieldset>')
    return "".join(out) + "</div>"


def ask(arg):
    """Questions inside a lesson. The answer appears as soon as the reader chooses."""
    out = []
    for k, q in enumerate(S["questions"][arg.strip()], 1):
        short = " short" if max(len(o) for o in q["options"]) < 26 else ""
        opts = "".join(f'<label><input type="radio" name="{arg}-{k}"{" data-right" if i == q["right"] else ""}><span>{inline(o)}</span></label>' for i, o in enumerate(q["options"]))
        out.append(f'<fieldset class="ask{short}"><legend>{k}. {inline(q["question"])}</legend>{small(q["code"]) if "code" in q else ""}<div class="opts">{opts}</div><div class="why" aria-live="polite" hidden data-why="{esc(inline(q["why"]), True)}"></div></fieldset>')
    return f'<div class="quiz">{"".join(out)}</div>'


def small(c):
    return f'<pre class="askcode"><code>{esc(c)}</code></pre>'


def exercise(arg):
    """An exercise that checks the reader's program."""
    i = arg.strip(); x = S["exercises"][i]
    read = lambda v: (ROOT / "data/server" / v[2:]).read_text(encoding="utf-8") if v.startswith("@@") else (CODE / v[1:]).read_text(encoding="utf-8-sig").replace("\r", "") if v.startswith("@") else v
    files = lambda c: {k: read(v).rstrip() + "\n" for k, v in (c if isinstance(c, dict) else {"query.sql" if x.get("sql") else "Program.cs": c}).items()}
    data = {**({"web": 1, "root": x.get("root", "")} if x.get("web") else {}), **({"sql": x["sql"], "extra": x.get("extra", "")} if x.get("sql") else {}), "start": files(x["start"]), "hints": [inline(h) for h in x["hints"]], **({"model": files(x["model"])} if "model" in x else {"solution": x["solution"]}), "tests": [{**t, "hint": inline(t["hint"])} for t in x["tests"]]}
    return (f'<section class="exercise" id="{i}" data-id="{i}"><h4>{esc(x["title"])}</h4><p>{inline(x["task"])}</p><noscript>This part needs JavaScript.</noscript>'
            f'<script type="application/json">{json.dumps(data, ensure_ascii=False).replace("<", chr(92) + "u003c")}</script></section>')


def inline(t):
    t = esc(t, False); t = re.sub(r"(`+)(.+?)\1", lambda m: f"<code>{m[2].strip()}</code>", t); return re.sub(r"\*\*(.+?)\*\*", r"<strong>\1</strong>", t)


def contents(up):
    out = []
    for p, a, b in PARTS:
        out.append(f'<section><h3>{esc(p)}</h3><ol start="{a}">' + "".join(f'<li><a data-ch="{k}" href="{up}chapters/ch{k:02d}/">{esc(S["book"][k]["title"])}</a></li>' for k in range(a, b + 1)) + "</ol></section>")
    return '<div class="contents">' + "".join(out) + "</div>"


def taskflow():
    out = []
    for n, g in sorted(S["taskflow"].items()):
        new = "".join(f"<li>{esc(x)}</li>" for x in g["new"])
        out.append(f'<li id="ch{n}" value="{n}"><h2><a href="../chapters/ch{n:02d}/">Chapter {n}: {esc(S["book"][n]["title"])}</a></h2><p>{esc(g["now"])}</p><ul>{new}</ul></li>')
    return '<ol class="grow">' + "".join(out) + "</ol>"


def glossary():
    rows = [f'<div id="{w["id"]}"><dt>{esc(w["name"])}</dt><dd>{inline(w["meaning"])} <a href="../chapters/ch{w["chapter"]:02d}/">Chapter {w["chapter"]}</a></dd></div>' for w in sorted(S["words"], key=lambda w: re.sub(r"\W", "", w["name"].lower()))]
    return '<dl class="gloss">' + "".join(rows) + "</dl>"


def learning_graph():
    """The ideas of the book from data/learning-graph.txt, in the format of Dan McCreary's learning graphs."""
    groups, nodes, group = {}, {}, ""
    for l in (ROOT / "data/learning-graph.txt").read_text(encoding="utf-8").split("\n"):
        if not l.strip() or l.startswith("#"): continue
        if l.startswith("@"): group, name = [x.strip() for x in l[1:].split("|")]; groups[group] = name; continue
        key, label, place, needs = [x.strip() for x in l.split("|")]; ch, le = map(int, place.split("/"))
        if key in nodes or le > len(S["book"][ch]["lessons"]): raise ValueError(f"learning-graph.txt: look at the idea {key}")
        for x in needs.split():
            if x not in nodes: raise ValueError(f"learning-graph.txt: {key} needs {x}, but {x} is not in a line above it")
        nodes[key] = {"id": len(nodes) + 1, "key": key, "label": label, "group": group, "chapter": ch, "lesson": le, "needs": needs.split(), "cis": 1}
    # The Concept Impact Score (Dan McCreary): 1, plus the scores of all ideas that need this one directly.
    for v in reversed(nodes.values()):
        for x in v["needs"]: nodes[x]["cis"] += v["cis"]
    return groups, nodes


COLORS = ["SteelBlue", "Teal", "DimGray", "MediumPurple", "DarkOrchid", "Indigo", "Coral", "HotPink", "Gold", "DodgerBlue", "LimeGreen", "DarkGoldenrod", "OliveDrab", "Crimson", "Tomato"]


def graph_files(site):
    groups, nodes = learning_graph(); d = site / "learning-graph"; d.mkdir(parents=True, exist_ok=True); num = lambda k: nodes[k]["id"]
    (d / "learning-graph.json").write_text(json.dumps({
        "metadata": {"title": "C# and ASP.NET Core: From Zero to a Real Web App", "description": "The ideas of a free interactive book, and what to learn before each one.", "creator": "Guysnove", "version": "1.0", "format": "Learning Graph JSON v1.0",
                     "schema": "https://raw.githubusercontent.com/dmccreary/learning-graphs/refs/heads/main/src/schema/learning-graph-schema.json", "license": "CC BY-NC-SA 4.0 DEED"},
        "groups": {g: {"classifierName": n, "color": COLORS[i]} for i, (g, n) in enumerate(groups.items())},
        "nodes": [{k: v[k] for k in ("id", "label", "group", "cis", "chapter", "lesson")} for v in nodes.values()],
        "edges": [{"from": v["id"], "to": num(x)} for v in nodes.values() for x in v["needs"]]}, ensure_ascii=False, indent=1), encoding="utf-8")
    rows = [f'{v["id"]},"{v["label"]}",{"|".join(str(num(x)) for x in v["needs"])},{v["group"]}' for v in nodes.values()]
    (d / "learning-graph.csv").write_text("ConceptID,ConceptLabel,Dependencies,TaxonomyID\n" + "\n".join(rows) + "\n", encoding="utf-8")


def graph(up):
    """All ideas, one column for each chapter. graph.js adds the search, the lines and the steps."""
    groups, nodes = learning_graph(); color = dict(zip(groups, COLORS)); out = []
    for ch, b in sorted(S["book"].items()):
        lis = "".join(f'<li><a href="{up}chapters/ch{ch:02d}/{b["lessons"][v["lesson"] - 1][0][:-3]}/" data-id="{v["id"]}" data-group="{v["group"]}" data-lesson="{v["lesson"]}" data-needs="{" ".join(str(nodes[x]["id"]) for x in v["needs"])}" data-cis="{v["cis"]}"><i style="background:{color[v["group"]]}"></i>{esc(v["label"])}</a></li>' for v in sorted((v for v in nodes.values() if v["chapter"] == ch), key=lambda v: (v["lesson"], v["id"])))
        out.append(f'<section id="ch-{ch}" data-ch="{ch}"><h3><b>{ch}</b> {esc(b["title"])}</h3><ul>{lis}</ul></section>')
    legend = "".join(f'<li><label><input type="checkbox" checked value="{g}"><i style="background:{color[g]}"></i>{esc(n)} <span>({sum(v["group"] == g for v in nodes.values())})</span></label></li>' for g, n in groups.items())
    return f'<div id="graph" data-count="{len(nodes)}"><div class="pick"></div><div class="idea" aria-live="polite"></div><h2 id="all">All {len(nodes)} ideas</h2><p>Each column is a chapter. Select an idea to see what it needs, and what needs it.</p><details class="legend"><summary>Colours: choose the subjects to show</summary><ul>{legend}</ul></details><div class="map" tabindex="0" role="region" aria-label="All ideas, one column for each chapter"><div class="cols">{"".join(out)}</div></div></div>'


def on_pre_build(config):
    book = json.loads((ROOT / "data/book.json").read_text(encoding="utf-8"))
    S.update(book={int(k): v for k, v in book.items()}, pictures=json.loads((ROOT / "data/pictures.json").read_text()), runs=set(load("programs.yml")), outputs=json.loads((ROOT / "data/outputs.json").read_text(encoding="utf-8")),
             videos=load("videos.yml"), quizzes=load("quizzes.yml"), taskflow=load("taskflow.yml"), words=load("glossary.yml"), exercises=load("exercises.yml"), questions=load("questions.yml"), used=set())
    js = "/* Made automatically by hooks.py. */\nwindow.CHAPTERS=" + json.dumps({n: b["title"] for n, b in S["book"].items()}, ensure_ascii=False) + ";\nwindow.LESSONS=" + json.dumps({n: [[f[:-3], t] for f, t, m in b["lessons"]] for n, b in S["book"].items()}, ensure_ascii=False) + ";\nwindow.QCOUNT=" + json.dumps({n: len(q) for n, q in S["quizzes"].items()}) + ";\nwindow.QTEXT=" + json.dumps({f"{n}-{k}": q["question"] for n, qs in S["quizzes"].items() for k, q in enumerate(qs, 1)}, ensure_ascii=False) + ";\nwindow.WORDS=" + json.dumps({w["id"]: [w["name"], w["meaning"], w["chapter"]] for w in S["words"]}, ensure_ascii=False) + ";\n"
    out = ROOT / "docs/assets/js/data.js"
    if not out.exists() or out.read_text(encoding="utf-8") != js: out.write_text(js, encoding="utf-8")


MARK = re.compile(r"^\{\{(code|output|picture|lessons|quiz|ask|exercise|sim|sqlbox|contents|taskflow|glossary|graph)(?: (.*?))?\}\}$", re.M)


def tidy(md, n):
    """Keep the # of a heading that ends in C#, and link every "Chapter N" that points back to an earlier chapter."""
    out, code_ = [], False
    for l in md.split("\n"):
        if re.match(r"\s*(```|~~~)", l): code_ = not code_
        elif not code_:
            if re.match(r"#{1,6} ", l): l = re.sub(r"C#(?=\s*(\{:.*\})?$)", "C&#35;", l)
            elif n and not l.startswith(("{{", "<", "    ")):
                l = re.sub(r"(`[^`]*`|\[[^\]]*\]\([^)]*\))|\bChapter (\d+)(?!\d)", lambda m: m[0] if m[1] or not 0 < int(m[2]) < n else f"[Chapter {m[2]}](../ch{int(m[2]):02d}/index.md){{ .back }}", l)
        out.append(l)
    return "\n".join(out)


def on_page_markdown(md, page, config, files):
    page.slots = []
    up = "../" * page.url.count("/")
    n = page.meta.get("chapter")

    def one(m):
        kind, arg = m[1], m[2] or ""
        h = {"code": lambda: code(arg), "output": lambda: output(arg), "picture": lambda: picture(arg, up), "lessons": lambda: lessons(n, up), "quiz": lambda: quiz(n), "ask": lambda: ask(arg), "exercise": lambda: exercise(arg),
             "sim": lambda: f'<section class="sim" data-sim="{arg}"><noscript>This part needs JavaScript.</noscript></section>', "sqlbox": lambda: '<section class="sqlbox"><noscript>This part needs JavaScript.</noscript></section>',
             "contents": lambda: contents(up), "taskflow": taskflow, "glossary": glossary, "graph": lambda: graph(up)}[kind]()
        page.slots.append(h)
        return f'\n<div class="slot-{len(page.slots) - 1}"></div>\n'
    return MARK.sub(one, tidy(md, n))


def on_page_content(out, page, config, files):
    out = re.sub(r'<div class="slot-(\d+)"></div>', lambda m: page.slots[int(m[1])], out)
    n, k = page.meta.get("chapter"), page.meta.get("lesson")
    if n and k: out = f'<p class="where"><a href="../">Chapter {n}: {esc(S["book"][n]["title"])}</a>, lesson {k} of {len(S["book"][n]["lessons"])}</p>' + out
    v = video(n) if n else ""
    return f'<div class="page" data-chapter="{n or ""}" data-lesson="{"" if k is None else k}" data-video="{esc(v, True)}">{out}</div>'


def on_post_build(config):
    """Write the programs that the labs load, and copy the web pages of chapters 11 to 15."""
    site = Path(config["site_dir"]); graph_files(site)
    for r in S["runs"] | {x["solution"] for x in S["exercises"].values() if "solution" in x}:
        d = CODE / r; fs = sorted(d.rglob("*.cs"), key=lambda f: (f.name != "Program.cs", str(f)))
        out = site / "run" / f"{r}.json"; out.parent.mkdir(parents=True, exist_ok=True)
        out.write_text(json.dumps({"files": {f.relative_to(d).as_posix(): f.read_text(encoding="utf-8-sig").replace("\r", "") for f in fs}}, ensure_ascii=False), encoding="utf-8")
    out = site / "run/files/22/Sql/01_schema.sql.txt"; out.parent.mkdir(parents=True, exist_ok=True); out.write_text((CODE / "22/Sql/01_schema.sql").read_text(encoding="utf-8"), encoding="utf-8")
    done = set()
    for p in S["used"]:
        d = web_root(p) if lab(p) == "web" else None
        if not d or d in done: continue
        done.add(d); r = d.relative_to(CODE).as_posix(); shutil.copytree(d, site / "web" / r, dirs_exist_ok=True)
        fs = {f.relative_to(d).as_posix(): f.read_text(encoding="utf-8") for f in sorted(d.rglob("*")) if f.suffix in (".html", ".css", ".js", ".json")}
        out = site / "run" / f"{r}/page.json"; out.parent.mkdir(parents=True, exist_ok=True); out.write_text(json.dumps({"files": fs}, ensure_ascii=False), encoding="utf-8")
    for p in S["used"]:
        if lab(p) in ("js", "sql"):
            out = site / "run/files" / f"{p}.txt"; out.parent.mkdir(parents=True, exist_ok=True); out.write_text((CODE / p).read_text(encoding="utf-8-sig").replace("\r", ""), encoding="utf-8")
    for x in S["exercises"].values():
        if x.get("root"): shutil.copytree(CODE / x["root"], site / "web" / x["root"], dirs_exist_ok=True)
    sql = CODE / "22/Sql"
    (site / "run/22").mkdir(parents=True, exist_ok=True)
    (site / "run/22/start.json").write_text(json.dumps({"taskflow": "\n".join((sql / f).read_text(encoding="utf-8") for f in ("01_schema.sql", "02_seed.sql")), "projects": (sql / "03_projects.sql").read_text(encoding="utf-8"), "cafe": (sql / "cafe.sql").read_text(encoding="utf-8")}), encoding="utf-8")
