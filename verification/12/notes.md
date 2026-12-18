# № 12 · Корпус в сборе · стр. 14

- Корпус.prt × 1
- Втулка.prt × 1
- Пробка.prt × 1

Крепёж исключён. Резьба не моделируется.
Корпус — база. Плита 140×76×10, паз R6 на 20, М8 → Ø8 по 14 и ±23. Опора X105…140 (140−35), R40 со стороны торца, R30 у привалочной плоскости по виду, ребро 10. При расхождении 76 и 2×R40 сохранены оба. 3 отверстия Ø9 с Ø14×8 по Ø48. Втулка длиной 80 от X25 с Ø36, отверстие по номиналу М24 по виду, выступ Ø60 на последние 10, переход к Ø36 по касательной. Пробка заподлицо, М24 → Ø24, Ø10 насквозь, паз 4×5, фаски 1,6.
## Карта видов и положения

XY, YZ, ZX, XZ имеют нормали +Z, +X, +Y, −Y. Координаты в мм. Окружности заданы тройкой (центр, радиус), дуги тремя точками. R — вращение, + и − — добавление и вырез по двум пределам.

## Корпус

SKETCH_000 XY — [[(105, 5), (105, 30), (130, 40), (140, 40), (140, 5)]]. Операции (('R', 0, 360),)

SKETCH_001 XZ — ([(100, -45), (145, -45), (145, 0), (100, 0)],). Операции (('-', -45, 45),)

SKETCH_002 YZ — ([(-38, 10), (38, 10), (38, 55), (-38, 55)],). Операции (('+', 130, 140),)

SKETCH_003 XY — ([(0, -38), (140, -38), (140, 38), (0, 38), (0, 6), (20, 6, 26, 0, 20, 0), (20, -6), (0, -6)], (14, -23, 4), (14, 23, 4)). Операции (('+', 55, 65),)

SKETCH_004 XZ — ([(90, 55), (105, 30), (130, 30), (130, 55)],). Операции (('+', -5, 5),)

SKETCH_005 YZ — [(-20.784609690826528, 12, 4.5), (0, 24, 4.5), (20.784609690826528, 12, 4.5), (-20.784609690826528, 12, 7), (0, 24, 7), (20.784609690826528, 12, 7)]. Операции (('-', 105, 140, 0, 1, 2), ('-', 132, 140, 3, 4, 5))

## Втулка

SKETCH_000 XY — [[(0, 12), (0, 18), (80, 18), (80, 12)]]. Операции (('R', 0, 360),)

SKETCH_001 YZ — ([(-30, 0, 0, 30, 0, 0), (30, 0), (10.8, -14.4, 0, -18, 0, 0), (-10.8, -14.4)], (0, 0, 12)). Операции (('+', 70, 80),)

SKETCH_002 YZ — ((-20.784609690826528, 12, 4), (0, 24, 4), (20.784609690826528, 12, 4)). Операции (('-', 70, 80),)

## Пробка

SKETCH_000 XY — [[(0, 5), (0, 10.4), (1.6, 12), (18.4, 12), (20, 10.4), (20, 5)]]. Операции (('R', 0, 360),)

SKETCH_001 XZ — ([(-1, -2), (5, -2), (5, 2), (-1, 2)],). Операции (('-', -15, 15),)

- Корпус XYZ [0, 0, 0], поворот единичный, Fix

- Втулка XYZ [25, 0, 0], поворот единичный, Bond с базой

- Пробка XYZ [25, 0, 0], поворот единичный, Bond с базой

## Проверка после открытия

[Журнал](result.txt) · [Вывод NX](audit.log)

Вхождения 3, прототипы 3, эскизы 11. Все WellConstrained, DOF=0. В сборке одна фиксированная база. Все связи Solved, R/T/IR/IT = 0/0/0/0. Остальные компоненты жёстко связаны с базой через Bond. При изменении размеров посадки не пересчитываются автоматически.

Ниже — измерения NX. BOX содержит минимальные и максимальные координаты X, Y, Z в мм. Данные по цилиндрам, конусам и их осям см. в строках FACE журнала.

- BOX Пробка 25 -12 -12 45 12 12
- BOX Втулка 25 -30 -18 105 30 30
- BOX Корпус 0 -40 0 140 40 65

- Втулка / Пробка — касание
- Корпус / Пробка — раздельно
- Корпус / Втулка — касание

### Габариты и проекции

- Пробка по осям детали · 20 × 24 × 24 мм
- Втулка по осям детали · 80 × 60 × 48 мм
- Корпус по осям детали · 140 × 80 × 65 мм

[Проекции кромок по данным NX](Виды.png). Положения надписей размеров вынесены на отдельные листы проекций эскизов.

Расстояния между раздельными телами по минимуму NX.

- Корпус / Пробка 43 mm

### История построения

**Пробка**

- LABEL=Value RELATIONS=Horizontal, PointOnCurve, Vertical, Coincident
- PROFILE=SKETCH_000 curves=8 circles=0 dimensions=6
- LABEL=Value RELATIONS=PointOnCurve, Vertical, Horizontal, Coincident
- PROFILE=SKETCH_001 curves=5 circles=0 dimensions=3
- Revolve(1) section curves=6
- Extrude(3) section curves=4

**Втулка**

- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, Coincident
- PROFILE=SKETCH_000 curves=5 circles=0 dimensions=3
- LABEL=Value RELATIONS=Horizontal, Tangent, Coincident
- PROFILE=SKETCH_001 curves=9 circles=1 dimensions=3
- LABEL=Value RELATIONS=Horizontal, PointOnCurve, EqualRadius, Coincident
- PROFILE=SKETCH_002 curves=5 circles=3 dimensions=4
- Revolve(1) section curves=4
- Extrude(3) section curves=5
- Extrude(5) section curves=3

**Корпус**

- LABEL=Value RELATIONS=Horizontal, Vertical, Coincident
- PROFILE=SKETCH_000 curves=6 circles=0 dimensions=6
- LABEL=Value RELATIONS=PointOnCurve, Vertical, Horizontal, Coincident
- PROFILE=SKETCH_001 curves=5 circles=0 dimensions=3
- LABEL=Value RELATIONS=PointOnCurve, Vertical, Horizontal, Coincident
- PROFILE=SKETCH_002 curves=5 circles=0 dimensions=3
- LABEL=Value RELATIONS=PointOnCurve, Vertical, EqualRadius, Collinear, Horizontal, Coincident
- PROFILE=SKETCH_003 curves=15 circles=2 dimensions=7
- LABEL=Value RELATIONS=Horizontal, Vertical, Coincident
- PROFILE=SKETCH_004 curves=5 circles=0 dimensions=5
- LABEL=Value RELATIONS=Horizontal, PointOnCurve, EqualRadius, Coincident
- PROFILE=SKETCH_005 curves=8 circles=6 dimensions=5
- Revolve(1) section curves=5
- Extrude(3) section curves=4
- Extrude(5) section curves=4
- Extrude(7) section curves=10
- Extrude(9) section curves=4
- Extrude(11) section curves=3
- Extrude(12) section curves=3

### Проверка изменения размеров на временных копиях

V — объём тела до и после в мм³. В журнале DIM приведены имена ведущих размеров.

- EDIT Пробка.prt
- TEST SKETCH_000 VerticalDim p5 1,6 -> 1,62 V=7019,6048287963 -> 7046,59138808756 errors=0 changed=True
- TEST SKETCH_001 VerticalDim p10 4 -> 4,02 V=7019,6048287963 -> 7018,20664797708 errors=0 changed=True
- EDIT Втулка.prt
- TEST SKETCH_000 VerticalDim p2 6 -> 6,02 V=54094,3200739833 -> 54257,606452454 errors=0 changed=True
- TEST SKETCH_001 DiameterDim p7 24 -> 24,02 V=54094,3200739833 -> 54094,3200739833 errors=0 changed=False
- TEST SKETCH_001 DiameterDim p7 24 -> 23,98 V=54094,3200739833 -> 54101,8567547593 errors=0 changed=True
- TEST SKETCH_002 VerticalDim p13 12 -> 12,02 V=54094,3200739833 -> 54094,3200739833 errors=0 changed=True
- TEST SKETCH_002 DiameterDim p10 8 -> 8,02 V=54094,3200739833 -> 54086,7708268367 errors=0 changed=True
- EDIT Корпус.prt
- TEST SKETCH_000 VerticalDim p5 10 -> 10,02 V=189679,53053593 -> 189710,921045371 errors=0 changed=True
- TEST SKETCH_001 VerticalDim p10 45 -> 45,02 V=189679,53053593 -> 189679,53053593 errors=0 changed=False
- TEST SKETCH_001 VerticalDim p10 45 -> 44,98 V=189679,53053593 -> 189679,53053593 errors=0 changed=False
- TEST SKETCH_001 VerticalDim p10 45 -> 33,75 V=189679,53053593 -> 192616,691950255 errors=0 changed=True
- TEST SKETCH_002 VerticalDim p15 45 -> 45,02 V=189679,53053593 -> 189679,53053593 errors=0 changed=False
- TEST_ERROR SKETCH_002 p15 -0,02 Update undo happened.
- REBUILD_ERROR 670024 Update undo happened.
- TEST_ERROR SKETCH_002 p15 -11,25 Update undo happened.
- REBUILD_ERROR 670024 Update undo happened.
- TEST SKETCH_002 VerticalDim p14 10 -> 10,02 V=189679,53053593 -> 189679,53053593 errors=0 changed=False
- TEST_ERROR SKETCH_002 p14 -0,02 Update undo happened.
- REBUILD_ERROR 670024 Update undo happened.
- TEST_ERROR SKETCH_002 p14 -2,5 Update undo happened.
- REBUILD_ERROR 670024 Update undo happened.
- TEST SKETCH_002 HorizontalDim p13 76 -> 76,02 V=189679,53053593 -> 189688,035581908 errors=0 changed=True
- TEST SKETCH_003 VerticalDim p24 76 -> 76,02 V=189679,53053593 -> 189707,53053593 errors=0 changed=True
- TEST SKETCH_003 DiameterDim p19 8 -> 8,02 V=189679,53053593 -> 189674,497704499 errors=0 changed=True
- TEST SKETCH_004 VerticalDim p31 25 -> 25,02 V=189679,53053593 -> 189678,031734971 errors=0 changed=True
- TEST SKETCH_005 VerticalDim p38 12 -> 12,02 V=189679,53053593 -> 189679,53053593 errors=0 changed=True
- TEST SKETCH_005 DiameterDim p35 14 -> 14,02 V=189679,53053593 -> 189668,967244792 errors=0 changed=True

Интерактивная проверка читаемости всех размеров и перетаскивания компонентов остаётся открытой. Результаты сопоставления переходов и других мелких элементов приведены в примечаниях.
