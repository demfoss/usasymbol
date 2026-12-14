# Десять новых рейтингов — 14 декабря 2026

Темы выбраны по выгрузкам GSC: «Страницы.csv» и разбор 12.12 в PLAN.md, раздел 0c. Лучше всего работают странные географические вопросы по каждому штату: столицы по высоте, столица — не крупнейший город, маяки. Также работают спортивные команды (WNBA) и история (порядок вступления штатов). Отсутствие тем проверено по `Content/rankings` и `Content/collections`.

| Страница | Файл | Строк |
|---|---|---|
| Second Largest City in Each State | [YAML](../../rankings/geography/second-largest-city-by-state.yml) | 49 |
| Smallest Town in Each State | [YAML](../../rankings/geography/smallest-town-by-state.yml) | 49 |
| Fastest Growing City in Each State | [YAML](../../rankings/demographics/fastest-growing-city-by-state.yml) | 49 |
| Most Populous County in Each State | [YAML](../../rankings/geography/most-populous-county-by-state.yml) | 50 |
| Least Populous County in Each State | [YAML](../../rankings/geography/least-populous-county-by-state.yml) | 50 |
| Record Rainfall by State | [YAML](../../rankings/geography/record-rainfall-by-state.yml) | 49 |
| Record Snowfall by State | [YAML](../../rankings/geography/record-snowfall-by-state.yml) | 50 |
| How Long Each State Was a Territory | [YAML](../../rankings/government/how-long-each-state-was-a-territory.yml) | 31 |
| NWSL Teams by State | [YAML](../../rankings/sports/nwsl-teams-by-state.yml) | 13 |
| Presidents Buried by State | [YAML](../../rankings/culture/presidents-buried-by-state.yml) | 19 |

## Данные

- Census Vintage 2025, вышел весной 2026: SUB-EST2025 (города) и CO-EST2025 (округа). Файлы лежат в [data/rankings-2026-12-14](../data/rankings-2026-12-14/).
  - Hawaii исключён из трёх городских страниц: там нет инкорпорированных городов.
  - Для консолидированных city-county взят balance (как в рейтингах Census).
  - В шести штатах Новой Англии «town» — это MCD-города (towns/cities), а не places.
  - В рейтинге самых маленьких городов не учитываются places с оценкой 0 жителей.
  - Рост городов считается от базы 2020 года, порог 5 000 жителей, аннексии включены.
- NOAA SCEC [records.csv](../data/rankings-2026-12-14/scec-records.csv): рекорды за 24 часа по осадкам и снегу, а также глубина снежного покрова. Kansas исключён из страницы осадков: его рекорд «under review». Rhode Island получил новый рекорд снега 37.9″ в феврале 2026 года.
- Территории: годы организации и годы вступления по Wikipedia (Historical regions, List of states by date of admission). Метрика — разница в годах. 19 штатов никогда не были организованными территориями.
- NWSL 2026: 16 клубов. Команды считаются по штату стадиона, Washington Spirit (D.C.) в штаты не входит. Чемпион 2026 — Kansas City Current, проверено поиском.
- Президенты: 40 умерших. Wilson похоронен в D.C. и в штаты не входит. Carter похоронен в 2025 году.

Генератор и проверки лежат в `tmp/rankings-dec14/`: `data.py`, `build.py`, `check.py`. Все числа в тексте сверены с таблицами скриптом. Контекстные факты взяты из общеизвестных источников: Centralia, Tavistock, Kalaupapa, Toledo War и т. п.

## Фото

Всего 30 JPEG 1600×900 с Unsplash (CDN images.unsplash.com, лицензия Unsplash): hero и две фотографии под первым и вторым H2. Авторы и ссылки записаны в [rankings-photos-2026-12-14.json](rankings-photos-2026-12-14.json). Изображения лежат в `wwwroot/images/rankings/december-14/`. Pixabay API без ключа недоступен, а поиск Unsplash закрыт антиботом, поэтому ID фото собраны через страницы поиска Unsplash.

В шаблоне `_Sections.cshtml` фото в секции с таблицей выводится после таблицы. Поэтому таблицы top-10 вынесены в отдельные секции после двух секций с фото.

## Правки вне контента

- `Views/Shared/Components/Tables/_Table.cshtml`: колонка типа `date` парсилась и форматировалась в культуре сервера. На машине с ru-RU выходило «февр. 9, 1963». Теперь используется en-US.
- Исправлены «????????» в статусах BACKLOG (партия 12.12) и «2020?2024» в methodology семи страниц той же партии.

## Проверки

- Сборка `dotnet build` без ошибок. Локальный запуск на отдельной SQLite, все 10 страниц отдают 200.
- На каждой странице один H1. Значения в HTML-таблице совпадают с YAML, карта совпадает по каждому штату.
- Под первыми двумя H2 стоят фото, все изображения отдают 200.
- Title ≤58 символов, description ≤152. В прозе нет «—», «;» и «:», абзацы ≤75 слов, ссылки ведут на существующие рейтинги.
- Скриншот десктопа (Chrome) просмотрен.
