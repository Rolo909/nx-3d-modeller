# № 26 · Корпус в сборе · стр. 28

- Крышка.prt × 1
- Фланец.prt × 1
- Корпус.prt × 1

Крепёж исключён. Резьба не моделируется.
База — корпус. X от 0 до 120, наружные Ø80 до 85, Ø50 до 90, М24×1,5 до торца. Патрубок на 45 до Z70. Каналы Ø10 и Ø12, ступени 15. Проточки шириной 4, Ø21,8. Радиусы R1 и R0,5 требуют проверки. Крышка торцом на X5, расточка под Ø80 глубиной 5; Ø20, Ø40, переход к Ø56. Оба фланца Ø120 со срезами до 100. По окружности Ø100 на 45° расположены четыре отверстия по видам вместо трёх по числу шпилек, крепёж исключён. М8 → Ø8, вход 1×45°. Фланец от X85, отверстие Ø50.
## Карта видов и положения

XY, YZ, ZX, XZ имеют нормали +Z, +X, +Y, −Y. Координаты в мм. Окружности заданы тройкой (центр, радиус), дуги тремя точками. R — вращение, + и − — добавление и вырез по двум пределам.

## Крышка

SKETCH_000 XY — [[(0, 10), (0, 25), (33, 32.5), (33, 40), (40, 40), (40, 28), (28, 20), (7, 20), (7, 10)]]. Операции (('R', 0, 360),)

SKETCH_001 YZ — ([(-50, -33.166247903554, 0, -60, 0, 0), (50, -33.166247903554), (50, 33.166247903554, 0, 60, 0, 0), (-50, 33.166247903554)], (0, 0, 40), (-35.35533905932737, -35.35533905932737, 4.5), (-35.35533905932737, 35.35533905932737, 4.5), (35.35533905932737, -35.35533905932737, 4.5), (35.35533905932737, 35.35533905932737, 4.5)). Операции (('+', 33, 45),)

## Фланец

SKETCH_000 YZ — ([(-50, -33.166247903554, 0, -60, 0, 0), (50, -33.166247903554), (50, 33.166247903554, 0, 60, 0, 0), (-50, 33.166247903554)], (0, 0, 25), (-35.35533905932737, -35.35533905932737, 4.0), (-35.35533905932737, 35.35533905932737, 4.0), (35.35533905932737, -35.35533905932737, 4.0), (35.35533905932737, 35.35533905932737, 4.0)). Операции (('+', 0, 10),)

SKETCH_001 XY — [[(0, -31.35533905932737), (0, -30.35533905932737), (1, -31.35533905932737)]]. Операции (('RC', -35.35533905932737, -35.35533905932737),)

SKETCH_002 XY — [[(0, 39.35533905932737), (0, 40.35533905932737), (1, 39.35533905932737)]]. Операции (('RC', 35.35533905932737, -35.35533905932737),)

SKETCH_003 XY — [[(0, -31.35533905932737), (0, -30.35533905932737), (1, -31.35533905932737)]]. Операции (('RC', -35.35533905932737, 35.35533905932737),)

SKETCH_004 XY — [[(0, 39.35533905932737), (0, 40.35533905932737), (1, 39.35533905932737)]]. Операции (('RC', 35.35533905932737, 35.35533905932737),)

## Корпус

SKETCH_000 XY — [[(0, 28), (0, 40), (85, 40), (85, 25), (90, 25), (90, 10.9), (94, 10.9), (95.1, 12), (118.4, 12), (120, 10.4), (120, 6), (105, 6), (105, 5), (63, 5), (63, 12.5), (73, 17.5), (73, 28)]]. Операции (('R', 0, 360),)

SKETCH_001 ZX — [[(35, 45), (35, 55.9), (44, 55.9), (45.1, 57), (68.4, 57), (70, 55.4), (70, 45)]]. Операции (('RU', 45, 360),)

SKETCH_002 XY — [(45, 0, 5), (45, 0, 6)]. Операции (('-', 20, 55, 0), ('-', 55, 70, 1))

- Корпус XYZ [0, 0, 0], поворот единичный, Fix

- Крышка XYZ [-40, 0, 0], поворот единичный, Bond с базой

- Фланец XYZ [85, 0, 0], поворот единичный, Bond с базой

Малые скругления R1 и R0,5 в проточках корпуса сохранены как прямые участки профиля с фасками.

## Проверка после открытия

[Журнал](result.txt) · [Вывод NX](audit.log)

Вхождения 3, прототипы 3, эскизы 10. Все WellConstrained, DOF=0. В сборке одна фиксированная база. Все связи Solved, R/T/IR/IT = 0/0/0/0. Остальные компоненты жёстко связаны с базой через Bond. При изменении размеров посадки не пересчитываются автоматически.

Ниже — измерения NX. BOX содержит минимальные и максимальные координаты X, Y, Z в мм. Данные по цилиндрам, конусам и их осям см. в строках FACE журнала.

- BOX Фланец 84,999995 -50 -60 95 50 60
- BOX Крышка -40 -50 -60 5 50 60
- BOX Корпус 0 -40 -40 120 40 70

- Крышка / Фланец — раздельно
- Корпус / Фланец — касание
- Корпус / Крышка — касание

### Габариты и проекции

- Фланец по осям детали · 10 × 100 × 120 мм
- Крышка по осям детали · 45 × 100 × 120 мм
- Корпус по осям детали · 120 × 80 × 110 мм

[Проекции кромок по данным NX](Виды.png). Положения надписей размеров вынесены на отдельные листы проекций эскизов.

Расстояния между раздельными телами по минимуму NX.

- Крышка / Фланец 80 mm

### История построения

**Фланец**

- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, EqualRadius, Coincident
- PROFILE=SKETCH_000 curves=15 circles=5 dimensions=6
- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, Coincident
- PROFILE=SKETCH_001 curves=4 circles=0 dimensions=3
- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, Coincident
- PROFILE=SKETCH_002 curves=4 circles=0 dimensions=3
- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, Coincident
- PROFILE=SKETCH_003 curves=4 circles=0 dimensions=3
- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, Coincident
- PROFILE=SKETCH_004 curves=4 circles=0 dimensions=3
- Extrude(1) section curves=9
- Revolve(3) section curves=3
- Revolve(5) section curves=3
- Revolve(7) section curves=3
- Revolve(9) section curves=3

**Крышка**

- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, Coincident
- PROFILE=SKETCH_000 curves=10 circles=0 dimensions=10
- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, EqualRadius, Coincident
- PROFILE=SKETCH_001 curves=15 circles=5 dimensions=6
- Revolve(1) section curves=9
- Extrude(3) section curves=9

**Корпус**

- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, Coincident
- PROFILE=SKETCH_000 curves=18 circles=0 dimensions=19
- LABEL=Value RELATIONS=Horizontal, Vertical, Coincident
- PROFILE=SKETCH_001 curves=8 circles=0 dimensions=9
- LABEL=Value RELATIONS=PointOnCurve, Coincident
- PROFILE=SKETCH_002 curves=3 circles=2 dimensions=3
- Revolve(1) section curves=17
- Revolve(3) section curves=7
- Extrude(5) section curves=1
- Extrude(6) section curves=1

### Проверка изменения размеров на временных копиях

V — объём тела до и после в мм³. В журнале DIM приведены имена ведущих размеров.

- EDIT Фланец.prt
- TEST SKETCH_000 VerticalDim p5 70,710678118 -> 70,730678118 V=82433,6188602381 -> 82433,6188599028 errors=0 changed=True
- TEST SKETCH_000 DiameterDim p2 8 -> 8,02 V=82433,6188602381 -> 82423,5531970407 errors=0 changed=True
- TEST SKETCH_001 VerticalDim p10 1 -> 1,02 V=82433,6188602381 -> 82433,556149481 errors=0 changed=True
- TEST SKETCH_002 VerticalDim p15 1 -> 1,02 V=82433,6188602381 -> 82433,5387339231 errors=0 changed=True
- TEST SKETCH_003 VerticalDim p20 1 -> 1,02 V=82433,6188602381 -> 82433,5561494682 errors=0 changed=True
- TEST SKETCH_004 VerticalDim p25 1 -> 1,02 V=82433,6188602381 -> 82433,5387341063 errors=0 changed=True
- EDIT Крышка.prt
- TEST SKETCH_000 VerticalDim p9 7,5 -> 7,52 V=132400,269856555 -> 132400,269856555 errors=0 changed=False
- TEST SKETCH_000 VerticalDim p9 7,5 -> 7,48 V=132400,269856555 -> 132365,092815294 errors=0 changed=True
- TEST SKETCH_001 VerticalDim p17 70,710678118 -> 70,730678118 V=132400,269856555 -> 132400,269856152 errors=0 changed=True
- TEST SKETCH_001 DiameterDim p14 9 -> 9,02 V=132400,269856555 -> 132386,683096244 errors=0 changed=True
- EDIT Корпус.prt
- TEST SKETCH_000 VerticalDim p18 12 -> 12,02 V=281964,792752706 -> 282384,619853904 errors=0 changed=True
- TEST SKETCH_001 VerticalDim p29 1,1 -> 1,12 V=281964,792752706 -> 282001,915528904 errors=0 changed=True
- TEST SKETCH_002 HorizontalDim p34 45 -> 45,02 V=281964,792752706 -> 281964,792752602 errors=0 changed=True
- TEST SKETCH_002 DiameterDim p33 12 -> 12,02 V=281964,792752706 -> 281959,13317354 errors=0 changed=True

Интерактивная проверка читаемости всех размеров и перетаскивания компонентов остаётся открытой. Результаты сопоставления переходов и других мелких элементов приведены в примечаниях.
