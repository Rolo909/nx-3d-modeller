# № 1 · Основание в сборе · стр. 3

- Фиксатор.prt × 1
- Тарелка.prt × 1
- Основание.prt × 1

Крепёж исключён. Резьба не моделируется.
База — Основание. Комплект из репозитория без правок. По листу фиксатор из листа 6, R6, Ø14 и 2×Ø9 на 100. Тарелка Ø14, Ø30, R3, угол 90°. Основание 35, фланец 35−20=15, 2×Ø9 и 2×М8, М27, Ø64 глубиной 5. Номиналы М8 и М27 при исключении резьбы соответствуют Ø8 и Ø27.
Тарелка SKETCH_000 → Revolve(1). Фиксатор SKETCH_000 → SB Tab(1), четыре фланца, SKETCH_001 → SB Normal Cutout(7,8). Основание SKETCH_000/001 → Extrude(2,3) и Revolve(4).
Audit-7f539566-cf5b-4f8c-925a-d4c3772b97f8.log и result.txt, AUDIT_OK, FILES_OK. Визуальная и размерная приёмка отдельно.

## Проверка после открытия

[Журнал](result.txt) · [Вывод NX](audit.log)

Вхождения 3, прототипы 3, эскизы 5. Все WellConstrained, DOF=0. В сборке одна фиксированная база. Все связи Solved, R/T/IR/IT = 0/0/0/0. Использованы штатные связи исходника.

Ниже — измерения NX. BOX содержит минимальные и максимальные координаты X, Y, Z в мм. Данные по цилиндрам, конусам и их осям см. в строках FACE журнала.

- BOX Тарелка -37,4852813742386 -37,4852813742386 -75 37,4852813742386 37,4852813742386 -55
- BOX Фиксатор -32,5 -60 -81 32,5 60 -15
- BOX Основание -60 -60 -15 60 60 20

- Фиксатор / Тарелка — объёмное пересечение
- Основание / Тарелка — раздельно
- Основание / Фиксатор — касание

### Габариты и проекции

- Тарелка по осям детали · 20 × 74.970563 × 74.970563 мм
- Фиксатор по осям детали · 65 × 120 × 66 мм
- Основание по осям детали · 120 × 120 × 35 мм

[Проекции кромок по данным NX](Виды.png). Положения надписей размеров вынесены на отдельные листы проекций эскизов.

Расстояния между раздельными телами по минимуму NX.

- Основание / Тарелка 40 mm

### История построения

**Тарелка**

- LABEL=Value RELATIONS=Collinear, Coincident, PointOnCurve, Parallel, Concentric, Tangent, Vertical, Horizontal
- PROFILE=SKETCH_000 curves=9 circles=0 dimensions=6
- Revolve(1) section curves=8

**Фиксатор**

- THICKNESS=6
- BEND_STATE=Bent
- BEND_STATE=Bent
- BEND_STATE=Bent
- BEND_STATE=Bent
- AdvancedFlange
- AdvancedFlange
- AdvancedFlange
- AdvancedFlange
- LABEL=Value RELATIONS=Coincident, Midpoint, Vertical, Horizontal
- PROFILE=SKETCH_000 curves=6 circles=1 dimensions=4
- LABEL=Value RELATIONS=Tangent, Coincident, Vertical, EqualRadius, Concentric, Midpoint
- PROFILE=SKETCH_001 curves=15 circles=2 dimensions=6
- FLANGES=4 BENDS=0 CONTOUR_FLANGES=0
- SB Tab(1) section curves=5
- SB Normal Cutout(7) section curves=12
- SB Normal Cutout(8) section curves=2

**Основание**

- LABEL=Value RELATIONS=Concentric, Coincident, Tangent, EqualRadius, Midpoint, Vertical, Horizontal
- PROFILE=SKETCH_000 curves=16 circles=6 dimensions=9
- LABEL=Value RELATIONS=Collinear, PointOnCurve, EqualRadius, Tangent, Coincident, Vertical, Horizontal
- PROFILE=SKETCH_001 curves=7 circles=0 dimensions=5
- Extrude(2) section curves=13
- Extrude(3) section curves=1
- Revolve(4) section curves=6

### Проверка изменения размеров на временных копиях

V — объём тела до и после в мм³. В журнале DIM приведены имена ведущих размеров.

- EDIT Тарелка.prt
- TEST SKETCH_000 AngularDim p5 45 -> 45,02 V=26459,8545193413 -> 26447,2748612308 errors=0 changed=True
- EDIT Фиксатор.prt
- TEST SKETCH_000 DiameterDim p2 14 -> 14,02 V=36931,1656159459 -> 36928,5247931613 errors=0 changed=True
- TEST SKETCH_001 RadiusDim p24 32,5 -> 32,52 V=36931,1656159459 -> 36950,131422397 errors=0 changed=True
- TEST SKETCH_001 DiameterDim p22 9 -> 9,02 V=36931,1656159459 -> 36927,0774055831 errors=0 changed=True
- EDIT Основание.prt
- TEST SKETCH_000 DiameterDim p6 64 -> 64,02 V=137477,301980351 -> 137467,247313063 errors=0 changed=True
- TEST SKETCH_001 RadiusDim p11 5 -> 5,02 V=137477,301980351 -> 137478,090742217 errors=0 changed=True

Интерактивная проверка читаемости всех размеров и перетаскивания компонентов остаётся открытой. Результаты сопоставления переходов и других мелких элементов приведены в примечаниях.
