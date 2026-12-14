"""Render the WGAI docs (markdown + slides/ep*.html) to PDF: python3 Docs/WGAI/build_pdf.py

Needs markdown-it-py and a Chromium (headless shell from Playwright's cache, or set CHROME=...).
"""
import glob, os, pathlib, re, subprocess, sys
from markdown_it import MarkdownIt

HERE = pathlib.Path(__file__).resolve().parent
FONT = (HERE / "../../Assets/Art/UI/Fonts/BreeSerif-Regular.ttf").resolve().as_uri()
DOCS = ["PromptLogBook", "NaskahVideo"]

CSS = """
@font-face { font-family: Bree; src: url('%s'); }
@page { size: A4; margin: 16mm 15mm 16mm 15mm; }
* { box-sizing: border-box; }
body { font: 9.3pt/1.4 'Noto Sans', 'Liberation Sans', sans-serif; color: #1d2230; }
h1, h2, h3 { font-family: Bree, serif; font-weight: normal; color: #14213d; break-after: avoid; }
h1 { font-size: 21pt; margin: 0 0 4pt; color: #b3471d; }
h2 { font-size: 14pt; margin: 14pt 0 5pt; padding-bottom: 2pt; border-bottom: 1.5pt solid #e9a23b; }
h3 { font-size: 11pt; margin: 11pt 0 4pt; }
p, ul, ol { margin: 0 0 5pt; }
ul { padding-left: 14pt; }
hr { border: 0; border-top: 0.6pt solid #d8dbe2; margin: 9pt 0; }
table { width: 100%%; border-collapse: collapse; margin: 3pt 0 7pt; font-size: 8.6pt; break-inside: auto; }
tr { break-inside: auto; }
th, td { border: 0.5pt solid #cfd3dc; padding: 3pt 5pt; vertical-align: top; text-align: left; }
th { background: #14213d; color: #fff; font-weight: 600; }
tr:nth-child(even) td { background: #f6f7fa; }
code { font: 8.2pt 'JetBrains Mono', monospace; background: #f0f1f5; padding: 0 2pt; border-radius: 2pt; }
pre { background: #f0f1f5; padding: 6pt 8pt; border-radius: 3pt; font-size: 7.6pt; line-height: 1.3; break-inside: avoid; white-space: pre-wrap; }
pre code { background: none; padding: 0; }
blockquote { margin: 4pt 0 7pt; padding: 4pt 8pt; border-left: 3pt solid #e9a23b; background: #fdf6ea; }
blockquote p { margin: 0; }
code.todo { background: #ffe27a; color: #7a3d00; font-weight: 700; }
a { color: #b3471d; text-decoration: none; }
""" % FONT

# One episode per page: each page can sit next to the recorder.
EPISODE_CSS = "body { font-size: 9pt; } table { font-size: 8.3pt; } h2 { break-before: page; } h2:first-of-type { break-before: auto; } tr { break-inside: avoid; }"


def chrome():
    if os.environ.get("CHROME"):
        return os.environ["CHROME"]
    hits = sorted(glob.glob(os.path.expanduser(
        "~/.cache/ms-playwright/chromium_headless_shell-*/chrome-headless-shell-linux64/chrome-headless-shell")))
    for name in ("chromium", "google-chrome", "chromium-browser"):
        path = subprocess.run(["which", name], capture_output=True, text=True).stdout.strip()
        if path:
            hits.append(path)
    if not hits:
        sys.exit("Chromium not found; set CHROME=/path/to/chrome")
    return hits[-1]


def render(name, browser):
    md = MarkdownIt("commonmark", {"html": False}).enable("table")
    body = md.render((HERE / f"{name}.md").read_text(encoding="utf-8"))
    css = CSS + (EPISODE_CSS if name == "NaskahVideo" else "")
    body = re.sub(r"<code>(\[ISI[^<]*)</code>", r'<code class="todo">\1</code>', body)  # unfilled = loud
    html = HERE / f".{name}.html"
    html.write_text(f"<!doctype html><meta charset=utf-8><title>{name}</title><style>{css}</style>{body}",
                    encoding="utf-8")
    pdf = HERE / f"{name}.pdf"
    subprocess.run([browser, "--headless", "--no-sandbox", "--disable-gpu", "--no-pdf-header-footer",
                    "--allow-file-access-from-files", f"--print-to-pdf={pdf}", html.as_uri()],
                   check=True, capture_output=True)
    html.unlink()
    pages = subprocess.run(["pdfinfo", str(pdf)], capture_output=True, text=True).stdout
    print(pdf.name, re.search(r"Pages:\s+(\d+)", pages).group(1) if "Pages" in pages else "?", "halaman")


def render_slides(browser, ep):
    """slides/ep1.html -> SlideEp1.pdf + slides/ep1/slide-N.png (1920x1080)."""
    src, pdf, out = HERE / "slides" / f"{ep}.html", HERE / f"Slide{ep.capitalize()}.pdf", HERE / "slides" / ep
    subprocess.run([browser, "--headless", "--no-sandbox", "--disable-gpu", "--no-pdf-header-footer",
                    "--allow-file-access-from-files", f"--print-to-pdf={pdf}", src.as_uri()],
                   check=True, capture_output=True)
    out.mkdir(exist_ok=True)
    for old in out.glob("slide-*.png"):
        old.unlink()
    subprocess.run(["pdftoppm", "-r", "96", "-png", str(pdf), str(out / "slide")], check=True)
    print(pdf.name, len(list(out.glob("slide-*.png"))), "slide")


if __name__ == "__main__":
    b = chrome()
    eps = sorted(p.stem for p in (HERE / "slides").glob("ep*.html"))
    for d in sys.argv[1:] or DOCS + eps:
        render_slides(b, d) if d.startswith("ep") else render(d, b)
