# № 20 · Корпус в сборе · стр. 22

- Уголок.prt × 1
- Планка.prt × 1
- Корпус.prt × 1

Крепёж исключён. Резьба не моделируется.
База — корпус Ø70/38×95, лыска Z27=62−35 до X70. Проушины на Ø92, R10, принято радиальное продолжение до Ø70, толщина 14, три Ø9. М8 → Ø8 на X12,42. Уголок на лыске, 65×38×5 с гибом R5, полка 50; паз 9 с R4,5, осевые 15,8. Планка R19, оси крепления 85−12−30 и 85−12 дают смещение −31, отверстия Ø9 и уступ Ø15 на 5. Ø13 в центре дуги.
## Карта видов и положения

XY, YZ, ZX, XZ имеют нормали +Z, +X, +Y, −Y. Координаты в мм. Окружности заданы тройкой (центр, радиус), дуги тремя точками. R — вращение, + и − — добавление и вырез по двум пределам.

## Уголок

SKETCH_000 XY — ([(0, -19), (65, -19), (65, 19), (0, 19)], (12, 0, 4.5), (42, 0, 4.5)). Операции (('T', 0, 5),)

Flange 90°, длина 50, внутренний R5, кромки по серединам (65, 0, 5)

SKETCH_001 YZ — ([(-4.5, 27, 0, 22.5, 0, 27), (4.5, 27), (4.5, 42, 0, 46.5, 0, 42), (-4.5, 42)],). Операции (('N', 0, 0),)

## Планка

SKETCH_000 XY — [[(0, -19), (85, -19), (85, 19), (0, 19, -19, 0, 0, 0)], (0, 0, 6.5), (43, 0, 4.5), (73, 0, 4.5), (43, 0, 7.5), (73, 0, 7.5)]. Операции (('+', 0, 12, 0, 1, 2, 3), ('-', 7, 12, 4, 5))

## Корпус

SKETCH_000 XY — [[(0, 19), (0, 35), (95, 35), (95, 19)]]. Операции (('R', 0, 360),)

SKETCH_001 XZ — ([(-2, 27), (70, 27), (70, 37), (-2, 37)],). Операции (('-', -40, 40),)

SKETCH_002 XY — ((12, 0, 4), (42, 0, 4)). Операции (('-', 15, 32),)

SKETCH_003 YZ — ([(-10, -30), (-10, -46, 0, -56, 0, -46), (10, -46), (10, -30)], (0, -46, 4.5)). Операции (('+', 81, 95),) Поворот плоскости вокруг X на 0°.

SKETCH_004 YZ — ([(-10, -30), (-10, -46, 0, -56, 0, -46), (10, -46), (10, -30)], (0, -46, 4.5)). Операции (('+', 81, 95),) Поворот плоскости вокруг X на 120°.

SKETCH_005 YZ — ([(-10, -30), (-10, -46, 0, -56, 0, -46), (10, -46), (10, -30)], (0, -46, 4.5)). Операции (('+', 81, 95),) Поворот плоскости вокруг X на 240°.

- Корпус XYZ [0, 0, 0], поворот единичный, Fix

- Уголок XYZ [0, 0, 27], поворот единичный, Bond с базой

- Планка XYZ [-31, 0, 32], поворот единичный, Bond с базой

## Сверка проекций

На проекциях NX у корпуса видны три радиальные проушины, два отверстия на лыске и проходной осевой канал. На уголке виден один гиб, продолговатый паз и два отверстия. NX подтвердил контакт планки с уголком и уголка с корпусом.

## Проверка после открытия

[Журнал](result.txt) · [Вывод NX](audit.log)

Вхождения 3, прототипы 3, эскизы 9. Все WellConstrained, DOF=0. В сборке одна фиксированная база. Все связи Solved, R/T/IR/IT = 0/0/0/0. Остальные компоненты жёстко связаны с базой через Bond. При изменении размеров посадки не пересчитываются автоматически.

Ниже — измерения NX. BOX содержит минимальные и максимальные координаты X, Y, Z в мм. Данные по цилиндрам, конусам и их осям см. в строках FACE журнала.

- BOX Планка -50 -19 32 54 19 44
- BOX Уголок 0 -19 27 65,0000000000001 19 77
- BOX Корпус 0 -49,8371685740842 -56 95 49,8371685740842 35

- Уголок / Планка — касание
- Корпус / Планка — раздельно
- Корпус / Уголок — касание

### Габариты и проекции

- Планка по осям детали · 104 × 38 × 12 мм
- Уголок по осям детали · 65 × 38 × 50 мм
- Корпус по осям детали · 95 × 99.674337 × 91 мм

[Проекции кромок по данным NX](Виды.png). Положения надписей размеров вынесены на отдельные листы проекций эскизов.

### История построения

**Планка**

- LABEL=Value RELATIONS=Horizontal, Vertical, EqualRadius, Coincident
- PROFILE=SKETCH_000 curves=13 circles=5 dimensions=7
- Extrude(1) section curves=7
- Extrude(2) section curves=2

**Уголок**

- THICKNESS=5
- BEND_STATE=Bent
- AdvancedFlange
- LABEL=Value RELATIONS=PointOnCurve, Horizontal, EqualRadius, Vertical, Coincident
- PROFILE=SKETCH_000 curves=7 circles=2 dimensions=5
- LABEL=Value RELATIONS=Horizontal, PointOnCurve, EqualRadius, Vertical, Coincident
- PROFILE=SKETCH_001 curves=11 circles=0 dimensions=3
- FLANGES=1 BENDS=0 CONTOUR_FLANGES=0
- SB Tab(1) section curves=6
- SB Normal Cutout(4) section curves=4

**Корпус**

- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, Coincident
- PROFILE=SKETCH_000 curves=5 circles=0 dimensions=3
- LABEL=Value RELATIONS=Vertical, Horizontal, Coincident
- PROFILE=SKETCH_001 curves=5 circles=0 dimensions=4
- LABEL=Value RELATIONS=PointOnCurve, Horizontal, EqualRadius, Coincident
- PROFILE=SKETCH_002 curves=4 circles=2 dimensions=3
- LABEL=Value RELATIONS=Horizontal, PointOnCurve, Vertical, Coincident
- PROFILE=SKETCH_003 curves=8 circles=1 dimensions=4
- LABEL=Value RELATIONS=Horizontal, PointOnCurve, Vertical, Coincident
- PROFILE=SKETCH_004 curves=8 circles=1 dimensions=4
- LABEL=Value RELATIONS=Horizontal, PointOnCurve, Vertical, Coincident
- PROFILE=SKETCH_005 curves=8 circles=1 dimensions=4
- Revolve(1) section curves=4
- Extrude(3) section curves=4
- Extrude(5) section curves=2
- Extrude(7) section curves=5
- Extrude(9) section curves=5
- Extrude(11) section curves=5

### Проверка изменения размеров на временных копиях

V — объём тела до и после в мм³. В журнале DIM приведены имена ведущих размеров.

- EDIT Планка.prt
- TEST SKETCH_000 p6 12 -> 12,02 V=41314,1148273685 -> 41323,2348273685 errors=0 changed=True
- EDIT Уголок.prt
- TEST SKETCH_000 p4 38 -> 38,02 V=18659,1259971548 -> 18669,8040943999 errors=0 changed=True
- TEST SKETCH_001 p16 15 -> 15,02 V=18659,1259971548 -> 18658,2259971548 errors=0 changed=True
- EDIT Корпус.prt
- TEST SKETCH_000 p2 16 -> 16,02 V=253566,895792067 -> 253900,164600218 errors=0 changed=True
- TEST SKETCH_001 p8 10 -> 10,02 V=253566,895792067 -> 253566,895792067 errors=0 changed=False
- TEST SKETCH_001 p7 27 -> 27,02 V=253566,895792067 -> 253627,210167782 errors=0 changed=True
- TEST SKETCH_002 p13 30 -> 30,02 V=253566,895792067 -> 253566,895792155 errors=0 changed=False
- TEST SKETCH_002 p12 12 -> 12,02 V=253566,895792067 -> 253566,895792242 errors=0 changed=False
- TEST SKETCH_002 p11 8 -> 8,02 V=253566,895792067 -> 253562,762392089 errors=0 changed=True
- TEST SKETCH_003 p19 16 -> 16,02 V=253566,895792067 -> 253572,495791231 errors=0 changed=True
- TEST SKETCH_004 p25 16 -> 16,02 V=253566,895792067 -> 253572,495792075 errors=0 changed=True
- TEST SKETCH_005 p31 16 -> 16,02 V=253566,895792067 -> 253572,495792059 errors=0 changed=True

Интерактивная проверка читаемости всех размеров и перетаскивания компонентов остаётся открытой. Результаты сопоставления переходов и других мелких элементов приведены в примечаниях.
