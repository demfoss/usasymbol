# Рейтинги 2026-12-14, партия 3

Генератор: `tmp/rankings-dec14c/build3.py` (= head.py + pages3.py + tail.py). Данные: `tmp/rankings-dec14c/data3.py` → `data.json`, плотины `damcheck.py` → `dams.json`, высоты городов `elev.py` + `elevfix.py` → `elev2.json` (копия в `data/rankings-2026-12-14c/city-elevations.json`).
Сырые данные: `content-pipeline/data/rankings-2026-12-14c/` (+ Census V2025 из `rankings-2026-12-14/`, ASFIN и Gazetteer округов из `rankings-2026-12-14b/`).
Фото: Unsplash, `wwwroot/images/rankings/december-14c/<slug>/{hero,section-1,section-2}.jpg`, авторы в `reports/rankings-photos-2026-12-14c.json`. Фото стоят сразу под первыми двумя H2, таблицы вынесены в отдельные секции.

| Страница | Строк | Источник | Заметки |
|---|---|---|---|
| government/korean-war-deaths-by-state | 50 | NARA (DCAS), Census 1950 | на 100 000 жителей переписи 1950; D.C., Пуэрто-Рико и территории только в тексте и FAQ |
| geography/least-densely-populated-county-by-state | 50 | Census V2025 + Gazetteer 2024 | сортировка по возрастанию, №1 = самый пустой (Yukon-Koyukuk) |
| geography/highest-city-by-state | 49 | Census V2025 (SUB-EST) + USGS GNIS + USGS 3DEP (EPQS) | города от 5 000 жителей; в Новой Англии towns; высота в точке GNIS; Гавайи без incorporated cities; Ледвилл упомянут текстом (меньше 5 000) |
| geography/tallest-dam-by-state | 50 | USACE NID | NID Height; без хвостохранилищ и шламовых дамб (они вынесены в текст), без вспомогательных сооружений |
| crime/robocall-complaints-by-state | 50 | FTC DNC Data Book FY2025 | на 100 000 жителей, население 1.07.2025; Иллинойс 608.8 и Невада 608.0 почти вровень (при населении 2023 года первая Невада), текст это оговаривает |
| taxes/severance-tax-revenue-by-state | 33 | Census ASFIN 2023 | 17 штатов без поступлений не показываются нулями, перечислены в тексте и FAQ |
| education/largest-school-district-by-state | 50 | Census F-33 2023 (elsec23) | осенний набор 2022-23; чартеры отдельными системами |
| infrastructure/largest-power-plant-by-state | 50 | EIA-860 2024 | паспортная мощность всех генераторов станции |
| infrastructure/largest-solar-farm-by-state | 49 | EIA-860 2024 | у Северной Дакоты нет станции от 1 МВт |
| infrastructure/largest-wind-farm-by-state | 43 | EIA-860 2024 | нет ветряков в AL, AR, FL, GA, KY, LA, SC; Vineyard Wind 1 в EIA-860 2024 ещё Proposed |

Проверки: build3.py без замечаний (кроме ложного срабатывания на «Yukon-Koyukuk Census Area», это название). check3.py OK на всех 10 (HTTP 200, один H1, значения карты = YAML, фото под H2, ячейки = YAML). mapcheck: у всех карт 5 групп, цвета монотонны; карты плотин, роботозвонков и высот переведены на log, у них группы ровные.

## Проверка агентом и исправления

Агент проверил 9 страниц (кроме highest-city) на мусор в таблицах, технические подписи и раскраску карт. Исправлено:
- Названия: Mossyrock Dam, Don Pedro Dam, North Fork Clearwater River одинаково в обеих таблицах; Plant Bowen, Plant Barry, Crystal River Energy Complex; Hoosac Wind вместо New England Wind (это компания-владелец); Colebrook South Wind; Toombs Solar, Russellville Solar, MTSun Solar; Queen Anne's County, Matanuska-Susitna Borough; Los Angeles Unified School District и Houston Independent School District в национальной таблице.
- Тип станции в национальной таблице берётся тот же, что в основной (W. A. Parish: Coal and natural gas), регистр «natural gas».
- Форматы без хвостов «.0» (мегаватты, площадь, жалобы, миллионы долларов); доля налога у NC и TN теперь 0.004%, а не 0.00%.
- Корейская война: в таблицу по годам добавлен 1954; число штатов, где погибших меньше, чем из Пуэрто-Рико, считается из данных (34, а не 22).
- Год голосования о разделе Alpine School District исправлен на 2024 (по замечанию агента, отдельно не проверялся). FAQ про W. A. Parish переписан однозначно. «two-turbine pilot». Абзацы не начинаются с цифры.
- Подпись карты налога: «States in gray reported no severance tax revenue».

Высоты: у мест Census код округа 000, поэтому сначала срабатывал только радиус 0,3°, и для больших по площади городов бралась внутренняя точка (Анкоридж 3 993 фута, Анаконда 8 865). elevfix.py пересчитал 13 таких мест по точке GNIS; места, оставшиеся на внутренней точке (111), лидером штата не становятся.

Не трогал (общее для сайта): обозначения «–<» в легенде, медиана вида 254.5, sr-only таблица без пустых строк для штатов без данных. Русские даты и числа в карточке штата появляются только на локальном сервере (культура машины); на проде проверить en-US.
Фото section-1 на highest-city (ч/б колокольня) не опознано по месту, на проверку пользователю.
