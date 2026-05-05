const fs = require('fs');
const path = require('path');
const { marked } = require('marked');

const SRC = process.argv[2];
const OUT_HTML = process.argv[3];

if (!SRC || !OUT_HTML) {
    console.error('usage: node build.js <input.md> <output.html>');
    process.exit(1);
}

let md = fs.readFileSync(SRC, 'utf8');

// Strip Pandoc YAML front matter so it doesn't render as a horizontal rule + dl.
md = md.replace(/^---\n[\s\S]*?\n---\n/, '');

// Configure marked: GFM tables, line-breaks, slugged ids on headings for ToC.
const slugger = (() => {
    const used = new Set();
    return (text) => {
        let s = String(text).toLowerCase()
            .replace(/[^\w\s-]/g, '')
            .replace(/\s+/g, '-')
            .replace(/-+/g, '-')
            .replace(/^-|-$/g, '');
        let out = s, i = 1;
        while (used.has(out)) out = s + '-' + (++i);
        used.add(out);
        return out;
    };
})();

const headings = [];
const renderer = new marked.Renderer();
const baseHeading = renderer.heading.bind(renderer);
renderer.heading = (text, level, raw) => {
    const id = slugger(raw || text);
    headings.push({ level, text: String(raw || text), id });
    return `<h${level} id="${id}">${text}</h${level}>\n`;
};

marked.setOptions({ renderer, gfm: true, breaks: false });

const body = marked.parse(md);

// Build a Table of Contents from headings (skip the implicit title h1).
const tocItems = headings
    .filter(h => h.level >= 1 && h.level <= 3)
    .map(h => `<li class="toc-l${h.level}"><a href="#${h.id}">${escapeHtml(h.text)}</a></li>`)
    .join('\n');

function escapeHtml(s) {
    return s.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;');
}

const css = `
@page {
    size: A4;
    margin: 22mm 18mm 22mm 18mm;
    @bottom-center {
        content: "MGKit — Mobile Game Framework  ·  Page " counter(page) " of " counter(pages);
        font-family: -apple-system, "Segoe UI", Roboto, sans-serif;
        font-size: 9pt;
        color: #888;
    }
}

* { box-sizing: border-box; }

html, body {
    font-family: -apple-system, "Segoe UI", "Helvetica Neue", Arial, sans-serif;
    font-size: 10.5pt;
    line-height: 1.55;
    color: #1f2328;
    margin: 0;
    padding: 0;
    -webkit-print-color-adjust: exact;
    print-color-adjust: exact;
}

.cover {
    text-align: center;
    page-break-after: always;
    padding-top: 4cm;
}

.cover .brand {
    font-size: 16pt;
    color: #5b6268;
    letter-spacing: 0.25em;
    text-transform: uppercase;
    margin-bottom: 0.5cm;
}

.cover .title {
    font-size: 36pt;
    font-weight: 800;
    color: #0d1117;
    line-height: 1.15;
    margin: 0 0 0.5cm 0;
}

.cover .subtitle {
    font-size: 16pt;
    color: #444c56;
    margin-bottom: 2cm;
}

.cover .accent-bar {
    width: 80px;
    height: 4px;
    background: linear-gradient(90deg, #5e8efb, #b48cff);
    margin: 1cm auto 1.5cm auto;
    border-radius: 2px;
}

.cover .meta {
    font-size: 11pt;
    color: #5b6268;
    line-height: 1.8;
}

.cover .meta b { color: #1f2328; }

.toc-page {
    page-break-after: always;
}

.toc-page h2 {
    font-size: 22pt;
    border-bottom: 2px solid #d0d7de;
    padding-bottom: 0.3em;
    margin-bottom: 0.8em;
}

.toc-list {
    list-style: none;
    padding: 0;
    margin: 0;
}

.toc-list li {
    margin: 0.15em 0;
    line-height: 1.5;
}

.toc-list li a {
    color: #1f2328;
    text-decoration: none;
}

.toc-l1 { font-size: 12pt; font-weight: 700; margin-top: 0.6em !important; }
.toc-l2 { padding-left: 1.2em; font-size: 10.5pt; }
.toc-l3 { padding-left: 2.4em; font-size: 10pt; color: #57606a !important; }
.toc-l3 a { color: #57606a !important; }

.body h1 {
    font-size: 22pt;
    font-weight: 800;
    color: #0d1117;
    margin-top: 1.2em;
    margin-bottom: 0.4em;
    padding-bottom: 0.25em;
    border-bottom: 2px solid #d0d7de;
    page-break-before: always;
    page-break-after: avoid;
}

.body h1:first-of-type { page-break-before: auto; }

.body h2 {
    font-size: 16pt;
    font-weight: 700;
    color: #0d1117;
    margin-top: 1.4em;
    margin-bottom: 0.4em;
    padding-bottom: 0.2em;
    border-bottom: 1px solid #eaeef2;
    page-break-after: avoid;
}

.body h3 {
    font-size: 13pt;
    font-weight: 700;
    color: #1f2328;
    margin-top: 1.2em;
    margin-bottom: 0.3em;
    page-break-after: avoid;
}

.body h4 {
    font-size: 11pt;
    font-weight: 700;
    color: #1f2328;
    margin-top: 1em;
    margin-bottom: 0.25em;
    page-break-after: avoid;
}

.body p {
    margin: 0.55em 0;
    text-align: justify;
}

.body a { color: #0969da; text-decoration: none; }

.body strong { font-weight: 700; color: #0d1117; }
.body em { font-style: italic; }

.body ul, .body ol {
    margin: 0.55em 0;
    padding-left: 1.5em;
}

.body li { margin: 0.12em 0; }

.body blockquote {
    margin: 0.8em 0;
    padding: 0.4em 1em;
    color: #57606a;
    border-left: 4px solid #d0d7de;
    background: #f6f8fa;
}

.body code {
    font-family: "JetBrains Mono", "Fira Code", Consolas, "Liberation Mono", monospace;
    font-size: 9.5pt;
    background: #f6f8fa;
    padding: 0.1em 0.35em;
    border-radius: 3px;
    color: #0d1117;
}

.body pre {
    background: #0d1117;
    color: #c9d1d9;
    padding: 12px 14px;
    border-radius: 6px;
    overflow-x: auto;
    font-size: 9pt;
    line-height: 1.5;
    page-break-inside: avoid;
    margin: 0.7em 0;
}

.body pre code {
    background: transparent;
    color: inherit;
    padding: 0;
    font-size: 9pt;
}

.body table {
    border-collapse: collapse;
    width: 100%;
    margin: 0.8em 0;
    page-break-inside: avoid;
    font-size: 9.5pt;
}

.body table th, .body table td {
    border: 1px solid #d0d7de;
    padding: 6px 10px;
    text-align: left;
    vertical-align: top;
}

.body table th {
    background: #f6f8fa;
    font-weight: 700;
}

.body table tr:nth-child(even) td { background: #fbfcfd; }

.body hr {
    border: 0;
    border-top: 1px solid #eaeef2;
    margin: 1.2em 0;
}

.body img { max-width: 100%; }
`;

const html = `<!doctype html>
<html lang="en">
<head>
<meta charset="utf-8">
<title>MGKit — Mobile Game Framework</title>
<style>${css}</style>
</head>
<body>

<section class="cover">
    <div class="brand">Rinval Games</div>
    <div class="accent-bar"></div>
    <h1 class="title">MGKit<br><span style="font-size:0.55em;font-weight:600;color:#444c56;">Mobile Game Framework</span></h1>
    <div class="subtitle">Complete Manual · Version 1.0.0</div>
    <div class="accent-bar"></div>
    <div class="meta">
        <div><b>Unity 2020.3+</b> · TextMeshPro · uGUI · 1125 × 2436</div>
        <div>contact@rinvalai.com · rinvalai.com</div>
    </div>
</section>

<section class="toc-page">
    <h2>Table of Contents</h2>
    <ul class="toc-list">
        ${tocItems}
    </ul>
</section>

<section class="body">
${body}
</section>

</body>
</html>`;

fs.writeFileSync(OUT_HTML, html, 'utf8');
console.log(`wrote ${OUT_HTML}`);
console.log(`headings: ${headings.length}`);
