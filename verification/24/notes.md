# № 24 · Корпус в сборе · стр. 26

- Корпус.prt × 1
- Фланец.prt × 1
- Поршень.prt × 1
- Кольцо.prt × 1

Крепёж исключён. Резьба не моделируется.
Корпус — база. Цилиндр Ø50/40 длина 120, передний фланец Ø80 на 10 с четырьмя М8 по Ø60. Сзади квадрат 60×60 R7,5 с Ø9 по 45. Патрубок на X85 до Z50, наружный Ø32, Ø20 с Ø30×4, фланец Ø54, М6 на Ø42. Фланец 2 от X−10, М16, Ø25, Ø38, Ø9 и Ø15×6. Поршень X−70…30 до упора, шток Ø12, М16 → Ø16, канавка Ø34 шириной 3,3 между 93,7 и 97, малые радиусы инструмента и уклон требуют сверки. Уплотнение свободное, тип 034-038-25, внутренний Ø33, сечение 2,5 по ГОСТ 9833-73, табл. размеров https://meganorm.ru/mega_doc/norm/gost_gosudarstvennyj-standart/8/gost_9833-73_gosudarstvennyy_standart_soyuza_ssr_koltsa.html . Ожидается натяг 0,5 мм на радиус, деформация не моделируется.
## Карта видов и положения

XY, YZ, ZX, XZ имеют нормали +Z, +X, +Y, −Y. Координаты в мм. Окружности заданы тройкой (центр, радиус), дуги тремя точками. R — вращение, + и − — добавление и вырез по двум пределам.

## Корпус

SKETCH_000 XY — [[(0, 20), (0, 40), (10, 40), (10, 25), (120, 25), (120, 20)]]. Операции (('R', 0, 360),)

SKETCH_001 YZ — ((30, 0, 4.0), (-30, 0, 4.0), (0, 30, 4.0), (0, -30, 4.0)). Операции (('-', 0, 10),)

SKETCH_002 YZ — ([(-22.5, -30.0), (22.5, -30.0, 27.803300858899107, -27.803300858899107, 22.5, -22.5), (30.0, -22.5), (30.0, 22.5, 27.803300858899107, 27.803300858899107, 22.5, 22.5), (22.5, 30.0), (-22.5, 30.0, -27.803300858899107, 27.803300858899107, -22.5, 22.5), (-30.0, 22.5), (-30.0, -22.5, -27.803300858899107, -27.803300858899107, -22.5, -22.5)], (0, 0, 20), (-22.5, -22.5, 4.5), (-22.5, 22.5, 4.5), (22.5, -22.5, 4.5), (22.5, 22.5, 4.5)). Операции (('+', 110, 120),)

SKETCH_003 XY — ((85, 0, 16),). Операции (('+', 20, 42),)

SKETCH_004 XY — ((85, 0, 27),). Операции (('+', 42, 50),)

SKETCH_005 XY — [(85, 0, 10), (85, 0, 15), (106, 0, 3.0), (64, 0, 3.0), (85, 21, 3.0), (85, -21, 3.0)]. Операции (('-', 0, 50, 0), ('-', 46, 50, 1), ('-', 42, 50, 2, 3, 4, 5))

## Фланец

SKETCH_000 XY — [[(0, 8), (0, 40), (10, 40), (10, 19), (27, 19), (30, 16), (30, 12.5), (14, 12.5), (14, 8)]]. Операции (('R', 0, 360),)

SKETCH_001 YZ — [(30, 0, 4.5), (-30, 0, 4.5), (0, 30, 4.5), (0, -30, 4.5), (30, 0, 7.5), (-30, 0, 7.5), (0, 30, 7.5), (0, -30, 7.5)]. Операции (('-', 0, 10, 0, 1, 2, 3), ('-', 0, 6, 4, 5, 6, 7))

## Поршень

SKETCH_000 XY — [[(0, 0), (0, 5), (1, 6), (20, 6), (22, 8), (90, 8), (90, 18), (91, 19), (93.7, 19), (93.7, 17), (97, 17), (97, 19), (99, 19), (100, 18), (100, 0)]]. Операции (('R', 0, 360),)

SKETCH_001 XY — ((6, 0, 2.5),). Операции (('-', -8, 8),)

## Кольцо

SKETCH_000 XY — [(0, 17.75, 1.25)]. Операции (('R', 0, 360),)

- Корпус XYZ [0, 0, 0], поворот единичный, Fix

- Фланец XYZ [-10, 0, 0], поворот единичный, Bond с базой

- Поршень XYZ [-70, 0, 0], поворот единичный, Bond с базой

- Кольцо XYZ [25.35, 0, 0], поворот единичный, Bond с базой

## Сверка проекций

По видам NX сверены два торцевых фланца, поперечный патрубок, осевая канавка поршня и четыре вхождения. Свободное уплотнение сечением 2,5 мм пересекается с поршнем в канавке. См. размеры и допущение о недеформированном кольце выше.

## Проверка после открытия

[Журнал](result.txt) · [Вывод NX](audit.log)

Вхождения 4, прототипы 4, эскизы 11. Все WellConstrained, DOF=0. В сборке одна фиксированная база. Все связи Solved, R/T/IR/IT = 0/0/0/0. Остальные компоненты жёстко связаны с базой через Bond. При изменении размеров посадки не пересчитываются автоматически.

Ниже — измерения NX. BOX содержит минимальные и максимальные координаты X, Y, Z в мм. Данные по цилиндрам, конусам и их осям см. в строках FACE журнала.

- BOX Кольцо 24,1 -19 -19 26,6 19 19
- BOX Поршень -70 -19 -19 30 19 19
- BOX Фланец -10 -40 -40 20 40 40
- BOX Корпус 0 -40 -40 120 40 50

- Поршень / Кольцо — объёмное пересечение
- Фланец / Кольцо — раздельно
- Фланец / Поршень — касание
- Корпус / Кольцо — раздельно
- Корпус / Поршень — раздельно
- Корпус / Фланец — касание

### Габариты и проекции

- Кольцо по осям детали · 2.5 × 38 × 38 мм
- Поршень по осям детали · 100 × 38 × 38 мм
- Фланец по осям детали · 30 × 80 × 80 мм
- Корпус по осям детали · 120 × 80 × 90 мм

[Проекции кромок по данным NX](Виды.png). Положения надписей размеров вынесены на отдельные листы проекций эскизов.

Расстояния между раздельными телами по минимуму NX.

- Фланец / Кольцо 4,378943062423 mm
- Корпус / Кольцо 0,999999999999995 mm
- Корпус / Поршень 0,999999999999997 mm

### История построения

**Кольцо**

- LABEL=Value RELATIONS=PointOnCurve, Coincident
- PROFILE=SKETCH_000 curves=2 circles=1 dimensions=2
- Revolve(1) section curves=1

**Поршень**

- LABEL=Value RELATIONS=Horizontal, Vertical, Collinear, Coincident
- PROFILE=SKETCH_000 curves=16 circles=0 dimensions=15
- LABEL=Value RELATIONS=PointOnCurve, Coincident
- PROFILE=SKETCH_001 curves=2 circles=1 dimensions=2
- Revolve(1) section curves=15
- Extrude(3) section curves=1

**Фланец**

- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, Coincident
- PROFILE=SKETCH_000 curves=10 circles=0 dimensions=9
- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, EqualRadius, Coincident
- PROFILE=SKETCH_001 curves=10 circles=8 dimensions=4
- Revolve(1) section curves=9
- Extrude(3) section curves=4
- Extrude(4) section curves=4

**Корпус**

- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, Coincident
- PROFILE=SKETCH_000 curves=7 circles=0 dimensions=5
- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, EqualRadius, Coincident
- PROFILE=SKETCH_001 curves=6 circles=4 dimensions=3
- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, EqualRadius, Coincident
- PROFILE=SKETCH_002 curves=27 circles=5 dimensions=5
- LABEL=Value RELATIONS=PointOnCurve, Coincident
- PROFILE=SKETCH_003 curves=2 circles=1 dimensions=2
- LABEL=Value RELATIONS=PointOnCurve, Coincident
- PROFILE=SKETCH_004 curves=2 circles=1 dimensions=2
- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, EqualRadius, Coincident
- PROFILE=SKETCH_005 curves=12 circles=6 dimensions=7
- Revolve(1) section curves=6
- Extrude(3) section curves=4
- Extrude(5) section curves=13
- Extrude(7) section curves=1
- Extrude(9) section curves=1
- Extrude(11) section curves=1
- Extrude(12) section curves=1
- Extrude(13) section curves=4

### Проверка изменения размеров на временных копиях

V — объём тела до и после в мм³. В журнале DIM приведены имена ведущих размеров.

- EDIT Кольцо.prt
- TEST SKETCH_000 VerticalDim p1 17,75 -> 17,77 V=547,454619122926 -> 548,071469397994 errors=0 changed=True
- TEST SKETCH_000 DiameterDim p0 2,5 -> 2,52 V=547,454619122926 -> 556,248930124516 errors=0 changed=True
- EDIT Поршень.prt
- TEST SKETCH_000 VerticalDim p14 1 -> 1,02 V=26473,3584446507 -> 26486,9326800762 errors=0 changed=True
- TEST SKETCH_001 HorizontalDim p18 6 -> 6,02 V=26473,3584446507 -> 26473,3584446664 errors=0 changed=True
- TEST SKETCH_001 DiameterDim p17 5 -> 5,02 V=26473,3584446507 -> 26471,5549308491 errors=0 changed=True
- EDIT Фланец.prt
- TEST SKETCH_000 VerticalDim p8 21 -> 21,02 V=56510,9686527732 -> 56561,2467016012 errors=0 changed=True
- TEST SKETCH_001 VerticalDim p14 60 -> 60,02 V=56510,9686527732 -> 56510,9686527732 errors=0 changed=True
- TEST SKETCH_001 DiameterDim p12 15 -> 15,02 V=56510,9686527732 -> 56499,6513793979 errors=0 changed=True
- EDIT Корпус.prt
- TEST SKETCH_000 VerticalDim p4 15 -> 15,02 V=147756,826105514 -> 147807,104154429 errors=0 changed=True
- TEST SKETCH_001 VerticalDim p9 60 -> 60,02 V=147756,826105514 -> 147756,826105514 errors=0 changed=True
- TEST SKETCH_001 DiameterDim p7 8 -> 8,02 V=147756,826105514 -> 147746,760442652 errors=0 changed=True
- TEST SKETCH_002 VerticalDim p16 45,00000000034 -> 45,02000000034 V=147756,826105514 -> 147768,826104895 errors=0 changed=True
- TEST SKETCH_002 DiameterDim p14 9 -> 9,02 V=147756,826105514 -> 147745,503805487 errors=0 changed=True
- TEST SKETCH_003 HorizontalDim p20 85 -> 85,02 V=147756,826105514 -> 147756,826104543 errors=0 changed=True
- TEST SKETCH_003 DiameterDim p19 32 -> 32,02 V=147756,826105514 -> 147776,620499708 errors=0 changed=True
- TEST SKETCH_004 HorizontalDim p24 85 -> 85,02 V=147756,826105514 -> 147756,826105514 errors=0 changed=True
- TEST SKETCH_004 DiameterDim p23 54 -> 54,02 V=147756,826105514 -> 147770,400299052 errors=0 changed=True
- TEST SKETCH_005 VerticalDim p33 42 -> 42,02 V=147756,826105514 -> 147756,826105514 errors=0 changed=True
- TEST SKETCH_005 DiameterDim p29 6 -> 6,02 V=147756,826105514 -> 147750,784194522 errors=0 changed=True

Интерактивная проверка читаемости всех размеров и перетаскивания компонентов остаётся открытой. Результаты сопоставления переходов и других мелких элементов приведены в примечаниях.
