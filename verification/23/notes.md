# № 23 · Корпус в сборе · стр. 25

- Скоба.prt × 1
- Основание.prt × 1
- Корпус.prt × 1

Крепёж исключён. Резьба не моделируется.
База — основание 150×64×12 с Ø20 и 2 М10 по 120. Корпус шириной 142, высотой 80, глубиной 58. Симметричное размещение по Y принято по совмещению центральных отверстий. Стенки (98−80)/2, полки 10, каналы Ø11 с Ø18 на 6, в крыше пазы 3×30, Ø20 глубиной 15. Скоба t3 R3 шириной 80, центральный просвет 35, ступень 15, площадка 40, после 55 ширина 30; ось пазов на высоте 90, до центра второго 20, R5, наружный R15. Гибы от центра наружу.
## Карта видов и положения

XY, YZ, ZX, XZ имеют нормали +Z, +X, +Y, −Y. Координаты в мм. Окружности заданы тройкой (центр, радиус), дуги тремя точками. R — вращение, + и − — добавление и вырез по двум пределам.

## Скоба

SKETCH_000 XY — ([(-20.5, -20), (20.5, -20), (20.5, 20), (-20.5, 20)], (0, 0, 10)). Операции (('T', 0, 3),)

Flange 90°, длина 18, внутренний R3, кромки по серединам (-20.5, 0, 0, 20.5, 0, 0)

Flange 90°, длина 22.5, внутренний R3, кромки по серединам (-20.5, 0, -15, 20.5, 0, -15)

Flange 90°, длина 105, внутренний R3, кромки по серединам (-40, 0, -12, 40, 0, -12)

SKETCH_001 YZ — ([(-24, 40), (-15, 40), (-15, 75, 0, 90, 0, 75), (15, 75), (15, 40), (24, 40), (24, 94), (-24, 94)], [(-5, 55, 0, 50, 0, 55), (5, 55), (5, 75, 0, 80, 0, 75), (-5, 75)]). Операции (('N', 0, 0),)

## Основание

SKETCH_000 XY — ([(-75, -32), (75, -32), (75, 32), (-75, 32)], (0, 0, 10), (-60, 0, 5), (60, 0, 5)). Операции (('+', 0, 12),)

## Корпус

SKETCH_000 XZ — ([(-71, 0), (-40, 0), (-40, 55), (40, 55), (40, 0), (71, 0), (71, 10), (49, 10), (49, 80), (-49, 80), (-49, 10), (-71, 10)],). Операции (('+', -29, 29),)

SKETCH_001 XY — [(-60, 0, 5.5), (60, 0, 5.5), (-60, 0, 9), (60, 0, 9), (0, 0, 10), [(-40, -15), (-37, -15), (-37, 15), (-40, 15)], [(37, -15), (40, -15), (40, 15), (37, 15)]]. Операции (('-', 0, 10, 0, 1), ('-', 4, 10, 2, 3), ('-', 55, 70, 4), ('-', 55, 80, 5, 6))

- Основание XYZ [0, 0, 0], поворот единичный, Fix

- Скоба XYZ [0, 0, 27], поворот единичный, Bond с базой

- Корпус XYZ [0, 0, 12], поворот единичный, Bond с базой

## Проверка после открытия

[Журнал](result.txt) · [Вывод NX](audit.log)

Вхождения 3, прототипы 3, эскизы 5. Все WellConstrained, DOF=0. В сборке одна фиксированная база. Все связи Solved, R/T/IR/IT = 0/0/0/0. Остальные компоненты жёстко связаны с базой через Bond. При изменении размеров посадки не пересчитываются автоматически.

Ниже — измерения NX. BOX содержит минимальные и максимальные координаты X, Y, Z в мм. Данные по цилиндрам, конусам и их осям см. в строках FACE журнала.

- BOX Корпус -71 -29 12 71 29 92
- BOX Скоба -40 -20 12 40 20 117
- BOX Основание -75 -32 0 75 32 12

- Скоба / Корпус — касание
- Основание / Корпус — касание
- Основание / Скоба — касание

### Габариты и проекции

- Корпус по осям детали · 142 × 58 × 80 мм
- Скоба по осям детали · 80 × 40 × 105 мм
- Основание по осям детали · 150 × 64 × 12 мм

[Проекции кромок по данным NX](Виды.png). Положения надписей размеров вынесены на отдельные листы проекций эскизов.

### История построения

**Корпус**

- LABEL=Value RELATIONS=PointOnCurve, Vertical, Collinear, Horizontal, Coincident
- PROFILE=SKETCH_000 curves=15 circles=0 dimensions=6
- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, Collinear, EqualRadius, Coincident
- PROFILE=SKETCH_001 curves=17 circles=5 dimensions=7
- Extrude(1) section curves=12
- Extrude(3) section curves=2
- Extrude(4) section curves=2
- Extrude(5) section curves=1
- Extrude(6) section curves=8

**Скоба**

- THICKNESS=3
- BEND_STATE=Bent
- BEND_STATE=Bent
- BEND_STATE=Bent
- BEND_STATE=Bent
- BEND_STATE=Bent
- BEND_STATE=Bent
- AdvancedFlange
- AdvancedFlange
- AdvancedFlange
- AdvancedFlange
- AdvancedFlange
- AdvancedFlange
- LABEL=Value RELATIONS=PointOnCurve, Vertical, Horizontal, Coincident
- PROFILE=SKETCH_000 curves=5 circles=1 dimensions=3
- LABEL=Value RELATIONS=Horizontal, PointOnCurve, EqualRadius, Vertical, Collinear, Coincident
- PROFILE=SKETCH_001 curves=23 circles=0 dimensions=7
- FLANGES=6 BENDS=0 CONTOUR_FLANGES=0
- SB Tab(1) section curves=5
- SB Normal Cutout(9) section curves=12

**Основание**

- LABEL=Value RELATIONS=PointOnCurve, Horizontal, EqualRadius, Vertical, Coincident
- PROFILE=SKETCH_000 curves=10 circles=3 dimensions=5
- Extrude(1) section curves=7

### Проверка изменения размеров на временных копиях

V — объём тела до и после в мм³. В журнале DIM приведены имена ведущих размеров.

- EDIT Корпус.prt
- TEST SKETCH_000 VerticalDim p5 25 -> 25,02 V=212013,717538157 -> 212127,397538157 errors=0 changed=True
- TEST SKETCH_001 VerticalDim p14 30 -> 30,02 V=212013,717538157 -> 212010,717538157 errors=0 changed=True
- TEST SKETCH_001 DiameterDim p10 20 -> 20,02 V=212013,717538157 -> 212004,288047808 errors=0 changed=True
- EDIT Скоба.prt
- TEST SKETCH_000 VerticalDim p2 40 -> 40,02 V=30096,2384458732 -> 30108,3831359226 errors=0 changed=True
- TEST SKETCH_000 DiameterDim p0 20 -> 20,02 V=30096,2384458732 -> 30094,3525478032 errors=0 changed=True
- TEST SKETCH_001 VerticalDim p58 19 -> 19,02 V=30096,2384458732 -> 30096,2384458732 errors=0 changed=False
- TEST SKETCH_001 VerticalDim p58 19 -> 18,98 V=30096,2384458732 -> 30096,2384458732 errors=0 changed=False
- TEST SKETCH_001 VerticalDim p57 20 -> 20,02 V=30096,2384458732 -> 30098,5145351962 errors=0 changed=True
- EDIT Основание.prt
- TEST SKETCH_000 VerticalDim p4 64 -> 64,02 V=109545,133223538 -> 109581,133223538 errors=0 changed=True
- TEST SKETCH_000 DiameterDim p1 10 -> 10,02 V=109545,133223538 -> 109537,585861347 errors=0 changed=True

Интерактивная проверка читаемости всех размеров и перетаскивания компонентов остаётся открытой. Результаты сопоставления переходов и других мелких элементов приведены в примечаниях.
