# Building the manual as a PDF

The package ships **`MGKit-Manual.pdf`** pre-built in this folder, so most buyers won't need to build anything. This file is here for anyone who edits `MGKit-Manual.md` and wants to regenerate the PDF.

## Option 1 — Pandoc (recommended, one command)

The cleanest output. Free.

**Install:**
- Windows: download from https://pandoc.org/installing.html
- macOS: `brew install pandoc` and `brew install --cask basictex` (or `mactex`)
- Linux: `sudo apt install pandoc texlive-xetex`

**Build:**

```bash
cd Assets/Rinval/MGKit/Documentation
pandoc MGKit-Manual.md -o MGKit-Manual.pdf --pdf-engine=xelatex --toc --toc-depth=3 -V geometry:margin=1in -V fontsize=11pt
```

Output: `MGKit-Manual.pdf` next to the markdown file. Includes table of contents, page numbers, hyperlinked section refs.

## Option 2 — Headless Chrome / Edge (no Pandoc needed)

Works on any Windows / macOS / Linux machine that has Chrome or Edge installed. This is how the shipped PDF was built.

**Steps:**

1. Install Node.js (https://nodejs.org). 18+ is fine.
2. From a terminal:

```bash
mkdir mgkit-pdf-build && cd mgkit-pdf-build
npm init -y
npm install marked@12
```

3. Drop the `build.js` script (in this folder, alongside the PDF) into `mgkit-pdf-build/`. Then run:

```bash
node build.js "<path-to>/MGKit-Manual.md" manual.html
```

4. Print the HTML to PDF with headless Chrome:

```bash
# Windows (PowerShell)
& "C:\Program Files\Google\Chrome\Application\chrome.exe" --headless=new --disable-gpu --print-to-pdf=MGKit-Manual.pdf --no-pdf-header-footer "file:///$(Resolve-Path manual.html)"

# macOS
"/Applications/Google Chrome.app/Contents/MacOS/Google Chrome" --headless=new --disable-gpu --print-to-pdf=MGKit-Manual.pdf --no-pdf-header-footer "file://$(pwd)/manual.html"

# Linux
google-chrome --headless=new --disable-gpu --print-to-pdf=MGKit-Manual.pdf --no-pdf-header-footer "file://$(pwd)/manual.html"
```

Output: `MGKit-Manual.pdf` with a styled cover page, ToC, and page numbers in the footer.

## Option 3 — VSCode "Markdown PDF" extension

Easiest if you already use VSCode.

1. Install the **Markdown PDF** extension by yzane.
2. Open `MGKit-Manual.md` in VSCode.
3. Right-click → **Markdown PDF: Export (pdf)**.
4. Output appears next to the source file.

## Option 4 — Typora

Native Markdown editor with one-click PDF export. https://typora.io (free trial, paid).

1. Open `MGKit-Manual.md` in Typora.
2. **File → Export → PDF**.

## Option 5 — Online converter

Paste the markdown into any of:
- https://md2pdf.netlify.app
- https://www.markdowntopdf.com
- https://dillinger.io (then File → Export As → PDF)

Quality is lower than Pandoc / Chrome but acceptable.

## Asset Store requirements

Unity Asset Store accepts both Markdown and PDF for documentation. Either format passes review. We ship both — buyers who want to read on iPad open the PDF, buyers who want to grep / edit use the Markdown.
