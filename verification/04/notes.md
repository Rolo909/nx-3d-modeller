# № 4 · Основание в сборе · стр. 6

- Основание.prt × 1
- Корпус.prt × 1
- Крышка.prt × 1

Крепёж исключён. Резьба не моделируется.
База 100×50×60, торцы 10×45°. Разрез А-А и вид сбоку дают переднюю полость 60×30 до высоты 40, верхний паз 30 на глубину 20. М8 → Ø8 сверху на 15 по осям ±40, Y15, поперечные М8 на Z20, X±20. Корпус 60×30×50, совмещение по 35 даёт Z=20−35. Выборки открытые с R8 на глубину 7, Ø9 насквозь. Центральное Ø16. Нижние М8 глубиной 23, резьба на 20 не строится. Крышка 60×30×15, ступени Ø15×7, Ø9, Ø16×5.
## Карта видов и положения

XY, YZ, ZX, XZ имеют нормали +Z, +X, +Y, −Y. Координаты в мм. Окружности заданы тройкой (центр, радиус), дуги тремя точками. R — вращение, + и − — добавление и вырез по двум пределам.

## Основание

SKETCH_000 XZ — ([(-40, 0), (40, 0), (50, 10), (50, 60), (15, 60), (15, 40), (-15, 40), (-15, 60), (-50, 60), (-50, 10)], (-20, 20, 4), (20, 20, 4)). Операции (('+', -50, 0),)

SKETCH_001 XY — ([(-30, 0), (30, 0), (30, 30), (-30, 30)],). Операции (('-', 0, 40),)

SKETCH_002 XY — ((-40, 15, 4), (40, 15, 4)). Операции (('-', 45, 60),)

## Корпус

SKETCH_000 XY — [[(-30, -15), (30, -15), (30, 15), (-30, 15)], (0, 0, 8), (-20, 0, 4), (20, 0, 4)]. Операции (('+', 0, 50, 0, 1), ('-', 0, 23, 2, 3))

SKETCH_001 XZ — [(-20, 35, 4.5), (20, 35, 4.5), [(-30, 27), (-20, 27, -12, 35, -20, 35), (-20, 43), (-30, 43)], [(30, 27), (20, 27, 12, 35, 20, 35), (20, 43), (30, 43)]]. Операции (('-', -15, 15, 0, 1), ('-', 8, 15, 2, 3))

## Крышка

SKETCH_000 XY — [[(-30, -15), (30, -15), (30, 15), (-30, 15)], (-20, 0, 4.5), (20, 0, 4.5), (-20, 0, 7.5), (20, 0, 7.5), (0, 0, 8)]. Операции (('+', 0, 15, 0, 1, 2), ('-', 0, 7, 3, 4), ('-', 10, 15, 5))

- Основание XYZ [0, 0, 0], поворот единичный, Fix

- Корпус XYZ [0, 15, -15], поворот единичный, Bond с базой

- Крышка XYZ [0, 15, -30], поворот единичный, Bond с базой

## Проверка после открытия

[Журнал](result.txt) · [Вывод NX](audit.log)

Вхождения 3, прототипы 3, эскизы 6. Все WellConstrained, DOF=0. В сборке одна фиксированная база. Все связи Solved, R/T/IR/IT = 0/0/0/0. Остальные компоненты жёстко связаны с базой через Bond. При изменении размеров посадки не пересчитываются автоматически.

Ниже — измерения NX. BOX содержит минимальные и максимальные координаты X, Y, Z в мм. Данные по цилиндрам, конусам и их осям см. в строках FACE журнала.

- BOX Крышка -30 0 -30 30 30 -15
- BOX Корпус -30 0 -15 30 30 35
- BOX Основание -50 0 0 50 50 60

- Корпус / Крышка — касание
- Основание / Крышка — раздельно
- Основание / Корпус — касание

### Габариты и проекции

- Крышка по осям детали · 60 × 30 × 15 мм
- Корпус по осям детали · 60 × 30 × 50 мм
- Основание по осям детали · 100 × 50 × 60 мм

[Проекции кромок по данным NX](Виды.png). Положения надписей размеров вынесены на отдельные листы проекций эскизов.

Расстояния между раздельными телами по минимуму NX.

- Основание / Крышка 15 mm

### История построения

**Крышка**

- LABEL=Value RELATIONS=PointOnCurve, Horizontal, EqualRadius, Vertical, Coincident
- PROFILE=SKETCH_000 curves=11 circles=5 dimensions=6
- Extrude(1) section curves=6
- Extrude(2) section curves=2
- Extrude(3) section curves=1

**Корпус**

- LABEL=Value RELATIONS=PointOnCurve, Horizontal, EqualRadius, Vertical, Coincident
- PROFILE=SKETCH_000 curves=10 circles=3 dimensions=5
- LABEL=Value RELATIONS=PointOnCurve, Vertical, Horizontal, EqualRadius, Collinear, Coincident
- PROFILE=SKETCH_001 curves=17 circles=2 dimensions=5
- Extrude(1) section curves=5
- Extrude(2) section curves=2
- Extrude(4) section curves=2
- Extrude(5) section curves=8

**Основание**

- LABEL=Value RELATIONS=Horizontal, PointOnCurve, EqualRadius, Vertical, Collinear, Coincident
- PROFILE=SKETCH_000 curves=15 circles=2 dimensions=9
- LABEL=Value RELATIONS=PointOnCurve, Vertical, Horizontal, Coincident
- PROFILE=SKETCH_001 curves=4 circles=0 dimensions=2
- LABEL=Value RELATIONS=Horizontal, PointOnCurve, EqualRadius, Coincident
- PROFILE=SKETCH_002 curves=4 circles=2 dimensions=3
- Extrude(1) section curves=12
- Extrude(3) section curves=4
- Extrude(5) section curves=2

### Проверка изменения размеров на временных копиях

V — объём тела до и после в мм³. В журнале DIM приведены имена ведущих размеров.

- EDIT Крышка.prt
- TEST SKETCH_000 VerticalDim p5 30 -> 30,02 V=22502,8101163862 -> 22520,8101163862 errors=0 changed=True
- TEST SKETCH_000 DiameterDim p2 16 -> 16,02 V=22502,8101163862 -> 22500,295271467 errors=0 changed=True
- EDIT Корпус.prt
- TEST SKETCH_000 VerticalDim p4 30 -> 30,02 V=71060,8642498434 -> 71120,8642498435 errors=0 changed=True
- TEST SKETCH_000 DiameterDim p1 8 -> 8,02 V=71060,8642498434 -> 71049,288737552 errors=0 changed=True
- TEST SKETCH_001 VerticalDim p13 27 -> 27,02 V=71060,8642498434 -> 71060,8642498434 errors=0 changed=True
- TEST SKETCH_001 DiameterDim p9 9 -> 9,02 V=71060,8642498434 -> 71047,8436049314 errors=0 changed=True
- EDIT Основание.prt
- TEST SKETCH_000 VerticalDim p8 20 -> 20,02 V=189481,416227979 -> 189551,416227979 errors=0 changed=True
- TEST SKETCH_000 DiameterDim p0 8 -> 8,02 V=189481,416227979 -> 189471,350565117 errors=0 changed=True
- TEST SKETCH_001 VerticalDim p12 30 -> 30,02 V=189481,416227979 -> 189435,426847278 errors=0 changed=True
- TEST SKETCH_002 VerticalDim p17 15 -> 15,02 V=189481,416227979 -> 189481,416227979 errors=0 changed=True
- TEST SKETCH_002 DiameterDim p15 8 -> 8,02 V=189481,416227979 -> 189473,866980833 errors=0 changed=True

Интерактивная проверка читаемости всех размеров и перетаскивания компонентов остаётся открытой. Результаты сопоставления переходов и других мелких элементов приведены в примечаниях.
