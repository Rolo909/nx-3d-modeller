# № 11 · Корпус в сборе · стр. 13

- Корпус.prt × 1
- Поршень.prt × 1
- Крышка.prt × 1

Крепёж исключён. Резьба не моделируется.
По решению пользователя винт 3 исключён. База — корпус, ось X. Принимаю посадку крышки от X0 до X16. Поршень от X30=16+50−36, выведено из схемы установки до упора, ступени винта на 50 и конца резьбы на 36. Корпус Ø70 с камерой Ø50 до X110, Ø55×15 под крышку 16, отверстия в 8 от торца. Ступень 15 против 16 даёт пересечение, размеры сохранены. Фланец габаритом 80 по осям 60 с R10, 4 отверстия Ø9, принято глухое дно корпуса по схеме. Патрубок Ø40 до Z50 с М30×1. Поршень Ø50 длиной 15 с двумя фасками 1×45°, М8. Крышка Ø55 с М16 и четырьмя радиальными М8 на 16. Номиналы резьб заменены гладкими диаметрами.
## Карта видов и положения

XY, YZ, ZX, XZ имеют нормали +Z, +X, +Y, −Y. Координаты в мм. Окружности заданы тройкой (центр, радиус), дуги тремя точками. R — вращение, + и − — добавление и вырез по двум пределам.

## Корпус

SKETCH_000 XY — [[(0, 27.5), (0, 33), (16, 33), (16, 35), (120, 35), (120, 0), (110, 0), (110, 25), (15, 25), (15, 27.5)]]. Операции (('R', 0, 360),)

SKETCH_001 YZ — ([(-30.0, -40.0), (30.0, -40.0, 37.071067811865476, -37.071067811865476, 30.0, -30.0), (40.0, -30.0), (40.0, 30.0, 37.071067811865476, 37.071067811865476, 30.0, 30.0), (30.0, 40.0), (-30.0, 40.0, -37.071067811865476, 37.071067811865476, -30.0, 30.0), (-40.0, 30.0), (-40.0, -30.0, -37.071067811865476, -37.071067811865476, -30.0, -30.0)], (-30, -30, 4.5), (-30, 30, 4.5), (30, -30, 4.5), (30, 30, 4.5)). Операции (('+', 110, 120),)

SKETCH_002 XY — ((80, 0, 20),). Операции (('+', 25, 50),)

SKETCH_003 XY — ((80, 0, 15),). Операции (('-', 0, 50),)

SKETCH_004 XY — ((8, 0, 4.5),). Операции (('-', -40, 40),)

SKETCH_005 XZ — ((8, 0, 4.5),). Операции (('-', -40, 40),)

## Поршень

SKETCH_000 XY — [[(0, 4), (0, 24), (1, 25), (14, 25), (15, 24), (15, 4)]]. Операции (('R', 0, 360),)

## Крышка

SKETCH_000 XY — [[(0, 8), (0, 27.5), (16, 27.5), (16, 8)]]. Операции (('R', 0, 360),)

SKETCH_001 XY — [(8, 0, 4)]. Операции (('-', -28, -11.5), ('-', 11.5, 28))

SKETCH_002 XZ — [(8, 0, 4)]. Операции (('-', -28, -11.5), ('-', 11.5, 28))

- Корпус XYZ [0, 0, 0], поворот единичный, Fix

- Поршень XYZ [30, 0, 0], поворот единичный, Bond с базой

- Крышка XYZ [0, 0, 0], поворот единичный, Bond с базой

Пересечение корпуса и крышки подтверждено повторно. При толщине крышки 16 мм и глубине расточки 15 мм получен осевой заход на 1 мм в ступень Ø50.

## Проверка после открытия

[Журнал](result.txt) · [Вывод NX](audit.log)

Вхождения 3, прототипы 3, эскизы 10. Все WellConstrained, DOF=0. В сборке одна фиксированная база. Все связи Solved, R/T/IR/IT = 0/0/0/0. Остальные компоненты жёстко связаны с базой через Bond. При изменении размеров посадки не пересчитываются автоматически.

Ниже — измерения NX. BOX содержит минимальные и максимальные координаты X, Y, Z в мм. Данные по цилиндрам, конусам и их осям см. в строках FACE журнала.

- BOX Крышка 0 -27,5 -27,5 16 27,5 27,5
- BOX Поршень 30 -25 -25 45 25 25
- BOX Корпус 0 -40 -40 120 40 50

- Поршень / Крышка — раздельно
- Корпус / Крышка — объёмное пересечение
- Корпус / Поршень — касание

### Габариты и проекции

- Крышка по осям детали · 16 × 55 × 55 мм
- Поршень по осям детали · 15 × 50 × 50 мм
- Корпус по осям детали · 120 × 80 × 90 мм

[Проекции кромок по данным NX](Виды.png). Положения надписей размеров вынесены на отдельные листы проекций эскизов.

Расстояния между раздельными телами по минимуму NX.

- Поршень / Крышка 14 mm

### История построения

**Крышка**

- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, Coincident
- PROFILE=SKETCH_000 curves=5 circles=0 dimensions=3
- LABEL=Value RELATIONS=PointOnCurve, Coincident
- PROFILE=SKETCH_001 curves=2 circles=1 dimensions=2
- LABEL=Value RELATIONS=PointOnCurve, Coincident
- PROFILE=SKETCH_002 curves=2 circles=1 dimensions=2
- Revolve(1) section curves=4
- Extrude(3) section curves=1
- Extrude(4) section curves=1
- Extrude(6) section curves=1
- Extrude(7) section curves=1

**Поршень**

- LABEL=Value RELATIONS=Horizontal, PointOnCurve, Vertical, Coincident
- PROFILE=SKETCH_000 curves=8 circles=0 dimensions=6
- Revolve(1) section curves=6

**Корпус**

- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, Coincident
- PROFILE=SKETCH_000 curves=10 circles=0 dimensions=8
- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, EqualRadius, Coincident
- PROFILE=SKETCH_001 curves=26 circles=4 dimensions=4
- LABEL=Value RELATIONS=PointOnCurve, Coincident
- PROFILE=SKETCH_002 curves=2 circles=1 dimensions=2
- LABEL=Value RELATIONS=PointOnCurve, Coincident
- PROFILE=SKETCH_003 curves=2 circles=1 dimensions=2
- LABEL=Value RELATIONS=PointOnCurve, Coincident
- PROFILE=SKETCH_004 curves=2 circles=1 dimensions=2
- LABEL=Value RELATIONS=PointOnCurve, Coincident
- PROFILE=SKETCH_005 curves=2 circles=1 dimensions=2
- Revolve(1) section curves=10
- Extrude(3) section curves=12
- Extrude(5) section curves=1
- Extrude(7) section curves=1
- Extrude(9) section curves=1
- Extrude(11) section curves=1

### Проверка изменения размеров на временных копиях

V — объём тела до и после в мм³. В журнале DIM приведены имена ведущих размеров.

- EDIT Крышка.prt
- TEST SKETCH_000 VerticalDim p2 19,5 -> 19,52 V=31593,9538474933 -> 31645,2340356023 errors=0 changed=True
- TEST SKETCH_001 HorizontalDim p6 8 -> 8,02 V=31593,9538474933 -> 31593,9538475558 errors=0 changed=True
- TEST SKETCH_001 DiameterDim p5 8 -> 8,02 V=31593,9538474933 -> 31585,9750071522 errors=0 changed=True
- TEST SKETCH_002 HorizontalDim p12 8 -> 8,02 V=31593,9538474933 -> 31593,9538474903 errors=0 changed=True
- TEST SKETCH_002 DiameterDim p11 8 -> 8,02 V=31593,9538474933 -> 31585,9750073769 errors=0 changed=True
- EDIT Поршень.prt
- TEST SKETCH_000 VerticalDim p5 1 -> 1,02 V=28543,4636529657 -> 28587,4212362537 errors=0 changed=True
- EDIT Корпус.prt
- TEST SKETCH_000 VerticalDim p7 2 -> 2,02 V=255736,912561375 -> 256124,154008356 errors=0 changed=True
- TEST SKETCH_001 VerticalDim p13 60,00000000046 -> 60,02000000046 V=255736,912561375 -> 255752,912560369 errors=0 changed=True
- TEST SKETCH_001 DiameterDim p11 9 -> 9,02 V=255736,912561375 -> 255725,590261175 errors=0 changed=True
- TEST SKETCH_002 HorizontalDim p17 80 -> 80,02 V=255736,912561375 -> 255736,912561247 errors=0 changed=True
- TEST SKETCH_002 DiameterDim p16 40 -> 40,02 V=255736,912561375 -> 255759,616752263 errors=0 changed=True
- TEST SKETCH_003 HorizontalDim p21 80 -> 80,02 V=255736,912561375 -> 255736,912561366 errors=0 changed=True
- TEST SKETCH_003 DiameterDim p20 30 -> 30,02 V=255736,912561375 -> 255711,049637316 errors=0 changed=True
- TEST SKETCH_004 HorizontalDim p25 8 -> 8,02 V=255736,912561375 -> 255736,912561375 errors=0 changed=True
- TEST SKETCH_004 DiameterDim p24 9 -> 9,02 V=255736,912561375 -> 255733,781297214 errors=0 changed=True
- TEST SKETCH_005 HorizontalDim p29 8 -> 8,02 V=255736,912561375 -> 255736,912561371 errors=0 changed=True
- TEST SKETCH_005 DiameterDim p28 9 -> 9,02 V=255736,912561375 -> 255733,781297382 errors=0 changed=True

Интерактивная проверка читаемости всех размеров и перетаскивания компонентов остаётся открытой. Результаты сопоставления переходов и других мелких элементов приведены в примечаниях.
