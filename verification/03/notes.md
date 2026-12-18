# № 3 · Корпус в сборе · стр. 5

- Пластина.prt × 1
- Фланец 2.prt × 1
- Корпус.prt × 1
- Фланец 4.prt × 1

Крепёж исключён. Резьба не моделируется.
Корпус — база X0…120, Ø72/60, дно 6, Ø26, скругления R8 и R2. Зенковка Ø16,5 под 90°, Ø9 на оси М8 фланца 2 в X104 (120+6−30+8). Пластина 98×56×5, боковые выборки до ширины 50 высотой 20, четыре Ø7 с базами 82×42; ось X63=104−41, Z0. Фланец 2 Ø72, Ø60; фланец 4 Ø58, М24×1,5 и Ø16. Нижние выступы до Z−6 шириной от Y13 до окружности, М6 → Ø6 на Y±21. Фланец 4 развёрнут по X, плоскость в X6=104−82+8−24. По оси Z отступ от пластины до прямоугольного выступа по виду 21−5. Имена согласованы.
## Карта видов и положения

XY, YZ, ZX, XZ имеют нормали +Z, +X, +Y, −Y. Координаты в мм. Окружности заданы тройкой (центр, радиус), дуги тремя точками. R — вращение, + и − — добавление и вырез по двум пределам.

## Пластина

SKETCH_000 XY — ([(-49, -28), (49, -28), (49, -10), (25, -10), (25, 10), (49, 10), (49, 28), (-49, 28), (-49, 10), (-25, 10), (-25, -10), (-49, -10)], (-41, -21, 3.5), (-41, 21, 3.5), (41, -21, 3.5), (41, 21, 3.5)). Операции (('+', 0, 5),)

## Фланец 2

SKETCH_000 XY — [[(18, 0), (18, 30), (24, 30), (24, 36), (30, 36), (30, 0)]]. Операции (('R', 0, 360),)

SKETCH_001 YZ — ([(13, 0), (30, 0, 29.8496231131986, -3, 0, 0), (29.393876913398138, -6), (13, -6)], [(-13, 0), (-30, 0, -29.8496231131986, -3, 0, 0), (-29.393876913398138, -6), (-13, -6)]). Операции (('+', 0, 18),)

SKETCH_002 XY — ((8, -21, 3), (8, 21, 3)). Операции (('-', -6, 0),)

SKETCH_003 YZ — ([(-8, 21), (8, 21), (8, 28.91366458960192, 0, 30, 0, 0), (-8, 28.91366458960192)],). Операции (('+', 0, 18),)

SKETCH_004 XY — ((8, 0, 4),). Операции (('-', 21, 31),)

## Корпус

SKETCH_000 XY — [[(0, 13), (0, 28, 2.3431457505076203, 33.65685424949238, 8, 28), (8, 36), (120, 36), (120, 30), (8, 30, 6.585786437626905, 29.414213562373096, 8, 28), (6, 28), (6, 13)]]. Операции (('R', 0, 360),)

SKETCH_001 XY — ((104, 0, 4.5),). Операции (('-', 28, 38),)

SKETCH_002 ZX — [[(32.25, 108.5), (36, 112.25), (36, 108.5)]]. Операции (('RC', 104, 360),)

## Фланец 4

SKETCH_000 XY — [[(18, 8), (18, 29), (21, 29), (24, 26), (24, 12), (52.4, 12), (54, 10.4), (54, 8)]]. Операции (('R', 0, 360),)

SKETCH_001 YZ — ([(13, 0), (29, 0, 28.844410203711913, -3, 0, 0), (28.372521918222215, -6), (13, -6)], [(-13, 0), (-29, 0, -28.844410203711913, -3, 0, 0), (-28.372521918222215, -6), (-13, -6)]). Операции (('+', 0, 18),)

SKETCH_002 XY — ((8, -21, 3), (8, 21, 3)). Операции (('-', -6, 0),)

- Корпус XYZ [0, 0, 0], поворот единичный, Fix

- Пластина XYZ [63, 0, 0], поворот единичный, Bond с базой

- Фланец 2 XYZ [96, 0, 0], поворот единичный, Bond с базой

- Фланец 4 XYZ [30, 0, 0], поворот [-1, 0, 0, 0, -1, 0, 0, 0, 1], Bond с базой

## Проверка после открытия

[Журнал](result.txt) · [Вывод NX](audit.log)

Вхождения 4, прототипы 4, эскизы 12. Все WellConstrained, DOF=0. В сборке одна фиксированная база. Все связи Solved, R/T/IR/IT = 0/0/0/0. Остальные компоненты жёстко связаны с базой через Bond. При изменении размеров посадки не пересчитываются автоматически.

Ниже — измерения NX. BOX содержит минимальные и максимальные координаты X, Y, Z в мм. Данные по цилиндрам, конусам и их осям см. в строках FACE журнала.

- BOX Фланец 4 -24 -29 -29 30 29 29
- BOX Фланец 2 96 -36 -36 126 36 36
- BOX Пластина 14 -28 0 112 28 5
- BOX Корпус 0 -36 -36 120 36 36

- Фланец 2 / Фланец 4 — раздельно
- Пластина / Фланец 4 — касание
- Пластина / Фланец 2 — касание
- Корпус / Фланец 4 — касание
- Корпус / Фланец 2 — касание
- Корпус / Пластина — раздельно

### Габариты и проекции

- Фланец 4 по осям детали · 54 × 58 × 58 мм
- Фланец 2 по осям детали · 30 × 72 × 72 мм
- Пластина по осям детали · 98 × 56 × 5 мм
- Корпус по осям детали · 120 × 72 × 72 мм

[Проекции кромок по данным NX](Виды.png). Положения надписей размеров вынесены на отдельные листы проекций эскизов.

Расстояния между раздельными телами по минимуму NX.

- Фланец 2 / Фланец 4 66 mm
- Корпус / Пластина 1,55707469334422 mm

### История построения

**Фланец 4**

- LABEL=Value RELATIONS=Horizontal, Vertical, Coincident
- PROFILE=SKETCH_000 curves=9 circles=0 dimensions=10
- LABEL=Value RELATIONS=Horizontal, PointOnCurve, Vertical, Collinear, EqualRadius, Coincident
- PROFILE=SKETCH_001 curves=12 circles=0 dimensions=3
- LABEL=Value RELATIONS=PointOnCurve, Vertical, EqualRadius, Coincident
- PROFILE=SKETCH_002 curves=4 circles=2 dimensions=3
- Revolve(1) section curves=8
- Extrude(3) section curves=8
- Extrude(5) section curves=2

**Фланец 2**

- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, Coincident
- PROFILE=SKETCH_000 curves=7 circles=0 dimensions=5
- LABEL=Value RELATIONS=Horizontal, PointOnCurve, Vertical, Collinear, EqualRadius, Coincident
- PROFILE=SKETCH_001 curves=12 circles=0 dimensions=3
- LABEL=Value RELATIONS=PointOnCurve, Vertical, EqualRadius, Coincident
- PROFILE=SKETCH_002 curves=4 circles=2 dimensions=3
- LABEL=Value RELATIONS=PointOnCurve, Vertical, Horizontal, Coincident
- PROFILE=SKETCH_003 curves=5 circles=0 dimensions=3
- LABEL=Value RELATIONS=PointOnCurve, Coincident
- PROFILE=SKETCH_004 curves=2 circles=1 dimensions=2
- Revolve(1) section curves=6
- Extrude(3) section curves=8
- Extrude(5) section curves=2
- Extrude(7) section curves=4
- Extrude(9) section curves=1

**Пластина**

- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, EqualRadius, Collinear, Coincident
- PROFILE=SKETCH_000 curves=23 circles=4 dimensions=7
- Extrude(1) section curves=16

**Корпус**

- LABEL=Value RELATIONS=Horizontal, Vertical, PointOnCurve, Coincident
- PROFILE=SKETCH_000 curves=13 circles=0 dimensions=5
- LABEL=Value RELATIONS=PointOnCurve, Coincident
- PROFILE=SKETCH_001 curves=2 circles=1 dimensions=2
- LABEL=Value RELATIONS=Horizontal, Vertical, Coincident
- PROFILE=SKETCH_002 curves=4 circles=0 dimensions=4
- Revolve(1) section curves=8
- Extrude(3) section curves=1
- Revolve(5) section curves=3

### Проверка изменения размеров на временных копиях

V — объём тела до и после в мм³. В журнале DIM приведены имена ведущих размеров.

- EDIT Фланец 4.prt
- TEST SKETCH_000 VerticalDim p9 3 -> 3,02 V=24373,7524745713 -> 24389,9681192384 errors=0 changed=True
- TEST SKETCH_001 HorizontalDim p14 56,745043836 -> 56,765043836 V=24373,7524745713 -> 24350,1508673829 errors=0 changed=True
- TEST SKETCH_002 VerticalDim p19 42 -> 42,02 V=24373,7524745713 -> 24373,7524745713 errors=0 changed=True
- TEST SKETCH_002 DiameterDim p17 6 -> 6,02 V=24373,7524745713 -> 24371,4867579495 errors=0 changed=True
- EDIT Фланец 2.prt
- TEST SKETCH_000 VerticalDim p4 6 -> 6,02 V=46722,3187716369 -> 46749,4696719863 errors=0 changed=True
- TEST SKETCH_001 HorizontalDim p9 58,787753826 -> 58,807753826 V=46722,3187716369 -> 46696,0553457692 errors=0 changed=True
- TEST SKETCH_002 VerticalDim p14 42 -> 42,02 V=46722,3187716369 -> 46722,3187716369 errors=0 changed=True
- TEST SKETCH_002 DiameterDim p12 6 -> 6,02 V=46722,3187716369 -> 46720,0530550152 errors=0 changed=True
- TEST SKETCH_003 VerticalDim p19 21,0000000106 -> 21,0200000106 V=46722,3187716369 -> 46717,5640792906 errors=0 changed=True
- TEST SKETCH_004 HorizontalDim p23 8 -> 8,02 V=46722,3187716369 -> 46722,3187715983 errors=0 changed=True
- TEST SKETCH_004 DiameterDim p22 8 -> 8,02 V=46722,3187716369 -> 46720,0877510392 errors=0 changed=True
- EDIT Пластина.prt
- TEST SKETCH_000 VerticalDim p6 56 -> 56,02 V=21870,3097998705 -> 21880,1097998705 errors=0 changed=True
- TEST SKETCH_000 DiameterDim p0 7 -> 7,02 V=21870,3097998705 -> 21865,9052869702 errors=0 changed=True
- EDIT Корпус.prt
- TEST SKETCH_000 VerticalDim p4 15 -> 15,02 V=159676,922771899 -> 159786,02719656 errors=0 changed=True
- TEST SKETCH_001 HorizontalDim p8 104 -> 104,02 V=159676,922771899 -> 159677,579205424 errors=0 changed=True
- TEST SKETCH_001 DiameterDim p7 9 -> 9,02 V=159676,922771899 -> 159676,236395642 errors=0 changed=True
- TEST SKETCH_002 VerticalDim p14 3,75 -> 3,77 V=159676,922771899 -> 159675,646821653 errors=0 changed=True

Интерактивная проверка читаемости всех размеров и перетаскивания компонентов остаётся открытой. Результаты сопоставления переходов и других мелких элементов приведены в примечаниях.
