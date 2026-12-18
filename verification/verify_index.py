from collections import Counter
import csv
from hashlib import sha256
from pathlib import Path
import re
import sys

work = Path(__file__).parent
repo = work.parent
workspace = repo
catalog = list(csv.DictReader((repo / "tools/catalog.csv").open(encoding="utf-8-sig")))
sheet_parts = {
    1: {"Фиксатор"},
    6: {"Скоба"},
    7: {"Основание", "Каркас"},
    8: {"Кронштейн"},
    17: {"Стойка"},
    18: {"Кронштейн"},
    19: {"Кронштейн"},
    20: {"Уголок"},
    23: {"Скоба"},
    27: {"Контакт"},
}
failures = []
def require(condition, problem):
    if not condition:
        failures.append(problem)

expected_hash="81832dea5b6e3dc690aea90a0d6cab4f49236da2c37c587526d6d6a24e54a4c8"
require(sha256((repo / "Postroenie_Sborki_SAPR.pdf").read_bytes()).hexdigest()==expected_hash,
        "PDF источника изменён")
expected_folders = {f'Вариант {row["number"]}' for row in catalog}
actual_folders = {folder.name for folder in workspace.glob("Вариант *") if folder.is_dir()}
require(expected_folders == actual_folders, str(expected_folders ^ actual_folders))
for row in catalog:
    number=int(row["number"])
    folder=workspace / f"Вариант {number}"
    notes=work / f"{number:02}"
    requested=(notes / "parts.txt").read_text(encoding="utf-8-sig").splitlines()
    model_names=set(requested) | {row["name"]}
    require({p.name for p in folder.iterdir()}=={p+".prt" for p in model_names},f"{number} Состав папки")
    result=(notes / "result.txt").read_text(encoding="utf-8-sig",errors="replace")
    lines=result.splitlines()
    require(lines[-2:]==["AUDIT_OK", "FILES_OK"],f"{number} Контрольные строки NX")
    names=Counter(line[5:] for line in lines if line.startswith("PART="))
    require(names==Counter(requested),f"{number} Вхождения {names}")
    required_pairs=len(requested)*(len(requested)-1)//2
    require(len([x for x in lines if x.startswith("PAIR ")])==required_pairs,f"{number} Пар тел")
    require(result.count("Success R/T/IR/IT 0/0/0/0")==len(requested),f"{number} Степени свободы вхождений")
    require("Fixed count: 1" in lines,f"{number} Фиксация базы")
    for fragment in result.split("\nComponent ")[1:]:
        part_name=fragment.splitlines()[0]
        if part_name in sheet_parts.get(number,set()):
            require("SHEET_METAL=True" in fragment and "BEND_STATE=Bent" in fragment,
                    f"{number} Состояние листового металла {part_name}")
    require(not re.search(r"^GEOMETRY_ERROR ",result,re.M),f"{number} Снятие геометрии")
    if result.endswith("FILES_OK\n"):
        print(f'{number:02} · {len(set(requested))} деталей · {len(requested)} вхождений · {required_pairs} пар')
for failure in failures:
    print(failure, file=sys.stderr)
raise SystemExit(bool(failures))
