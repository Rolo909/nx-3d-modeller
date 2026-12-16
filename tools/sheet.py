import csv
import hashlib
import sys
from pathlib import Path

import pypdfium2 as pdf

root = Path(__file__).resolve().parents[1]
source = root / "Postroenie_Sborki_SAPR.pdf"
if hashlib.sha256(source.read_bytes()).hexdigest() != "81832dea5b6e3dc690aea90a0d6cab4f49236da2c37c587526d6d6a24e54a4c8":
    raise ValueError("PDF changed. Verify page mapping first.")
with (root / "tools/catalog.csv").open(encoding="utf-8") as file:
    rows = list(csv.DictReader(file))
if [int(r["number"]) for r in rows] != list(range(1, 28)):
    raise ValueError("Invalid catalog")
doc = pdf.PdfDocument(source)
if len(doc) != 29 or any(int(r["page"]) != int(r["number"]) + 2 for r in rows):
    raise ValueError("Invalid page mapping")
if len(sys.argv) != 2 or sys.argv[1] not in [r["number"] for r in rows]:
    sys.exit("Specify one number 1..27")
n = int(sys.argv[1])
row = rows[n - 1]
dest = root / ".work" / f"{n:02}"
dest.mkdir(parents=True, exist_ok=True)
try:
    page = doc[int(row["page"]) - 1]
    page.render(scale=5).to_pil().save(dest / "sheet.png")
finally:
    doc.close()
print(row, dest / "sheet.png")
