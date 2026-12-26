/* The labs: run C#, step through it, change web pages, and ask a database questions. Everything runs in the reader's own browser. */
(function () {
  const D = document, base = new URL("../..", D.currentScript.src.split("?")[0].replace(/[^/]*$/, "")).href;
  const el = (t, c, h) => { const e = D.createElement(t); if (c) e.className = c; if (h != null) e.textContent = h; return e; };
  const btn = (text, fn, c) => { const b = el("button", c || "", text); b.type = "button"; b.onclick = fn; return b; };
  const esc = s => s.replace(/[&<>]/g, c => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;" })[c]);
  const KW = { cs: "abstract as async await base bool break byte case catch char class const continue decimal default do double else enum false finally float for foreach get if in init int interface internal is long namespace new not null object or and out override params private protected public readonly record ref required return sealed set static string struct switch this throw true try typeof using value var virtual void when where while with yield", js: "async await break case catch class const continue default delete do else export extends false finally for from function if import in instanceof let new null of return static super switch this throw true try typeof undefined var void while", sql: "add all alter and as asc begin by case check column commit count create cross default delete desc distinct drop else end exists explain foreign from group having in index inner insert integer into is join key left like limit not null on or order pragma primary query plan references rollback select set strict sum table text then transaction unique update values view when where with" };
  function paint(s, lang) {
    if (lang === "html") return esc(s).replace(/(&lt;!--[\s\S]*?--&gt;)|(&lt;\/?)([\w-]+)|("[^"\n]*")|([\w-]+)(?==)/g, (m, c, a, t, q, at) => c ? wrap("c", c) : t ? a + wrap("k", t) : q ? wrap("s", q) : at ? wrap("a", at) : m);
    if (lang === "css") return esc(s).replace(/(\/\*[\s\S]*?\*\/)|([\w-]+)(?=\s*:[^{}]*;)|(#[0-9a-fA-F]{3,8}\b|\b\d[\w.%]*)|("[^"\n]*")/g, (m, c, p, n, q) => wrap(c ? "c" : p ? "a" : n ? "n" : "s", m));
    const words = new Set((KW[lang] || "").split(" ")), com = lang === "sql" ? "--[^\\n]*" : "\\/\\/[^\\n]*|\\/\\*[\\s\\S]*?\\*\\/", str = lang === "sql" ? "'(?:[^']|'')*'" : lang === "cs" ? '\\$?@?\\$?"(?:\\\\.|[^"\\\\\\n])*"|\'(?:\\\\.|[^\'\\\\\\n])\'' : "\"(?:\\\\.|[^\"\\\\\\n])*\"|'(?:\\\\.|[^'\\\\\\n])*'|`(?:\\\\.|[^`\\\\])*`";
    let out = "", i = 0; const re = new RegExp(`(${com})|(${str})|\\b(\\d[\\d_.]*[mMdDfFlL]?)\\b|([A-Za-z_]\\w*)`, "g");
    for (const m of s.matchAll(re)) { out += esc(s.slice(i, m.index)); i = m.index + m[0].length; const w = m[4]; out += m[1] ? wrap("c", esc(m[0])) : m[2] ? wrap("s", esc(m[0])) : m[3] ? wrap("n", m[0]) : words.has(lang === "sql" ? w.toLowerCase() : w) ? wrap("k", w) : s[i] === "(" ? wrap("f", w) : /^[A-Z]/.test(w) && lang === "cs" ? wrap("t", w) : w; }
    return out + esc(s.slice(i));
  }
  const wrap = (c, s) => s.split("\n").map(x => `<i class="${c}">${x}</i>`).join("\n");
  const langOf = f => /\.cs$/.test(f) ? "cs" : /\.html$/.test(f) ? "html" : /\.css$/.test(f) ? "css" : /\.m?js$/.test(f) ? "js" : /\.sql$/.test(f) ? "sql" : "";

  /* A small editor: coloured text behind a normal text box. */
  function editor(files, open, change) {
    const start = { ...files }, box = el("div"), tabs = el("div", "tabs"), ed = el("div", "ed"), pre = el("pre"), ta = el("textarea"); let cur = open || Object.keys(files)[0], marks = {};
    ta.spellcheck = false; ta.setAttribute("autocapitalize", "off"); ta.setAttribute("autocomplete", "off"); ta.wrap = "off"; pre.setAttribute("aria-hidden", "true"); ed.append(pre, ta); box.append(tabs, ed);
    const draw = () => { pre.innerHTML = paint(files[cur], langOf(cur)).split("\n").map((l, i) => `<span class="row${marks.now === i + 1 ? " now" : ""}${(marks.err || []).includes(i + 1) ? " err" : ""}" data-n="${i + 1}">${l || " "}</span>`).join(""); pre.scrollTop = ta.scrollTop; pre.scrollLeft = ta.scrollLeft; };
    const show = f => { cur = f; ta.value = files[f]; ta.setAttribute("aria-label", `Code of ${f}. Press Escape, then Tab, to leave the editor.`); ed.style.setProperty("--h", Math.min(26, Math.max(7, files[f].split("\n").length * 1.17 + 1.9)) + "rem"); tabs.replaceChildren(...Object.keys(files).map(k => { const b = btn(k, () => { marks = {}; show(k); change && change("tab"); }); b.setAttribute("aria-pressed", k === cur); return b; })); tabs.hidden = Object.keys(files).length < 2; ta.scrollTop = 0; draw(); };
    let esc_ = false; ta.addEventListener("input", () => { files[cur] = ta.value; marks = {}; draw(); change && change("text"); }); ta.addEventListener("scroll", () => { pre.scrollTop = ta.scrollTop; pre.scrollLeft = ta.scrollLeft; });
    ta.addEventListener("keydown", e => { if (e.key === "Escape") { esc_ = true; return; } if (e.key === "Tab" && !esc_ && !e.shiftKey) { e.preventDefault(); D.execCommand("insertText", false, langOf(cur) === "cs" ? "    " : "  "); } else if (e.key === "Enter" && !e.ctrlKey && !e.metaKey) { const l = ta.value.slice(0, ta.selectionStart).split("\n").pop(), ind = l.match(/^\s*/)[0] + (/\{\s*$/.test(l) ? (langOf(cur) === "cs" ? "    " : "  ") : ""); if (ind) { e.preventDefault(); D.execCommand("insertText", false, "\n" + ind); } } if (e.key !== "Shift") esc_ = false; });
    show(cur);
    return { box, ta, files, get cur() { return cur; }, show, reset() { Object.assign(files, start); marks = {}; show(cur); }, mark(m) { marks = m; draw(); const n = m.now || (m.err || [])[0]; if (n) { const h = parseFloat(getComputedStyle(pre).lineHeight); const y = (n - 1) * h; if (y < ta.scrollTop + h || y > ta.scrollTop + ta.clientHeight - 4 * h) ta.scrollTop = Math.max(0, y - ta.clientHeight / 2); pre.scrollTop = ta.scrollTop; } } };
  }

  /* The C# compiler lives in a separate worker, so a loop that never ends cannot freeze the page. */
  let W, ready, jobs = {}, id = 0;
  function start() { W = new Worker(base + "assets/cs/worker.js", { type: "module" }); ready = new Promise((ok, no) => { W.onerror = e => no(new Error("The C# compiler could not start. " + (e.message || ""))); W.onmessage = ({ data }) => { if (data.ready) ok(); else if (data.failed) no(new Error("The C# compiler could not start. Please check your connection and try again.")); else if (data.started) jobs[data.started] && jobs[data.started].go(); else if (jobs[data.id]) { jobs[data.id].ok(data); delete jobs[data.id]; } }; }); ready.catch(() => { W.terminate(); W = null; }); }
  async function cs(files, input, trace, seed) {
    if (!W) start(); await ready;
    return new Promise((ok, no) => { const k = ++id; let t; jobs[k] = { ok: d => { clearTimeout(t); ok(d); }, go: () => { t = setTimeout(() => { delete jobs[k]; W.terminate(); W = null; no(new Error("The program ran for more than 10 seconds, so it was stopped. It probably has a loop that never ends. Look at the condition of each loop: what makes it become false?")); }, 10000); } }; W.postMessage({ id: k, files: files["Program.cs"] == null ? files : { "Program.cs": files["Program.cs"], ...files }, input, trace, seed }); });
  }
  window.runCSharp = cs;
  /* Which file does each compiler message belong to? Compile the other files without Program.cs: what is still wrong is in them. */
  async function locate(files, errs) {
    const other = Object.keys(files).filter(f => f !== "Program.cs"); if (!other.length || !files["Program.cs"]) return errs;
    try { const r = await cs({ ...files, "Program.cs": "System.Console.WriteLine();\n" }, "", false, 1), k = p => `${p.line},${p.col},${p.id}`, left = new Set(r.problems.filter(p => p.error).map(k)); errs.forEach(p => { p.file = !left.has(k(p)) ? "Program.cs" : other.length === 1 ? other[0] : ""; }); } catch (e) { /* the messages stay without a file name */ }
    return errs;
  }
  const HELP = { CS1002: "A statement needs a semicolon ( ; ) at the end. Look at the end of this line, or the line above it.", CS0103: "C# does not know this name. Check the spelling and the capital letters, and check that the variable was created before this line.", CS1003: "Something is missing here. Often it is the semicolon ( ; ) at the end of this line or the line above it.", CS1010: "A text in double quotes was opened but not closed on the same line.", CS1012: "Single quotes are for one character only. Use double quotes for text.", CS1026: "A closing bracket ) is missing.", CS1513: "A closing curly brace } is missing.", CS1514: "An opening curly brace { is missing.", CS0029: "The value has a different type from the variable it is going into.", CS0266: "The value has a different type. C# only does this conversion if you ask for it, for example with (int).", CS0117: "This type has nothing with that name. Check the spelling and the capital letters.", CS1061: "This object has nothing with that name. Check the spelling and the capital letters.", CS0165: "The variable is used before it has a value.", CS0128: "There is already a variable with this name here.", CS0246: "C# does not know this type. Check the spelling, or add the right using line.", CS8600: "This value may be null (nothing at all). It is only a warning, so the program still runs.", CS8602: "This may be null, and using it then would crash. It is only a warning.", CS0219: "This variable gets a value but is never used. It is only a warning.", CS7036: "The method or constructor needs a value that was not given.", CS0161: "Every path through the method must return a value." };
  function screen(con, text, hold) {
    con.replaceChildren(); const re = /\u0001([^\u0002]*)\u0002|\u0003([\s\S]*?)(?:\u0004|$)/g; let i = 0;
    for (const m of text.matchAll(re)) { con.append(text.slice(i, m.index)); i = m.index + m[0].length; con.append(m[1] != null ? el("span", "typed", m[1]) : el("span", "boom", m[2])); } con.append(text.slice(i));
    if (!text && !hold) con.append(el("span", "hint", "The program finished without printing anything."));
  }
  function csLab(files, open, o = {}) {
    const lab = el("div", "lab"); let answers = [], seed = 1, tick = 0, timer;
    const ed = editor(files, open, w => { if (w === "text") { stepBox.hidden = true; o.onText && o.onText(); } }), con = el("div", "con"), probs = el("div"), stepBox = el("div"), bar = el("div", "bar"); con.setAttribute("aria-live", "polite"); con.setAttribute("role", "region"); con.setAttribute("aria-label", "What the program prints"); con.tabIndex = 0; stepBox.hidden = true;
    con.append(el("span", "hint", "Choose Run. What the program prints appears here."));
    const run = btn(o.runText || "Run", () => { answers = []; seed = 1 + Math.floor(Math.random() * 1e6); go(false); }), step = btn("Step through", () => { if (!answers.length) seed = 1 + Math.floor(Math.random() * 1e6); go(true); }, "alt"), reset = btn(o.resetText || "Undo my changes", () => { answers = []; ed.reset(); o.onReset && o.onReset(); probs.replaceChildren(); stepBox.hidden = true; }, "alt");
    bar.append(run, step, reset); if (o.close) bar.append(btn("Close", o.close, "alt")); lab.append(ed.box, bar, probs, stepBox, con);
    async function go(trace) {
      const t = ++tick; clearInterval(timer); stepBox.hidden = true; probs.replaceChildren(); ed.mark({}); run.disabled = step.disabled = true;
      if (!W) { con.replaceChildren(el("span", "hint", "Getting the C# compiler ready. The first time, this downloads about 10 MB, so it can take a moment. After that it is quick.")); } else if (!answers.length) con.replaceChildren(el("span", "hint", "Running…"));
      let r; try { r = await cs(files, answers.map(a => a + "\n").join(""), trace, seed); } catch (e) { con.replaceChildren(el("span", "boom", e.message)); r = null; } run.disabled = step.disabled = false; if (!r || t !== tick) return;
      const errs = r.problems.filter(p => p.error), warns = r.problems.filter(p => !p.error);
      if (errs.length) { await locate(files, errs); if (errs[0].file && errs[0].file !== ed.cur) ed.show(errs[0].file); con.replaceChildren(el("span", "hint", "The program did not run, because the compiler found a mistake. Fix the first one, then run it again.")); ed.mark({ err: errs.filter(p => !p.file || p.file === ed.cur).map(p => p.line) }); }
      const list = (ps, c) => { if (!ps.length) return; const b = el("div", "probs " + c); ps.slice(0, 4).forEach(p => { const x = el("p"); x.append(el("strong", "", `${p.file ? p.file + ", line" : "Line"} ${p.line}, ${p.id}: `), p.message); if (HELP[p.id]) x.append(el("br"), HELP[p.id]); b.append(x); }); probs.append(b); }; list(errs, ""); if (!errs.length) list(warns.filter(p => HELP[p.id]), "warn");
      if (errs.length) return;
      if (trace && !r.needsInput && r.steps && r.steps.length) steps(r); else screen(con, r.text, r.needsInput);
      if (r.needsInput) { const i = el("input"); i.type = "text"; i.setAttribute("aria-label", "Type your answer, then press Enter"); i.autocomplete = "off"; con.append(i, el("span", "hint", trace ? " type an answer, then press Enter. After the last answer you can step through." : " type an answer, then press Enter")); i.addEventListener("keydown", e => { if (e.key === "Enter") { e.preventDefault(); answers.push(i.value); go(trace); } }); i.focus({ preventScroll: true }); con.scrollTop = con.scrollHeight; }
      if (r.cut) con.append(el("span", "hint", "\n(The program printed a lot, so only the first part is shown.)"));
    }
    function steps(r) {
      const S = r.steps, n = S.length; let k = 0, old = {}; const head = el("div", "bar"), info = el("span"), slide = el("input"), vars = el("div", "vars"), tip = el("p", "small"); slide.type = "range"; slide.min = 0; slide.max = n; slide.value = 0; slide.setAttribute("aria-label", "Step"); slide.className = "grow"; vars.setAttribute("aria-live", "polite");
      ed.show(files["Program.cs"] != null ? "Program.cs" : Object.keys(files)[0]);
      const at = i => { const s = S[i], v = {}; if (s) for (let j = 2; j < s.length; j += 2) v[s[j]] = s[j + 1]; return v; };
      const show = i => { k = Math.max(0, Math.min(n, i)); slide.value = k; const s = S[k]; old = k ? at(k - 1) : {}; const v = s ? at(k) : old; ed.mark({ now: s ? s[0] : 0 }); info.textContent = s ? `Step ${k + 1} of ${n}. Next: line ${s[0]}` : "The program has finished"; vars.replaceChildren(...Object.keys(v).map(x => { const c = el("span", old[x] !== v[x] && s ? "new" : ""); c.append(el("b", "", x), " = " + v[x]); return c; })); if (!Object.keys(v).length) vars.append(el("span", "", "no variables yet")); screen(con, s ? r.text.slice(0, s[1]) : r.text, true); back.disabled = !k; next.disabled = k >= n; if (k >= n) { clearInterval(timer); play.textContent = "Play"; } };
      const back = btn("Back", () => show(k - 1), "alt"), next = btn("Next step", () => show(k + 1)), play = btn("Play", () => { if (play.textContent === "Stop") { clearInterval(timer); play.textContent = "Play"; return; } if (k >= n) show(0); play.textContent = "Stop"; clearInterval(timer); timer = setInterval(() => show(k + 1), 700); }, "alt");
      slide.oninput = () => show(+slide.value); head.append(back, next, play, slide); tip.textContent = "The marked line runs next. A yellow edge shows a value that just changed."; stepBox.replaceChildren(info, vars, head, tip); stepBox.hidden = false; show(0);
    }
    return { lab, bar, probs, con, stepBox, run: () => run.click(), step: () => step.click(), ed };
  }

  /* Web pages and scripts run in a closed frame. */
  /* Gives every while and for loop a check, so that a loop without an end is stopped and does not freeze the page. */
  function guard(s) {
    const skip = i => { const c = s[i], d = s[i + 1]; if (c === "/" && d === "/") { const e = s.indexOf("\n", i); return e < 0 ? s.length : e; } if (c === "/" && d === "*") { const e = s.indexOf("*/", i + 2); return e < 0 ? s.length : e + 2; } if (c === '"' || c === "'" || c === "`") { let j = i + 1; while (j < s.length && s[j] !== c && (c === "`" || s[j] !== "\n")) j += s[j] === "\\" ? 2 : 1; return j + 1; } return i; };
    const close = i => { let n = 0; while (i < s.length) { const j = skip(i); if (j > i) { i = j; continue; } if (s[i] === "(") n++; if (s[i] === ")" && !--n) return i; i++; } return -1; };
    const put = []; let i = 0;
    while (i < s.length) { const j = skip(i); if (j > i) { i = j; continue; }
      const m = /[a-z]/.test(s[i]) && !/[\w$.]/.test(s[i - 1] || "") && /^(while|for)\s*(await\s*)?\(/.exec(s.slice(i, i + 40)); if (!m) { i++; continue; }
      const a = i + m[0].length - 1, b = close(a); if (b < 0) break; if (m[1] === "while") put.push([a + 1, "__loop()||("], [b, ")"]); else { const g = /^\s*\{/.exec(s.slice(b + 1, b + 200)); if (g) put.push([b + 1 + g[0].length, "__loop();"]); } i = a + 1; }
    let out = "", k = 0; put.sort((x, y) => x[0] - y[0]).forEach(([a, x]) => { out += s.slice(k, a) + x; k = a; }); return out + s.slice(k);
  }
  const INJECT = `(()=>{let t0=0,n=0;window.__loop=()=>{if(!t0){t0=performance.now();setTimeout(()=>{t0=0},0)}if(++n%500===0&&performance.now()-t0>1500)throw new Error("This loop never ends, so it was stopped");return false};const S=(k,v)=>parent.postMessage({lab:1,k,v},"*");const f=(v,d)=>{if(typeof v==="string")return d?"'"+v+"'":v;if(v===null||v===undefined||typeof v==="number"||typeof v==="boolean")return Object.is(v,-0)?"-0":String(v);if(typeof v==="bigint")return v+"n";if(typeof v==="symbol")return v.toString();if(typeof v==="function")return "["+(/^class/.test(v)?"class ":"Function: ")+(v.name||"(anonymous)")+"]";if(v instanceof Error)return v.name+": "+v.message;if(v instanceof Date)return isNaN(v)?"Invalid Date":v.toISOString();if(v instanceof Node)return "<"+(v.nodeName||"").toLowerCase()+">";if(d>3)return "…";if(v instanceof Map)return "Map("+v.size+") { "+[...v].map(e=>f(e[0],1)+" => "+f(e[1],1)).join(", ")+" }";if(v instanceof Set)return "Set("+v.size+") { "+[...v].map(e=>f(e,1)).join(", ")+" }";if(Array.isArray(v)||v instanceof NodeList){const a=[...v].map(e=>f(e,(d||0)+1));const s=a.length?"[ "+a.join(", ")+" ]":"[]";return s.length<76?s:"[\\n  "+a.join(",\\n  ")+"\\n]"}const n=v.constructor&&v.constructor!==Object?v.constructor.name+" ":"";const a=Object.keys(v).map(k=>(/^[\\w$]+$/.test(k)?k:"'"+k+"'")+": "+f(v[k],(d||0)+1));const s=n+(a.length?"{ "+a.join(", ")+" }":"{}");return s.length<76?s:n+"{\\n  "+a.join(",\\n  ")+"\\n}"};
for(const k of ["log","info","warn","error","debug"])console[k]=(...a)=>S(k==="error"||k==="warn"?"bad":"log",a.map(x=>f(x)).join(" "));console.table=x=>S("log",f(x));
addEventListener("error",e=>{if(e.message)S("bad","Uncaught "+e.message.replace(/^Uncaught /,"")+(e.lineno&&!e.filename.startsWith("data")?" (line "+Math.max(1,e.lineno-(window.__off||0))+")":e.lineno?" (line "+e.lineno+")":""))});addEventListener("unhandledrejection",e=>S("bad","Uncaught (in promise) "+f(e.reason)));
const m={};const st={getItem:k=>k in m?m[k]:null,setItem:(k,v)=>{m[k]=String(v)},removeItem:k=>{delete m[k]},clear:()=>{for(const k in m)delete m[k]},key:i=>Object.keys(m)[i]??null,get length(){return Object.keys(m).length}};for(const n of ["localStorage","sessionStorage"])try{Object.defineProperty(window,n,{value:st})}catch(e){}
const F=window.fetch;window.fetch=async(u,o={})=>{if(String(u).replace(/^https?:\\/\\/localhost:\\d+/,"")==="/echo"){const b=String(o.body||"");S("note","The page sent: "+(o.method||"GET")+" "+u+"\\n"+b);return new Response(JSON.stringify({received:true,length:b.length,at:new Date().toTimeString().slice(0,8)}),{status:200,headers:{"Content-Type":"application/json"}})}const z=window.__files||{},n=new URL(u,"http://x/"+(window.__dir||""));if(!/^https?:/.test(u)&&!n.pathname.startsWith("/api")){const k=decodeURIComponent(n.pathname.slice(1));return k in z?new Response(z[k],{status:200,headers:{"Content-Type":/json$/.test(k)?"application/json":"text/plain"}}):new Response("Not found",{status:404,statusText:"Not Found"})}return F(u,o)};
addEventListener("click",e=>{const a=e.target.closest&&e.target.closest("a[href]");if(!a||e.defaultPrevented)return;const h=a.getAttribute("href");if(h.startsWith("#")){e.preventDefault();const t=document.getElementById(h.slice(1));t?t.scrollIntoView():scrollTo(0,0);return}e.preventDefault();S(/^(https?:|mailto:|tel:)/.test(h)?"note":"go",/^(https?:|mailto:|tel:)/.test(h)?"This link goes to "+h:h)});
addEventListener("submit",e=>{if(e.defaultPrevented)return;e.preventDefault();const t=e.target,me=((e.submitter&&e.submitter.getAttribute("formmethod"))||t.method||"get").toUpperCase(),d=new FormData(t,e.submitter),q=new URLSearchParams();let multi=t.enctype==="multipart/form-data";for(const [k,v] of d)q.append(k,typeof v==="string"?v:v.name);const a=(t.getAttribute("action")||"(this page)");S("note",me==="GET"?"The browser would now ask for:\\nGET "+a+"?"+q:"The browser would now send:\\nPOST "+a+"\\nContent-Type: "+(multi?"multipart/form-data":"application/x-www-form-urlencoded")+"\\n\\n"+(multi?[...d].map(p=>p[0]+": "+(typeof p[1]==="string"?p[1]:"file "+(p[1].name||"(none)")+", "+p[1].size+" bytes")).join("\\n"):q))})})();`;
  const b64 = s => btoa(String.fromCharCode(...new TextEncoder().encode(s)));
  function build(files, page, root, extra = "") {
    const dir = page.includes("/") ? page.replace(/[^/]*$/, "") : "", at = (rel, d) => { const u = new URL(rel, "http://x/" + d); return u.origin === "http://x" ? decodeURIComponent(u.pathname.slice(1)) : ""; };
    const js = (f, seen = []) => "data:text/javascript;base64," + b64(guard(files[f]).replace(/(from\s*|import\s*)(["'])(\.[^"']+)\2/g, (m, a, q, r) => { const t = at(r, f.replace(/[^/]*$/, "")); return files[t] && !seen.includes(t) ? `${a}${q}${js(t, [...seen, f])}${q}` : m; }));
    let h = files[page]; h = h.replace(/<link\b[^>]*>/gi, m => { const r = m.match(/href="([^"]+)"/i), t = r && at(r[1], dir); if (!t || !files[t] || !/stylesheet/i.test(m)) return m; const c = files[t].replace(/url\((["']?)(?!data:|https?:|#)([^)"']+)\1\)/g, (x, q, u) => `url("${new URL(u, root + t)}")`); return m.replace(r[0], `href="data:text/css;base64,${b64(c)}"`); }).replace(/(<script\b[^>]*\bsrc=")([^"]+)(")/gi, (m, a, r, z) => { const t = at(r, dir); return t && files[t] ? a + js(t) + z : m; });
    const data = JSON.stringify(Object.fromEntries(Object.entries(files).filter(([k]) => /\.json$/.test(k)))).replace(/</g, "\\u003c"), add = `<base href="${root + dir}"><script>window.__files=${data};window.__dir=${JSON.stringify(dir)};${INJECT}<\/script>${extra}`; return /<head(\s[^>]*)?>/i.test(h) ? h.replace(/<head(\s[^>]*)?>/i, m => m + add) : /<html[^>]*>/i.test(h) ? h.replace(/<html[^>]*>/i, m => m + add) : /<!doctype[^>]*>/i.test(h) ? h.replace(/<!doctype[^>]*>/i, m => m + add) : add + h;
  }
  function webLab(files, open, root, o = {}) {
    const lab = el("div", "lab"), con = el("div", "con"), frame = el("iframe"), bar = el("div", "bar"); let page = /\.html$/.test(open) ? open : Object.keys(files).find(f => /(^|\/)index\.html$/.test(f)) || Object.keys(files).find(f => /\.html$/.test(f)), t; frame.setAttribute("sandbox", "allow-scripts allow-forms allow-modals"); con.setAttribute("aria-live", "polite"); con.setAttribute("role", "region"); con.setAttribute("aria-label", "Messages from the page"); con.hidden = true; if (page && !o.js) frame.title = "The page you are editing";
    const ed = editor(files, open, w => { if (w === "tab" && /\.html$/.test(ed.cur) && !o.js) page = ed.cur; if (w === "text" && o.onText) o.onText(); if (!o.js) { clearTimeout(t); t = setTimeout(show, 350); } });
    function show() { con.replaceChildren(); con.hidden = !o.js; frame.srcdoc = o.js ? `<!doctype html><meta charset="utf-8"><script>window.__off=0;${INJECT}<\/script><script src="data:text/javascript;base64,${b64(guard(files[ed.cur]))}"><\/script>` : build(files, page, root); }
    addEventListener("message", e => { if (e.source !== frame.contentWindow || !e.data || !e.data.lab) return; const { k, v } = e.data; if (k === "go") { const f = decodeURIComponent(new URL(v, "http://x/" + page).pathname.slice(1)); if (files[f]) { page = f; ed.show(f); show(); } else { con.hidden = false; con.append(el("div", "hint", "This link goes to " + v)); } return; } if (con.childNodes.length > 300) return; con.hidden = false; con.append(el("div", k === "bad" ? "boom" : k === "note" ? "typed" : "", String(v))); });
    if (o.js) { frame.hidden = true; bar.append(btn("Run", show)); } else {
      const w = el("input"), l = el("label"), n = el("span"); w.type = "range"; w.min = 280; w.max = 1200; w.step = 10; w.setAttribute("aria-label", "Width of the page in pixels"); const full = () => Math.round(frame.parentNode ? lab.clientWidth - 32 : 700);
      w.oninput = () => { const x = +w.value, f = full(); frame.style.width = x + "px"; frame.style.maxWidth = "none"; const s = Math.min(1, f / x); frame.style.transform = `scale(${s})`; frame.style.transformOrigin = "0 0"; frame.style.height = 384 / s + "px"; hold.style.height = "384px"; n.textContent = x + " pixels wide"; }; l.append("Width ", w); bar.append(l, n); queueMicrotask(() => requestAnimationFrame(() => { w.value = Math.min(1200, full()); w.oninput(); }));
    }
    const hold = el("div"); hold.style.overflow = "hidden"; hold.append(frame); bar.append(btn(o.resetText || "Undo my changes", () => { ed.reset(); show(); o.onReset && o.onReset(); }, "alt")); if (o.close) bar.append(btn("Close", o.close, "alt")); lab.append(ed.box, bar, hold, con); if (o.js) hold.hidden = false; queueMicrotask(show); return { lab, ed, bar, con };
  }

  /* Tests for a web page. The page opens in a hidden frame of its own, and the test looks at it from the inside. */
  const PROBE = `const $=q=>document.querySelector(q),$$=q=>[...document.querySelectorAll(q)],wait=ms=>new Promise(r=>setTimeout(r,ms)),el_=x=>typeof x==="string"?$(x):x;
const cs=(x,p)=>{const e=el_(x);if(!e)throw new Error("There is no "+x+" on the page.");return getComputedStyle(e)[p]};
const rgb=s=>{const m=String(s).match(/[\\d.]+/g);return m?m.slice(0,3).map(Number):[0,0,0]},alpha=s=>{const m=String(s).match(/[\\d.]+/g)||[];return m.length>3?+m[3]:s==="transparent"?0:1};
const back=x=>{for(let e=el_(x);e;e=e.parentElement){const c=getComputedStyle(e).backgroundColor;if(alpha(c)>0.5)return rgb(c)}return [255,255,255]};
const lum=c=>{const [r,g,b]=c.map(v=>{v/=255;return v<=0.03928?v/12.92:((v+0.055)/1.055)**2.4});return 0.2126*r+0.7152*g+0.0722*b};
const contrast=x=>{const e=el_(x);if(!e)throw new Error("Part of the page is missing.");const a=lum(rgb(getComputedStyle(e).color)),b=lum(back(e));return (Math.max(a,b)+0.05)/(Math.min(a,b)+0.05)};
const before=(e,q)=>{const h=$$(q).filter(x=>(x.compareDocumentPosition(e)&4)&&x.textContent.trim());return h[h.length-1]};
const fields=()=>$$("form input,form select,form textarea").filter(x=>!["submit","reset","hidden","button"].includes(x.type)),ctl=n=>{const f=$("form");if(!f)throw new Error("There is no form on the page.");const c=[...f.elements].filter(x=>x.name===n);return c[0]};
const ok=(c,v)=>{const o=c.value;c.value=v;const r=c.value===v&&c.checkValidity();c.value=o;return r};
const type=(q,v)=>{const e=$(q);if(!e)throw new Error("There is no "+q+" on the page.");e.value=v;for(const k of ["input","change"])e.dispatchEvent(new Event(k,{bubbles:true}))},pick=(q,i)=>{const e=$(q);e.selectedIndex=i;for(const k of ["input","change"])e.dispatchEvent(new Event(k,{bubbles:true}))};
const nm=c=>{const [r,g,b]=c,x=Math.max(r,g,b),n=Math.min(r,g,b),d=x-n;if(d<25)return x<45?"black":x>235?"white":x>190?"light grey":"grey";let h=x===r?((g-b)/d+6)%6:x===g?(b-r)/d+2:(r-g)/d+4;h*=60;return (n>190?"light ":x<110?"dark ":"")+(h<18||h>=335?"red":h<45?"orange":h<70?"yellow":h<165?"green":h<195?"turquoise":h<260?"blue":h<300?"purple":"pink")};
const oc=v=>v===true?"open":v===false?"closed":String(v);
const rules=[];const walk=(L,m)=>{for(const r of L){if(r.selectorText)rules.push({sel:r.selectorText,style:r.style,media:m,text:r.cssText});else if(r.cssRules)walk(r.cssRules,r.conditionText||m)}};
for(const k in files)if(/\\.css$/.test(k)){const s=new CSSStyleSheet();s.replaceSync(files[k]);walk(s.cssRules,"")}for(const s of $$("style")){const c=new CSSStyleSheet();c.replaceSync(s.textContent);walk(c.cssRules,"")}
const has=(re,p)=>rules.some(r=>re.test(r.sel)&&[...r.style].some(x=>x.startsWith(p)));
const dark=()=>{const d=rules.filter(r=>/prefers-color-scheme:\\s*dark/.test(r.media));if(!d.length)return false;const s=document.createElement("style");s.textContent=d.map(r=>r.text).join("\\n");document.head.append(s);return true};`;
  let probes = 0;
  function testPage(files, orig, page, root, t) {
    const key = "p" + ++probes, safe = s => s.replace(/<\/(script)/gi, "<\\/$1").replace(/<!--/g, "<\\!--"), frame = el("iframe"), w = t.width || 800;
    const script = `<script>window.__errs=[];window.focused=[];HTMLElement.prototype.focus=function(){focused.push(this)};addEventListener("error",e=>{if(e.message)__errs.push(e.message.replace(/^Uncaught /,"")+(e.filename.startsWith("data")&&e.lineno?" (line "+e.lineno+" of your script)":""))});addEventListener("unhandledrejection",e=>__errs.push(String(e.reason&&e.reason.message||e.reason)));${t.before || ""};addEventListener("load",async()=>{await new Promise(r=>setTimeout(r,20));const S=(ok,got)=>parent.postMessage({labtest:${JSON.stringify(key)},ok:!!ok,got:got==null?"":String(got),errs:__errs.slice(0,2)},"*");try{const files=${safe(JSON.stringify(files))},orig=${safe(JSON.stringify(orig))};${safe(PROBE)}
const r=await(async()=>{${safe(t.js)}})();Array.isArray(r)?S(r[0],r[1]):S(r,r?"yes":"no")}catch(e){S(false,e&&/^There is no|^Part of|^This loop/.test(e.message)?e.message:"");}});<\/script>`;
    frame.setAttribute("sandbox", "allow-scripts allow-forms"); frame.tabIndex = -1; frame.setAttribute("aria-hidden", "true"); frame.title = "test"; frame.style.cssText = `position:fixed;left:-5000px;top:0;width:${w}px;height:800px;border:0;max-width:none`;
    return new Promise(done => { let timer; const end = r => { clearTimeout(timer); removeEventListener("message", on); frame.remove(); done(r); }, on = e => { if (e.source === frame.contentWindow && e.data && e.data.labtest === key) end(e.data); }; addEventListener("message", on); timer = setTimeout(() => end({ ok: false, got: "", errs: [], slow: true }), 6000); frame.srcdoc = build(files, page, root, script); D.body.append(frame); });
  }

  /* SQL: a real SQLite database in the page. */
  let SQL; const loadSql = () => SQL = SQL || new Promise((ok, no) => { const s = el("script"); s.src = base + "assets/sql/sql-wasm.js"; s.onload = () => initSqlJs({ locateFile: f => base + "assets/sql/" + f }).then(ok, no); s.onerror = () => no(new Error("The database could not be loaded.")); D.head.append(s); });
  const seed = () => fetch(base + "run/22/start.json").then(r => r.json());
  const newDb = async (which, extra) => { const [S, d] = await Promise.all([loadSql(), seed()]), db = new S.Database(); if (which === "taskflow" || which === "linked") db.run(d.taskflow); if (which === "linked") db.run(d.projects); if (which === "cafe") db.run(d.cafe); if (extra) db.run(extra); return db; };
  /* Tests for SQL. The same steps run twice, in two new databases: once with the reader's statements and once with the model answer. */
  async function testSql(mine, model, which, extra, t) {
    const one = async sql => {
      const db = await newDb(which, extra), last = q => { const r = db.exec(q); return r.length ? r[r.length - 1] : { columns: [], values: [] }; }, x = { rows: [], cols: 0 };
      try {
        if (t.setup) db.run(t.setup);
        try { const r = last(sql.replace(/^\s*\..*$/gm, "")); x.rows = r.values; x.cols = r.columns.length; } catch (e) { x.err = e.message; }
        try { db.run("ROLLBACK"); x.open = true; } catch (e) { /* no open transaction: good */ }
        if (x.err) return x;
        try {
          if (t.setup2) db.run(t.setup2);
          if (t.after) { try { db.run(t.after); x.said = "accepted"; } catch (e) { if (!/constraint failed/.test(e.message)) throw e; x.said = "refused"; } }
          if (t.probe) { const r = last(t.probe); x.rows = r.values; x.cols = r.columns.length; delete x.said; }
          if (t.plan) { x.rows = last("EXPLAIN QUERY PLAN " + t.plan).values.map(r => [r[3]]); x.cols = 1; }
        } catch (e) { x.bad = e.message; }
        return x;
      } finally { db.close(); }
    };
    if (t.code) { const ok = new RegExp(t.code, "i").test(mine.replace(/--.*$/gm, "")); return { ok, want: t.want, got: ok ? "yes" : "not yet" }; }
    const a = await one(mine), b = await one(model), cell = c => c === null ? "NULL" : typeof c === "number" ? String(Math.round(c * 1e6) / 1e6) : String(c), text = x => x.said || (x.rows.length ? x.rows.slice(0, 6).map(r => r.map(cell).join(", ")).join("\n") + (x.rows.length > 6 ? `\n… ${x.rows.length} rows` : "") : "no rows");
    const want = text(b); if (a.err) return { ok: false, want, got: "(an error)", note: `The database says: ${a.err}.` }; if (a.bad) return { ok: false, want, got: "(an error)", note: `The test says: ${a.bad}.` };
    const A = a.rows.map(r => JSON.stringify(r.map(cell))), B = b.rows.map(r => JSON.stringify(r.map(cell))), sorted = x => [...x].sort().join("\n"), same = sorted(A) === sorted(B), ok = a.said === b.said && same && (!t.ordered || A.join("\n") === B.join("\n")); let note = "";
    if (!ok && a.open && !t.after) note = "Your transaction never ends, so its changes are lost. Add COMMIT."; else if (!ok && !a.said && !t.probe && !t.plan && a.rows.length && a.cols !== b.cols) note = `Your result has ${a.cols} column${a.cols === 1 ? "" : "s"}, and this task asks for ${b.cols}.`; else if (!ok && same && t.ordered) note = "The rows are right, but their order is not.";
    return { ok, want, got: text(a), note };
  }
  function sqlLab(text, which, o = {}) {
    const lab = el("div", "lab"), files = o.files || { "query.sql": text }, ed = editor(files, "query.sql", w => { if (w === "text" && o.onText) o.onText(); }), out = el("div"), seen = el("div"), bar = el("div", "bar"), pick = el("select"); let db; out.setAttribute("aria-live", "polite");
    [["taskflow", "TaskFlow: Tasks"], ["linked", "TaskFlow: Tasks and Projects"], ["cafe", "Sunny Café: MenuItems, Orders, OrderLines"], ["empty", "An empty database"]].forEach(([v, t]) => { const p = el("option", "", t); p.value = v; pick.append(p); }); pick.value = which; pick.setAttribute("aria-label", "Database");
    const fresh = async () => { const x = await newDb(pick.value, o.extra); if (db) db.close(); db = x; };
    const table = r => { const w = el("div", "tbl"), t = el("table"), h = el("tr"); r.columns.forEach(c => h.append(el("th", "", c))); t.append(h); r.values.slice(0, 100).forEach(v => { const x = el("tr"); v.forEach(c => x.append(el("td", c === null ? "null" : "", c === null ? "NULL" : String(c)))); t.append(x); }); w.tabIndex = 0; w.append(t); return w; };
    async function run() { out.replaceChildren(el("p", "small", "Working…")); try { if (!db || o.fresh) await fresh(); out.replaceChildren(); const q = files["query.sql"]; if (/^\s*\./m.test(q)) { out.append(note("Lines that start with a dot, such as .tables, belong to the sqlite3 program. This box understands SQL only.")); } const before = db.exec("SELECT total_changes()")[0].values[0][0]; const r = db.exec(q.replace(/^\s*\..*$/gm, "")); r.forEach(x => out.append(table(x), el("p", "small", x.values.length + (x.values.length === 1 ? " row" : " rows")))); const ch = db.exec("SELECT total_changes()")[0].values[0][0] - before; if (ch) out.append(note(`${ch} row${ch === 1 ? "" : "s"} added, changed or deleted.`)); if (!r.length && !ch) out.append(note("Done. No rows to show.")); } catch (e) { out.append(note("The database says: " + e.message, 1)); } }
    const note = (t, bad) => { const p = el("div", "probs" + (bad ? "" : " warn")); p.append(el("p", "", t)); return p; };
    pick.onchange = async () => { await fresh(); out.replaceChildren(note("You now have a fresh copy of this database.")); }; if (o.fresh) {
      const look = btn("Look at the tables", async () => { if (look.textContent !== "Look at the tables") { look.textContent = "Look at the tables"; seen.replaceChildren(); return; } const x = await newDb(which, o.extra), names = (x.exec("SELECT name FROM sqlite_master WHERE type = 'table' ORDER BY rowid")[0] || { values: [] }).values; seen.replaceChildren(); names.forEach(([n]) => { const r = x.exec(`SELECT * FROM "${n}"`)[0]; seen.append(el("p", "small", n)); if (r) seen.append(table(r)); }); x.close(); if (!names.length) seen.append(note("This database is empty. It has no tables yet.")); look.textContent = "Hide the tables"; }, "alt");
      bar.append(btn("Run it", run, "alt"), look, btn("Start again", () => { ed.reset(); out.replaceChildren(); o.onReset && o.onReset(); }, "alt"));
    } else bar.append(btn("Run", run), pick, btn("Put the data back", async () => { await fresh(); out.replaceChildren(note("The data is back to how it started.")); }, "alt")); if (o.close) bar.append(btn("Close", o.close, "alt"));
    if (o.examples) { const ex = el("div", "bar"); ex.append("Examples:"); o.examples.forEach(([t, q, w]) => ex.append(btn(t, () => { files["query.sql"] = q; ed.show("query.sql"); if (w && pick.value !== w) { pick.value = w; fresh().then(run); } else run(); }, "alt"))); lab.append(ex); }
    lab.append(ed.box, bar, seen, out); return { lab, run, ed, bar, out };
  }
  function statements(text, a, b) { const L = text.split("\n"); let s = a - 1, e = b - 1; while (s > 0 && !/;\s*(--.*)?$/.test(L[s - 1])) s--; while (e < L.length - 1 && !/;\s*(--.*)?$/.test(L[e])) e++; return L.slice(s, e + 1).join("\n").trim(); }

  window.LAB = { testPage, testSql, locate, HELP,  base, el, btn, csLab, webLab, sqlLab, paint };
  D.addEventListener("click", async e => {
    const b = e.target.closest("[data-act]"); if (!b) return; const fig = b.closest("figure.code"), act = b.dataset.act, path = fig.dataset.path;
    if (act === "copy") { const t = [...fig.querySelectorAll(".l")].map(l => l.textContent).join(""); try { await navigator.clipboard.writeText(t); b.textContent = "Copied"; } catch (x) { b.textContent = "Select the code to copy it"; } setTimeout(() => b.textContent = "Copy", 1800); return; }
    const old = fig.nextElementSibling && fig.nextElementSibling.classList.contains("lab") ? fig.nextElementSibling : null; if (old) { if (old.dataset.kind === "cs") old.go[act](); else old.scrollIntoView({ block: "nearest" }); return; }
    b.disabled = true; try {
      const [ch, top] = path.split("/"); let L; const close = () => { L.lab.remove(); b.focus(); };
      if (act === "run" || act === "step") { const d = await (await fetch(`${base}run/${ch}/${top}.json`)).json(); const rel = path.split("/").slice(2).join("/"); L = csLab(d.files, d.files[rel] ? rel : null, { close }); L.lab.dataset.kind = "cs"; L.lab.go = { run: L.run, step: L.step }; fig.after(L.lab); L[act](); }
      else if (act === "web") { let dir = path.split("/").slice(0, -1), d; while (dir.length > 1) { const r = await fetch(`${base}run/${dir.join("/")}/page.json`); if (r.ok) { d = await r.json(); break; } dir.pop(); } L = webLab(d.files, path.slice(dir.join("/").length + 1), `${base}web/${dir.join("/")}/`, { close }); fig.after(L.lab); }
      else if (act === "js") { const t = await whole(path); L = webLab({ [path.split("/").pop()]: t }, path.split("/").pop(), base, { close, js: 1 }); fig.after(L.lab); }
      else if (act === "sql") { const t = await whole(path), part = statements(t, +fig.dataset.from, +fig.dataset.to); L = sqlLab(/02_seed/.test(path) ? (await whole("22/Sql/01_schema.sql")).trim() + "\n\n" + part + "\n\nSELECT * FROM Tasks;" : part, /cafe_solutions/.test(path) ? "cafe" : /0[12]_|schema|seed|cafe\.sql/.test(path) ? "empty" : /projects/.test(path) ? "taskflow" : "linked", { close }); fig.after(L.lab); L.run(); }
      L.lab.scrollIntoView({ block: "nearest" });
    } catch (x) { const p = el("p", "small", "This could not be loaded. Please check your connection and try again."); fig.after(p); setTimeout(() => p.remove(), 5000); } b.disabled = false;
  });
  const whole = p => fetch(`${base}run/files/${p}.txt`).then(r => { if (!r.ok) throw 0; return r.text(); });
})();
