# Рейтинги 2026-12-14, партия 2

Генератор: `tmp/rankings-dec14b/build2.py` (данные: `tmp/rankings-dec14b/data2.py` → `data.json`).
Сырые данные: `content-pipeline/data/rankings-2026-12-14b/` (+ Census V2025 из `rankings-2026-12-14/`).
Фото: Unsplash, `wwwroot/images/rankings/december-14b/<slug>/{hero,section-1,section-2}.jpg`, авторы в `reports/rankings-photos-2026-12-14b.json`.
Фото стоят сразу под первыми двумя H2 (текстовые секции), таблицы вынесены в отдельные секции.

| Страница | Строк | Источник | Заметки |
|---|---|---|---|
| demographics/fastest-shrinking-city-by-state | 48 | Census V2025 SUB-EST | города от 5 000 жителей в 2020; Айдахо без падающих городов, Гавайи без городов |
| demographics/fastest-growing-county-by-state | 50 | Census V2025 CO-EST | округа от 10 000 жителей в 2020 (иначе в топ лезут округа на 1 000 человек) |
| geography/most-densely-populated-county-by-state | 50 | Census V2025 + Gazetteer 2024 | плотность по площади суши |
| government/state-debt-per-capita | 50 | Census ASFIN 2023 | долг правительства штата на конец FY2023 / население 1.07.2023 |
| taxes/state-tax-revenue-per-capita | 50 | Census ASFIN 2023 | налоги штата FY2023 / население 1.07.2023 |
| crime/crypto-scam-losses-by-state | 50 | FBI IC3 2025 (стр. 56–57) | потери на жителя, население V2025 |
| government/vietnam-war-deaths-by-state | 50 | NARA (DCAS) | по штату home of record; на душу не считали (нет населения 1960-х) |
| geography/unesco-world-heritage-sites-by-state | 23 | UNESCO | 26 объектов в штатах, межштатные считаются в каждом штате; Okefenokee 2026 |
| sports/world-series-wins-by-state | 15 | MLB / Wikipedia | 118 титулов в штатах; D.C. 2, Торонто 2 вне штатов; 2026 Brewers (проверено) |
| sports/stanley-cup-wins-by-state | 14 | NHL / Wikipedia | 58 кубков в штатах, включая Seattle 1917; 2026 Hurricanes (проверено) |

Проверки: build2.py без замечаний (кроме слова UNESCO в подписи карты, это тема страницы), check2.py OK на всех 10 (HTTP 200, один H1, значения карты = YAML, фото под H2, ячейки = YAML).

## Проверка агентом и исправления (обе партии, 20 страниц)

Агент проверил таблицы, технические подписи и раскраску карт. Исправлено:
- Карты: `color_scale: log` раньше игнорировался (least-populous-county была одного цвета, densest 2 цвета и т.д.). В `Helpers/MapLegendBuilder.cs` для log пороги теперь считаются по квантилям с округлением до 2 значащих цифр; затронуто ~290 страниц с log. Значение одного штата на карте теперь полное (9,694,934 вместо 9.694934M).
- Выезжающая карточка штата на карте: подписи и форматы берутся из колонок таблицы (было "Pop2020: 16269", стало "Population (2020): 16,269"). `ChoroplethBuilder.Build(..., columns)`, `MapBlockHelper`, `RankingsController`.
- Key takeaways: аббревиатуры не переводятся в нижний регистр ("NWSL teams"); убрана подпись "log scale".
- Таблицы-дубли топ-10 под заголовками "...in the US" заменены настоящими национальными списками (Celina TX, Kings County, Bronx и т.д.) или удалены (rainfall, snowfall, smallest-town, debt, tax).
- smallest-town и least-populous: сортировка по возрастанию (№1 = самый маленький).
- Названия станций NOAA очищены от кодов (1NE, Pump Stn, VOR/DME, Haleakali -> Haleakala).
- second-largest: колонка "Share of Largest City"; debt: итог в миллионах; crypto: единый формат итогов; убрано "($), USD".
- presidents-buried: breaks [2, 3, 5].

Не трогал (решения владельца, есть проверки в tools/): дробная медиана "3,333.5", последовательные номера при равных значениях.
Локально в карточке штата даты статуса штата по-русски ("июля 26, 1788") из-за культуры машины; на проде проверить en-US.
