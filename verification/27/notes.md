# № 27 · Корпус в сборе · стр. 29

- Ось.prt × 1
- Контакт.prt × 1
- Корпус.prt × 1
- Кольцо.prt × 1

Крепёж исключён. Резьба не моделируется.
База — корпус X0…90, Ø120/60/30 и отверстие Ø15 со ступенью М12, с торца выборка Ø90 на 10. Число отверстий Ø10 по Ø100 не задано, принято 4 по симметрии вида, глубина 15. Ось 110, выступает на 20 при совмещении торцов с корпусом. Ступень М12×28 от X62 против X65, зазор сохранён. Кольцо Ø50×20 с Ø15 центрировано по отверстию поперечного штифта: X=−20+13−10=−17, контакт перед ним от X−19. М6 по осям ±17,5. Штифт 6 исключён как крепёж по ГОСТ. Контакт лист 2, Ø50 с шейкой 10, R3, подъём 5−2 за 16, R2. Полки с высотой 6 и внутренней шириной 14. Мелкие радиусы проточки оси требуют сверки.
## Карта видов и положения

XY, YZ, ZX, XZ имеют нормали +Z, +X, +Y, −Y. Координаты в мм. Окружности заданы тройкой (центр, радиус), дуги тремя точками. R — вращение, + и − — добавление и вырез по двум пределам.

## Ось

SKETCH_000 XY — [[(0, 0), (0, 6.5), (1, 7.5), (82, 7.5), (82, 4.75), (86, 4.75), (87.25, 6), (109, 6), (110, 5), (110, 0)]]. Операции (('R', 0, 360),)

SKETCH_001 XZ — ((13, 0, 3),). Операции (('-', -10, 10),)

## Корпус

SKETCH_000 XY — [[(0, 45), (0, 60), (35, 60), (35, 30), (65, 30), (65, 15), (90, 15), (90, 6), (65, 6), (65, 7.5), (10, 7.5), (10, 45)]]. Операции (('R', 0, 360),)

SKETCH_001 YZ — ((50, 0, 2.5), (-50, 0, 2.5), (0, 50, 2.5), (0, -50, 2.5)). Операции (('-', 0, 15),)

## Кольцо

SKETCH_000 XY — [[(0, 7.5), (0, 25), (20, 25), (20, 7.5)]]. Операции (('R', 0, 360),)

SKETCH_001 YZ — ((0, -17.5, 3), (0, 17.5, 3)). Операции (('-', 0, 20),)

SKETCH_002 XZ — [[(0, -14.5), (0, -13.5), (1, -14.5)]]. Операции (('RC', -17.5, 360),)

SKETCH_003 XZ — [[(0, 20.5), (0, 21.5), (1, 20.5)]]. Операции (('RC', 17.5, 360),)

SKETCH_004 XZ — ((10, 0, 3),). Операции (('-', -26, 26),)

## Контакт

SKETCH_000 XY — ([(-5, 27), (-5, 26.832815729997478, -5.59464882278818, 25.03997281599589, -8, 26.832815729997478), (-7.142857142857143, 23.957871187497748, 0, -25, 0, 0), (7.142857142857143, 23.957871187497748, 5.59464882278818, 25.03997281599589, 8, 26.832815729997478), (5, 26.832815729997478), (5, 27)], (0, 0, 7.5), (0, -17.5, 3.5), (0, 17.5, 3.5)). Операции (('T', 0, 2),)

Flange 90°, длина 15.721179403900294, внутренний R2, кромки по серединам (0, 27, 2)

- Корпус XYZ [0, 0, 0], поворот единичный, Fix

- Ось XYZ [-20, 0, 0], поворот единичный, Bond с базой

- Кольцо XYZ [-17, 0, 0], поворот единичный, Bond с базой

- Контакт XYZ [-19, 0, 0], поворот [0, 1, 0, 0, 0, 1, 1, 0, 0], Bond с базой

Верх контакта имеет общую высоту 60 мм и ступень 5 мм. Длина его боковых полок требует уточнения по размеру 15 мм.

## Проверка после открытия

[Журнал](result.txt) · [Вывод NX](audit.log)

Вхождения 4, прототипы 4, эскизы 10. Все WellConstrained, DOF=0. В сборке одна фиксированная база. Все связи Solved, R/T/IR/IT = 0/0/0/0. Остальные компоненты жёстко связаны с базой через Bond. При изменении размеров посадки не пересчитываются автоматически.

Ниже — измерения NX. BOX содержит минимальные и максимальные координаты X, Y, Z в мм. Данные по цилиндрам, конусам и их осям см. в строках FACE журнала.

- BOX Контакт -20,0000000000265 -24,9999999997773 -25 -14,0000000000264 24,9999999997773 60,0000000000899
- BOX Кольцо -17 -25 -25 3 25 25
- BOX Ось -20 -7,5 -7,5 90 7,5 7,5
- BOX Корпус 0 -60 -60 90 60 60

- Кольцо / Контакт — касание
- Ось / Контакт — касание
- Ось / Кольцо — касание
- Корпус / Контакт — раздельно
- Корпус / Кольцо — раздельно
- Корпус / Ось — касание

### Габариты и проекции

- Контакт по осям детали · 50 × 85 × 6 мм
- Кольцо по осям детали · 20 × 50 × 50 мм
- Ось по осям детали · 110 × 15 × 15 мм
- Корпус по осям детали · 90 × 120 × 120 мм

[Проекции кромок по данным NX](Виды.png). Положения надписей размеров вынесены на отдельные листы проекций эскизов.

Расстояния между раздельными телами по минимуму NX.

- Корпус / Контакт 14,0000000000264 mm
- Корпус / Кольцо 7 mm

### История построения

**Контакт**

- THICKNESS=2
- BEND_STATE=Bent
- BEND_STATE=Bent
- BEND_STATE=Bent
- BEND_STATE=Bent
- AdvancedFlange
- AdvancedFlange
- AdvancedFlange
- AdvancedFlange
- LABEL=Value RELATIONS=Tangent, EqualRadius, PointOnCurve, Horizontal, Vertical, Coincident
- PROFILE=SKETCH_000 curves=11 circles=3 dimensions=8
- FLANGES=4 BENDS=0 CONTOUR_FLANGES=0
- SB Tab(1) section curves=9

**Кольцо**

- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, Coincident
- PROFILE=SKETCH_000 curves=5 circles=0 dimensions=3
- LABEL=Value RELATIONS=PointOnCurve, Vertical, EqualRadius, Coincident
- PROFILE=SKETCH_001 curves=3 circles=2 dimensions=2
- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, Coincident
- PROFILE=SKETCH_002 curves=4 circles=0 dimensions=3
- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, Coincident
- PROFILE=SKETCH_003 curves=4 circles=0 dimensions=3
- LABEL=Value RELATIONS=PointOnCurve, Coincident
- PROFILE=SKETCH_004 curves=2 circles=1 dimensions=2
- Revolve(1) section curves=4
- Extrude(3) section curves=2
- Revolve(5) section curves=3
- Revolve(7) section curves=3
- Extrude(9) section curves=1

**Ось**

- LABEL=Value RELATIONS=Horizontal, Vertical, Coincident
- PROFILE=SKETCH_000 curves=10 circles=0 dimensions=11
- LABEL=Value RELATIONS=PointOnCurve, Coincident
- PROFILE=SKETCH_001 curves=2 circles=1 dimensions=2
- Revolve(1) section curves=10
- Extrude(3) section curves=1

**Корпус**

- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, Collinear, Coincident
- PROFILE=SKETCH_000 curves=13 circles=0 dimensions=10
- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, EqualRadius, Coincident
- PROFILE=SKETCH_001 curves=6 circles=4 dimensions=3
- Revolve(1) section curves=12
- Extrude(3) section curves=4

### Проверка изменения размеров на временных копиях

V — объём тела до и после в мм³. В журнале DIM приведены имена ведущих размеров.

- EDIT Контакт.prt
- TEST SKETCH_000 VerticalDim p7 17,50000000022 -> 17,52000000022 V=4574,02646093166 -> 4574,02646093606 errors=0 changed=True
- TEST SKETCH_000 DiameterDim p3 7 -> 7,02 V=4574,02646093166 -> 4573,145558356 errors=0 changed=True
- EDIT Кольцо.prt
- TEST SKETCH_000 VerticalDim p2 17,5 -> 17,52 V=33587,9861274925 -> 33649,7100953523 errors=0 changed=True
- TEST SKETCH_001 VerticalDim p6 35 -> 35,02 V=33587,9861274925 -> 33588,1062342875 errors=0 changed=True
- TEST SKETCH_001 DiameterDim p5 6 -> 6,02 V=33587,9861274925 -> 33580,8094690459 errors=0 changed=True
- TEST SKETCH_002 VerticalDim p11 1 -> 1,02 V=33587,9861274925 -> 33588,1914603457 errors=0 changed=True
- TEST SKETCH_003 VerticalDim p16 1 -> 1,02 V=33587,9861274925 -> 33587,7553251522 errors=0 changed=True
- TEST SKETCH_004 HorizontalDim p20 10 -> 10,02 V=33587,9861274925 -> 33587,9861274815 errors=0 changed=True
- TEST SKETCH_004 DiameterDim p19 6 -> 6,02 V=33587,9861274925 -> 33581,2946354029 errors=0 changed=True
- EDIT Ось.prt
- TEST SKETCH_000 VerticalDim p10 1 -> 1,02 V=17005,2830655459 -> 17081,0212620155 errors=0 changed=True
- TEST SKETCH_001 HorizontalDim p14 13 -> 13,02 V=17005,2830655459 -> 17005,2830655423 errors=0 changed=True
- TEST SKETCH_001 DiameterDim p13 6 -> 6,02 V=17005,2830655459 -> 17002,5682653288 errors=0 changed=True
- EDIT Корпус.prt
- TEST SKETCH_000 VerticalDim p9 15 -> 15,02 V=420993,050535117 -> 421256,988300316 errors=0 changed=True
- TEST SKETCH_001 VerticalDim p14 100 -> 100,02 V=420993,050535117 -> 420993,050535117 errors=0 changed=True
- TEST SKETCH_001 DiameterDim p12 5 -> 5,02 V=420993,050535117 -> 420983,606907601 errors=0 changed=True

Интерактивная проверка читаемости всех размеров и перетаскивания компонентов остаётся открытой. Результаты сопоставления переходов и других мелких элементов приведены в примечаниях.
