# Десять новых ranking-страниц от 29 ноября 2026

Написаны вручную по `Content/content-pipeline/prompts/ranking.md`. В каждой странице заполнены все 50 штатов без пустых значений, добавлены числовая карта, два раздела H2, четыре FAQ, внутренние ссылки, hero и две фотографии `full-width-tall`, привязанные к разделам. Данные относятся к ACS 2020–2024, год в title не добавлен. Страницы на сервер не публиковались. Фотографии синхронизированы с Bunny 3 декабря 2026, их доступность через CDN проверена.

## Страницы

| Страница | YAML | URL | Строк | Локальный HTTP |
|---|---|---|---:|---:|
| Children as a Share of State Population | [Файл](../../rankings/demographics/children-share-by-state.yml) | /rankings/demographics/children-share-by-state | 50 | 200 |
| Hispanic Population by State | [Файл](../../rankings/demographics/hispanic-population-by-state.yml) | /rankings/demographics/hispanic-population-by-state | 50 | 200 |
| Black Population by State | [Файл](../../rankings/demographics/black-population-by-state.yml) | /rankings/demographics/black-population-by-state | 50 | 200 |
| Asian American Population by State | [Файл](../../rankings/demographics/asian-american-population-by-state.yml) | /rankings/demographics/asian-american-population-by-state | 50 | 200 |
| Native American Population by State | [Файл](../../rankings/demographics/native-american-population-by-state.yml) | /rankings/demographics/native-american-population-by-state | 50 | 200 |
| Housing Vacancy Rate by State | [Файл](../../rankings/economy/vacancy-rate-by-state.yml) | /rankings/economy/vacancy-rate-by-state | 50 | 200 |
| Mobile Homes by State | [Файл](../../rankings/economy/mobile-homes-by-state.yml) | /rankings/economy/mobile-homes-by-state | 50 | 200 |
| Prewar Homes by State | [Файл](../../rankings/economy/prewar-homes-by-state.yml) | /rankings/economy/prewar-homes-by-state | 50 | 200 |
| Mortgage-Free Homes by State | [Файл](../../rankings/economy/mortgage-free-homes-by-state.yml) | /rankings/economy/mortgage-free-homes-by-state | 50 | 200 |
| Homes Without Complete Plumbing by State | [Файл](../../rankings/economy/homes-without-complete-plumbing-by-state.yml) | /rankings/economy/homes-without-complete-plumbing-by-state | 50 | 200 |

Семь соответствующих пунктов BACKLOG отмечены как написанные. Три дополнительных темы о жилье перечислены в этом отчёте.

## Данные и определения

Первичный источник — U.S. Census Bureau, ACS 2020–2024 five-year estimates. Официальные таблицы `data.census.gov` указаны в `page.sources` каждой страницы. Поскольку официальный API потребовал ключ, исходные численности получены через [открытый API Census Reporter](https://api.censusreporter.org/1.0/data/show/acs2024_5yr?table_ids=B01001,B03003,B02001,B25002,B25024,B25034,B25081,B25047&geo_ids=040%7C01000US,01000US).

Проценты равны числителю, делённому на соответствующий знаменатель, с умножением на сто и округлением до двух десятичных знаков. Национальная строка рассчитана из опубликованных национальных численностей, а не как среднее процентов штатов. D.C. и Пуэрто-Рико исключены из списка штатов, но национальная база сохранена в соответствии с охватом национальной таблицы.

| Тема | Таблица | Числитель | Знаменатель |
|---|---|---|---|
| Дети | B01001 | Сумма возрастных групп до восемнадцати лет для мужчин и женщин | Всё население |
| Hispanic or Latino | B03003 | Hispanic or Latino, любая раса | Всё население |
| Black population | B02001 | Black or African American alone | Всё население |
| Asian population | B02001 | Asian alone | Всё население |
| Native population | B02001 | American Indian and Alaska Native alone | Всё население |
| Vacancy | B25002 | Vacant housing units | Все housing units |
| Mobile homes | B25024 | Mobile home | Все housing units |
| Prewar homes | B25034 | Built 1939 or earlier | Все housing units |
| Mortgage-free | B25081 | Housing units without a mortgage | Только owner-occupied housing units |
| Incomplete plumbing | B25047 | Lacking complete plumbing facilities | Все housing units, включая vacant и seasonal |

Последняя тема намеренно описывает весь жилищный фонд. Её показатели не следует заменять показателями только заселённых домохозяйств. В расовых таблицах используется категория `alone`, а не `alone or in combination`; Native Hawaiian and Other Pacific Islander не включены в Asian.

## Проверки

- Сверены все 500 процентных значений с исходными численностями, порядок строк, национальные значения и competition ranks при совпадении округлённых процентов. Расхождений нет.
- Все десять страниц загружены реальным приложением и вернули HTTP 200. В HTML каждой страницы обнаружены ровно 50 строк штатов, один H1 и две полноширинные фигуры под H2.
- Title укладываются в 58 символов, description в 152. В основных таблицах реальные числа и формат `0.00'%'`. Логарифмическая карта включена там, где разрыв между крайними значениями превышает двадцатикратный.
- Проверены локальные изображения, тематическое соответствие и alt. Все 30 изображений вернули HTTP 200. Названия мест не приписываются иллюстративным фотографиям без подтверждения. У каждого снимка под H2 есть существующий section id и `layout: full-width-tall`.
- Тексты перечитаны отдельно от таблиц. В абзацах и FAQ нет повторяющихся наборов статистики, источники и определения вынесены в methodology и sources.
- Проверена десктопная страница в Chrome. При мобильной проверке общего шаблона замечено горизонтальное обрезание части вводного текста и верхней карточки; шаблоны и CSS в этой контентной задаче не изменялись.
- `git diff --check` для изменённых отслеживаемых файлов прошёл. Файлы YAML успешно разбираются приложением.
- Общий `RankingTakeawaysChecks` запускается, но останавливается на синтетическом тесте `Even-sample median must retain its fraction`, до проверки файлов рейтингов. Это отдельная проблема общего форматирования, новые страницы дополнительно проверены через HTTP и прямое сопоставление данных.

Локальный запуск использовал отдельную SQLite-базу в `tmp` и отдельный каталог DataProtection, без изменения конфигурации проекта.

## Фотографии

Все 30 локальных файлов находятся в `wwwroot/images/rankings/november-29/`, общий размер около 10 МБ. Несколько подходящих снимков повторно использованы между разными страницами; внутри каждой страницы hero и две фотографии различаются. Каталог `wwwroot/images` исключён из Git правилами проекта и обслуживается через Bunny CDN. Фотографии этой партии включены в завершённую синхронизацию 3 декабря 2026.

Для Unsplash действует [Unsplash License](https://unsplash.com/license), для Pixabay — [Pixabay Content License](https://pixabay.com/service/license-summary/). Фотографии служат иллюстрациями темы, а не изображениями конкретных обследованных домохозяйств. Наличие дома на снимке не означает, что он свободен от ипотеки, пустует или лишён сантехники.

| Локальный файл | Источник |
|---|---|
| children-hero.jpg | [Artem Kniaz, Unsplash](https://unsplash.com/photos/DqgMHzeio7g) |
| children-1.jpg | [Howen, Unsplash](https://unsplash.com/photos/8YQw-j2oo3s) |
| children-2.jpg | [J K, Unsplash](https://unsplash.com/photos/gM-I2gGKqck) |
| hispanic-hero.jpg | [Imitat, Unsplash](https://unsplash.com/photos/8yRPDEHPV9g) |
| hispanic-1.jpg | [Gabriel Tovar, Unsplash](https://unsplash.com/photos/2Aor5Cf_6kE) |
| hispanic-2.jpg | [Michael J. Vega, Unsplash](https://unsplash.com/photos/KYbe6Ei2vl8) |
| black-hero.jpg | [GWScott, Pixabay](https://pixabay.com/photos/farm-field-silos-agriculture-5934209/) |
| black-1.jpg | [clarencealford, Pixabay](https://pixabay.com/photos/boat-riverboat-mississippi-water-7269804/) |
| black-2.jpg | [Unsplash, Chicago Theatre](https://images.unsplash.com/photo-1494522358652-f30e61a60313) |
| asian-hero.jpg | [Slobodan Tomic, Unsplash](https://unsplash.com/photos/bd_H7B-jMXI) |
| asian-1.jpg | [AussieActive, Unsplash](https://unsplash.com/photos/VxFQCqaI7pk) |
| asian-2.jpg | [Annie Spratt, Unsplash](https://unsplash.com/photos/D2jtGg1p7_o) |
| native-hero.jpg | [Dennis Zhang, Unsplash](https://unsplash.com/photos/TgKBL0ZfLIE) |
| native-1.jpg | [Jesse Bonales, Unsplash](https://unsplash.com/photos/fEhAUC9NvQk) |
| native-2.jpg | [Cleveland Museum of Art, Unsplash](https://unsplash.com/photos/TekNwomke5A), исторический снимок Edward S. Curtis, также public domain |
| vacancy-hero.jpg | [Colin redwood, Unsplash](https://unsplash.com/photos/DaJZoDrSUSM) |
| vacancy-1.jpg | [Alexandr Popadin, Unsplash](https://unsplash.com/photos/KFOi8ie41Rg) |
| vacancy-2.jpg | [Unsplash, современный дом](https://images.unsplash.com/photo-1600585154340-be6161a56a0c) |
| mobile-hero.jpg | [Brian Wangenheim, Unsplash](https://unsplash.com/photos/esx_MLBNOEI) |
| mobile-1.jpg | [Brian Wangenheim, Unsplash](https://unsplash.com/photos/sdi2HhW-jkE) |
| mobile-2.jpg | [Slobodan Tomic, Unsplash](https://unsplash.com/photos/bd_H7B-jMXI) |
| prewar-hero.jpg | [Mike Bryant, Unsplash](https://unsplash.com/photos/5aSGI7qPx5I) |
| prewar-1.jpg | [Chloë Forbes-Kindlen, Unsplash](https://unsplash.com/photos/bZJgbuAfRTI) |
| prewar-2.jpg | [Unsplash, современный дом](https://images.unsplash.com/photo-1600585154340-be6161a56a0c) |
| mortgage-hero.jpg | [Gus Ruballo, Unsplash](https://unsplash.com/photos/h5QNclJUiA8) |
| mortgage-1.jpg | [Unsplash, дом с верандой](https://images.unsplash.com/photo-1570129477492-45c003edd2be) |
| mortgage-2.jpg | [Unsplash, современный дом](https://images.unsplash.com/photo-1600585154340-be6161a56a0c) |
| plumbing-hero.jpg | [Corey Simoneau, Unsplash](https://unsplash.com/photos/Ev-zjm-xGx4) |
| plumbing-1.jpg | [R Gray, Unsplash](https://unsplash.com/photos/g1FWDjc0Zv0) |
| plumbing-2.jpg | [Imani, Unsplash](https://unsplash.com/photos/vDQ-e3RtaoE) |
