# № 6 · Корпус в сборе · стр. 8

- Корпус.prt × 1
- Крышка.prt × 1
- Скоба.prt × 2

Крепёж исключён. Резьба не моделируется.
Корпус — база. Фланец 108=84+2×12, R12, высота от 35 до 50, М8 на квадрате 84. Ступень Ø86 до 60, расточка Ø72 до 48 (12), глубже паз шириной 32 до Z25 (60−35); опорная ширина 54. По центру два М8 на 40 по осям скоб. Крышка 30, дно 6, R2, Ø98 и Ø86. Четыре Ø9 с зенковкой Ø16,5. Скоба 24×30 t4, 4 гиба R4 до высоты 40 и просвета 10, Ø9.
## Карта видов и положения

XY, YZ, ZX, XZ имеют нормали +Z, +X, +Y, −Y. Координаты в мм. Окружности заданы тройкой (центр, радиус), дуги тремя точками. R — вращение, + и − — добавление и вырез по двум пределам.

## Корпус

SKETCH_000 XY — ([(-54, -27), (54, -27), (54, 27), (-54, 27)],). Операции (('+', 0, 35),)

SKETCH_001 XY — ([(-42.0, -54.0), (42.0, -54.0, 50.48528137423857, -50.48528137423857, 42.0, -42.0), (54.0, -42.0), (54.0, 42.0, 50.48528137423857, 50.48528137423857, 42.0, 42.0), (42.0, 54.0), (-42.0, 54.0, -50.48528137423857, 50.48528137423857, -42.0, 42.0), (-54.0, 42.0), (-54.0, -42.0, -50.48528137423857, -50.48528137423857, -42.0, -42.0)], (-42, -42, 4.0), (-42, 42, 4.0), (42, -42, 4.0), (42, 42, 4.0)). Операции (('+', 35, 50),)

SKETCH_002 XY — ((0, 0, 43),). Операции (('+', 50, 60),)

SKETCH_003 XY — ((0, 0, 36),). Операции (('-', 48, 60),)

SKETCH_004 XY — ([(-32.2490309931942, -16), (32.2490309931942, -16, 36, 0, 0, 0), (32.2490309931942, 16), (-32.2490309931942, 16, -36, 0, 0, 0)],). Операции (('-', 25, 48),)

SKETCH_005 XY — ((-20, 0, 4), (20, 0, 4)). Операции (('-', 0, 25),)

## Крышка

SKETCH_000 XY — ([(-42.0, -54.0), (42.0, -54.0, 50.48528137423857, -50.48528137423857, 42.0, -42.0), (54.0, -42.0), (54.0, 42.0, 50.48528137423857, 50.48528137423857, 42.0, 42.0), (42.0, 54.0), (-42.0, 54.0, -50.48528137423857, 50.48528137423857, -42.0, 42.0), (-54.0, 42.0), (-54.0, -42.0, -50.48528137423857, -50.48528137423857, -42.0, -42.0)], (0, 0, 43), (-42, -42, 4.5), (-42, 42, 4.5), (42, -42, 4.5), (42, 42, 4.5)). Операции (('+', 0, 10),)

SKETCH_001 ZX — [[(10, 43), (10, 49), (30, 49), (30, 0), (24, 0), (24, 41, 23.414213562373096, 42.41421356237309, 22, 41), (22, 43)]]. Операции (('RU', 0, 360),)

SKETCH_002 ZX — [[(6.25, -37.5), (10, -33.75), (10, -37.5)]]. Операции (('RC', -42, -42),)

SKETCH_003 ZX — [[(6.25, -37.5), (10, -33.75), (10, -37.5)]]. Операции (('RC', -42, 42),)

SKETCH_004 ZX — [[(6.25, 46.5), (10, 50.25), (10, 46.5)]]. Операции (('RC', 42, -42),)

SKETCH_005 ZX — [[(6.25, 46.5), (10, 50.25), (10, 46.5)]]. Операции (('RC', 42, 42),)

## Скоба

SKETCH_000 XY — ([(-12, -15), (12, -15), (12, 15), (-12, 15)], (0, 0, 4.5)). Операции (('T', 0, 4),)

Flange 90°, длина 40, внутренний R4, кромки по серединам (0, 15, 4, 0, -15, 4)

Flange 90°, длина 10, внутренний R4, кромки по серединам (0, 11, 40, 0, -11, 40)

- Корпус XYZ [0, 0, 0], поворот единичный, Fix

- Крышка XYZ [0, 0, 50], поворот единичный, Bond с базой

- Скоба XYZ [20, 0, 25], поворот единичный, Bond с базой

- Скоба XYZ [-20, 0, 25], поворот единичный, Bond с базой

## Сверка проекций

На проекциях NX видны уступ корпуса, гнездо Ø72, два отверстия на шаге 40, крышка с четырьмя отверстиями и две скобы. В торце каждой скобы видны четыре гиба и просвет между верхними полками. NX измерил габарит скобы 24 × 30 × 40 мм, толщину 4 мм и расстояние 16 мм между скобами.

## Проверка после открытия

[Журнал](result.txt) · [Вывод NX](audit.log)

Вхождения 4, прототипы 3, эскизы 13. Все WellConstrained, DOF=0. В сборке одна фиксированная база. Все связи Solved, R/T/IR/IT = 0/0/0/0. Остальные компоненты жёстко связаны с базой через Bond. При изменении размеров посадки не пересчитываются автоматически.

Ниже — измерения NX. BOX содержит минимальные и максимальные координаты X, Y, Z в мм. Данные по цилиндрам, конусам и их осям см. в строках FACE журнала.

- BOX Скоба -32 -15 25 -8 15 65
- BOX Скоба 8 -15 25 32 15 65
- BOX Крышка -54 -54 50 54 54 80
- BOX Корпус -54 -54 0 54 54 60

- Скоба / Скоба — раздельно
- Крышка / Скоба — раздельно
- Крышка / Скоба — раздельно
- Корпус / Скоба — касание
- Корпус / Скоба — касание
- Корпус / Крышка — касание

### Габариты и проекции

- Скоба по осям детали · 24 × 30 × 40 мм
- Крышка по осям детали · 108 × 108 × 30 мм
- Корпус по осям детали · 108 × 108 × 60 мм

[Проекции кромок по данным NX](Виды.png). Положения надписей размеров вынесены на отдельные листы проекций эскизов.

Расстояния между раздельными телами по минимуму NX.

- Скоба / Скоба 16 mm
- Крышка / Скоба 7,65880590585541 mm
- Крышка / Скоба 7,65880590585541 mm

### История построения

**Скоба**

- THICKNESS=4
- BEND_STATE=Bent
- BEND_STATE=Bent
- BEND_STATE=Bent
- BEND_STATE=Bent
- AdvancedFlange
- AdvancedFlange
- AdvancedFlange
- AdvancedFlange
- LABEL=Value RELATIONS=PointOnCurve, Vertical, Horizontal, Coincident
- PROFILE=SKETCH_000 curves=5 circles=1 dimensions=3
- FLANGES=4 BENDS=0 CONTOUR_FLANGES=0
- SB Tab(1) section curves=5

**Крышка**

- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, EqualRadius, Coincident
- PROFILE=SKETCH_000 curves=27 circles=5 dimensions=5
- LABEL=Value RELATIONS=Horizontal, PointOnCurve, Vertical, Coincident
- PROFILE=SKETCH_001 curves=10 circles=0 dimensions=6
- LABEL=Value RELATIONS=Horizontal, Vertical, Coincident
- PROFILE=SKETCH_002 curves=4 circles=0 dimensions=4
- LABEL=Value RELATIONS=Horizontal, Vertical, Coincident
- PROFILE=SKETCH_003 curves=4 circles=0 dimensions=4
- LABEL=Value RELATIONS=Horizontal, Vertical, Coincident
- PROFILE=SKETCH_004 curves=4 circles=0 dimensions=4
- LABEL=Value RELATIONS=Horizontal, Vertical, Coincident
- PROFILE=SKETCH_005 curves=4 circles=0 dimensions=4
- Extrude(1) section curves=13
- Revolve(3) section curves=7
- Revolve(5) section curves=3
- Revolve(7) section curves=3
- Revolve(9) section curves=3
- Revolve(11) section curves=3

**Корпус**

- LABEL=Value RELATIONS=PointOnCurve, Vertical, Horizontal, Coincident
- PROFILE=SKETCH_000 curves=4 circles=0 dimensions=2
- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, EqualRadius, Coincident
- PROFILE=SKETCH_001 curves=26 circles=4 dimensions=4
- LABEL=Value RELATIONS=Coincident
- PROFILE=SKETCH_002 curves=1 circles=1 dimensions=1
- LABEL=Value RELATIONS=Coincident
- PROFILE=SKETCH_003 curves=1 circles=1 dimensions=1
- LABEL=Value RELATIONS=Vertical, EqualRadius, Horizontal, Coincident
- PROFILE=SKETCH_004 curves=6 circles=0 dimensions=2
- LABEL=Value RELATIONS=PointOnCurve, Horizontal, EqualRadius, Coincident
- PROFILE=SKETCH_005 curves=3 circles=2 dimensions=2
- Extrude(1) section curves=4
- Extrude(3) section curves=12
- Extrude(5) section curves=1
- Extrude(7) section curves=1
- Extrude(9) section curves=4
- Extrude(11) section curves=2

### Проверка изменения размеров на временных копиях

V — объём тела до и после в мм³. В журнале DIM приведены имена ведущих размеров.

- EDIT Скоба.prt
- TEST SKETCH_000 VerticalDim p2 30 -> 30,02 V=9700,64573199467 -> 9702,56573199467 errors=0 changed=True
- TEST SKETCH_000 DiameterDim p0 9 -> 9,02 V=9700,64573199467 -> 9699,51350200232 errors=0 changed=True
- EDIT Крышка.prt
- TEST SKETCH_000 VerticalDim p4 83,99999999919 -> 84,01999999919 V=124456,397596325 -> 124477,957849906 errors=0 changed=True
- TEST SKETCH_000 DiameterDim p2 9 -> 9,02 V=124456,397596325 -> 124445,075296833 errors=0 changed=True
- TEST SKETCH_001 VerticalDim p12 6 -> 6,02 V=124456,397596325 -> 124579,573168929 errors=0 changed=True
- TEST SKETCH_002 VerticalDim p18 3,75 -> 3,77 V=124456,397596325 -> 124456,34306115 errors=0 changed=True
- TEST SKETCH_003 VerticalDim p24 3,75 -> 3,77 V=124456,397596325 -> 124456,343052668 errors=0 changed=True
- TEST SKETCH_004 VerticalDim p30 3,75 -> 3,77 V=124456,397596325 -> 124456,274244335 errors=0 changed=True
- TEST SKETCH_005 VerticalDim p36 3,75 -> 3,77 V=124456,397596325 -> 124456,274236018 errors=0 changed=True
- EDIT Корпус.prt
- TEST SKETCH_000 VerticalDim p1 54 -> 54,02 V=329734,962698288 -> 329810,562698288 errors=0 changed=True
- TEST SKETCH_001 VerticalDim p7 83,99999999919 -> 84,01999999919 V=329734,962698288 -> 329767,362701869 errors=0 changed=True
- TEST SKETCH_001 DiameterDim p5 8 -> 8,02 V=329734,962698288 -> 329719,864204864 errors=0 changed=True
- TEST SKETCH_002 DiameterDim p10 86 -> 86,02 V=329734,962698288 -> 329761,983536702 errors=0 changed=True
- TEST SKETCH_003 DiameterDim p13 72 -> 72,02 V=329734,962698288 -> 329707,815568017 errors=0 changed=True
- TEST SKETCH_004 HorizontalDim p17 64,498061986 -> 64,518061986 V=329734,962698288 -> 329794,818984626 errors=0 changed=True
- TEST SKETCH_005 HorizontalDim p21 40 -> 40,02 V=329734,962698288 -> 329734,962698288 errors=0 changed=True
- TEST SKETCH_005 DiameterDim p20 8 -> 8,02 V=329734,962698288 -> 329722,380619711 errors=0 changed=True

Интерактивная проверка читаемости всех размеров и перетаскивания компонентов остаётся открытой. Результаты сопоставления переходов и других мелких элементов приведены в примечаниях.
