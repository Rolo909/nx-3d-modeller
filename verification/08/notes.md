# № 8 · Корпус в сборе · стр. 10

- Корпус.prt × 1
- Кронштейн.prt × 1
- Ролик.prt × 1

Крепёж исключён. Резьба не моделируется.
База — корпус 56×70×80 с площадкой от X6, выступом Ø34 и пазом 38×56. Скругление в углах принято R2 по форме. Два М12 по X36, центральное М16 — по номиналам. Кронштейн 60×74, t8, гибы R10 внутрь снаружи до 45+14, ось отверстия Ø17 от верха на 35. Два Ø11 на 45 от плоскости корпуса, высота 14 от низа. Прямой скос с касанием R14, 25 по верху. Ролик Ø42/11 длиной 40 с R3, осевые зазоры (44−40)/2=2.
## Карта видов и положения

XY, YZ, ZX, XZ имеют нормали +Z, +X, +Y, −Y. Координаты в мм. Окружности заданы тройкой (центр, радиус), дуги тремя точками. R — вращение, + и − — добавление и вырез по двум пределам.

## Корпус

SKETCH_000 XZ — ([(6, -40), (56, -40), (56, -28), (20, -28, 18.585786437626904, -27.414213562373096, 20, -26), (18, -26), (18, 26, 18.585786437626904, 27.414213562373096, 20, 26), (20, 28), (56, 28), (56, 40), (6, 40)],). Операции (('+', -35, 35),)

SKETCH_001 YZ — ((0, 0, 17),). Операции (('+', 0, 6),)

SKETCH_002 YZ — ((0, 0, 8),). Операции (('-', 0, 18),)

SKETCH_003 XY — ((36, 0, 6),). Операции (('-', -40, 40),)

## Кронштейн

SKETCH_000 XY — ([(-30, -39), (30, -39), (30, 35), (-30, 35)], (0, 0, 8.5)). Операции (('T', 0, 8),)

Flange 90°, длина 59, внутренний R10, кромки по серединам (30, -2, 8, -30, -2, 8)

SKETCH_001 YZ — ((-25, 45, 5.5), [(-39, 45, -31.87011483656466, 57.19842293628214, -25, 45), (-17.742639695369405, 56.97208091389179), (35, 25), (38, 25), (38, 65), (-42, 65), (-42, 45)]). Операции (('N', 0, 0),)

## Ролик

SKETCH_000 XY — [[(0, 5.5), (0, 18, 0.8786796564403576, 20.121320343559642, 3, 18), (3, 21), (37, 21, 39.121320343559645, 20.121320343559642, 37, 18), (40, 18), (40, 5.5)]]. Операции (('R', 0, 360),)

- Корпус XYZ [0, 0, 0], поворот единичный, Fix

- Кронштейн XYZ [0, 0, 0], поворот [0, -1, 0, 0, 0, 1, -1, 0, 0], Bond с базой

- Ролик XYZ [-45, -20, -25], поворот [0, 1, 0, 0, 0, 1, 1, 0, 0], Bond с базой

## Сверка проекций

На проекциях NX видны две отогнутые полки кронштейна, отверстие на стенке кронштейна и по одному отверстию на каждой полке. Отверстия кронштейна и ролика лежат на одной оси. Временная раздельная обработка двух контуров дала ошибку листового выреза, поэтому в комплекте сохранена прошедшая Audit модель с общим вырезом.

## Проверка после открытия

[Журнал](result.txt) · [Вывод NX](audit.log)

Вхождения 3, прототипы 3, эскизы 7. Все WellConstrained, DOF=0. В сборке одна фиксированная база. Все связи Solved, R/T/IR/IT = 0/0/0/0. Остальные компоненты жёстко связаны с базой через Bond. При изменении размеров посадки не пересчитываются автоматически.

Ниже — измерения NX. BOX содержит минимальные и максимальные координаты X, Y, Z в мм. Данные по цилиндрам, конусам и их осям см. в строках FACE журнала.

- BOX Ролик -66 -20 -46 -24 20 -4
- BOX Кронштейн -59,0000250000918 -30,0050000000001 -39,005 0 30,005 35,005
- BOX Корпус 0 -35 -40 56 35 40

- Кронштейн / Ролик — раздельно
- Корпус / Ролик — раздельно
- Корпус / Кронштейн — касание

### Габариты и проекции

- Ролик по осям детали · 40 × 42 × 42 мм
- Кронштейн по осям детали · 60 × 74 × 59 мм
- Корпус по осям детали · 56 × 70 × 80 мм

[Проекции кромок по данным NX](Виды.png). Положения надписей размеров вынесены на отдельные листы проекций эскизов.

Расстояния между раздельными телами по минимуму NX.

- Кронштейн / Ролик 2,00000000000002 mm
- Корпус / Ролик 24,7055795281057 mm

### История построения

**Ролик**

- LABEL=Value RELATIONS=Horizontal, Vertical, PointOnCurve, EqualRadius, Coincident
- PROFILE=SKETCH_000 curves=12 circles=0 dimensions=4
- Revolve(1) section curves=6

**Кронштейн**

- THICKNESS=8
- BEND_STATE=Bent
- BEND_STATE=Bent
- AdvancedFlange
- AdvancedFlange
- LABEL=Value RELATIONS=PointOnCurve, Vertical, Horizontal, Coincident
- PROFILE=SKETCH_000 curves=5 circles=1 dimensions=4
- LABEL=Value RELATIONS=Tangent, Horizontal, Vertical, Coincident
- PROFILE=SKETCH_001 curves=10 circles=1 dimensions=9
- FLANGES=2 BENDS=0 CONTOUR_FLANGES=0
- SB Tab(1) section curves=5
- SB Normal Cutout(5) section curves=8

**Корпус**

- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, Collinear, EqualRadius, Coincident
- PROFILE=SKETCH_000 curves=18 circles=0 dimensions=6
- LABEL=Value RELATIONS=Coincident
- PROFILE=SKETCH_001 curves=1 circles=1 dimensions=1
- LABEL=Value RELATIONS=Coincident
- PROFILE=SKETCH_002 curves=1 circles=1 dimensions=1
- LABEL=Value RELATIONS=PointOnCurve, Coincident
- PROFILE=SKETCH_003 curves=2 circles=1 dimensions=2
- Extrude(1) section curves=10
- Extrude(3) section curves=1
- Extrude(5) section curves=1
- Extrude(7) section curves=1

### Проверка изменения размеров на временных копиях

V — объём тела до и после в мм³. В журнале DIM приведены имена ведущих размеров.

- EDIT Ролик.prt
- TEST SKETCH_000 VerticalDim p3 12,5 -> 12,52 V=51122,9425046524 -> 51228,0648555489 errors=0 changed=True
- EDIT Кронштейн.prt
- TEST SKETCH_000 VerticalDim p3 39 -> 39,02 V=69502,4290780391 -> 69521,9462455832 errors=0 changed=True
- TEST SKETCH_000 DiameterDim p0 17 -> 17,02 V=69502,4290780391 -> 69498,1539987561 errors=0 changed=True
- TEST_ERROR SKETCH_001 p29 0,02 The input parameter is NULL or invalid.
- TEST_ERROR SKETCH_001 p29 -0,02 The input parameter is NULL or invalid.
- TEST_ERROR SKETCH_001 p29 -2,0069797715 The input parameter is NULL or invalid.
- TEST_ERROR SKETCH_001 p28 0,02 The input parameter is NULL or invalid.
- TEST_ERROR SKETCH_001 p28 -0,02 The input parameter is NULL or invalid.
- TEST_ERROR SKETCH_001 p28 -5 The input parameter is NULL or invalid.
- TEST_ERROR SKETCH_001 p27 0,02 The input parameter is NULL or invalid.
- TEST_ERROR SKETCH_001 p27 -0,02 The input parameter is NULL or invalid.
- TEST_ERROR SKETCH_001 p27 -6,25 The input parameter is NULL or invalid.
- TEST_ERROR SKETCH_001 p26 0,02 The input parameter is NULL or invalid.
- TEST_ERROR SKETCH_001 p26 -0,02 The input parameter is NULL or invalid.
- TEST_ERROR SKETCH_001 p26 -0,75 The input parameter is NULL or invalid.
- TEST_ERROR SKETCH_001 p25 0,02 The input parameter is NULL or invalid.
- TEST_ERROR SKETCH_001 p25 -0,02 The input parameter is NULL or invalid.
- TEST_ERROR SKETCH_001 p25 -0,75 The input parameter is NULL or invalid.
- TEST_ERROR SKETCH_001 p24 0,02 The input parameter is NULL or invalid.
- TEST_ERROR SKETCH_001 p24 -0,02 The input parameter is NULL or invalid.
- TEST_ERROR SKETCH_001 p24 -8,75 The input parameter is NULL or invalid.
- TEST_ERROR SKETCH_001 p23 0,02 The input parameter is NULL or invalid.
- TEST_ERROR SKETCH_001 p23 -0,02 The input parameter is NULL or invalid.
- TEST_ERROR SKETCH_001 p23 -6,25 The input parameter is NULL or invalid.
- TEST_ERROR SKETCH_001 p22 0,02 The input parameter is NULL or invalid.
- TEST_ERROR SKETCH_001 p22 -0,02 The input parameter is NULL or invalid.
- TEST_ERROR SKETCH_001 p22 -3,5000000000775 The input parameter is NULL or invalid.
- TEST_ERROR SKETCH_001 p21 0,02 The input parameter is NULL or invalid.
- TEST_ERROR SKETCH_001 p21 -0,02 The input parameter is NULL or invalid.
- TEST_ERROR SKETCH_001 p21 -2,75 The input parameter is NULL or invalid.
- UNVERIFIED SKETCH_001
- DIAMETER_UNVERIFIED SKETCH_001
- EDIT Корпус.prt
- TEST SKETCH_000 VerticalDim p5 80 -> 80,02 V=130274,247900338 -> 130344,247907357 errors=0 changed=True
- TEST SKETCH_001 DiameterDim p8 34 -> 34,02 V=130274,247900338 -> 130280,658634307 errors=0 changed=True
- TEST SKETCH_002 DiameterDim p11 16 -> 16,02 V=130274,247900338 -> 130265,194458629 errors=0 changed=True
- TEST SKETCH_003 HorizontalDim p15 36 -> 36,02 V=130274,247900338 -> 130274,247900338 errors=0 changed=True
- TEST SKETCH_003 DiameterDim p14 12 -> 12,02 V=130274,247900338 -> 130265,192573673 errors=0 changed=True

Интерактивная проверка читаемости всех размеров и перетаскивания компонентов остаётся открытой. Результаты сопоставления переходов и других мелких элементов приведены в примечаниях.
