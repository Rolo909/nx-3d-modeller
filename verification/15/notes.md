# № 15 · Корпус в сборе · стр. 17

- Корпус.prt × 1
- Крышка.prt × 1
- Трубка.prt × 1

Крепёж исключён. Резьба не моделируется.
Корпус и крышка Ø76 на 40, общая плоскость X0. Боковая полость Ø30 от Y−10, трубка по Y от −10 до 70, Ø30/22. В корпусе уступы 12×30 под проушины R10 по осям ±50 с Ø11. Основные Ø11 по 50 с выборкой Ø17 глубиной 8 в крышке и шестигранником 16 в корпусе. Глубина шестигранного гнезда 15 мм по разрезу Б–Б. Ширина шестигранника 16 мм, размер между вершинами 17,6 мм. Гайки не добавлены.
## Карта видов и положения

XY, YZ, ZX, XZ имеют нормали +Z, +X, +Y, −Y. Координаты в мм. Окружности заданы тройкой (центр, радиус), дуги тремя точками. R — вращение, + и − — добавление и вырез по двум пределам.

## Корпус

SKETCH_000 YZ — ((0, 0, 38), (0, -25, 5.5), (0, 25, 5.5)). Операции (('+', 0, 40),)

SKETCH_001 ZX — ((0, 0, 15),). Операции (('-', -10, 45),)

SKETCH_002 YZ — ([(-15, -34), (-9.5, -53.1224989991992, 0, -60, 0, -50), (9.5, -53.1224989991992), (15, -34)], (0, -50, 5.5)). Операции (('+', 28, 40),)

SKETCH_003 YZ — ([(-15, 34), (-9.5, 53.1224989991992, 0, 60, 0, 50), (9.5, 53.1224989991992), (15, 34)], (0, 50, 5.5)). Операции (('+', 28, 40),)

SKETCH_004 YZ — ([(0, -33.8), (8, -29.4), (8, -20.6), (0, -16.2), (-8, -20.6), (-8, -29.4)], [(0, 16.2), (8, 20.6), (8, 29.4), (0, 33.8), (-8, 29.4), (-8, 20.6)]). Операции (('-', 25, 40),)

## Крышка

SKETCH_000 YZ — ((0, 0, 38), (0, -25, 5.5), (0, 25, 5.5)). Операции (('+', 0, 40),)

SKETCH_001 ZX — ((0, 0, 15),). Операции (('-', -10, 45),)

SKETCH_002 YZ — ((0, -25, 8.5), (0, 25, 8.5)). Операции (('-', 32, 40),)

## Трубка

SKETCH_000 XY — [[(0, 11), (0, 15), (80, 15), (80, 11)]]. Операции (('R', 0, 360),)

- Корпус XYZ [0, 0, 0], поворот единичный, Fix

- Крышка XYZ [0, 0, 0], поворот [-1, 0, 0, 0, 1, 0, 0, 0, -1], Bond с базой

- Трубка XYZ [0, -10, 0], поворот [0, 1, 0, 0, 0, 1, 1, 0, 0], Bond с базой

## Проверка после открытия

[Журнал](result.txt) · [Вывод NX](audit.log)

Вхождения 3, прототипы 3, эскизы 9. Все WellConstrained, DOF=0. В сборке одна фиксированная база. Все связи Solved, R/T/IR/IT = 0/0/0/0. Остальные компоненты жёстко связаны с базой через Bond. При изменении размеров посадки не пересчитываются автоматически.

Ниже — измерения NX. BOX содержит минимальные и максимальные координаты X, Y, Z в мм. Данные по цилиндрам, конусам и их осям см. в строках FACE журнала.

- BOX Трубка -15 -10 -15 15 70 15
- BOX Крышка -40 -38 -38 0,949327624097548 38 38
- BOX Корпус -0,949327624097548 -38 -60 40 38 60

- Крышка / Трубка — касание
- Корпус / Трубка — касание
- Корпус / Крышка — касание

### Габариты и проекции

- Трубка по осям детали · 80 × 30 × 30 мм
- Крышка по осям детали · 40 × 76 × 76 мм
- Корпус по осям детали · 40 × 76 × 120 мм

[Проекции кромок по данным NX](Виды.png). Положения надписей размеров вынесены на отдельные листы проекций эскизов.

### История построения

**Трубка**

- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, Coincident
- PROFILE=SKETCH_000 curves=5 circles=0 dimensions=3
- Revolve(1) section curves=4

**Крышка**

- LABEL=Value RELATIONS=PointOnCurve, Vertical, EqualRadius, Coincident
- PROFILE=SKETCH_000 curves=6 circles=3 dimensions=3
- LABEL=Value RELATIONS=Coincident
- PROFILE=SKETCH_001 curves=1 circles=1 dimensions=1
- LABEL=Value RELATIONS=PointOnCurve, Vertical, EqualRadius, Coincident
- PROFILE=SKETCH_002 curves=3 circles=2 dimensions=2
- Extrude(1) section curves=3
- Extrude(3) section curves=1
- Extrude(5) section curves=2

**Корпус**

- LABEL=Value RELATIONS=PointOnCurve, Vertical, EqualRadius, Coincident
- PROFILE=SKETCH_000 curves=6 circles=3 dimensions=3
- LABEL=Value RELATIONS=Coincident
- PROFILE=SKETCH_001 curves=1 circles=1 dimensions=1
- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Coincident
- PROFILE=SKETCH_002 curves=7 circles=1 dimensions=6
- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Coincident
- PROFILE=SKETCH_003 curves=7 circles=1 dimensions=6
- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, Collinear, Coincident
- PROFILE=SKETCH_004 curves=22 circles=0 dimensions=5
- Extrude(1) section curves=3
- Extrude(3) section curves=1
- Extrude(5) section curves=5
- Extrude(7) section curves=5
- Extrude(9) section curves=12

### Проверка изменения размеров на временных копиях

V — объём тела до и после в мм³. В журнале DIM приведены имена ведущих размеров.

- EDIT Трубка.prt
- TEST SKETCH_000 VerticalDim p2 4 -> 4,02 V=26138,0508778671 -> 26288,9478562043 errors=0 changed=True
- EDIT Крышка.prt
- TEST SKETCH_000 VerticalDim p2 50 -> 50,02 V=155046,932585475 -> 155046,932585475 errors=0 changed=True
- TEST SKETCH_000 DiameterDim p1 11 -> 11,02 V=155046,932585475 -> 155024,795667001 errors=0 changed=True
- TEST SKETCH_001 DiameterDim p5 30 -> 30,02 V=155046,932585475 -> 155025,025699599 errors=0 changed=True
- TEST SKETCH_002 VerticalDim p9 50 -> 50,02 V=155046,932585475 -> 155046,932585475 errors=0 changed=True
- TEST SKETCH_002 DiameterDim p8 17 -> 17,02 V=155046,932585475 -> 155038,382426909 errors=0 changed=True
- EDIT Корпус.prt
- TEST SKETCH_000 VerticalDim p2 50 -> 50,02 V=162786,856917712 -> 162786,856917712 errors=0 changed=True
- TEST SKETCH_000 DiameterDim p1 11 -> 11,02 V=162786,856917712 -> 162769,562450154 errors=0 changed=True
- TEST SKETCH_001 DiameterDim p5 30 -> 30,02 V=162786,856917712 -> 162764,950031835 errors=0 changed=True
- TEST SKETCH_002 VerticalDim p13 16,00000000009 -> 16,02000000009 V=162786,856917712 -> 162792,733007918 errors=0 changed=True
- TEST SKETCH_002 DiameterDim p9 11 -> 11,02 V=162786,856917712 -> 162782,706245498 errors=0 changed=True
- TEST SKETCH_003 VerticalDim p21 16,00000000009 -> 16,02000000009 V=162786,856917712 -> 162792,733007907 errors=0 changed=True
- TEST SKETCH_003 DiameterDim p17 11 -> 11,02 V=162786,856917712 -> 162782,706245498 errors=0 changed=True
- TEST SKETCH_004 VerticalDim p28 67,6 -> 67,62 V=162786,856917712 -> 162784,456917712 errors=0 changed=True

Интерактивная проверка читаемости всех размеров и перетаскивания компонентов остаётся открытой. Результаты сопоставления переходов и других мелких элементов приведены в примечаниях.
