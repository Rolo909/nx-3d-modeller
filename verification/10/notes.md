# № 10 · Корпус в сборе · стр. 12

- Основание.prt × 1
- Корпус.prt × 1
- Крышка.prt × 1
- Пластина.prt × 1

Крепёж исключён. Резьба не моделируется.
Основание — база. Профиль Ø86 до X10, Ø100 до X40. Каналы Ø60 до 25, Ø20, посадка под пластину Ø74, ширина 30, глубина 4. Проушины с центрами ±62, Ø13, R13, толщина 12. Уточнить литейные переходы. Пластина 4×30 со срезами от Ø74, отверстие Ø14. Корпус с X−30, Ø100, камера Ø60, расточка Ø86 до X10. Четыре М8 на Ø80 глубиной 23, нарезка 16 не строится. Крышка от X−40 с зенковками Ø16,5 под 90° и Ø9, центральное Ø10.
## Карта видов и положения

XY, YZ, ZX, XZ имеют нормали +Z, +X, +Y, −Y. Координаты в мм. Окружности заданы тройкой (центр, радиус), дуги тремя точками. R — вращение, + и − — добавление и вырез по двум пределам.

## Основание

SKETCH_000 XY — [[(0, 30), (0, 43), (10, 43), (10, 50), (40, 50), (40, 10), (25, 10), (25, 30)]]. Операции (('R', 0, 360),)

SKETCH_001 YZ — ([(-15, -33.823069050575526, 0, -37, 0, 0), (15, -33.823069050575526), (15, 33.823069050575526, 0, 37, 0, 0), (-15, 33.823069050575526)],). Операции (('-', 0, 4),)

SKETCH_002 YZ — ([(-40.12046117365403, -29.838709677419356), (-10.431319905150046, -69.75806451612904, 0, -75, 0, -62), (10.431319905150046, -69.75806451612904), (40.12046117365403, -29.838709677419356)], (0, -62, 6.5)). Операции (('+', 28, 40),) Поворот плоскости вокруг X на 0°.

SKETCH_003 YZ — ([(-40.12046117365403, -29.838709677419356), (-10.431319905150046, -69.75806451612904, 0, -75, 0, -62), (10.431319905150046, -69.75806451612904), (40.12046117365403, -29.838709677419356)], (0, -62, 6.5)). Операции (('+', 28, 40),) Поворот плоскости вокруг X на 180°.

## Корпус

SKETCH_000 XY — [[(0, 30), (0, 50), (40, 50), (40, 43), (30, 43), (30, 30)]]. Операции (('R', 0, 360),)

SKETCH_001 YZ — ((40, 0, 4.0), (-40, 0, 4.0), (0, 40, 4.0), (0, -40, 4.0)). Операции (('-', 0, 23),)

## Крышка

SKETCH_000 XY — [[(0, 5), (0, 50), (10, 50), (10, 5)]]. Операции (('R', 0, 360),)

SKETCH_001 YZ — ((40, 0, 4.5), (-40, 0, 4.5), (0, 40, 4.5), (0, -40, 4.5)). Операции (('-', 0, 10),)

SKETCH_002 XY — [[(0, -35.5), (0, -31.75), (3.75, -35.5)]]. Операции (('RC', -40, 360),)

SKETCH_003 XY — [[(0, 44.5), (0, 48.25), (3.75, 44.5)]]. Операции (('RC', 40, 360),)

SKETCH_004 XZ — [[(0, -35.5), (0, -31.75), (3.75, -35.5)]]. Операции (('RC', -40, 360),)

SKETCH_005 XZ — [[(0, 44.5), (0, 48.25), (3.75, 44.5)]]. Операции (('RC', 40, 360),)

## Пластина

SKETCH_000 YZ — ([(-15, -33.823069050575526, 0, -37, 0, 0), (15, -33.823069050575526), (15, 33.823069050575526, 0, 37, 0, 0), (-15, 33.823069050575526)], (0, 0, 7)). Операции (('+', 0, 4),)

- Основание XYZ [0, 0, 0], поворот единичный, Fix

- Корпус XYZ [-30, 0, 0], поворот единичный, Bond с базой

- Крышка XYZ [-40, 0, 0], поворот единичный, Bond с базой

- Пластина XYZ [0, 0, 0], поворот единичный, Bond с базой

## Сверка проекций

На проекциях NX у основания видны две проушины на противоположных сторонах, центральное отверстие и выборка под пластину. Крышка и корпус имеют четыре отверстия по окружности. Контакты корпуса с крышкой, основанием и пластиной подтверждены в NX.

## Проверка после открытия

[Журнал](result.txt) · [Вывод NX](audit.log)

Вхождения 4, прототипы 4, эскизы 13. Все WellConstrained, DOF=0. В сборке одна фиксированная база. Все связи Solved, R/T/IR/IT = 0/0/0/0. Остальные компоненты жёстко связаны с базой через Bond. При изменении размеров посадки не пересчитываются автоматически.

Ниже — измерения NX. BOX содержит минимальные и максимальные координаты X, Y, Z в мм. Данные по цилиндрам, конусам и их осям см. в строках FACE журнала.

- BOX Пластина 0 -15 -37 4 15 37
- BOX Крышка -40 -50 -50 -30 50 50
- BOX Корпус -30 -50 -50 10 50 50
- BOX Основание 0 -50 -75 40 50 75

- Крышка / Пластина — раздельно
- Корпус / Пластина — касание
- Корпус / Крышка — касание
- Основание / Пластина — касание
- Основание / Крышка — раздельно
- Основание / Корпус — касание

### Габариты и проекции

- Пластина по осям детали · 4 × 30 × 74 мм
- Крышка по осям детали · 10 × 100 × 100 мм
- Корпус по осям детали · 40 × 100 × 100 мм
- Основание по осям детали · 40 × 100 × 150 мм

[Проекции кромок по данным NX](Виды.png). Положения надписей размеров вынесены на отдельные листы проекций эскизов.

### История построения

**Пластина**

- LABEL=Value RELATIONS=PointOnCurve, Vertical, EqualRadius, Coincident
- PROFILE=SKETCH_000 curves=7 circles=1 dimensions=3
- Extrude(1) section curves=5

**Крышка**

- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, Coincident
- PROFILE=SKETCH_000 curves=5 circles=0 dimensions=3
- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, EqualRadius, Coincident
- PROFILE=SKETCH_001 curves=6 circles=4 dimensions=3
- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, Coincident
- PROFILE=SKETCH_002 curves=4 circles=0 dimensions=3
- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, Coincident
- PROFILE=SKETCH_003 curves=4 circles=0 dimensions=3
- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, Coincident
- PROFILE=SKETCH_004 curves=4 circles=0 dimensions=3
- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, Coincident
- PROFILE=SKETCH_005 curves=4 circles=0 dimensions=3
- Revolve(1) section curves=4
- Extrude(3) section curves=4
- Revolve(5) section curves=3
- Revolve(7) section curves=3
- Revolve(9) section curves=3
- Revolve(11) section curves=3

**Корпус**

- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, Coincident
- PROFILE=SKETCH_000 curves=7 circles=0 dimensions=5
- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, EqualRadius, Coincident
- PROFILE=SKETCH_001 curves=6 circles=4 dimensions=3
- Revolve(1) section curves=6
- Extrude(3) section curves=4

**Основание**

- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, Coincident
- PROFILE=SKETCH_000 curves=9 circles=0 dimensions=7
- LABEL=Value RELATIONS=PointOnCurve, Vertical, EqualRadius, Coincident
- PROFILE=SKETCH_001 curves=6 circles=0 dimensions=2
- LABEL=Value RELATIONS=Tangent, PointOnCurve, Horizontal, Coincident
- PROFILE=SKETCH_002 curves=6 circles=1 dimensions=5
- LABEL=Value RELATIONS=Tangent, PointOnCurve, Horizontal, Coincident
- PROFILE=SKETCH_003 curves=6 circles=1 dimensions=5
- Revolve(1) section curves=8
- Extrude(3) section curves=4
- Extrude(5) section curves=5
- Extrude(7) section curves=5

### Проверка изменения размеров на временных копиях

V — объём тела до и после в мм³. В журнале DIM приведены имена ведущих размеров.

- EDIT Пластина.prt
- TEST SKETCH_000 p2 30 -> 30,02 V=8014,62484158098 -> 8020,03617684046 errors=0 changed=True
- EDIT Крышка.prt
- TEST SKETCH_000 p2 45 -> 45,02 V=74193,6192530442 -> 74256,4636724866 errors=0 changed=True
- TEST SKETCH_001 p7 80 -> 80,02 V=74193,6192530442 -> 74194,2941980531 errors=0 changed=True
- TEST SKETCH_002 p12 3,75 -> 3,77 V=74193,6192530442 -> 74194,9668775454 errors=0 changed=True
- TEST SKETCH_003 p17 3,75 -> 3,77 V=74193,6192530442 -> 74191,9683461048 errors=0 changed=True
- TEST SKETCH_004 p22 3,75 -> 3,77 V=74193,6192530442 -> 74194,9668775454 errors=0 changed=True
- TEST SKETCH_005 p27 3,75 -> 3,77 V=74193,6192530442 -> 74191,9683461047 errors=0 changed=True
- EDIT Корпус.prt
- TEST SKETCH_000 p4 7 -> 7,02 V=166623,791161095 -> 166875,168838865 errors=0 changed=True
- TEST SKETCH_001 p9 80 -> 80,02 V=166623,791161095 -> 166623,791161096 errors=0 changed=False
- TEST SKETCH_001 p8 80 -> 80,02 V=166623,791161095 -> 166623,791161095 errors=0 changed=False
- TEST SKETCH_001 p7 8 -> 8,02 V=166623,791161095 -> 166600,640136513 errors=0 changed=True
- EDIT Основание.prt
- TEST SKETCH_000 p6 7 -> 7,02 V=236500,12957255 -> 236644,855685808 errors=0 changed=True
- TEST SKETCH_001 p10 30 -> 30,02 V=236500,12957255 -> 236498,874696515 errors=0 changed=True
- TEST SKETCH_002 p17 32,16129032349 -> 32,18129032349 V=236500,12957255 -> 236512,26222322 errors=0 changed=True
- TEST SKETCH_003 p24 32,16129032349 -> 32,18129032349 V=236500,12957255 -> 236512,262223217 errors=0 changed=True

Интерактивная проверка читаемости всех размеров и перетаскивания компонентов остаётся открытой. Результаты сопоставления переходов и других мелких элементов приведены в примечаниях.
