# № 25 · Корпус в сборе · стр. 27

- Корпус.prt × 1
- Крышка.prt × 1
- Пластина.prt × 1

Крепёж исключён. Резьба не моделируется.
Корпус длиной 125. Внутренний торец X=10 (125−115), буртик до 25. Ø110, лыску снизу до X70 на 2=110−108. Отверстия на 20,60 сверху М10 и снизу М12×1,25 по номиналам. Крышка от X105 (125−20) длиной 52, М100×1,5 → Ø100, проточки Ø97,8 и Ø100,7. Для мелких радиусов проточек необходима отдельная проверка. Пластина 85×60, R55, 15 по краям и 10 посередине, принимаю полки до ширины 60. Межосевое 35 против 40 на корпусе, совмещена первая ось, вторая со смещением 5 мм.
## Карта видов и положения

XY, YZ, ZX, XZ имеют нормали +Z, +X, +Y, −Y. Координаты в мм. Окружности заданы тройкой (центр, радиус), дуги тремя точками. R — вращение, + и − — добавление и вырез по двум пределам.

## Корпус

SKETCH_000 XY — [[(0, 15), (0, 55), (105, 55), (105, 48.9), (109, 48.9), (110.1, 50), (123.4, 50), (125, 48.4), (125, 42.5), (10, 42.5), (10, 25), (25, 25), (25, 15)]]. Операции (('R', 0, 360),)

SKETCH_001 XZ — ([(-2, -60), (70, -60), (70, -53), (-2, -53)],). Операции (('-', -60, 60),)

SKETCH_002 XY — ((20, 0, 5), (60, 0, 5)). Операции (('-', 35, 60),)

SKETCH_003 XY — ((20, 0, 6), (60, 0, 6)). Операции (('-', -60, -35),)

## Крышка

SKETCH_000 XY — [[(0, 51.6), (0, 55), (22, 55), (52, 30), (52, 10), (30, 10), (30, 20), (20, 20), (20, 50.35), (14, 50.35), (13.65, 50), (1.6, 50)]]. Операции (('R', 0, 360),)

## Пластина

SKETCH_000 YZ — ([(-30, 50), (-22.9128784747792, 50, 0, 55, 0, 0), (22.9128784747792, 50), (30, 50), (30, 65), (-30, 65)],). Операции (('+', 0, 85),)

SKETCH_001 XY — ((25, 0, 5.5), (60, 0, 5.5)). Операции (('-', 48, 66),)

SKETCH_002 ZX — [[(60.5, 30.5), (65, 35), (65, 30.5)]]. Операции (('RC', 25, 360),)

SKETCH_003 ZX — [[(60.5, 65.5), (65, 70), (65, 65.5)]]. Операции (('RC', 60, 360),)

- Корпус XYZ [0, 0, 0], поворот единичный, Fix

- Крышка XYZ [105, 0, 0], поворот единичный, Bond с базой

- Пластина XYZ [-5, 0, 0], поворот единичный, Bond с базой

В модели у проточек корпуса и крышки сохранены диаметры и ширины. Малые сопряжения R0,5, R1 и R1,6 в деталях A упрощены. Несогласованность шага отверстий 40 и 35 мм даёт смещение второй оси на 5 мм.

## Проверка после открытия

[Журнал](result.txt) · [Вывод NX](audit.log)

Вхождения 3, прототипы 3, эскизы 9. Все WellConstrained, DOF=0. В сборке одна фиксированная база. Все связи Solved, R/T/IR/IT = 0/0/0/0. Остальные компоненты жёстко связаны с базой через Bond. При изменении размеров посадки не пересчитываются автоматически.

Ниже — измерения NX. BOX содержит минимальные и максимальные координаты X, Y, Z в мм. Данные по цилиндрам, конусам и их осям см. в строках FACE журнала.

- BOX Пластина -5 -30 50 80 30 65
- BOX Крышка 105 -55 -55 157 55 55
- BOX Корпус 0 -55 -55 125 55 55

- Крышка / Пластина — раздельно
- Корпус / Пластина — касание
- Корпус / Крышка — касание

### Габариты и проекции

- Пластина по осям детали · 85 × 60 × 15 мм
- Крышка по осям детали · 52 × 110 × 110 мм
- Корпус по осям детали · 125 × 110 × 110 мм

[Проекции кромок по данным NX](Виды.png). Положения надписей размеров вынесены на отдельные листы проекций эскизов.

Расстояния между раздельными телами по минимуму NX.

- Крышка / Пластина 25 mm

### История построения

**Пластина**

- LABEL=Value RELATIONS=PointOnCurve, Vertical, Horizontal, Collinear, Coincident
- PROFILE=SKETCH_000 curves=8 circles=0 dimensions=4
- LABEL=Value RELATIONS=PointOnCurve, Horizontal, EqualRadius, Coincident
- PROFILE=SKETCH_001 curves=4 circles=2 dimensions=3
- LABEL=Value RELATIONS=Horizontal, Vertical, Coincident
- PROFILE=SKETCH_002 curves=4 circles=0 dimensions=4
- LABEL=Value RELATIONS=Horizontal, Vertical, Coincident
- PROFILE=SKETCH_003 curves=4 circles=0 dimensions=4
- Extrude(1) section curves=6
- Extrude(3) section curves=2
- Revolve(5) section curves=3
- Revolve(7) section curves=3

**Крышка**

- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, Coincident
- PROFILE=SKETCH_000 curves=13 circles=0 dimensions=14
- Revolve(1) section curves=12

**Корпус**

- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, Coincident
- PROFILE=SKETCH_000 curves=14 circles=0 dimensions=14
- LABEL=Value RELATIONS=Vertical, Horizontal, Coincident
- PROFILE=SKETCH_001 curves=5 circles=0 dimensions=4
- LABEL=Value RELATIONS=PointOnCurve, Horizontal, EqualRadius, Coincident
- PROFILE=SKETCH_002 curves=4 circles=2 dimensions=3
- LABEL=Value RELATIONS=PointOnCurve, Horizontal, EqualRadius, Coincident
- PROFILE=SKETCH_003 curves=4 circles=2 dimensions=3
- Revolve(1) section curves=13
- Extrude(3) section curves=4
- Extrude(5) section curves=2
- Extrude(7) section curves=2

### Проверка изменения размеров на временных копиях

V — объём тела до и после в мм³. В журнале DIM приведены имена ведущих размеров.

- EDIT Пластина.prt
- TEST SKETCH_000 VerticalDim p3 15 -> 15,02 V=60588,8184584776 -> 60687,0171322196 errors=0 changed=True
- TEST SKETCH_001 HorizontalDim p8 35 -> 35,02 V=60588,8184584776 -> 60589,8066397959 errors=0 changed=True
- TEST SKETCH_001 DiameterDim p6 11 -> 11,02 V=60588,8184584776 -> 60584,914743408 errors=0 changed=True
- TEST SKETCH_002 VerticalDim p14 4,5 -> 4,52 V=60588,8184584776 -> 60586,413255142 errors=0 changed=True
- TEST SKETCH_003 VerticalDim p20 4,5 -> 4,52 V=60588,8184584776 -> 60586,413255142 errors=0 changed=True
- EDIT Крышка.prt
- TEST SKETCH_000 VerticalDim p13 3,4 -> 3,42 V=206571,530540004 -> 206811,588431124 errors=0 changed=True
- EDIT Корпус.prt
- TEST SKETCH_000 VerticalDim p13 5 -> 5,02 V=505068,919166274 -> 505749,848178798 errors=0 changed=True
- TEST SKETCH_001 VerticalDim p19 7 -> 7,02 V=505068,919166274 -> 505068,919166274 errors=0 changed=False
- TEST SKETCH_001 VerticalDim p19 7 -> 6,98 V=505068,919166274 -> 505068,919166274 errors=0 changed=False
- TEST SKETCH_001 VerticalDim p19 7 -> 5,25 V=505068,919166274 -> 505068,919166274 errors=0 changed=False
- TEST SKETCH_001 VerticalDim p18 53 -> 53,02 V=505068,919166274 -> 505105,44554859 errors=0 changed=True
- TEST SKETCH_002 HorizontalDim p24 40 -> 40,02 V=505068,919166274 -> 505068,919166233 errors=0 changed=True
- TEST SKETCH_002 DiameterDim p22 10 -> 10,02 V=505068,919166274 -> 505061,03614 errors=0 changed=True
- TEST SKETCH_003 HorizontalDim p29 40 -> 40,02 V=505068,919166274 -> 505068,919166182 errors=0 changed=True
- TEST SKETCH_003 DiameterDim p27 12 -> 12,02 V=505068,919166274 -> 505060,835072108 errors=0 changed=True

Интерактивная проверка читаемости всех размеров и перетаскивания компонентов остаётся открытой. Результаты сопоставления переходов и других мелких элементов приведены в примечаниях.
