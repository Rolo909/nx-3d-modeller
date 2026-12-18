# № 14 · Корпус в сборе · стр. 16

- Корпус.prt × 1
- Крышка.prt × 1
- Втулка.prt × 1

Крепёж исключён. Резьба не моделируется.
Корпус — база. По разрезу А высота 60, длина 146, ширина 60. Центральная выборка 72, скругление R10, R44, посадка Ø60 с расточкой R32 на 28 с переднего торца. По виду сверху окно шириной 28, литейные переходы приняты R4 из 3…5. Опоры с Ø9 по 126×40, сверху четыре М8×12 на 15 по 86×40. Крышка Ø60, R44, уступ R32, четыре Ø9 на 86×40, бобышки R10, М10 по центру. Втулка Ø60/45×60. По схеме ось Y.
## Карта видов и положения

XY, YZ, ZX, XZ имеют нормали +Z, +X, +Y, −Y. Координаты в мм. Окружности заданы тройкой (центр, радиус), дуги тремя точками. R — вращение, + и − — добавление и вырез по двум пределам.

## Корпус

SKETCH_000 XZ — ([(-53, 0), (-30, 0, 0, -30, 0, 0), (30, 0), (53, 0), (53, -60), (-53, -60)],). Операции (('+', -30, 30),)

SKETCH_001 XZ — нижняя выемка 72, дуга R44 и две касательные дуги R10. Вырез через тело на 60.

SKETCH_002 XY — ([(-69.0, -30.0), (-40.0, -30.0, -37.17157287525381, -28.82842712474619, -40.0, -26.0), (-36.0, -26.0), (-36.0, 26.0, -37.17157287525381, 28.82842712474619, -40.0, 26.0), (-40.0, 30.0), (-69.0, 30.0, -71.82842712474618, 28.82842712474619, -69.0, 26.0), (-73.0, 26.0), (-73.0, -26.0, -71.82842712474618, -28.82842712474619, -69.0, -26.0)], (-63, -20, 4.5), (-63, 20, 4.5)). Операции (('+', -60, -46),)

SKETCH_003 XY — ([(40.0, -30.0), (69.0, -30.0, 71.82842712474618, -28.82842712474619, 69.0, -26.0), (73.0, -26.0), (73.0, 26.0, 71.82842712474618, 28.82842712474619, 69.0, 26.0), (69.0, 30.0), (40.0, 30.0, 37.17157287525381, 28.82842712474619, 40.0, 26.0), (36.0, 26.0), (36.0, -26.0, 37.17157287525381, -28.82842712474619, 40.0, -26.0)], (63, -20, 4.5), (63, 20, 4.5)). Операции (('+', -60, -46),)

SKETCH_004 XZ — ((0, 0, 32),). Операции (('-', 2, 30),)

SKETCH_005 XY — ([(-28.0, -14.0), (28.0, -14.0, 30.82842712474619, -12.82842712474619, 28.0, -10.0), (32.0, -10.0), (32.0, 10.0, 30.82842712474619, 12.82842712474619, 28.0, 10.0), (28.0, 14.0), (-28.0, 14.0, -30.82842712474619, 12.82842712474619, -28.0, 10.0), (-32.0, 10.0), (-32.0, -10.0, -30.82842712474619, -12.82842712474619, -28.0, -10.0)],). Операции (('-', -50, 0),)

SKETCH_006 XY — ((-43, -20, 4.0), (-43, 20, 4.0), (43, -20, 4.0), (43, 20, 4.0)). Операции (('-', -15, 0),)

## Крышка

SKETCH_000 XZ — ([(-53, 0), (-30, 0, 0, 30, 0, 0), (30, 0), (53, 0), (53, 14), (41.71330722922842, 14, 0, 44, 0, 0), (-41.71330722922842, 14), (-53, 14)],). Операции (('+', -30, 30),)

SKETCH_001 XZ — ((0, 0, 32),). Операции (('-', 2, 30),)

SKETCH_002 XY — ((-43, -20, 4.5), (-43, 20, 4.5), (43, -20, 4.5), (43, 20, 4.5), (0, 0, 5)). Операции (('-', 0, 45),)

SKETCH_003 XY — ((-43, -20, 10.0),). Операции (('-', 14, 48),)

SKETCH_004 XY — ((-43, 20, 10.0),). Операции (('-', 14, 48),)

SKETCH_005 XY — ((43, -20, 10.0),). Операции (('-', 14, 48),)

SKETCH_006 XY — ((43, 20, 10.0),). Операции (('-', 14, 48),)

## Втулка

SKETCH_000 XY — [[(0, 22.5), (0, 30), (60, 30), (60, 22.5)]]. Операции (('R', 0, 360),)

- Корпус XYZ [0, 0, 0], поворот единичный, Fix

- Крышка XYZ [0, 0, 0], поворот единичный, Bond с базой

- Втулка XYZ [0, -30, 0], поворот [0, 1, 0, 0, 0, 1, 1, 0, 0], Bond с базой

После пробы с контролем координат удалено одно избыточное ограничение горизонтальности в эскизе нижней выемки. Сравнение точек кривых до и после дало нулевое отклонение. Сверены проекции с опорными фланцами, полуцилиндрической посадкой, верхней и нижней частью корпуса.

## Проверка после открытия

[Журнал](result.txt) · [Вывод NX](audit.log)

Вхождения 3, прототипы 3, эскизы 15. Все WellConstrained, DOF=0. В сборке одна фиксированная база. Все связи Solved, R/T/IR/IT = 0/0/0/0. Остальные компоненты жёстко связаны с базой через Bond. При изменении размеров посадки не пересчитываются автоматически.

Ниже — измерения NX. BOX содержит минимальные и максимальные координаты X, Y, Z в мм. Данные по цилиндрам, конусам и их осям см. в строках FACE журнала.

- BOX Втулка -30 -30 -30 30 30 30
- BOX Крышка -53 -30 -1,95943487863577E-15 53 30 44
- BOX Корпус -73 -30 -60 73 30 0

- Крышка / Втулка — касание
- Корпус / Втулка — касание
- Корпус / Крышка — касание

### Габариты и проекции

- Втулка по осям детали · 60 × 60 × 60 мм
- Крышка по осям детали · 106 × 60 × 44 мм
- Корпус по осям детали · 146 × 60 × 60 мм

[Проекции кромок по данным NX](Виды.png). Положения надписей размеров вынесены на отдельные листы проекций эскизов.

### История построения

**Втулка**

- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, Coincident
- PROFILE=SKETCH_000 curves=5 circles=0 dimensions=3
- Revolve(1) section curves=4

**Крышка**

- LABEL=Value RELATIONS=Horizontal, PointOnCurve, Vertical, Collinear, Coincident
- PROFILE=SKETCH_000 curves=12 circles=0 dimensions=4
- LABEL=Value RELATIONS=Coincident
- PROFILE=SKETCH_001 curves=1 circles=1 dimensions=1
- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, EqualRadius, Coincident
- PROFILE=SKETCH_002 curves=9 circles=5 dimensions=4
- LABEL=Value RELATIONS=Coincident
- PROFILE=SKETCH_003 curves=2 circles=1 dimensions=3
- LABEL=Value RELATIONS=Coincident
- PROFILE=SKETCH_004 curves=2 circles=1 dimensions=3
- LABEL=Value RELATIONS=Coincident
- PROFILE=SKETCH_005 curves=2 circles=1 dimensions=3
- LABEL=Value RELATIONS=Coincident
- PROFILE=SKETCH_006 curves=2 circles=1 dimensions=3
- Extrude(1) section curves=8
- Extrude(3) section curves=1
- Extrude(5) section curves=5
- Extrude(7) section curves=1
- Extrude(9) section curves=1
- Extrude(11) section curves=1
- Extrude(13) section curves=1

**Корпус**

- LABEL=Value RELATIONS=Horizontal, PointOnCurve, Vertical, Collinear, Coincident
- PROFILE=SKETCH_000 curves=9 circles=0 dimensions=3
- LABEL=Value RELATIONS=Tangent, EqualRadius, PointOnCurve, Vertical, Coincident
- PROFILE=SKETCH_001 curves=7 circles=0 dimensions=4
- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, EqualRadius, Coincident
- PROFILE=SKETCH_002 curves=25 circles=2 dimensions=7
- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, EqualRadius, Coincident
- PROFILE=SKETCH_003 curves=25 circles=2 dimensions=7
- LABEL=Value RELATIONS=Coincident
- PROFILE=SKETCH_004 curves=1 circles=1 dimensions=1
- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, EqualRadius, Coincident
- PROFILE=SKETCH_005 curves=22 circles=0 dimensions=3
- LABEL=Value RELATIONS=PointOnCurve, Horizontal, Vertical, EqualRadius, Coincident
- PROFILE=SKETCH_006 curves=8 circles=4 dimensions=3
- Extrude(1) section curves=6
- Extrude(3) section curves=6
- Extrude(5) section curves=10
- Extrude(7) section curves=10
- Extrude(9) section curves=1
- Extrude(11) section curves=8
- Extrude(13) section curves=4

### Проверка изменения размеров на временных копиях

V — объём тела до и после в мм³. В журнале DIM приведены имена ведущих размеров.

- EDIT Втулка.prt
- TEST SKETCH_000 VerticalDim p2 7,5 -> 7,52 V=74220,1264410589 -> 74446,396510341 errors=0 changed=True
- EDIT Крышка.prt
- TEST SKETCH_000 HorizontalDim p3 106 -> 106,02 V=99956,0798602743 -> 99972,8798584035 errors=0 changed=True
- TEST SKETCH_001 DiameterDim p6 64 -> 64,02 V=99956,0798602743 -> 99928,1254113191 errors=0 changed=True
- TEST SKETCH_002 VerticalDim p12 40 -> 40,02 V=99956,0798602743 -> 99956,0798602743 errors=0 changed=True
- TEST SKETCH_002 DiameterDim p10 10 -> 10,02 V=99956,0798602743 -> 99951,8893330935 errors=0 changed=True
- TEST SKETCH_003 VerticalDim p17 20 -> 20,02 V=99956,0798602743 -> 99956,0798603145 errors=0 changed=True
- TEST SKETCH_003 DiameterDim p15 20 -> 20,02 V=99956,0798602743 -> 99953,016831375 errors=0 changed=True
- TEST SKETCH_004 VerticalDim p22 20 -> 20,02 V=99956,0798602743 -> 99956,0798603084 errors=0 changed=True
- TEST SKETCH_004 DiameterDim p20 20 -> 20,02 V=99956,0798602743 -> 99953,0168326555 errors=0 changed=True
- TEST SKETCH_005 VerticalDim p27 20 -> 20,02 V=99956,0798602743 -> 99956,0798603417 errors=0 changed=True
- TEST SKETCH_005 DiameterDim p25 20 -> 20,02 V=99956,0798602743 -> 99953,0168311838 errors=0 changed=True
- TEST SKETCH_006 VerticalDim p32 20 -> 20,02 V=99956,0798602743 -> 99956,0798601327 errors=0 changed=True
- TEST SKETCH_006 DiameterDim p30 20 -> 20,02 V=99956,0798602743 -> 99953,0168317696 errors=0 changed=True
- EDIT Корпус.prt
- TEST SKETCH_000 VerticalDim p2 60 -> 60,02 V=204860,661943528 -> 204901,461942607 errors=0 changed=True
- TEST SKETCH_001 VerticalDim p8 62 -> 62,02 V=204860,661943528 -> 204860,661940498 errors=0 changed=True
- TEST SKETCH_002 VerticalDim p17 52,00000000087 -> 52,02000000087 V=204860,661943528 -> 204871,208604825 errors=0 changed=True
- TEST SKETCH_002 DiameterDim p12 9 -> 9,02 V=204860,661943528 -> 204852,736331618 errors=0 changed=True
- TEST SKETCH_003 VerticalDim p26 52,00000000087 -> 52,02000000087 V=204860,661943528 -> 204870,581661921 errors=0 changed=True
- TEST SKETCH_003 DiameterDim p21 9 -> 9,02 V=204860,661943528 -> 204852,736332478 errors=0 changed=True
- TEST SKETCH_004 DiameterDim p29 64 -> 64,02 V=204860,661943528 -> 204843,986088868 errors=0 changed=True
- TEST SKETCH_005 VerticalDim p34 20,00000000087 -> 20,02000000087 V=204860,661943528 -> 204838,715207862 errors=0 changed=True
- TEST SKETCH_006 VerticalDim p39 40 -> 40,02 V=204860,661943528 -> 204860,661943528 errors=0 changed=True
- TEST SKETCH_006 DiameterDim p37 8 -> 8,02 V=204860,661943528 -> 204845,563449235 errors=0 changed=True

Интерактивная проверка читаемости всех размеров и перетаскивания компонентов остаётся открытой. Результаты сопоставления переходов и других мелких элементов приведены в примечаниях.
