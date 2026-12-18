# № 22 · Корпус в сборе · стр. 24

- Корпус.prt × 1
- Крышка.prt × 1
- Контакт.prt × 1

Крепёж исключён. Резьба не моделируется.
Корпус — база Ø95 длиной 30 с выступом до 35, центральные ступени Ø20, Ø30, Ø50, Ø60. Три ушка на радиусе 47,5+10 по виду без явного делительного диаметра; R10, Ø11. Три Ø9 с Ø15×6 по Ø75. М8 и М6 по номиналам. Крышка от 30, Ø95/60 до 42, выход Ø22. Контакт до упора X=30+42−61=11. Для внутренней поверхности юбки Ø59 принято Ø49 по форме. Паз шириной 7 с R3,5, до центра 11. По рисунку ответный паз снизу. Малые литейные радиусы требуют проверки.
## Карта видов и положения

XY, YZ, ZX, XZ имеют нормали +Z, +X, +Y, −Y. Координаты в мм. Окружности заданы тройкой (центр, радиус), дуги тремя точками. R — вращение, + и − — добавление и вырез по двум пределам.

## Корпус

SKETCH_000 XY — [[(0, 0), (0, 47.5), (30, 47.5), (30, 30), (35, 30), (35, 25), (5, 25), (5, 15), (25, 15), (25, 10), (10, 10), (10, 0)]]. Операции (('R', 0, 360),)

SKETCH_001 YZ — ([(-10, -43), (-10, -57.5, 0, -67.5, 0, -57.5), (10, -57.5), (10, -43)], (0, -57.5, 5.5)). Операции (('+', 0, 15),) Поворот плоскости вокруг X на 0°.

SKETCH_002 YZ — ([(-10, -43), (-10, -57.5, 0, -67.5, 0, -57.5), (10, -57.5), (10, -43)], (0, -57.5, 5.5)). Операции (('+', 0, 15),) Поворот плоскости вокруг X на 120°.

SKETCH_003 YZ — ([(-10, -43), (-10, -57.5, 0, -67.5, 0, -57.5), (10, -57.5), (10, -43)], (0, -57.5, 5.5)). Операции (('+', 0, 15),) Поворот плоскости вокруг X на 240°.

SKETCH_004 YZ — [(0.0, 37.5, 4.5), (-32.4759526, -18.75, 4.5), (32.4759526, -18.75, 4.5), (0.0, 37.5, 7.5), (-32.4759526, -18.75, 7.5), (32.4759526, -18.75, 7.5), (0, 20, 2.5), (0, -20, 2.5)]. Операции (('-', 0, 30, 0, 1, 2), ('-', 0, 6, 3, 4, 5), ('-', 0, 5, 6, 7))

SKETCH_005 XY — ((17, 0, 2.5),). Операции (('-', -16, 16),)

## Крышка

SKETCH_000 XY — [[(0, 31), (0, 47.5), (47, 47.5), (50, 44.5), (50, 11), (42, 11), (42, 30), (1, 30)]]. Операции (('R', 0, 360),)

SKETCH_001 YZ — ((0.0, 37.5, 4.0), (-32.4759526, -18.75, 4.0), (32.4759526, -18.75, 4.0)). Операции (('-', 0, 16),)

SKETCH_002 XY — ((26, 0, 3),). Операции (('-', -50, -25),)

## Контакт

SKETCH_000 XY — [[(0, 0), (0, 8), (1, 9), (20, 9), (20, 10), (53, 10), (53, 24.5), (38, 24.5), (38, 29.5), (61, 29.5), (61, 10), (84, 10), (85, 9), (85, 4), (70, 4), (70, 0)]]. Операции (('R', 0, 360),)

SKETCH_001 XY — ((6, 0, 2.5),). Операции (('-', -12, 12),)

SKETCH_002 XY — ([(36, -3.5), (49, -3.5, 52.5, 0, 49, 0), (49, 3.5), (36, 3.5)],). Операции (('-', -35, -20),)

- Корпус XYZ [0, 0, 0], поворот единичный, Fix

- Крышка XYZ [30, 0, 0], поворот единичный, Bond с базой

- Контакт XYZ [11, 0, 0], поворот единичный, Bond с базой

## Сверка проекций

По видам NX сверены три наружные проушины, два ряда торцевых отверстий корпуса, глухие отверстия крышки и прорезь контакта. NX измерил зазор 1 мм между контактом и корпусом при опоре контакта на крышку.

## Проверка после открытия

[Журнал](result.txt) · [Вывод NX](audit.log)

Вхождения 3, прототипы 3, эскизы 12. Все WellConstrained, DOF=0. В сборке одна фиксированная база. Все связи Solved, R/T/IR/IT = 0/0/0/0. Остальные компоненты жёстко связаны с базой через Bond. При изменении размеров посадки не пересчитываются автоматически.

Ниже — измерения NX. BOX содержит минимальные и максимальные координаты X, Y, Z в мм. Данные по цилиндрам, конусам и их осям см. в строках FACE журнала.

- BOX Контакт 11 -29,5 -29,5 96 29,5 29,5
- BOX Крышка 30 -47,5 -47,5 80 47,5 47,5
- BOX Корпус 0 -59,7964607176052 -67,5 35 59,7964607176052 47,5

- Крышка / Контакт — касание
- Корпус / Контакт — раздельно
- Корпус / Крышка — касание

### Габариты и проекции

- Контакт по осям детали · 85 × 59 × 59 мм
- Крышка по осям детали · 50 × 95 × 95 мм
- Корпус по осям детали · 35 × 119.592921 × 115 мм

[Проекции кромок по данным NX](Виды.png). Положения надписей размеров вынесены на отдельные листы проекций эскизов.

Расстояния между раздельными телами по минимуму NX.

- Корпус / Контакт 0,999999999999997 mm

### История построения

**Контакт**

- LABEL=Value RELATIONS=Horizontal, Vertical, Collinear, Coincident
- PROFILE=SKETCH_000 curves=17 circles=0 dimensions=14
- LABEL=Value RELATIONS=PointOnCurve, Coincident
- PROFILE=SKETCH_001 curves=2 circles=1 dimensions=2
- LABEL=Value RELATIONS=PointOnCurve, Vertical, Horizontal, Coincident
- PROFILE=SKETCH_002 curves=7 circles=0 dimensions=3
- Revolve(1) section curves=16
- Extrude(3) section curves=1
- Extrude(5) section curves=4

**Крышка**

- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, Coincident
- PROFILE=SKETCH_000 curves=9 circles=0 dimensions=9
- LABEL=Value RELATIONS=Horizontal, PointOnCurve, EqualRadius, Coincident
- PROFILE=SKETCH_001 curves=5 circles=3 dimensions=4
- LABEL=Value RELATIONS=PointOnCurve, Coincident
- PROFILE=SKETCH_002 curves=2 circles=1 dimensions=2
- Revolve(1) section curves=8
- Extrude(3) section curves=3
- Extrude(5) section curves=1

**Корпус**

- LABEL=Value RELATIONS=Horizontal, Vertical, Coincident
- PROFILE=SKETCH_000 curves=12 circles=0 dimensions=10
- LABEL=Value RELATIONS=Horizontal, PointOnCurve, Vertical, Coincident
- PROFILE=SKETCH_001 curves=8 circles=1 dimensions=4
- LABEL=Value RELATIONS=Horizontal, PointOnCurve, Vertical, Coincident
- PROFILE=SKETCH_002 curves=8 circles=1 dimensions=4
- LABEL=Value RELATIONS=Horizontal, PointOnCurve, Vertical, Coincident
- PROFILE=SKETCH_003 curves=8 circles=1 dimensions=4
- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, EqualRadius, Coincident
- PROFILE=SKETCH_004 curves=13 circles=8 dimensions=7
- LABEL=Value RELATIONS=PointOnCurve, Coincident
- PROFILE=SKETCH_005 curves=2 circles=1 dimensions=2
- Revolve(1) section curves=12
- Extrude(3) section curves=5
- Extrude(5) section curves=5
- Extrude(7) section curves=5
- Extrude(9) section curves=3
- Extrude(10) section curves=3
- Extrude(11) section curves=2
- Extrude(13) section curves=1

### Проверка изменения размеров на временных копиях

V — объём тела до и после в мм³. В журнале DIM приведены имена ведущих размеров.

- EDIT Контакт.prt
- TEST SKETCH_000 VerticalDim p13 5 -> 5,02 V=55947,5997142473 -> 56030,9622829243 errors=0 changed=True
- TEST SKETCH_001 HorizontalDim p17 6 -> 6,02 V=55947,5997142473 -> 55947,5997142887 errors=0 changed=False
- TEST SKETCH_001 DiameterDim p16 5 -> 5,02 V=55947,5997142473 -> 55944,8223212947 errors=0 changed=True
- TEST SKETCH_002 HorizontalDim p22 13 -> 13,02 V=55947,5997142473 -> 55946,8977215772 errors=0 changed=True
- EDIT Крышка.prt
- TEST SKETCH_000 VerticalDim p8 3 -> 3,02 V=228299,670376398 -> 228588,474193815 errors=0 changed=True
- TEST SKETCH_001 VerticalDim p14 37,5 -> 37,52 V=228299,670376398 -> 228299,670376398 errors=0 changed=False
- TEST SKETCH_001 VerticalDim p13 18,75 -> 18,77 V=228299,670376398 -> 228299,670376398 errors=0 changed=False
- TEST SKETCH_001 HorizontalDim p12 64,9519052 -> 64,9719052 V=228299,670376398 -> 228299,670376398 errors=0 changed=False
- TEST SKETCH_001 DiameterDim p11 8 -> 8,02 V=228299,670376398 -> 228287,591580964 errors=0 changed=True
- TEST SKETCH_002 HorizontalDim p18 26 -> 26,02 V=228299,670376398 -> 228299,67037644 errors=0 changed=False
- TEST SKETCH_002 DiameterDim p17 6 -> 6,02 V=228299,670376398 -> 228296,360953472 errors=0 changed=True
- EDIT Корпус.prt
- TEST SKETCH_000 VerticalDim p9 17,5 -> 17,52 V=181258,605147912 -> 181419,577998613 errors=0 changed=True
- TEST SKETCH_001 VerticalDim p15 14,5 -> 14,52 V=181258,605147912 -> 181264,605147815 errors=0 changed=True
- TEST SKETCH_001 DiameterDim p13 11 -> 11,02 V=181258,605147912 -> 181253,416807644 errors=0 changed=True
- TEST SKETCH_002 VerticalDim p21 14,5 -> 14,52 V=181258,605147912 -> 181264,605147914 errors=0 changed=True
- TEST SKETCH_002 DiameterDim p19 11 -> 11,02 V=181258,605147912 -> 181253,416807644 errors=0 changed=True
- TEST SKETCH_003 VerticalDim p27 14,5 -> 14,52 V=181258,605147912 -> 181264,605147909 errors=0 changed=True
- TEST SKETCH_003 DiameterDim p25 11 -> 11,02 V=181258,605147912 -> 181253,416807644 errors=0 changed=True
- TEST SKETCH_004 VerticalDim p36 17,5 -> 17,52 V=181258,605147912 -> 181258,605147912 errors=0 changed=False
- TEST SKETCH_004 VerticalDim p35 40 -> 40,02 V=181258,605147912 -> 181258,605147912 errors=0 changed=False
- TEST SKETCH_004 VerticalDim p34 18,75 -> 18,77 V=181258,605147912 -> 181258,605147912 errors=0 changed=False
- TEST SKETCH_004 HorizontalDim p33 64,9519052 -> 64,9719052 V=181258,605147912 -> 181258,605147912 errors=0 changed=False
- TEST SKETCH_004 DiameterDim p32 5 -> 5,02 V=181258,605147912 -> 181257,031209992 errors=0 changed=True
- TEST SKETCH_005 HorizontalDim p44 17 -> 17,02 V=181258,605147912 -> 181258,60514795 errors=0 changed=False
- TEST SKETCH_005 DiameterDim p43 5 -> 5,02 V=181258,605147912 -> 181257,014327178 errors=0 changed=True

Интерактивная проверка читаемости всех размеров и перетаскивания компонентов остаётся открытой. Результаты сопоставления переходов и других мелких элементов приведены в примечаниях.
