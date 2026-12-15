# usasymbol.com — план развития

> Обновлено: 2026-11-04. Основа — выгрузки Search Console (29.07–28.10.2026, раздел 0 ниже) + аудит репозитория.
> Контент: 648 рейтингов, 283 коллекции, 11 квизов, 40 ranking-hubs, weird-laws и weird-alcohol-laws на все 50 штатов.
> Сделанное не удаляется, а помечается ✅ / `[x]` с датой (чтобы не писать повторно), плюс запись в «Журнале» внизу.

---

## ▶ ОЧЕРЕДЬ РАБОТ — начинать отсюда

Главный вывод: сайт уже широкий. Рост — в **качестве существующих страниц**, а не в новых темах.

### 0e. Чистка старых рейтингов (СЛЕДУЮЩАЯ после символов, добавлено 2026-12-15)
> Начинать, когда закончены чистка Content/states и её финальный проход. Старые страницы писались до нынешних правил, в них ожидаются ошибки в таблицах, H2 и тексте.

- **Масштаб:** работа не меньше чистки символов, скорее больше: 907 файлов на 13,8 МБ против 1381 файла на 11,5 МБ у штатов (рейтинг в среднем 15 КБ против 8 КБ), и числа в тексте надо сверять с таблицами. Планировать на несколько сессий.
- **Объём:** «старые» = `date_modified` раньше 2026-10 или поля нет. По подсчёту 2026-12-15 это ~900 из 1017 yaml в `Content/rankings` (792 без даты, ~115 за июль–сентябрь). Возраст по git не определить: массовый коммит в ноябре задел 903 файла.
- **Порядок:** сначала страницы с показами из выгрузки GSC (`Страницы.csv`), потом остальные по хабам.
- **Что проверять** (правила: `prompts/ranking.md` + чек-лист ревью рейтингов):
  - таблицы: нет мусорных и дублирующих топ-10, нет пустых и N/A ячеек, единица не повторяется в заголовке и ячейке, нет технических подписей (сырые ключи, «log scale», коды станций);
  - каждое число и место в тексте, FAQ и description совпадает с таблицей;
  - H2: коротко (до 46 знаков), без двоеточия и тире, ключ естественно, вопросы в меньшинстве;
  - title без чисел (год только «by State 2026», редко), названия источников (BLS, Census, CDC…) только в методологии;
  - текст: без длинного тире, двоеточий, AI-штампов и «стен» текста, тон справочника;
  - **проверка на AI-текст:** в бриф входят приёмы humanizer (повтор H2 в первом предложении, раздутая значимость, хвосты «, reflecting/highlighting…», «not just X but Y», двойные оговорки, одинаковый ритм абзацев) и шаблонные фразы, повторяющиеся на десятках страниц; до и после чистки — read-only подсчёт штампов на 10 тыс. слов (как для штатов 2026-12-15), чтобы видеть результат цифрами;
  - карта в 5 упорядоченных цветовых группах; фото только под H2 текстовых секций; «smallest/least» страницы с asc-сортировкой;
  - устаревшее: «currently/recently», данные старше последнего доступного выпуска (обновление данных — отдельным решением, не молча).
- **Метод:** как в чистке символов — агент-писатель на пачку страниц одного хаба, затем агент-проверяющий по git diff (новые числа и факты сверяет поиском). Правки только вручную (AGENT_RULES), проверка YAML после каждой пачки, `date_modified` ставится только при содержательной правке. Без коммита до решения владельца.
- [ ] Составить список старых страниц с приоритетом по GSC и бриф для агентов (`.claude/briefs/rankings-cleanup-brief.md`).
- [ ] **DC в каждый рейтинг (решение владельца 2026-12-16: DC = «51-й штат»).** Агент добавляет строку District of Columbia в каждую таблицу, если источник даёт DC (Census, BLS, CDC и др. обычно дают). Если в источнике DC нет, строку не выдумывать, а коротко отметить в отчёте. Проверить, как DC выглядит на карте (choropleth) и в нумерации мест. Ранги считать либо среди 50 штатов (DC отдельной строкой), либо среди 51 строки: выбрать одно правило для всего сайта до старта.

### 0d. Редизайн страниц по образцу новой главной (на выходных, добавлено 2026-12-12)
> Образец: `docs/design/home-redesign-mockup-2026-12.png` (главная) и `docs/design/illustration-set-2026-12.png` (набор SVG-иллюстраций). Главную переносим первой, остальные страницы потом по тем же правилам. Перед правкой каждого шаблона сверяться с ad layout contract (одна `.article-content` в `<article>`, один полный по высоте сайдбар, без липких полос, без «ad» в именах классов).

**Правила стиля (из макета)**
- Цвета: navy + золото, серифные заголовки, светлый фон `#f3f6fa`, белые карточки с тонкой рамкой.
- Фото только там, где без него непонятно, что за раздел (птица, цветок, флаг, парк). Декоративные фоны (бледные горы, ночной город, молния, лес) убрать: они тяжёлые (LCP), часть похожа на сток, текст поверх читается хуже.
- Вместо декоративных фото: плоские SVG-иллюстрации в navy + золото (по паре КБ). Готовы State Match, Rankings, Compare, Parks; дорисовать Counties, Living Guides, Tools.
- Каждая ссылка в одном месте страницы, без дублей (на старой главной State Match был трижды, Compare дважды).
- Компактные плитки «иконка/миниатюра + название + подпись» вместо больших фото-карточек (так уже сделано на `/symbols`).

**Очередь**
- [x] 2026-12-12 (локально, ждёт деплоя) Главная по макету: hero с поиском и картой, раскрашенной по рейтингу (Cost of living / Income / Safety / Schools, места те же, что на страницах рейтингов); State Match + топ-6 рейтингов + форма Compare; 8 плиток символов; одна карточка National Parks; строка Quick lookups. Шапку и футер не трогаем (в футере обязательные CMP-ссылки и карточка приложения).
- [ ] Меню 8 → 5 пунктов (States, Rankings, Symbols, Parks, Tools), Compare/Quizzes/Collections в футер. Меняет все страницы, решать отдельно.
- [x] 2026-12-12 (локально, ждёт деплоя; решения: сайдбар с 1280px через `--xl`, ссылки на abbreviation остались в колонке таблицы, DC отдельной строкой под сеткой) `/states` по макету `docs/design/states-redesign-mockup-2026-12.png` (шаблон `Views/State/Listing.cshtml`):
  - вместо синего hero на полэкрана: крошки, H1 «All 50 U.S. States», одна строка описания; список начинается в первом экране; счётчики «51 states / 4 regions» убрать;
  - строка управления: поиск по названию и столице, чипсы регионов (All / Northeast / Midwest / South / West), «50 states», переключатель Cards / Table;
  - карточка = одна ссылка на `/states/{slug}`: флаг, название, «столица · регион», население. Значки региона/аббревиатуры поверх флага и вторую ссылку «XX abbreviation» убрать;
  - таблица с сортировкой: штат, столица, регион, население, год вступления (данные уже в модели State: Capital, Region, Population, StateHoodDate). Год населения в подписи брать из источника данных, а не писать «2020» наугад;
  - внизу «Go further»: Compare two states, State rankings, State symbols; блок «Explore State Symbols» с одной кнопкой удалить;
  - ⚠ макет убирает сайдбар и ставит 5 карточек в ряд. Это ломает ad layout contract (сайдбар Journey). Варианты: оставить сайдбар и 4 колонки, или `.page-shell-2col--xl` (сайдбар с 1280px). Решить перед переносом;
  - ⚠ ссылки «XX abbreviation» — 50 внутренних ссылок на `/states/*/abbreviation`. Убирать вместе с решением по этим 50 страницам (пункт в волне 2: уникальный контент или 301 на хаб аббревиатур);
  - ⚠ сейчас в списке 51 (с DC), в макете 50. DC оставить отдельной строкой внизу или убрать — решить;
  - в сайдбаре сейчас есть «Last Names», а страницы фамилий растут (раздел 0c): ссылку на `/guides/surnames` сохранить где-нибудь на странице.
- [ ] Остальные хабы: `/rankings`, `/national-parks`, `/tools`, `/collections` — убрать фото-фоны, плитки вместо крупных карточек.
- [x] 2026-12-12 (локально, ждёт деплоя) `/symbols` по макету `docs/design/symbols-redesign-mockup-2026-12.png`: поиск, чипсы групп, сортировка A–Z / Most states, 4 группы фото-карточек со шкалой «N/50», компактная ссылка на National symbols; сайдбар с 1280px (`--xl`). Первые 8 фото без lazy (LCP).
- [x] 2026-12-12 (локально, ждёт деплоя) Страница штата (шаблон `Views/State/Index.cshtml` на все 50 + DC) по макету `docs/design/state-page-redesign-mockup-2026-12.png`. Шапка: маленький флаг, H1, лид, факты в строку (Capital, Statehood, Population, Region, Abbr); не липкие вкладки. Дальше: 4 главных символа, таблица «All X Symbols» с чипсами групп, Name meaning, Oldest/Newest, FAQ, Sources, автор, пейджер на следующий штат. Сайдбар: карта-локатор → `/states/x/map`, «More on X», тёмная карточка Compare. Убрано: синий hero, Overview/Quick Facts, Most Recognized, Editorial, Guides & Collections, большая карта, Related States, нижний Compare. Вопрос про снег в FAQ скрыт фильтром, YAML не трогали. Селекторы Journey: `docs/design/journey-ad-selectors-2026-12.png`.
- [ ] Данные: у Alabama виски Clyde May's записан дважды (beverage и food «State Spirit»), в таблице две строки. Проверить дубли типов по всем штатам.
- [x] 2026-12-12 (локально, ждёт деплоя) Шаблон рейтинга по макету `docs/design/ranking-redesign-mockup-2026-12.png` (`Views/Rankings/Ranking.cshtml`, `_RankingHero.cshtml`, `_RankingBody.cshtml`, `css/ranking-page.css`). Порядок: hero (H1, ответ, строка Source · Updated · By, 4 цифры U.S./Typical/Highest/Lowest, Top 3) → вкладки → «Where does your state rank?» (геолокация → штат с прошлого рейтинга → типичный штат) → Key takeaways → таблица (полоски, строка United States между штатами, «vs U.S.» зелёным/красным только при `higher_is_better`) → карта → анализ → FAQ → About this data. Убрано: левое меню с фото, тег категории, опрос реакций, квиз и промо квиза, StateMatch CTA, двойной пикер сравнения, блок Highest/Lowest (компоненты не удалены). Рейтинги без чисел (законы) оставляют старый hero. Значение по США теперь с точностью колонки (было 0.5% вместо 0.45%).
- [ ] Реклама на рейтингах: в панели Journey убрать вставки посреди таблицы и снизить плотность в тексте (дизайнер: максимум один блок после анализа). В коде слотов не рисуем.
- [ ] Новая страница «{State} in all rankings» (все рейтинги одного штата: место и значение). Ссылка из виджета «Where does your state rank?» по макету.
- [x] 2026-12-12 (локально, ждёт деплоя) Гид по штату `/states/{slug}/living` по макету LivingAlabama (`Views/StateLiving/Index.cshtml`, `Services/StateLivingService.cs`, `css/state-living.css`). Порядок: светлая шапка (маленький флаг, ответ первой строкой из данных, 6 цифр с местом, кнопки, вкладки) → плюсы/минусы (стоимость жизни всегда первой; без дублей вроде purchasing power и без температуры/осадков) → калькулятор зарплаты → «Before you move, check locally» → «vs nearby states» (соседи по границе) → All data → округа → парки → FAQ (+ аренда, + нужная зарплата) → источники. Сайдбар: «Nearby living guides». Убрано: карточка с флагом и фактами, «Quick read», три карточки «what to know», шкалы диапазонов, блок «Put in context».
- [ ] **Гид по штату — где остановились:** проверить вживую DC (данных нет, плюсы/минусы скрыты, не видели после правки); каталог `/states/living` ещё старый — следующий в разделе 4 файла `docs/design/redesign-plan-2026-12.md` (сортируемая таблица вместо 50 карточек, без синего hero).
- [ ] **▶ Следующее (с 2026-12-13): шаблон коллекции** по макету `docs/design/collection-redesign-mockup-2026-12.png`. Полный план редизайна всех 14 шаблонов, приоритеты, правила рекламы и подробный чек-лист по коллекциям (каркас, Native American Names, списки законов и столиц, порядок работы) — в `docs/design/redesign-plan-2026-12.md`, раздел «2. Коллекции». После коллекций: State Match и сравнение (раздел 3 того же файла).
- [ ] Национальные символы (`/national-symbols`): переделать по макету `docs/design/national-symbols-redesign-mockup-2026-12.png`. Шапка без градиента, 5 групп, метки статуса с годом (закон / документ / традиция), настоящее фото Bill of Rights вместо средневековой рукописи, без «Explore more». Чек-лист: `docs/design/redesign-plan-2026-12.md`, раздел 6 → «Национальные символы — переделать».
- [ ] Реклама между hero и первым блоком главной: обсудить с Journey, не разрывать первый экран.

### 0c. Что залетело (GSC «Страницы», выгрузка 2026-12-12) и что писать дальше
> Период выгрузки не указан, при сравнении с базой из раздела 0 пересчитывать на день. Темы ниже проверены по `Content/` 2026-12-12: таких страниц нет. Перед стартом ещё раз `ls Content/rankings/*/ | grep <ключ>`. Числа и списки штатов только из официального источника.

**Отталкиваться от этого (клики · показы · CTR)**

| Кластер | Что залетело | Почему работает |
|---|---|---|
| Узкая госстатистика | fraud-scam-losses 12 · 126 · **9,5%**; state-government-employees-per-capita 17 · 300 · 5,7%; farm-employment 10 · 177 · 5,7%; officers-killed-in-the-line-of-duty 6 · 113 · 5,3%; olympic-medals 6 · 116 · 5,2%; organic-farms 11 · 222 · 5,0%; average-commute-distance 7 · 157 · 4,5%; food-insecurity 17 · 392 · 4,3%; clothing-spending 10 · 241 · 4,2% | Ответ (таблица 50 штатов) не помещается в сниппет, нужен клик. Лучший CTR сайта |
| Законы «можно ли в штате X» | alcohol-sales-laws 56 · 3408 · 1,6%; sleeping-in-your-car 29 · 2043; public-toplessness 20 · 808 · 2,5%; dry-states 17; age-of-consent 14; drinking-age 12; citizens-arrest 9 · 375 · 2,4%; marital-rape 7 · 178 · 3,9%; duty-to-inform 4 · 172 · 2,3% | Стабильный широкий кластер, много страниц по 5–50 кликов |
| Weird laws по штатам | michigan 7 · 104 · **6,7%**; connecticut 3,7%; west-virginia 3,4%; north-dakota 10 · 401 · 2,5%; nebraska, delaware, rhode-island, vermont; weird-alcohol-laws (ND, ID, MN 4,3%, DE, HI, CA) | Все 50+50 уже есть, новых не писать, усиливать перелинковку |
| Еда как символы | cookies 32 · 523 · **6,1%**; license-plate-slogans 36 · 792 · 4,6%; butterflies 3,3%; nuts 20 · 621 · 3,2%; pies 2,8%; desserts 2,8%; fruits 27 · 1267 | Маленькие показы, но клик почти гарантирован |
| Необычная география | **capitals-by-elevation 139 · 5903 · 2,35% (№1 сайта)**; lighthouses 43 · 1513 · 2,8%; capitals-not-largest-city 36 · 2262; rhode-islands-per-state 28; states-by-starting-letter 66 | Странный вопрос и таблица по 50 штатам |
| Экономика / крупные компании | fortune-500 103 · 3054 · 3,4%; largest-employer 3,2%; millionaires; purchasing-power | Узкий числовой вопрос |
| Агро-хвост | artichoke 4,8%, lentil 3,1%, sheep 2,6%, shrimp, banana, sugarbeet, lumber 21, beef, goat | Длинный хвост работает, пишется дёшево |
| Фамилии `/states/*/surnames` | georgia 9 · 718, california, ohio, mississippi, florida, illinois, wisconsin, maine, hawaii… (~15 штатов в выгрузке) | Растут. Ссылки «Last Names» в сайдбаре не убирать, пока не посмотрим динамику |

Не работает (не писать такое снова, только title/description по волне 3): borders (michigan 4110 · 0,36%), letter-страницы (letter-y 22060 · 0,23%), average-height 16108 · 0,43%, states-with-no-snow 7935 · 0,43%. Сети магазинов приносят клики (PNC 30, Starbucks 25, Chase 16, Target 14), но решение «новые не делать» в силе.

**Написать: законы (по решению «реальные пробелы в законах»)**
- [x] stun-gun-taser-laws-by-state — написано 2026-12-15 как law/taser-stun-gun-laws-by-state
- [x] pepper-spray-laws-by-state — написано 2026-12-15
- [x] brass-knuckles-legal-states — написано 2026-12-15 как law/brass-knuckles-laws-by-state
- [x] hitchhiking-laws-by-state — написано 2026-12-15
- [x] cottage-food-laws-by-state (продажа домашней еды) — написано 2026-12-15
- [x] kratom-legality-by-state — написано 2026-12-15 как law/kratom-laws-by-state
- [ ] golf-cart-street-legal-states
- [x] body-armor-laws-by-state — написано 2026-12-15
- [x] suppressor-legal-states — написано 2026-12-15 как law/suppressor-laws-by-state
- [ ] metal-detecting-laws-by-state
- [ ] scattering-ashes-laws-by-state

**Написать: узкая госстатистика (как fraud 9,5% и gov-employees 5,7%)**
- [ ] local-government-employees-per-capita (Census ASPEP)
- [ ] state-debt-per-capita (Census / Pew / Truth in Accounting)
- [ ] pension-funding-ratio-by-state (Pew / Equable)
- [ ] unclaimed-property-by-state (данные штатов / NAUPA)
- [ ] car-theft-by-state (NICB / FBI)
- [ ] catalytic-converter-theft-by-state (NICB)
- [x] internet-crime-losses-by-state (FBI IC3, соседняя тема fraud-scam-losses) — 2026-12-15 вместо новой страницы обновлён crime/cybercrime-by-state на IC3 2025 (потери на жителя), версия 2024 лежит в ranking-history
- [x] robocalls-by-state (FTC Do Not Call data book) — написано 2026-12-14 как crime/robocall-complaints-by-state

**Написать: новые категории символов (для детей и учителей, связка с приложением)**
- [ ] state shells (seashells): проверить, во скольких штатах официально
- [ ] state tartans
- [ ] state musical instruments
- [ ] state wildflowers (отдельно от flowers, где есть)
- [ ] state grasses

### 0b. Разбор GSC (3 мес., вывод от 2026-11-08) — порядок правок
> Правила: один пункт = один коммит; перед правкой смотреть код/контент; правки контента только вручную (AGENT_RULES.md); данные для пунктов «по данным» просить у владельца (GSC-выгрузки), не угадывать. Скачок 3–4.11 — выборы, не эффект правок: сравнивать недели после 10.11 с октябрём.

**Волна 1 — техника и дубли (без риска для текста)**
- [x] 2026-11-08: `?cmpscreen`, `?mode=timed` — `_Layout.cshtml` уже строит self-canonical без query; правка не нужна. Проверить на живом HTML `/states/maine/borders?cmpscreen`.
- [x] 2026-11-08: решение владельца — **/compare не закрываем от индекса**. Убраны `noindex` на пары/метрики/категории (CompareController), в sitemap возвращён широкий список метрик (ComparisonService.IndexableMetricSlugs). noindex вернуть только по полной выгрузке /compare с нулём показов за 3 мес.
- [x] 2026-11-08: схемы `/compare/laws/a-vs-b` и `/compare/a-vs-b/<metric>` — не дубль (категория = агрегат группы метрик); склеивать не нужно.
- [x] 2026-11-08: слиты `states-by-k12-education` → `public-school-rankings-by-state` (301 в legacy-redirects.yml, 19 файлов перелинкованы) и метрика `k12-rank` → `public-school-rank` (LegacySlugs). Хвост: запасной hero в PageContentService.cs:1064 и scripts/add-ranking-assets*.mjs ещё упоминают старый слаг.
- [x] 2026-11-08: аудит sitemap/внутренних ссылок — ни sitemap, ни шаблоны не отдают редиректящих URL; canonical без query. Остальное — из выгрузок GSC (нужны: Не найдено 404, Страница с редиректом, Альтернативная с canonical, «другой canonical», 5xx, noindex, отчёт по sitemap).
- [ ] 11 битых `related` в Content (ссылки на несуществующие рейтинги: great-plains-states, pacific-states, powerball-jackpot-winners-by-state, gambling-age-by-state, best-education-by-state, ghost-towns-by-state, northernmost-point-by-state, papa-johns/little-caesars/subway/jimmy-johns-locations-by-state) — убрать или написать страницы.
- [ ] `/compare/texas-vs-texas` отдаёт 200 — сделать 404.
- [x] 2026-11-08: аббревиатуры (хаб), границы (title + блок соседей), title/description 9 страниц — сделано, проверить на живом сайте. Хвост: ссылка из квиза обратно на хаб.
- [x] 2026-11-08 проверка на локальном рендере: хаб аббревиатур — 51 строка, один H1, нет «Penn.», FAQ без дублей, AP+Traditional в одной колонке (различие показано только где есть), 8 штатов «Spelled out in AP»; N+1 убран (кэш Traditional в контроллере). Страница WV: нет автолинка «Virginia» внутри «West Virginia», нет «Nearby states» по алфавиту. Borders: title/og/twitter едины и заданы в контроллере; Maine — «Borders Only One State»; ссылки на пары в алфавитном (каноническом) порядке, метрики для всех соседей; карта `#border-map` в первом экране.
- [ ] Проверить глазами в браузере (мобайл): хаб, WV, MI, DC, Maine/Colorado/Alaska borders; карта абрев. (WY/SD/AZ не чёрные — в SVG path, CSS красит `.state path`); не режет ли реклама блок «Compare with neighbors».
- [ ] Выкладка по дням (записать даты): 1) аббревиатуры, 2) границы, 3) слияние школ/K12, 4) title/description. После выкладки: переиндексация хаба аббревиатур и 2–3 страниц границ, переотправка sitemap. Контроль через 3–4 недели (после 10.11): позиция хаба (была 52), CTR границ (был 0,23%).
- [ ] Выгрузка GSC «Просканирована, не проиндексирована» с фильтром `/abbreviation` → решение по 50 страницам.
- [ ] (исходный пункт) 404 (323 URL): выгрузка из GSC → найти источник (sitemap / внутренние ссылки) → 301 или убрать ссылку.
- [ ] Sitemap и внутренние ссылки: нет обратных пар (`texas-vs-california`), старых схем, редиректов (4 275 переадресаций, 2 730 «вариант с canonical», 61 «другой canonical»).
- [ ] Две схемы URL /compare (`/compare/<пара>/<метрика>` vs `/compare/laws|climate/<пара>`): оставить одну, вторую 301.
- [ ] Слить `public-school-rankings-by-state` (13,5 тыс. показов) и `states-by-k12-education` (10 тыс.): 301 со второй, перенести лучшее; в /compare слить метрики `k12-rank` и `public-school-rank` (ComparisonMetricsConfig.cs:1607, 1725). Чистить внутренние ссылки.
- [ ] 5xx (2) и ошибка переадресации (1): найти и починить.

**Волна 2 — страницы с самым большим эффектом**
- [ ] **Аббревиатуры (№1)**: `/guides/state-abbreviations` (19 тыс. показов, поз. 52): таблица над картой, без плашек-филлера, колонка AP, обратный поиск, территории. Свяжать с квизом в обе стороны.
- [ ] 50 страниц `/states/*/abbreviation`: после проверки покрытия — либо уникальный контент, либо 301 на `/guides/state-abbreviations#xx`. Решение принять после выгрузки покрытия.
- [ ] Шаблон метрики в паре (`/compare/<пара>/<метрика>`): чинить графики, «but…but», стили, устаревшие данные (ACS 2021). Сначала 5–8 метрик с трафиком: public-school-rank, best-state-to-live-in, cost-of-living, violent-crime, income-tax, retirement-score, температуры.
- [ ] Страница пары `/compare/a-vs-b`: лёгкий хаб, ссылки на метрики (много не вкладывать).
- [ ] Шаблон рейтингов (~40% кликов): ждём скрины 1–2 страниц от владельца, проверить масштаб графиков и возраст данных.

**Волна 3 — CTR и перелинковка**
- [ ] Title/description страниц с показами без кликов: average-height, states-neighboring-states, states-with-no-snow, mcdonalds, symbols/colors, state-match. Обещать то, чего нет в сниппете («Map», «All 50 states ranked», год). Год в title — только если данные реально этого года.
- [ ] `/states/*/borders` (40 стр., 293 тыс. показов): title «States That Border X: Map & All N Neighbors» + блок «Compare X with its neighbors» (пары соседей + cost of living / taxes / schools).
- [ ] /compare-states: второй ряд популярных пар — соседи (IL–IN, NC–SC, IA–NE, OR–WA, MA–NH, ME–VT).
- [ ] Границы: один URL на «what states border X» — усилить ссылки на `/states/x/borders` из рейтинга и гайда.
- [ ] Контекстные ссылки на страницы 11–20 (drinking age, vehicle property tax, teacher salary, mottos, state-borders): со страниц штатов, из метрик /compare, из коллекций; заменить сайдбар «Explore More» с Last Names на контекстные ссылки (учесть ad-layout contract).
- [ ] Год и свежие данные для страниц на позициях 11–20 (сначала данные, потом title).

**Волна 4 — по данным GSC (нужны выгрузки от владельца)**
- [ ] Запросы по `grammy-winners-by-state` (31,7 тыс. показов, 8 кликов) и `state-match` (поз. 5,4, 3 клика): понять несовпадение запроса и title.
- [ ] Список всех /compare/ URL без показов за 3 мес. → noindex (по данным, не по типу).
- [ ] «Просканирована, не проиндексирована» (2 829): разобрать примеры; noindex (122) — проверить, что намеренные.
- [ ] Десктоп 17,2 vs мобайл 7,75: сравнить те же страницы по устройствам; гипотеза про рекламу на десктопе.
- [ ] Новые рейтинги: узкий вопрос + таблица 50 штатов (capitals by elevation, fortune 500, police per capita).

**Не тратить силы:** letter-страницы (y, 4-letter, x, z, s, n), Индия/UK/Канада.

### 0a. Страницы символов штатов (Content/states): тонкие секции и дубли — добавлено 2026-11-07
- ✅ 2026-11-07: проход по всем H2 (6817 шт., 1381 файл): ключ, длина ≤44, без двоеточий/тире/кавычек, не больше одного вопроса на страницу; 12 тонких страниц цветов получили 3 секции; пустышки со ссылкой на рейтинг убраны.
- [ ] **~455 секций короче 28 слов** (одно предложение под нормальным H2). Больше всего: food-* «How X Became State Y» («The Georgia General Assembly designated the peach … in 1995.»), dance, gemstone, fish. Расширить 2–3 предложениями: известные факты о символе (что это, где растёт/живёт/как используется, почему связан со штатом); числа и даты только из страницы или проверенные. Список секций получать скриптом (`sections[].paragraphs` < 28 слов) — по категориям, сначала food-*.
- [ ] Шаблонные H2 «X Facts» (827) и «What the X Was» оставлены; при желании чередовать формулировки.
- [ ] seo_title страниц песен: убрать кавычки вокруг названия песни.
- ✅ 2026-11-07: абзацы про медоносную пчелу, тигровую ласточку, монарха, божью коровку переписаны (46 файлов insect*), дублей абзацев между страницами нет.
- [ ] Остались дубли вне абзацев в insect*: списки `facts` (колония, размах крыльев), ответы faq (внешний вид), `visual_assets` alt/caption (до 20 файлов), шаблонные описания `sources`.

### 0. Срез GSC 29.07–28.10.2026 (база для сравнения) и фокус

> Источник: выгрузки GSC «Диаграмма / Запросы / Страницы» за 92 дня. Только Google, это клики, а не пользователи GA4. В «Страницах» и «Запросах» только строки с ≥3 (стр.) и ≥7 показов, хвост обрезан. Цель раздела: через 1, 2, 3 месяца взять тот же отчёт и сравнить. Ничего на сайте по этим выводам пока не менялось.

**Выводы**
- Клики/день выросли ×2,2 (110 → 246), показы ×1,8 (23 → 42 тыс.), позиция 17,2 → 10,1, CTR 0,48% → 0,58%. Скачок позиции 1.09 (17,7 → 11,6), затем плавное улучшение до 8,4 к 28.09 и откат к 9–11 в октябре, когда пришли новые страницы с хвостовыми позициями.
- Часть роста сезонная: база — летний минимум (школа вернулась ~17.08). Честно оценивать только в паре «тот же период год назад» или между соседними 28-дневками.
- Недельный ритм: суббота/воскресенье на 20–30% ниже будней. Сравнивать только полные недели.
- Деньги в кликах дают: (1) узкие числовые рейтинги, ответ которых не умещается в сниппет (capitals-by-elevation CTR 3,4%, nobel 9,5%, arson 5,9%, organ-donor 7,6%, goat 3,7%); (2) флаги с объектами (animals 213 кликов, stars 70, people 47); (3) длинный хвост agriculture/compare/weird-laws по 3–25 кликов на позициях 4–9; (4) квизы (abbreviations 80 кликов).
- Пустые показы (zero-click): letter-y 78 тыс. показов при CTR 0,10%, 4-letter-states 37 тыс. / 0,11%, grammy 30,6 тыс. / 0,02%, borders-страницы ~300 тыс. / 0,1–0,3%. Больше такого не писать.
- Крупнейшие незабранные рынки: образование (позиции 16–22, ~40 тыс. показов на 4 страницах), списки символов (flags 41, birds 29, flowers 29,5, mammals 22, trees 20, nicknames 24), abbreviations (поз. 54, 21 тыс. показов), capital-cities (поз. 47, 13,5 тыс.), land-area (поз. 31, 20 тыс.), average-height (76 тыс. показов, CTR 0,26%, поз. 8,6).
- Выборы 03.11.2026: midterm-turnout, voter-turnout, governor-races, congressional-districts уже в выдаче, red-and-blue-states на поз. 38.

**Базовые значения: 29.07–28.10.2026 (клики / показы / позиция)**

| Группа | Страница | Клики | Показы | Поз. |
|---|---|---|---|---|
| Сайт | в сумме за 92 дня (оценка по средним) | ≈17 500 | ≈3,2 млн | ≈12 |
| Сайт | неделя 29.07–04.08 → 22–28.10 | 770 → 1 725 | 162 252 → 297 762 | 17,2 → 10,1 |
| Ядро | / (главная) | 493 | 33 964 | 8,16 |
| Ядро | /states | 52 | 12 971 | 7,39 |
| Ядро | /symbols | 6 | 9 704 | 7,40 |
| Ядро | guides/state-abbreviations | 10 | 20 861 | 53,72 |
| Ядро | states-capital-cities | 16 | 13 524 | 47,46 |
| Ядро | states-by-land-area | 10 | 20 483 | 31,42 |
| Символы | symbols/flags | 11 | 5 550 | 41,45 |
| Символы | symbols/birds | 12 | 2 748 | 29,04 |
| Символы | symbols/flowers | 3 | 2 508 | 29,54 |
| Символы | symbols/mammals | 16 | 6 606 | 21,95 |
| Символы | symbols/trees | 13 | 2 739 | 19,82 |
| Символы | symbols/nicknames | 10 | 2 190 | 24,11 |
| Символы | symbols/mottos | 28 | 6 194 | 13,26 |
| Символы | symbols/colors | 131 | 22 085 | 8,67 |
| Символы | symbols/fruits | 126 | 10 759 | 9,90 |
| Образование | public-school-rankings-by-state | 196 | 15 020 | 16,65 |
| Образование | states-by-k12-education | 50 | 11 751 | 20,95 |
| Образование | teacher-salary-by-state | 69 | 10 946 | 20,02 |
| Образование | smartest-states | 101 | 8 186 | 11,07 |
| Образование | school-spending-by-state | 21 | 1 475 | 17,67 |
| Образование | average-act-score-by-state | 4 | 558 | 37,01 |
| Показы без кликов | average-height-by-state | 196 | 76 472 | 8,61 |
| Показы без кликов | states-containing-the-letter-y | 79 | 78 344 | 5,46 |
| Показы без кликов | states-neighboring-states | 88 | 51 981 | 10,25 |
| Показы без кликов | 4-letter-states | 43 | 37 545 | 6,44 |
| Показы без кликов | grammy-winners-by-state | 6 | 30 566 | 6,12 |
| Лидеры по кликам | capitals-by-elevation | 460 | 13 456 | 4,62 |
| Лидеры по кликам | fortune-500-companies-by-state | 240 | 10 797 | 8,99 |
| Лидеры по кликам | states-with-animals-on-the-flag | 213 | 8 790 | 6,28 |
| Лидеры по кликам | states-by-starting-letter | 203 | 16 949 | 7,01 |
| Лидеры по кликам | mcdonalds-by-state (✅ переписана 02.10) | 195 | 33 711 | 7,57 |
| Лидеры по кликам | states-with-no-snow (✅ переписана 02.10) | 121 | 35 696 | 8,13 |
| Выборы | midterm-turnout-by-state | 25 | 574 | 5,90 |
| Выборы | voter-turnout-by-state | 18 | 1 529 | 8,09 |
| Выборы | governor-races-2026-by-state | 4 | 323 | 14,58 |
| Выборы | congressional-districts-and-2030-apportionment | 9 | 935 | 8,22 |
| Выборы | trifecta-states-by-party-control | 5 | 722 | 9,60 |
| Выборы | red-and-blue-states | 9 | 2 182 | 38,08 |

**Ключевые запросы (клики / показы / поз.)**: state symbols 101 / 6 380 / 5,95 · state symbols usa 18 / 2 331 / 4,06 · state colors 14 / 1 538 / 6,56 · usa symbols 12 / 1 896 / 10,13 · state fruits 11 / 1 046 / 8,43 · state flags with animals 32 / 263 / 3,03 · fortune 500 companies by state 26 / 259 / 6,94 · state capitals by elevation 23 / 103 / 1,67 · teacher salary by state 2026 14 / 471 / 7,94 · state school rankings 15 / 330 / 8,42 · states ranked by education 7 / 482 / 18,44 · education rankings by state 3 / 837 / 22,71 · state education rankings 2 / 251 / 18,19 · state abbreviations quiz 7 / 223 / 9,33 · compare us states 14 / 30 / 3,2 · average height by state 4 / 567 / 9,52.

**Тест borders (запущен 02.10, тестовые 10 страниц)**: за 92 дня, в основном ДО теста: тест-группа 322 клика / 161 797 показов (CTR 0,20%); контроль (27 страниц с ≥3 кликов, хвост обрезан, завышен) 291 / 103 648 (CTR 0,28%). Для вердикта брать GSC с фильтром дат 02.10 → середина ноября против 02.09 → 01.10 по тем же URL, а не эти итоги.

**Контрольные точки.** Каждый раз выгружать «Диаграмма», «Страницы», «Запросы» за 28 дней, выровненных по дням недели, и заполнять колонку в таблице базы:
- 28.11.2026 (1 мес.): чистка после выборов; ноябрь против октября. Ожидать провал на День благодарения.
- 28.12.2026 (2 мес.): праздничный минимум, сравнивать только позиции и CTR, не клики.
- 28.01.2027 (3 мес.): первое честное сравнение после каникул; смотреть образование, символы, abbreviations.
- Позже: каждые 28 дней и ежегодно с тем же месяцем 2025.
- Регэксп-фильтры страниц в GSC для групп: `/rankings/education/`, `/rankings/agriculture/`, `/rankings/law/`, `/compare/`, `/states/[^/]+/borders`, `/states/[^/]+/surnames`, `/collections/flags/`, `/collections/laws/`, `/symbols`, `/quizzes`, `/rankings/government/`.

**На что делать упор в новых рейтингах (проверено по Content/, на сайте нет)**

Критерий: ответ не умещается в сниппет (таблица на 50 штатов + карта), есть «почему», тема нужна школьникам/учителям или тянет любопытство. Не писать: «сколько точек сети X», буквы/длина названий, массовые YMYL-законы.

| Приоритет | Кластер | Страницы (slug) | Почему |
|---|---|---|---|
| 1 | Образование (самая большая очередь спроса, поз. 16–22) | education/naep-reading-scores-by-state, naep-math-scores-by-state, student-teacher-ratio-by-state, teacher-shortage-by-state, college-tuition-by-state, bachelors-degree-attainment-by-state, college-enrollment-rate-by-state, school-cellphone-ban-states, four-day-school-week-by-state, school-start-date-by-state | Поддерживают ядро (public-school, k12, teacher-salary) внутренними ссылками и тематическим весом; запросы «state education rankings» и «school start date» сезонны (осень, январь) |
| 2 | Данные с «вау»-фактом по географии | geography/tallest-state-capitol-buildings (запрос уже поз. 1), fourteeners-by-state, longest-river-by-state, largest-lake-by-state, islands-by-state, ghost-towns-by-state | Рядом с лидером capitals-by-elevation; «Миссури длиннее Миссисипи», «самый высокий капитолий» |
| 3 | «Most popular X by state» (tv-show 30 кликов, college-team 28, fast-food 27, emoji, halloween) | culture/most-popular-pizza-topping-by-state, most-popular-soda-by-state, most-popular-ice-cream-flavor-by-state, most-popular-thanksgiving-pie-by-state, most-popular-baby-name-by-state, most-popular-music-genre-by-state, most-popular-streaming-service-by-state, most-popular-hobby-by-state | Низкий порог данных (опросы Google Trends, YouGov, SSA), интересно пользователям, шерится на Reddit/Pinterest |
| 4 | Спорт «из какого штата игроки» | sports/nfl-players-born-by-state, nba-players-born-by-state, mlb-players-born-by-state, heisman-winners-by-state, mlb-hall-of-famers-by-state | Рядом с рабочими nobel/astronauts/olympic-medals (CTR 4–10%); есть nascar-drivers и ufc-fighters, которые уже дают клики |
| 5 | Законы с мягкой формулировкой | law/romeo-and-juliet-laws-by-state (≈110 показов уже), dui-penalties-by-state, speeding-ticket-fines-by-state, hitchhiking-laws-by-state | Запросы существуют; брать только 50 штатов с проверяемым первичным источником (статуты) |
| 6 | Природа и здоровье | nature/wolf-population-by-state, bird-species-by-state, health/air-quality-by-state, skin-cancer-rate-by-state, demographics/largest-ancestry-by-state, foreign-born-population-by-state | Нужны для хабов Health, Outdoors, Population; сезонность слабая |
| 7 | Культура и еда | culture/roller-coasters-by-state, museums-per-capita-by-state, libraries-per-capita-by-state, food/breweries-per-capita-by-state, wineries-by-state | Туристические и «per capita» темы, как golf-courses и hunting-license-sales |
| 8 | Агро-хвост (в основном закрыт, 133 страницы) | agriculture/duck-production-by-state, tree-nut-production-by-state, alpaca-population-by-state, rabbit-population-by-state | Хвост 5–25 кликов на страницу, но тема почти исчерпана; брать только с понятной статистикой USDA |
| После итогов 2026 | Выборы | Обновить существующие evergreen-страницы и завершить архивные страницы цикла 2026 | Не создавать одноразовую страницу результатов. Цель — актуальность на годы, а не краткий трафик после Election Day |

Правила отбора: перед каждой страницей запускать `node tools/check-backlog.js`, а затем искать файл в `Content/rankings` и `Content/collections` (скрипт даёт ложные «EXISTS» по частичному совпадению слов). Формат серии: пачка 10 страниц, пауза 4–6 недель, GSC, масштабирование.
Квизы: уже есть 11 (abbreviations, birds, capitals, flags, flag-identification, license-plate-slogans, mottos, nicknames, seals, shapes, general). Новые квизы в приоритете ниже новых рейтингов; идея только одна, «neighbors quiz» (запрос «what states border…» имеет огромный спрос).

### 0.1. Политические страницы — долгосрочная актуальность после Midterms 2026

> Исправлено 2026-11-04: отдельную `government/midterm-results-by-state` не создавать. Одноразовая сводка быстро устареет и будет конкурировать с уже существующими страницами. Стратегия — поддерживать evergreen-рейтинги, а страницы с `2026` в URL один раз довести до точного исторического итога и сохранить как архив цикла.

**Что можно сделать сейчас, потому что это не зависит от незавершённого подсчёта:**

- [ ] Проверить `government/governor-term-limits-by-state` по конституциям и официальным справочникам; добавить правило регулярной ежегодной проверки. Это evergreen-страница, результаты отдельных выборов её не меняют.
- [ ] Улучшить `government/red-and-blue-states` как долгосрочную страницу: чётко разделить presidential lean, текущий state government control и swing-state methodology. Midterm-победа не должна автоматически перекрашивать президентскую классификацию.
- [ ] Подготовить evergreen-кандидат `government/senate-classes-by-state`: два места каждого штата, классы 1/2/3, длина срока и год следующей регулярной гонки. Обновляется по календарю и не привязан к хайпу одного цикла.
- [ ] Подготовить evergreen-кандидат `government/governor-election-cycle-by-state`: срок губернатора, обычный год выборов, двух- или четырёхлетний цикл, next election и связь с term limits.
- [ ] Зафиксировать для всех current-control страниц поля `data_as_of`/`date_modified` и источник, чтобы читателю было видно, на какую дату актуальны губернатор, палаты и trifecta.

**Страницы цикла 2026 — завершить и затем не превращать в постоянно меняющуюся ленту:**

- [ ] `government/governor-races-2026-by-state`: после сертификации заменить предвыборные формулировки на итоговые winners/flips, сохранить incumbents, retirements и term-limited governors как исторический справочник 2026. После финальной сверки обновлять только при исправлении ошибки.
- [ ] `government/senate-seats-up-in-2026-by-state`: после сертификации добавить итог победителей, смены партий и final Senate composition; сохранить объяснение Class 2 и special elections. После финальной сверки заморозить как архив 2026.

**Evergreen-страницы, которые должны обновляться дальше:**

- [ ] `government/red-and-blue-states` — после каждого президентского цикла пересчитывать margins/classification; партийный контроль штатов проверять ежегодно и после вступления новых администраций в должность.
- [ ] `government/trifecta-states-by-party-control` — обновлять после выборов и ещё раз после вступления избранных лиц в должность; всегда различать incoming и current control.
- [ ] `government/governor-term-limits-by-state` — ежегодная юридическая проверка и внеплановый апдейт после изменения конституции/закона.
- [ ] `government/midterm-turnout-by-state` — хранить сравнимые завершённые циклы 2018/2022/2026, а не только последний год; обновлять после устойчивой версии UF Election Lab.
- [ ] `government/voter-turnout-by-state` — синхронизировать методику, годы сравнения и ссылки с midterm turnout.
- [ ] `government/women-in-state-legislatures-by-state` — ежегодно обновлять после публикации CAWP/NCSL нового состава.
- [ ] Compare/state stats: `governor-party`, контроль House/Senate, trifecta и источники — ежегодно и после смены власти; `political-lean` обновлять только по принятой presidential methodology.
- [ ] Хаб Voting & Elections и related-блоки — связывать evergreen-страницы и архивы циклов, не создавать отдельные одноразовые results URLs.

**Контрольные даты:**

| Дата | Что сделать | Тип страницы |
|---|---|---|
| 2026-11-18 | Проверить оставшиеся AP calls по Alaska и Mississippi; ничего не называть final до завершения ключевых гонок | Архивы цикла 2026 |
| 2026-12-11 | После поздних сертификаций завершить `governor-races-2026-by-state` и `senate-seats-up-in-2026-by-state`; проверить recount/lawsuit | Архивы цикла 2026 |
| 2027-01-15 | Обновить current governor/House/Senate/trifecta после вступления новых составов в должность | Evergreen current-control |
| 2027-02-15 | При наличии устойчивых VEP estimates добавить 2026 как третий завершённый цикл, не удаляя 2018/2022 | Evergreen turnout |
| Ежегодно 15 января | Аудит current-control, women in legislatures, источников и `date_modified` | Evergreen |
| После президентских выборов | Пересчитать red/blue/swing classification по заранее зафиксированной методике | Evergreen political lean |

**Критерий качества:** страница должна отвечать на повторяющийся запрос пользователя и оставаться полезной после окончания новостного цикла. Выборные результаты — AP плюс официальный штатный источник; legislative control/trifectas — NCSL плюс штатные результаты; turnout — единая версия UF Election Lab для всех 50 штатов. Не создавать новый URL, если информацию можно устойчиво встроить в существующий evergreen-рейтинг или сохранить в архиве конкретного цикла.

### 1. Переписать топ-страницы по промпту ranking.md (3–5 стр./нед.)

Критерий: много показов, позиция 7–15, текст тонкий и/или нет раздела «почему». `state-capitals-by-elevation` не трогать. Показы — выгрузка GSC «Страницы».

| # | Страница | Показы | Поз. | Заметка |
|---|---|---|---|---|
| 1 | ✅ geography/states-neighboring-states | 50 417 | 12,1 | сделано 2026-10-02 · CTR 0,19% |
| 2 | ✅ geography/states-with-no-snow | 31 271 | 8,4 | сделано 2026-10-02 |
| 3 | ✅ food/mcdonalds-by-state | 22 446 | 8,0 | сделано 2026-10-02 |
| 4 | ✅ taxes/vehicle-property-tax-by-state | 15 752 | 14,6 | сделано 2026-10-02 |
| 5 | ✅ law/drinking-age-by-state | 12 342 | 19,3 | сделано 2026-10-02 |
| 6 | ✅ geography/wild-west-states | 11 673 | 9,6 | сделано 2026-10-02 · CTR 0,34% |
| 7 | ✅ education/teacher-salary-by-state | 10 862 | 21,7 | сделано 2026-10-02 · шаблон jobs частично (нет OEWS-полей) |
| 8 | ✅ geography/rhode-islands-per-state | 10 371 | 7,0 | сделано 2026-10-02 |
| 9 | ✅ taxes/cigarette-prices-by-state | 7 780 | 11,6 | сделано 2026-10-02 |
| 10 | ✅ culture/state-fairs-by-state | 7 699 | 9,9 | сделано 2026-10-02 · точные цифры 2025 у 14 ярмарок |
| 11 | ✅ infrastructure/largest-airport-by-state | 7 300 | 9,4 | сделано 2026-10-02 · сохранён предварительный набор FAA CY2025 |
| 12 | ✅ law/alcohol-sales-laws | 6 693 | 11,3 | сделано 2026-10-02 · категориальная карта разрешена пользователем |
| 13 | ✅ law/front-license-plate-states | 6 452 | 11,4 | сделано 2026-10-02 · карта по числу пластин, исключения для отдельных регистраций |
| 14 | ✅ government/military-bases-by-state | 6 372 | 10,5 | сделано 2026-10-02 · National Guard и reserve вне исходного подсчёта |
| 15 | ✅ law/fireworks-laws-by-state | 6 194 | 11,0 | сделано 2026-10-02 · категориальная карта разрешена пользователем |
| 16 | ✅ education/smartest-states | 5 909 | 11,5 | сделано 2026-10-02 · индексы разделены, причины IQ-различий исходные данные не доказывают |
| 17 | ✅ law/age-of-consent-by-state | 5 577 | 14,9 | сделано 2026-10-02 · исправлена Arizona, полный аудит всех исключений не проводился |
| 18 | ✅ law/radar-detector-legality-by-state | 5 503 | 16,1 | сделано 2026-10-02 · категориальная карта разрешена пользователем |
| 19 | ✅ geography/lighthouses-by-state | 4 126 | 8,2 | сделано 2026-10-02 · высота включает lightning rod, даты сохранившихся башен |
| 20 | ✅ culture/casinos-by-state | 3 210 | 11,4 | сделано 2026-10-02 · удалены revenue и online-статистики вне таблицы |
| 21 | culture/zoos-by-state | 3 193 | 14,4 | |
| 22 | education/hardest-bar-exams-by-state | 2 643 | 14,5 | |
| 23 | agriculture/chicken-production-by-state | 2 297 | 8,5 | |
| 24 | sports/golf-courses-by-state | 2 078 | 11,7 | |

Длинные тире «—» в прозе (213 файлов) убирать при переписке, отдельной задачей не делать.
Дальше — остальные рейтинги без «Why» пачками, по убыванию показов.

### 2. Хабы

- [ ] Расширять хабы новыми страницами из списков ниже: Driving Laws (+1–5, 13, 14, 32), Guns & Weapons (+9, 10), Family & Marriage (+6, 7), Schools & Education (+28–31), Jobs & Wages (+15–27).

### 3. Grammy

- [ ] Осталось 15 штатов без уроженца с подтверждённой победой: Alaska, Colorado, Delaware, Idaho, Iowa, Maine, Montana, Nebraska, Nevada, New Hampshire, Rhode Island, South Dakota, Utah, Vermont, Wyoming. Искать артистов, сверять по grammy.com.

### 4. Ждут данных

- [ ] **Школы**: `states-by-k12-education` (24 075 показов, поз. 17,5) и `public-school-rankings-by-state` (14 761, поз. 15,6) — обе дают ~200 кликов. Решение после выгрузки GSC «Запросы» по обоим URL. От неё же зависят compare-метрики `k12-rank` / `public-school-rank` и место k12-rank в sitemap.
- [ ] **Ядро с позициями 20–60**: states-by-land-area (31 727, поз. 28,7), states-capital-cities (19 558, поз. 45), guides/state-abbreviations (20 881, поз. 58). Сначала запросы и конкурирующие URL в GSC.
- [ ] **Тест borders** (запущен 2026-10-02): у 10 страниц (colorado, kentucky, idaho, oklahoma, south-dakota, iowa, maryland, kansas, delaware, rhode-island) новый description без списка соседей, остальные 40 — контроль. Сравнить CTR в середине ноября. Если сработало — переписать остальные.

### 4b. Идеи из внешних ссылок (добавлено 2026-11-09)

Ссылки с высоким DR пришли на страницы типа «таблица по штатам с понятным источником»: Fortune 500 (pt.wikipedia, DR 97), флаг South Carolina (wikiHow, 91), самый популярный фастфуд (HowStuffWorks, 90, ссылка на главную), Big Mac Index (worldpopulationreview, 74), Dunkin' (innerbody, 75). Слаги этих пяти страниц не менять и не сливать без 301.
- Копать в эту сторону: рейтинги «компании/бренды/цены по штатам» с официальным или отраслевым источником, которые другие сайты цитируют как данные. Идеи: Fortune 1000 по штатам, Forbes Global 2000 штаб-квартиры, Inc. 5000 по штатам, крупнейшие частные компании (Forbes Private 50), индекс цены кофе/бензина/яиц по штатам, любимая сеть кофеен и пиццы по штатам.
- Письмо редактору HowStuffWorks: заменить ссылку с главной на `/rankings/food/most-popular-fast-food-by-state`.
- Пересмотреть решение «не писать store counts»: Dunkin' получил ссылку DR 75. Допустимо для крупных сетей с чёткой «историей почему».
- Страницы ссылок обновлять первыми при выходе новых данных (Fortune 500 — июнь, Big Mac — январь/июль).
- [x] 2026-11-09: написаны десять новых рейтингов по ranking.md + фото Pixabay: average-rainfall, tourism-spending, small-businesses, health-insurance-premiums, women-owned-businesses, medical-debt, community-college-tuition, hunting-license-cost, fishing-license-cost, bird-species. Не закоммичено, не добавлено в хабы. Проверить вручную: слаг tourism-spending при метрике «доля отелей и общепита в ВВП» (переименовать в tourism-economy?), цены Kansas/Nebraska/California в лицензиях, North Carolina охота ($124/$32 против $119/$30 в правилах), факты «из головы» (Colorado — запрет мед. долгов, Hawaii 1974, Alaska/South Dakota/Colorado в women-owned), фото Pixabay 1280 px растянуты до 1600×900.
- [x] 2026-11-10: вторая десятка по ranking.md + фото Pixabay: alzheimers, std-rates, stem-degrees, mineral-production, er-wait-times, food-deserts, rural-hospital-closures, growing-season, financial-literacy-requirement-states, electric-bike-laws. Проверить: mineral-production (у 21 штата сумма неполная, USGS скрывает часть, ранги не совпадают с USGS, Wyoming 36-й против 11-го — переименовать «Reported…» или убрать ранги), food-deserts (значения агрегированы вручную по районам из ERS, в выпуске 2025 в магазины входят dollar stores, Connecticut №1 выглядит странно), e-bike (вторичные гиды, не NCSL), alzheimers (44 штата из перепечатки 247wallst), stem (2021-22), rural-hospital (37 штатов), факты «из головы» (Maryland в alzheimers/er-wait, SNHU/UMGC/WGU в stem, model bill/California 2015 в e-bike).
- [x] 2026-11-10: третья партия по ranking.md + фото Pixabay (17 страниц). Сети: michelin-star-restaurants (14 штатов), papa-johns, little-caesars, jimmy-johns (44), cracker-barrel (43), zaxbys (25), churchs-texas-chicken (28), hooters (30), buffalo-wild-wings; данные сетей — StoreLocationData (скрейп локаторов, ноябрь 2026), закрывают 3 из 11 битых `related` (papa-johns, little-caesars, jimmy-johns; добавить сюда ещё ссылку из subway/jimmys-johns-страниц при правке). Прочее: car-washes (Census CBP 2023), registered-vehicles (FHWA MV-1 2024), population-65-and-older (Census V2025), gender-ratio (Census V2025), young-professionals (ACS 2024), wage-growth (BLS QCEW Q1 2026), strip-clubs (TUSCL, 49 штатов), prostitution-laws (сводки Super Lawyers и др., часть значений приблизительная). Проверить: strip-clubs — убрать ссылку на tuscl.net из sources (риск для рекламы) или удалить страницу; prostitution-laws — значения штрафов и сроков приблизительные (NH, NC, IA 730 дн., AR/KS, KY/MS/WV/VT/DE/WA); papa-johns Vermont = 0 (убрать строку) и Michigan 32 (занижено?); gender-ratio — hero с немецкой надписью «Ausgang», заменить; Delaware в registered-vehicles (447 094 у FHWA против 990 678 у полиции); сети — год основания «из головы» (Papa John's 1984, Little Caesars 1959, Jimmy John's 1983, Hooters 1983 и банкротство 2025).
- [x] 2026-11-10: идеи из видео ES-Data. Написаны: nature/deadliest-natural-disaster-by-state (50 штатов, слабые строки: Delaware, New Mexico, Nevada, Maryland, Idaho, South Carolina/Georgia, Arkansas), economy/largest-shopping-mall-by-state (22 из 50 строк «Approximate», годы открытия Arkansas/Oregon/Connecticut/Arizona по памяти — проверить), economy/most-popular-supermarket-by-state (один источник Capital One Shopping без методологии, «Walmart Neighborhood Market» как сеть в AR/OK/LA/MS, странные доли AK/HI/ND — перепроверить или отложить). Подходят как коллекции (редакторские списки): придорожные достопримечательности, вымышленные персонажи, десерты/BBQ/завтраки/печенье/чипсы/хлопья/пончики/мороженое (бренд)/газировка — «по версии» с названием источника. Четвертаки штатов (дизайн, год, порядок выпуска, U.S. Mint) — коллекция collections/culture. Хаб «Origin of State Names» (язык, год) — по желанию. Пропустить: «где хотят отдыхать жители каждого штата» (данные закрыты), «худшая вещь в штате» (субъективно).
- [ ] **«В чём штат лучший / худший» — решение владельца 2026-11-10: вариант A** (отдельная страница на штат `/states/<state>/best-and-worst`, ~50 страниц), делать позже по плану; B и C пока не нужны. Первый шаг при старте: 3–5 штатов (Texas, California, Florida, Alaska, Vermont) и проверка в GSC. Исходное обсуждение. Данные уже есть: StateRankIndexService (индекс штат→места из 800+ рейтингов, блок «X also stands out in»). Варианты: (A) отдельная страница на штат `/states/<state>/best-and-worst` — «в чём Texas №1 и в чём последний», топ-10 сильных и слабых мест с ссылками на рейтинги, ~50 страниц, максимум поискового трафика («what is Texas best at»); (B) один рейтинг «Best-ranked states by number of #1 places» (сколько раз штат в топ-5 / низ-5) — 1 страница, хорошо для вирусности, мало длинных запросов; (C) оба: A как основа, B как хаб-индекс и точка входа. Моя рекомендация — C, сначала A на 3–5 штатах (Texas, California, Florida, Alaska, Vermont) и проверить в GSC. Учесть: higher_is_better в рейтингах расставлен не везде (лучше/хуже считать только по рейтингам с флагом), не выпускать страницы-шаблоны без текста, ad-layout contract.
### 4c. Ещё 100 идей рейтингов (добавлено 2026-11-10, проверено: нет ни в Content/rankings, collections, quizzes, ranking-hubs, ни в BACKLOG.md и PLAN.md)

Из ~330 придуманных тем 190 уже есть на сайте или в бэклоге, остались эти 100. Источники — стартовые, сверять перед написанием. Сети (StoreLocationData) вперемешку с официальными данными, не больше 5–7 однотипных подряд. Статус: `[ ]`. Пересечения: adverse-possession (есть страница про squatters) писать как «сроки и условия»; light-pollution и dark-sky-parks можно слить в одну; pharmacy-deserts может задеть hospitals/pharmacies. Темы на чувствительные данные (пособия, перепись) — только сухо, без стереотипов.

| # | slug | Угол | Источник | Статус |
|---|---|---|---|---|
| 1 | crime/car-break-ins-by-state | Взломы авто | NICB | [ ] |
| 2 | crime/jail-population-by-state | Население окружных тюрем | BJS | [ ] |
| 3 | crime/package-theft-by-state | Кражи посылок | SafeWise | [ ] |
| 4 | culture/emmy-winners-by-state | Лауреаты Emmy по штату рождения | Television Academy | [ ] |
| 5 | culture/pulitzer-prize-winners-by-state | Лауреаты Пулитцера | Pulitzer.org | [ ] |
| 6 | culture/rappers-by-state | Хип-хоп артисты | Billboard | [ ] |
| 7 | culture/renaissance-faires-by-state | Ренессанс-ярмарки | RenFair.com | [ ] |
| 8 | demographics/asian-population-by-state | Азиатское население | Census | [ ] |
| 9 | demographics/child-population-by-state | Доля детей до 18 | Census | [ ] |
| 10 | demographics/disability-rate-by-state | Люди с инвалидностью | ACS | [ ] |
| 11 | demographics/high-school-dropout-rate-by-state | Отсев в школе | NCES | [ ] |
| 12 | demographics/households-without-a-car-by-state | Домохозяйства без машины | ACS | [ ] |
| 13 | demographics/multiracial-population-by-state | Две и более расы | Census | [ ] |
| 14 | demographics/never-married-adults-by-state | Никогда не состоявшие в браке | ACS | [ ] |
| 15 | demographics/new-residents-moved-from-out-of-state | Приезжие из других штатов | ACS | [ ] |
| 16 | demographics/pacific-islander-population-by-state | Жители тихоокеанских островов | Census | [ ] |
| 17 | demographics/people-living-alone-by-state | Живущие одни | ACS | [ ] |
| 18 | demographics/same-sex-couples-by-state | Однополые пары | ACS | [ ] |
| 19 | demographics/single-parent-households-by-state | Неполные семьи | ACS | [ ] |
| 20 | demographics/vacant-homes-by-state | Пустующие дома | ACS | [ ] |
| 21 | economy/bakeries-per-capita-by-state | Пекарни на душу населения (NAICS 311811) | Census CBP | [ ] |
| 22 | economy/bank-branches-per-capita-by-state | Отделения банков на душу населения | FDIC | [ ] |
| 23 | economy/daycare-centers-per-capita-by-state | Детские сады и ясли на душу населения | Census CBP | [ ] |
| 24 | economy/dollar-stores-per-capita-by-state | Dollar stores на душу населения | StoreLocationData | [ ] |
| 25 | economy/enterprise-rent-a-car-locations-by-state | Enterprise Rent-A-Car: штаб в Сент-Луисе, аэропорты и город | StoreLocationData | [ ] |
| 26 | economy/inc-5000-companies-by-state | Быстрорастущие компании Inc. 5000 | Inc. | [ ] |
| 27 | economy/jcpenney-locations-by-state | JCPenney: Техас | StoreLocationData | [ ] |
| 28 | economy/jiffy-lube-locations-by-state | Jiffy Lube | StoreLocationData | [ ] |
| 29 | economy/largest-private-companies-by-state | Крупнейшие частные компании | Forbes | [ ] |
| 30 | economy/laundromats-by-state | Прачечные самообслуживания (NAICS 812320) | Census CBP | [ ] |
| 31 | economy/liquor-stores-per-capita-by-state | Алкогольные магазины на душу населения | Census CBP | [ ] |
| 32 | economy/movie-theaters-by-state | Кинотеатры на душу населения | Census CBP | [ ] |
| 33 | economy/nail-salons-by-state | Маникюрные салоны, Калифорния | Census CBP | [ ] |
| 34 | economy/pawn-shops-by-state | Ломбарды (CBP NAICS 522298) | Census CBP | [ ] |
| 35 | economy/pharmacy-deserts-by-state | Аптечные пустыни | Rutgers/ NCPA | [ ] |
| 36 | economy/real-estate-agents-per-capita-by-state | Агенты по недвижимости на душу населения | BLS OEWS | [ ] |
| 37 | economy/rv-parks-by-state | Кемпинги для автодомов | Census CBP | [ ] |
| 38 | economy/tax-preparers-by-state | Налоговые консультанты | BLS OEWS | [ ] |
| 39 | economy/thrift-stores-by-state | Секонд-хенды и комиссионки | Census CBP | [ ] |
| 40 | economy/truck-stops-by-state | Truck stops (Love's, Pilot, TA) | StoreLocationData | [ ] |
| 41 | economy/u-haul-locations-by-state | U-Haul: Аризона, миграции | StoreLocationData | [ ] |
| 42 | economy/venture-capital-by-state | Венчурные инвестиции | PitchBook | [ ] |
| 43 | economy/veterinary-clinics-by-state | Ветеринарные клиники на душу населения | Census CBP | [ ] |
| 44 | education/community-colleges-by-state | Число общественных колледжей | NCES | [ ] |
| 45 | education/online-college-enrollment-by-state | Онлайн-обучение | NCES | [ ] |
| 46 | education/school-spending-per-pupil-by-state | Расходы на ученика | Census | [ ] |
| 47 | education/school-superintendent-salary-by-state | Зарплата директоров школьных округов | NCES | [ ] |
| 48 | food/bob-evans-locations-by-state | Bob Evans: Огайо | StoreLocationData | [ ] |
| 49 | food/buffets-by-state | Шведские столы | Census CBP | [ ] |
| 50 | food/cheesecake-factory-locations-by-state | Cheesecake Factory: Калифорния | StoreLocationData | [ ] |
| 51 | food/coffee-roasters-by-state | Обжарщики кофе | SCA | [ ] |
| 52 | food/food-trucks-by-state | Фудтраки | Census CBP | [ ] |
| 53 | food/ice-cream-shops-per-capita-by-state | Магазины мороженого | Census CBP | [ ] |
| 54 | food/mexican-restaurants-per-capita-by-state | Мексиканские рестораны | Census CBP | [ ] |
| 55 | food/seafood-restaurants-by-state | Рестораны морепродуктов | Census CBP | [ ] |
| 56 | food/sushi-restaurants-by-state | Суши-рестораны | Census CBP | [ ] |
| 57 | food/vegan-restaurants-by-state | Веганские рестораны | HappyCow | [ ] |
| 58 | government/federal-spending-per-capita-by-state | Федеральные расходы на душу населения | USASpending | [ ] |
| 59 | government/legislator-salary-by-state | Зарплата законодателей | NCSL | [ ] |
| 60 | health/cesarean-rate-by-state | Кесарево сечение | CDC NVSS | [ ] |
| 61 | health/copd-rate-by-state | ХОБЛ, Аппалачи | CDC | [ ] |
| 62 | health/dialysis-centers-by-state | Центры диализа на душу населения | CMS | [ ] |
| 63 | health/hospice-providers-by-state | Хосписы и их число | CMS | [ ] |
| 64 | health/hospital-beds-per-capita-by-state | Больничные койки | AHA | [ ] |
| 65 | health/kidney-disease-rate-by-state | Болезни почек | CDC | [ ] |
| 66 | health/liver-disease-death-rate-by-state | Цирроз и болезни печени | CDC | [ ] |
| 67 | health/medicare-advantage-share-by-state | Доля Medicare Advantage | KFF | [ ] |
| 68 | health/opioid-prescriptions-by-state | Рецепты на опиоиды на 100 человек | CDC | [ ] |
| 69 | health/psychiatrists-per-capita-by-state | Психиатры на душу населения | HRSA | [ ] |
| 70 | health/telehealth-use-by-state | Телемедицина | Census Pulse | [ ] |
| 71 | health/urgent-care-centers-by-state | Центры неотложной помощи | Urgent Care Association | [ ] |
| 72 | law/adverse-possession-laws-by-state | Приобретательная давность (squatters уже есть) | state codes | [ ] |
| 73 | law/animal-cruelty-felony-by-state | Жестокое обращение с животными | ALDF | [ ] |
| 74 | law/cannabis-dispensaries-per-capita-by-state | Диспансеры на душу населения | state agencies | [ ] |
| 75 | law/ghost-gun-laws-by-state | Призрачное оружие | state codes | [ ] |
| 76 | law/hands-free-driving-laws-by-state | Hands-free законы | GHSA | [ ] |
| 77 | law/lottery-age-by-state | Возраст покупки лотереи | NCSL | [ ] |
| 78 | law/lottery-tax-by-state | Налог на выигрыш | state codes | [ ] |
| 79 | law/moped-laws-by-state | Мопеды | state DMVs | [ ] |
| 80 | law/name-change-laws-by-state | Смена имени | state codes | [ ] |
| 81 | law/notary-fees-by-state | Плата нотариуса | state codes | [ ] |
| 82 | law/permitless-carry-states | Ношение без разрешения | state codes | [ ] |
| 83 | law/state-income-tax-on-social-security | Налог на Social Security | Tax Foundation | [ ] |
| 84 | law/tobacco-21-laws-by-state | Возраст покупки табака 21 | CDC | [ ] |
| 85 | law/trespassing-laws-by-state | Правонарушение «вторжение» | state codes | [ ] |
| 86 | nature/campgrounds-by-state | Кемпинги | Recreation.gov | [ ] |
| 87 | nature/dark-sky-parks-by-state | Парки тёмного неба | IDA | [ ] |
| 88 | nature/days-below-freezing-by-state | Дни ниже нуля | NOAA | [ ] |
| 89 | nature/deer-vehicle-collisions-by-state | Столкновения с оленями | State Farm | [ ] |
| 90 | nature/light-pollution-by-state | Световое загрязнение и тёмное небо | IDA | [ ] |
| 91 | nature/rare-earth-and-lithium-by-state | Литий и редкоземельные | USGS | [ ] |
| 92 | nature/state-park-visitors-by-state | Посещаемость парков штатов | NASPD | [ ] |
| 93 | nature/sunny-days-by-state | Солнечные дни | NOAA | [ ] |
| 94 | nature/west-nile-virus-by-state | Вирус Западного Нила | CDC | [ ] |
| 95 | sports/fishing-participation-by-state | Участие в рыбалке | RBFF | [ ] |
| 96 | sports/high-school-football-participation-by-state | Школьный футбол | NFHS | [ ] |
| 97 | sports/pro-sports-teams-by-state | Команды NFL, NBA, MLB, NHL по штатам | лиги | [ ] |
| 98 | transport/ferry-systems-by-state | Паромы | BTS | [ ] |
| 99 | transport/roundabouts-by-state | Кольцевые развязки | IIHS | [ ] |
| 100 | transport/walkability-by-state | Пешеходная доступность | Walk Score | [ ] |

- Другие идеи без данных пока (из пустых пунктов бэклога): headlight-laws, left-lane-laws, electric-bike-laws, deer-population, growing-season, largest-dam, mountains-over-14000-feet.
- Картинки: аудит 2026-11-09 — у всех рейтингов есть hero и минимум 1 фото в тексте; не хватает файла hero у economy/easiest-hardest-states-to-save-money, hero в svg у most-popular-fast-food-by-state и biggest-church-by-state.

### 5. Новый контент — только реальные пробелы

- Списки ниже: «50 новых рейтингов» и вторая пачка.
- Уже есть (не писать): knife, butterfly knife, fireworks, window tint, squatters, one-party consent, rainwater, home alone, cousin marriage, car seat, helmet, raw milk, death tax, home/car insurance, minimum wage, right-to-work, квизы по столицам/флагам/формам/птицам/прозвищам, Walmart/Waffle House/Buc-ee's и др.

---

Статусы: `[ ]` не начато · `[~]` в работе · `[x]` готово (остаётся в плане с датой, запись — в журнал)

---

## 50 новых рейтингов (проверено: на сайте нет)

> Пачки с №101 — в [BACKLOG.md](BACKLOG.md). Проверка новых кандидатов: `node tools/check-backlog.js candidates.txt` из корня проекта (скрипт сверяет slug с Content/rankings, Content/collections, PLAN.md и BACKLOG.md).

Колонка «Почему интересно» — готовая причина для раздела «Why…» по новому промпту. Перед публикацией факты сверить с источником.

**Законы — в хабы Driving Laws / Guns & Weapons / Family & Marriage (14)**

| # | slug | Почему интересно |
|---|---|---|
| ~~1~~ | ~~law/right-on-red-laws-by-state~~ | ✅ 2026-10-02 · хабы Driving Laws + cars-and-roads |
| ~~2~~ | ~~law/open-container-laws-by-state~~ | ✅ 2026-10-02 · хабы Driving Laws, Alcohol + cars-and-roads |
| ~~3~~ | ~~law/lane-splitting-laws-by-state~~ | ✅ 2026-10-02 · хабы Driving Laws + cars-and-roads |
| 4 | law/move-over-laws-by-state | Есть во всех штатах, но сильно разные штрафы и охват ⚠️ Отложено 2026-10-02: нет проверяемой таблицы по 50 штатам (NCSL/AAA закрыты 403), нужны штрафы и охват disabled vehicles |
| ~~5~~ | ~~law/pets-in-hot-cars-laws-by-state~~ | ✅ 2026-10-02 · хабы Animals & Pets, Driving Laws + cars-and-roads |
| 6 | law/minor-curfew-laws-by-state | Штатные и городские комендантские часы для подростков ⚠️ Отложено 2026-10-02: нет данных по 50 штатам: комендантские часы в основном городские |
| ~~7~~ | ~~law/common-law-marriage-states~~ | ✅ 2026-10-02 · хаб Family & Marriage |
| 8 | law/lemon-laws-by-state | Сроки и пробег, после которых машину обязаны выкупить ⚠️ Отложено 2026-10-02: нет проверяемой таблицы: сводные таблицы с ошибками (Alabama, Colorado), нужна сверка 50 статутов |
| 9 | law/brass-knuckles-legality-by-state | Запрещены даже там, где разрешено огнестрельное оружие ⚠️ Отложено 2026-10-02: только SEO-блоги с противоречиями, нет надёжной таблицы |
| 10 | law/nunchucks-legality-by-state | Нью-Йорк запрещал до решения суда 2018 года ⚠️ Отложено 2026-10-02: запрещены только в Massachusetts, 49 строк «Legal» без числовой метрики для карты |
| 11 | law/metal-detecting-laws-by-state | Правила в парках и на пляжах, находки и археология ⚠️ Отложено 2026-10-02: правила парков и пляжей, нет таблицы по штатам и числовой метрики |
| 12 | law/roadkill-salvage-laws-by-state | Орегон в 2019 разрешил забирать сбитых оленей и лосей |
| 13 | law/golf-cart-street-legal-states | Пляжные и пенсионные городки Флориды |
| ~~14~~ | ~~law/bicycle-helmet-laws-by-state~~ | ✅ 2026-10-02 · хаб Driving Laws + cars-and-roads |

**Работа — хаб Jobs & Wages / «Salaries by State» (13)**

| # | slug | Почему интересно |
|---|---|---|
| ~~15~~ | ~~law/overtime-laws-by-state~~ | ✅ Написано 2026-10-02, DOL июль 2026, категориальная карта (числовая вводила бы в заблуждение). Kansas 46 ч — из закона штата, не из DOL |
| ~~16~~ | ~~law/paid-sick-leave-by-state~~ | ✅ Написано 2026-10-02, статус на октябрь 2026, карта по годовому лимиту часов |
| ~~17~~ | ~~law/meal-and-rest-break-laws-by-state~~ | ✅ Написано 2026-10-02, таблицы DOL от 1 янв 2023 |
| ~~18~~ | ~~law/minimum-age-to-work-by-state~~ | ✅ Написано 2026-10-02, DOL Employment/Age Certificate (янв 2024) + изменения штатов до 2026. Карта по возрасту, до которого нужен work permit; минимальный возраст 14 — федеральный |
| ~~19~~ | ~~economy/truck-driver-salary-by-state~~ | ✅ Написано 2026-10-02, OEWS May 2025 + RPP 2024, без «на 1 000 рабочих мест» |
| ~~20~~ | ~~economy/plumber-salary-by-state~~ | ✅ Написано 2026-10-02, OEWS May 2025 + RPP 2024 |
| ~~21~~ | ~~economy/dental-hygienist-salary-by-state~~ | ✅ Написано 2026-10-02, OEWS May 2025 |
| ~~22~~ | ~~economy/pharmacist-salary-by-state~~ | ✅ Написано 2026-10-02, OEWS May 2025 |
| ~~23~~ | ~~economy/nurse-practitioner-salary-by-state~~ | ✅ Написано 2026-10-02, OEWS May 2025 |
| ~~24~~ | ~~economy/software-developer-salary-by-state~~ | ✅ Написано 2026-10-02, OEWS May 2025 + RPP 2024, у Alaska зарплаты не опубликованы, без «на 1 000 рабочих мест» |
| ~~25~~ | ~~economy/hvac-technician-salary-by-state~~ | ✅ Написано 2026-10-02, OEWS May 2025 |
| ~~26~~ | ~~economy/welder-salary-by-state~~ | ✅ Написано 2026-10-02, OEWS May 2025 |
| ~~27~~ | ~~economy/physical-therapist-salary-by-state~~ | ✅ Написано 2026-10-02, OEWS May 2025 |

**Школа и подростки — хаб Schools & Education (5)**

| # | slug | Почему интересно |
|---|---|---|
| 28 | education/compulsory-school-age-by-state | Начало с 5 до 8 лет, окончание с 16 до 18 ⚠️ Отложено 2026-10-02: таблица NCES 2020 устарела (менялись Washington и др.), нужна свежая |
| 29 | education/corporal-punishment-in-schools-by-state | Всё ещё законны в части штатов, решение Верховного суда 1977 |
| 30 | education/school-cellphone-ban-states | Волна законов после Флориды (2023) |
| 31 | education/four-day-school-week-by-state | Популярна в сельских округах Колорадо, Миссури, Оклахомы |
| ~~32~~ | ~~law/minimum-driving-age-by-state~~ | ✅ 2026-10-02 · хаб Driving Laws, Cars & Roads + cars-and-roads |

**Энергия — новый хаб Energy (6)**

| # | slug | Почему интересно |
|---|---|---|
| 33 | infrastructure/oil-production-by-state | Техас (Пермский бассейн), Северная Дакота (Баккен) |
| 34 | infrastructure/natural-gas-production-by-state | Техас и Пенсильвания (сланец Marcellus) |
| 35 | infrastructure/coal-production-by-state | Вайоминг, бассейн Паудер-Ривер |
| 36 | infrastructure/solar-energy-by-state | Калифорния и быстрый рост Техаса |
| 37 | infrastructure/wind-energy-by-state | Техас первый по объёму, Айова — по доле |
| 38 | infrastructure/nuclear-power-plants-by-state | Иллинойс — больше всего реакторов |

**География и история — новый хаб Geography Facts (8)**

| # | slug | Почему интересно |
|---|---|---|
| 39 | geography/lowest-point-by-state | Долина Смерти −282 фута, Новый Орлеан ниже уровня моря |
| 40 | geography/longest-river-by-state | Миссури длиннее Миссисипи |
| 41 | geography/largest-lake-by-state | Большое Солёное озеро, Великие озёра |
| 42 | geography/tallest-waterfall-by-state | Йосемитский водопад |
| 43 | geography/caves-by-state | Мамонтова пещера — самая длинная система в мире |
| 44 | geography/civil-war-battles-by-state | Больше всего сражений было в Вирджинии |
| 45 | geography/national-historic-landmarks-by-state | Лидер — Нью-Йорк |
| 46 | geography/covered-bridges-by-state | Лидер — Пенсильвания |

**Госустройство — хаб Voting & Elections → «Government» (3)**

| # | slug | Почему интересно |
|---|---|---|
| ~~47~~ | ~~government/state-constitution-length-by-state~~ | ✅ 2026-10-02 · хаб Voting & Elections |
| ~~48~~ | ~~government/state-legislature-size-by-state~~ | ✅ 2026-10-02 · хаб Voting & Elections |
| ~~49~~ | ~~government/governor-salary-by-state~~ | ✅ 2026-10-02 · хаб Voting & Elections |

**Природа (1)**

| # | slug | Почему интересно |
|---|---|---|
| 50 | nature/endangered-species-by-state | Гавайи — больше всего видов под угрозой |

### Вторая пачка: ещё 50 (проверено: на сайте нет)

**Законы и право (12)**

| # | slug | Почему интересно |
|---|---|---|
| 51 | law/hitchhiking-laws-by-state | Во многих штатах разрешено, но не на автомагистралях |
| 52 | law/tattoo-age-laws-by-state | С согласием родителей в одних штатах можно раньше 18, в других нельзя никак |
| ~~53~~ | ~~law/tanning-bed-age-laws-by-state~~ | ✅ 2026-10-07 · пятнадцать проверенных штатов, возрастные пороги и родительские/медицинские исключения |
| 54 | law/dog-bite-laws-by-state | Строгая ответственность против правила «одного укуса» |
| 55 | law/breed-specific-legislation-by-state | Часть штатов запрещает городам запрещать породы собак |
| 56 | law/tiny-house-laws-by-state | Где крошечный дом можно сделать постоянным жильём |
| 57 | law/truancy-laws-by-state | Техас до 2015 года вёл прогулы как правонарушение в уголовном суде |
| 58 | law/divorce-waiting-period-by-state | Калифорния требует 6 месяцев ожидания |
| ~~59~~ | ~~law/small-claims-court-limits-by-state~~ | ✅ Написано 2026-10-07 · 50 штатов, официальные судебные источники, изменения Idaho и Maine 2026, хаб Housing & Property |
| 60 | law/speeding-ticket-fines-by-state | В Вирджинии превышение на 20 миль/ч — уже reckless driving |
| 61 | taxes/car-registration-fees-by-state | Плата зависит от веса, возраста или цены машины |
| 62 | taxes/ev-registration-fees-by-state | Доплата за электромобиль вместо налога на бензин |

**Работа и деньги (8)**

| # | slug | Почему интересно |
|---|---|---|
| ~~63~~ | ~~economy/tipped-minimum-wage-by-state~~ | ✅ 2026-10-02 · хаб Jobs & Wages (Salaries by State) |
| 64 | economy/social-security-benefits-by-state | Средняя пенсия по штатам |
| 65 | economy/average-water-bill-by-state | Засушливый Запад против Великих озёр |
| 66 | economy/average-internet-bill-by-state | Сельские штаты платят больше за медленный интернет |
| 67 | education/college-tuition-by-state | Обучение для жителей штата в госвузах (проверить лидера) |
| 68 | economy/average-home-size-by-state | Площадь домов на Юге и в Новой Англии |
| 69 | government/state-debt-by-state | Долг на жителя |
| 70 | government/federal-funding-by-state | Кто получает от Вашингтона больше, чем платит |

**Школа (6)**

| # | slug | Почему интересно |
|---|---|---|
| 71 | education/naep-reading-scores-by-state | «Табель страны», Массачусетс традиционно в лидерах |
| 72 | education/naep-math-scores-by-state | То же по математике |
| 73 | education/universal-school-meals-states | Калифорния и Мэн первыми ввели бесплатные обеды для всех (2022) |
| 74 | education/teacher-shortage-by-state | Незаполненные вакансии учителей |
| 75 | education/universal-pre-k-by-state | Джорджия (1995) и Оклахома (1998) — пионеры |
| 76 | education/school-start-date-by-state | Юг начинает в начале августа, Северо-Восток после Дня труда |

**Здоровье (5)**

| # | slug | Почему интересно |
|---|---|---|
| 77 | health/air-quality-by-state | Лесные пожары и долины с инверсией |
| 78 | health/smoking-rate-by-state | Юта — самый низкий уровень курения |
| 79 | health/water-fluoridation-by-state | Юта (2025) первой запретила фторирование, затем Флорида |
| 80 | health/dentists-per-capita-by-state | Доступ к стоматологам |
| 81 | health/skin-cancer-rate-by-state | Юта лидирует по меланоме: высота и солнце |

**Погода, природа, география (12)**

| # | slug | Почему интересно |
|---|---|---|
| ~~82~~ | ~~geography/record-high-temperature-by-state~~ | ✅ 2026-10-02 · хаб Weather & Disasters |
| 83 | geography/record-low-temperature-by-state | Аляска, −80°F (Проспект-Крик, 1971) |
| 84 | geography/sunniest-states | Аризона и Юма |
| 85 | geography/cloudiest-states | Тихоокеанский Северо-Запад и Аляска |
| 86 | geography/average-elevation-by-state | Колорадо — самая высокая средняя высота, Делавэр — самая низкая |
| 87 | geography/forest-cover-by-state | Мэн — самый лесистый штат |
| 88 | geography/hot-springs-by-state | Айдахо (проверить лидера) |
| 89 | geography/sinkholes-by-state | Карстовые породы Флориды |
| 90 | nature/avalanche-deaths-by-state | Колорадо лидирует |
| 91 | geography/glaciers-by-state | Аляска; тающие ледники Монтаны |
| 92 | geography/state-parks-by-state | Аляска — больше всего площади госпарков |
| 93 | nature/national-wildlife-refuges-by-state | Заповедники для птиц на миграционных путях |

**История и люди (5)**

| # | slug | Почему интересно |
|---|---|---|
| 94 | geography/revolutionary-war-battles-by-state | Больше всего сражений было в Южной Каролине |
| 95 | geography/shipwrecks-by-state | Великие озёра и «Кладбище Атлантики» у Внешних отмелей |
| 96 | demographics/native-american-tribes-by-state | Аляска — 229 федерально признанных племён |
| 97 | demographics/foreign-born-population-by-state | Калифорния — больше четверти жителей |
| 98 | demographics/largest-ancestry-by-state | Немецкое происхождение — самое частое в большинстве штатов |

**Разное (2)**

| # | slug | Почему интересно |
|---|---|---|
| 99 | food/craft-distilleries-by-state | Бум после смягчения законов о дистилляции |
| 100 | government/governor-term-limits-by-state | В Вирджинии губернатор не может служить два срока подряд |

**Хабы для второй пачки:** Driving Laws (+51, 60–62), Family & Marriage (+58), Animals & Pets (+54, 55), Schools & Education (+57, 71–76), Jobs & Wages (+63), Cost of Living (+64–68), Government (+69, 70, 100), Health (+77–81), Weather & Disasters (+82–85, 89, 90), Geography Facts (+86–88, 91), Outdoors (+92, 93), новый хаб **History** (+94, 95 и существующие original-13-colonies, oldest-city, а также civil war, landmarks и covered bridges из первой пачки), Population & People (+96–98).

**Запас:** lyme-disease-cases, meteorite-falls, roller-coasters, museums-per-capita, libraries-per-capita, ghost-towns, tallest-state-capitol-buildings, wolf-population, bird-species-by-state, fourteeners-by-state, islands-by-state, hitchhiking-laws.

## Цель на год (до октября 2027)

**1 200–1 500 → 2 000–3 000 пользователей в день.**
- 2× за 12 мес. = ~6% роста в месяц; 2,5× = ~8%/мес. Базовый сценарий — 2,0–2,5 тыс., 3 тыс. — если зайдёт раздел jobs и появятся ссылки.
- Сравнивать год к году или с тем же периодом прошлого года: летом и в декабре будет провал (школьная аудитория).

Вклад рычагов (грубо, в пользователях/день к концу года):

| Рычаг | Прирост |
|---|---|
| CTR и позиции существующих страниц | +250–450 |
| Ядро: хабы штатов, символы, abbreviations, capitals | +150–400 |
| Нишевые законы (~60 страниц) | +150–300 |
| Salaries by State (~30 профессий) | +150–400 |
| Квизы и инструменты | +100–250 |
| Внешний трафик и ссылки | +50–200 |
| **Итого** | **+850–2 000** |

Темп: ~3–4 новые качественные страницы в неделю (~150–200 за год) + переработка ~50 существующих.

Промежуточные ориентиры (пользователей/день): январь 2027 — 1,5–1,7 тыс.; апрель — 1,8–2,0 тыс.; лето — просадка; октябрь 2027 — 2,0–3,0 тыс.

Риски: core-апдейты Google (особенно для шаблонных страниц), AI Overviews снижают CTR на фактовых запросах, сезонность.

## Срез на старте (сентябрь 2026)

> ⚠️ Файл `usasymbol.com_SearchPerformanceOverview_*.csv` по формату похож на выгрузку **Bing Webmaster Tools**, а не GSC. Уточнить разбивку трафика по источникам в GA4 (Acquisition → Traffic acquisition). Если Bing крупный — подключить IndexNow.

**Что работает** (масштабировать формат):
- Узкие рейтинги «X by state» с понятной цифрой: capitals-by-elevation (409 кликов, CTR 3,3%), nobel-prize (CTR 12%), goat-population, plastic-surgery, police-per-capita, gas-stations, oyster/wool/crawfish.
- Флаги с объектами: flags-with-animals (338 кликов), eagles (CTR 4,5%), people-figures.
- Нишевые законы: позиции 7–10, CTR 1–5% (alcohol-sales, sleeping-in-car, happy-hour, toplessness, lockpick, purple-paint, weird-laws-in-*).
- Фамилии по штатам (Rhode Island CTR 5,6%).
- Compare-пары по метрикам — CTR 2–30% на малых объёмах.

**Что не работает:**
- Хабы штатов `/states/{state}` — поз. 27–48.
- Ядровые списки символов: flags 41 · flowers 24 · birds 24 · trees 18,6 · nicknames 23 · mammals 27.
- Тривия по буквам/длине названий — сотни тысяч показов, CTR < 0,1% (zero-click).
- Массовые YMYL-законы: marijuana 81, abortion 60, marital-rape 54.
- Разделы most-dangerous-cities, counties, tools.

## Принятые решения

- ❌ **Не делаем** страницы «сколько точек сети X» (McDonald's, Target и т.п.) — голая цифра, zero-click. Существующие не трогаем. Исключение — сюжетные темы («Waffle House Index»).
- ❌ **Не делаем** новые страницы тривии по буквам/длине названий.
- ❌ **Не вкладываемся** в массовые YMYL-законы, counties, most-dangerous-cities, random-генераторы.
- ❌ **Не ставим** числа и ответы в title (проверено). Формат — «[Topic] | [Map, States, Facts]», год только «by State 2026» для ежегодных данных.
- ✅ Новый контент — только то, что нельзя ответить одной строкой в выдаче: объяснение, полная таблица + карта, свой составной рейтинг, инструмент/квиз.
- ✅ Новые серии запускаем пачкой 10 страниц → ждём 4–6 недель → смотрим GSC → масштабируем.

---

## Техника (по мере сил)

- [ ] Compare климат: `compare/climate/a-vs-b`, `/average-temperature`, `/summer-temperature`, `/winter-temperature` — один основной URL.
- [ ] Границы: `states-neighboring-states` / `guides/state-borders` / `states-by-border-type` — развести интенты или склеить.
- [ ] GSC → «Страницы»: проверить «Просканировано, не проиндексировано», особенно `/compare/`. Если compare раздут — убрать из sitemap пары без спроса, остальное noindex.
- [ ] Разбить sitemap по разделам: rankings, collections, compare, states, laws, quizzes, jobs.
- [ ] Разметка: `ItemList` (рейтинги), `Dataset` (таблицы), `FAQPage`, `BreadcrumbList`, `dateModified`.
- [ ] `max-image-preview:large` + OG-картинка-карта на каждом рейтинге.
- [ ] Регэксп-фильтры в GSC по разделам для ежемесячного сравнения.
- [ ] Compare-шаблон: title-вопрос («Is Texas Hotter Than Florida?») — сначала проверить, не противоречит ли правилу title без чисел.
- [ ] **Версии данных по годам (добавлено 2026-11-10, решение владельца: реализовать).** Когда обновляем данные рейтинга, старая версия не должна пропадать: нужно уметь вернуться к ней и сравнить новое со старым. Сейчас перезапись YAML теряет прошлое (history только в git, его трудно читать и сравнивать). Что нужно:
  - **Хранение.** Снимок на каждый год/релиз источника рядом с рейтингом, например `Content/rankings/<cat>/<slug>.history/<год-или-релиз>.yml` (или одна секция `history:` в самом файле). В снимке только таблица, `sources`, `methodology`, год и дата. Текст страницы остаётся один (актуальный). Перед каждым обновлением данных — сохранить снимок (вручную по AGENT_RULES или скриптом только с разрешения владельца).
  - **Сравнение.** Новая колонка/блок «Change vs <год>» (абсолютно и в местах), «Biggest risers/fallers» (топ-5 вверх/вниз по месту), у пары штатов — динамика. ranking.md уже требует использовать предыдущий период в тексте (раздел YEAR-OVER-YEAR), сейчас такие колонки делаются вручную и только в части страниц (college tuition, wage growth).
  - **Интерфейс.** Переключатель года на странице рейтинга (select «Data year»), таблица и карта перерисовываются; архивные версии открываются по `?year=2025` (или `/rankings/<cat>/<slug>/2025`). Canonical всегда на актуальную страницу без параметра, архив с `noindex, follow`, в sitemap только актуальная (как с `?cmpscreen`).
  - **Данные для сверки.** Страница `/compare` и «X also stands out in» берут только актуальный снимок. Динамика по штатам (`/states/<state>`: «в 2024 было N-е место, в 2026 стало M-е») — второй этап.
  - **Приоритет страниц с историей:** те, что обновляются каждый год и на которые ведут внешние ссылки (fortune-500-companies-by-state, big-mac-index, dunkin-donuts, most-popular-fast-food, minimum-wage, cost of living), потом зарплаты BLS OEWS, потом сети (StoreLocationData).
  - **Миграция.** Для уже написанных страниц стартового снимка может не быть — не выдумывать прошлое. Включать историю только с первого обновления после выкладки функции; для страниц с готовыми колонками «prior» (college tuition, wage growth) создать снимок из них.
  - **Первый шаг:** выбрать формат хранения и показать макет на 1–2 страницах (например, fortune-500 и minimum-wage), проверить влияние на размер YAML и скорость загрузки (RankingDirectoryService читает все файлы при старте), ad-layout contract (один `.article-content`, без sticky). Связано с календарём обновлений («Свежесть и сезонность»).

## Ядро сайта: хабы штатов и символы

- [ ] **Хаб штата** `/states/{state}`: символы карточками, быстрые факты, соседи (ссылка на /borders), блок «Where [State] ranks» (топ‑5 / последние 5 из всех рейтингов), compare с соседями, фамилии, законы, цвета, зарплаты.
- [ ] **Списки символов** (flags, flowers, birds, trees, nicknames, mammals, mottos): таблица 50 штатов (символ, год, научное название, фото), FAQ, факты («7 штатов с Northern Cardinal»).
- [ ] **guides/state-abbreviations** — переписать: полная таблица (USPS + традиционные), printable, путаемые пары (MS/MO/MI/MA/ME…), квиз внизу. Отдельная страница «Confusing state abbreviations» (запрос «is ms mississippi»).
- [ ] **states-capital-cities** — таблица, printable, карта, квиз.
- [ ] Хабы категорий `/rankings`, `/rankings/law`, `/rankings/economy`, `/rankings/sports` — витрины с описанием и топ-страницами.
- [ ] Перелинковка: имя штата в рейтинге → хаб штата; хлебные крошки.

## Законы — то, чего нет в списках выше

- [ ] Sunday hunting / blue laws
- [ ] burial on private property
- [ ] swords, slingshots
- [ ] seat belt laws — переписать (поз. 61)

## Salaries by State — раздел jobs

**Источник:** BLS OEWS May 2025 + BEA Regional Price Parities. Не смешивать с Indeed/ZipRecruiter. ⚠️ Перед запуском проверить на bls.gov дату релиза.

**URL:** хаб уже есть — `/rankings/tag/jobs-wages` (H1 «Salaries by State»). Новые страницы — `/rankings/economy/{profession}-salary-by-state`. `teacher-salary-by-state` и `electrician-salary-by-state` — оставить URL, переделать по шаблону.

**Шаблон страницы:**
- [ ] Hero из данных: средняя по США, лидер/аутсайдер, разрыв в %, лидер после RPP
- [ ] Карта средней зарплаты
- [ ] Таблица: mean, median, hourly, employment (лишнее — в секции)
- [ ] Highest / lowest paying states
- [ ] **Salary adjusted for cost of living** (BEA RPP)
- [ ] **Licensing by state** — главное отличие от конкурентов
- [ ] Скрытые значения BLS (`**`, `#`) → «Data not available», не 0

**Техника:**
- [ ] Импортёр: OEWS xlsx + BEA RPP → фильтр по SOC → JSON
- [ ] Ежегодное обновление одним запуском (весна, после релиза OEWS)

**Пачка 1** — профессии из списка «Работа» (№19–27) + Registered Nurses, Police (переделать существующие). Пачка 2 (если пачка 1 держит топ‑10): LPN, nursing assistants, medical assistants, physician assistants, firefighters (существует), correctional officers, information security analysts, accountants. Пачка 3: paralegal, sonographer, radiologic technologist, respiratory therapist, carpenter, power-line installer, diesel mechanic, machinist, veterinarian, data scientist.

**Не делаем:** real estate agent (самозанятые), commercial driver (дубль truck driver), data analyst (нет SOC), solar installer / wind turbine tech / pilot / flight attendant (много скрытых значений), social worker одной страницей.

## Свои составные рейтинги и коллекции

- [ ] Best states for teachers (зарплата + RPP + class size)
- [ ] Best states for nurses (зарплата + RPP + Compact)
- [ ] Most expensive states to own a car (vehicle tax + страховка + бензин + inspections)
- [ ] Флаги: horses, trees, ships, mottos
- [ ] Переписать hottest-states (поз. 21,7)

## Квизы и инструменты

- [ ] State shapes quiz, blank map quiz («50 states no names»), state birds quiz, nicknames quiz, neighbors quiz — сначала проверить, каких нет среди 11 существующих
- [ ] Калькулятор «How many X fit in Y» (любая пара штатов) — развитие rhode-islands-per-state
- [ ] State Name Finder (буква/длина) — один инструмент вместо новых страниц тривии

## Внешний трафик и ссылки

- [ ] Карта-картинка для каждого рейтинга (OG + пост)
- [ ] Reddit: r/MapPorn, r/dataisbeautiful
- [ ] Pinterest: карты, флаги, printable-списки
- [ ] Рассылка местным СМИ штатов топ‑3 / последних 3 по каждому новому рейтингу
- [ ] Кнопка «Embed this map» с атрибуцией

## Свежесть и сезонность

- [ ] **Январь 2027:** 2026 → 2027 в заголовках, обновить данные и `dateModified`
- [ ] Весна 2027: обновить jobs из нового релиза OEWS
- Сезонный календарь (публиковать/обновлять за 4–6 недель): сентябрь–октябрь — снег, first snow, snow belt · январь–март — налоги · май — ураганы · июнь — state fairs

## Журнал

| Дата | Что сделано | Проверить |
|---|---|---|
| 2026-12-15 | В очередь добавлен пункт 0e: после чистки символов пройтись по старым рейтингам (~900 yaml без даты или с датой до октября): таблицы, H2, числа в тексте, title, карта, фото. Чистка штатов: полностью готовы VA, WA, AZ, KS, WV, OH, MN; в работе AK, HI, NE, NM, SD, ID | Бриф для рейтингов перед стартом |
| 2026-12-14 | Четвёртая партия, 10 рейтингов (отчёт content-pipeline/reports/rankings-written-2026-12-14d.md): lowest-city (Census + USGS), oldest-power-plant, largest-hydroelectric-plant, battery-storage (EIA-860 2024), high-hazard-dams (USACE NID), tobacco-tax-revenue, alcohol-tax-revenue, corporate-income-tax-revenue, state-liquor-store-revenue (Census ASFIN 2023), do-not-call-registrations (FTC DNC FY2025). Фото в wwwroot/images/rankings/december-14d, залиты в Bunny | Через 4 недели показы; налоговые страницы сравнить с severance |
| 2026-12-15 | Шестая партия, 20 рейтингов агентами (отчёт content-pipeline/reports/rankings-written-2026-12-15b.md): законы pepper-spray, taser-stun-gun, brass-knuckles, body-armor, hitchhiking, kratom, suppressor, cottage-food; GNIS lakes, islands, waterfalls, mountains; NID dams, oldest-dam; Census fastest-shrinking-county; ASFIN higher-education-spending, parks-and-recreation-spending, sales-tax-revenue, income-tax-revenue; cybercrime-by-state обновлён на IC3 2025 (старая версия в ranking-history/crime/cybercrime-by-state/2026-08-13.yml). Генератор tmp/rankings-dec15b (build.py + page_<slug>.py), бриф агентов BRIEF.md, проверка CHECK-BRIEF.md | Законы с датами: NY pepper spray A1838 (на подписи у губернатора), NY body armor Heeter v. James (2-й округ), NYC stun gun cert (конференция 8.01.2027), Колорадо cottage food с 1.01.2027, Кентукки kratom с 1.07.2027; states-with-no-natural-lakes: Trout Pond в WV |
| 2026-12-15 | Пятая партия, 10 рейтингов (отчёт content-pipeline/reports/rankings-written-2026-12-15.md): prison-spending, highway-spending, public-welfare-spending, state-debt-interest, estate-tax-revenue, real-estate-transfer-tax-revenue (Census ASFIN 2023), birth-rate, death-rate (Census V2025), largest-coal-power-plant, largest-natural-gas-power-plant (EIA-860 2024). Отклонены: sports-betting revenue, state police spending, parks spending, vehicle license revenue (разная классификация по штатам). Фото в wwwroot/images/rankings/december-15, залиты в Bunny | Через 4 недели показы; проверить, берут ли birth-rate и death-rate широкий спрос |
| 2026-12-14 | Третья партия, 10 рейтингов (отчёт content-pipeline/reports/rankings-written-2026-12-14c.md): korean-war-deaths (NARA), least-densely-populated-county (Census V2025 + Gazetteer), highest-city (Census V2025 + USGS GNIS/3DEP), tallest-dam (USACE NID), robocall-complaints (FTC DNC FY2025), severance-tax-revenue (Census ASFIN 2023), largest-school-district (Census F-33), largest-power-plant, largest-solar-farm, largest-wind-farm (EIA-860 2024). Фото Unsplash в wwwroot/images/rankings/december-14c, залиты в Bunny | Через 4 недели показы; robocalls: Иллинойс и Невада почти вровень, при новых данных проверить лидера |
| 2026-12-14 | Ещё 10 рейтингов (отчёт content-pipeline/reports/rankings-written-2026-12-14b.md): fastest-shrinking-city, fastest-growing-county, most-densely-populated-county (Census V2025 + Gazetteer), state-debt-per-capita, state-tax-revenue-per-capita (Census ASFIN 2023), crypto-scam-losses (FBI IC3 2025), vietnam-war-deaths (NARA), unesco-world-heritage-sites, world-series-wins, stanley-cup-wins. Фото Unsplash в wwwroot/images/rankings/december-14b, december-14 и 14b залиты в Bunny | Через 4 недели показы новых страниц |
| 2026-12-14 | 10 новых рейтингов по prompts/ranking.md (отчёт content-pipeline/reports/rankings-written-2026-12-14.md): second-largest-city, smallest-town, fastest-growing-city, most/least-populous-county (Census V2025), record-rainfall, record-snowfall (NOAA SCEC), how-long-each-state-was-a-territory, nwsl-teams, presidents-buried. Hero + 2 фото Unsplash под H2 (wwwroot/images/rankings/december-14). Фикс культуры дат в _Table.cshtml | december-14 залит в Bunny (55 файлов); через 4 недели показы новых гео-страниц |
| 2026-12-12 | Редизайн шаблона страницы флага (все 50 штатов + DC, макет docs/design/flag-page-redesign-mockup-2026-12.png): вкладки вместо левого TOC, «Design and colors» = символы + цвета с HEX/copy, простая линия версий, факты сеткой, FAQ-аккордеон. Убраны «build the flag», тёмные плашки, inline «More symbols», квиз, карусель версий, «You might also like». Добавлено скачивание: SVG, PNG 600/1200/2400/3600, раскраска (scripts/generate-flag-downloads.mjs → wwwroot/images/flags/downloads/{slug}-state-flag*). Новое поле yaml `similar_flags`: заполнено у 34 штатов (только правдивые сходства; у Ohio, Colorado, Maryland и др. блока нет), картинки чужих флагов в wwwroot/images/flags/similar/. Картинки залиты в Bunny | В Journey отключить категории Gambling и Dating; через 4–6 недель сравнить показы флагов в Google Images |
| 2026-12-12 | Редизайн сравнений по макетам docs/design/compare-{pair,hub}-redesign-mockup-2026-12.png. Пара: одна полоска счёта вместо двух карточек, пикер с кнопкой Compare, «Which is better for you?», убрана дублирующая таблица «Where each state leads», калькулятор зарплаты свёрнут в карточку под таблицей (ссылка ?salary= открывает его), «More comparisons» (A vs …, B vs …). Хаб: убран блок «California vs Texas at a glance», заголовок по центру, категории компактной сеткой. Страницы «пара + метрика» НЕ трогали: по выгрузке GSC они дают 140 кликов / 26k показов на 441 URL против 20 кликов у 96 страниц пар — noindex срезал бы основной трафик сравнений | Решить судьбу метрик-страниц (оставить / noindex только тех, у кого 0 показов) и привести их палитру к общей |
| 2026-12-12 | Разбор новой выгрузки GSC «Страницы»: раздел 0c (что залетело и от чего отталкиваться, список новых страниц: 11 законов, 8 госстатистик, 5 категорий символов). /symbols: 42 большие карточки заменены на 4 группы компактных плиток. Приложение USA Symbols (iOS): Smart App Banner, карточка в футере, FAQ на /quiz, тихая строка в результате квиза (только iOS, только символьные квизы, раз в 14 дней). ads.txt: 301 на Journey | Через 4 недели сравнить кластеры из 0c; проверить /symbols на мобайле; после деплоя открыть https://usasymbol.com/ads.txt (должен быть 301 на adstxt.journeymv.com) |
| 2026-12-12 | Редизайн по макетам: главная (карта по рейтингам), /states (карточки/таблица, фильтры), /symbols (группы фото-карточек, поиск, сортировка), шаблон страницы штата (таблица символов с группами, сайдбар-локатор, Compare-карточка, пейджер). Сохранён ad layout contract | После деплоя проверить в Journey, что объявления встают в .article-content и сайдбар; через 4 недели сравнить CTR страниц штатов |
| 2026-12-12 | Шаблон рейтинга по макету (все ~800 рейтингов): таблица поднята под виджет штата, hero с 4 цифрами и строкой источника, строка United States в таблице, убраны реакции/квиз/левое меню. Проверено 120 случайных рейтингов (все 200) | Через 2–4 недели сравнить в GSC CTR и среднее время на /rankings/*; проверить мобильную таблицу на телефоне |
| 2026-11-10 | Третья партия: 17 новых рейтингов параллельно по ranking.md с фото Pixabay (9 сетей, автомойки, число машин, 65+, мужчины и женщины, молодые специалисты, рост зарплат, стрип-клубы, законы о проституции). Часть агентов упала на лимите расходов и была возобновлена через SendMessage без потери данных. YAML парсится, картинки на месте | Сверить шаткое (см. 4b), убрать ссылку на tuscl.net, заменить hero у gender-ratio, добавить в хабы и теги RankingTopicTags, поправить `related` у subway/jersey-mikes |
| 2026-11-10 | Вторая десятка новых рейтингов параллельно по ranking.md с фото Pixabay: alzheimers-by-state (Alzheimer's Association, 2020), std-rates-by-state (CDC 2023), stem-degrees-by-state (NCES 2021-22), mineral-production-by-state (USGS MCS 2026), er-wait-times-by-state (CMS), food-deserts-by-state (USDA ERS, агрегат по районам), rural-hospital-closures-by-state (Sheps, 37 штатов), growing-season-by-state (NOAA normals, среднее по станциям), financial-literacy-requirement-states (NGPF), electric-bike-laws-by-state (вторичные гиды). Первую десятку дополнили Alaska (колледжи), Kentucky (женщины-владельцы), Mississippi и Tennessee (рыбалка) приблизительными значениями с пометкой. YAML парсится, картинки на месте, длинных тире нет | Сверить шаткое (см. пункт 4b), добавить обе партии в хабы и теги, после деплоя открыть 3–4 страницы и посмотреть фото (все Pixabay 1280 px растянуты до 1600×900) |
| 2026-11-09 | Десять новых рейтингов параллельно (по 3–4 агента) строго по ranking.md с фото Pixabay (hero + 2 в тексте): average-rainfall (NOAA), tourism-spending (BEA, доля NAICS 72), small-businesses (SBA 2022), health-insurance-premiums (KFF 2025), women-owned-businesses (Census ABS 2023, 49 штатов), medical-debt (Urban Institute 2023), community-college-tuition (College Board 2026-27, 49 штатов), hunting-license-cost (50), fishing-license-cost (48), bird-species (eBird). YAML и картинки проверены, длинных тире и «;» нет. Идеи из внешних ссылок — раздел 4b | Сверить шаткие цены лицензий, слаг tourism, факты «из головы»; добавить в хабы и теги; после деплоя открыть 3–4 страницы и посмотреть фото |
| 2026-11-07 | Редакторский проход по H2 страниц символов штатов (6817 H2): ключи, короткие заголовки, без двоеточий/тире/кавычек; шаблонные секции переименованы; 12 тонких страниц цветов дополнены; пустышки со ссылками на рейтинг убраны; дубли текста про пчёл переписаны | Собрать сайт и открыть 3–5 страниц (птица, цвет, mammal, рыба); тонкие секции (~455) расширить отдельно |
| 2026-11-04 | План политических страниц переработан под долгосрочную актуальность: одноразовая midterm-results отменена; страницы 2026 завершаются как архивы, red/blue, trifectas, term limits, turnout и state control поддерживаются как evergreen; добавлены идеи senate classes и governor election cycle | Не гнаться за кратким election-day трафиком; ежегодный аудит 15 января, отдельные проверки сертификации и стабильной VEP turnout |
| 2026-10-31 | Разбор GSC за 29.07–28.10: добавлен раздел 0 в очередь (выводы, базовая таблица значений для сравнения через 1/2/3 месяца, контрольные даты, регэксп-фильтры, приоритеты новых рейтингов с примерами ненаписанных). Страницы не менялись | Выгрузки 28.11.2026, 28.12.2026, 28.01.2027; тест borders с датами 02.10 → середина ноября |
| 2026-10-10 | Пакет к midterms 2026: 22 новые политические страницы. Механика выборов (voter-id, early-voting, mail-in, same-day registration, automatic registration, felon voting, ranked-choice, closed/open primaries, redistricting, ballot initiative, recall, election-day holiday), власть и партии (trifectas, Senate 2026, governors 2026, bellwether, congressional districts и 2030, women in legislatures, midterm turnout), темы дебатов (Medicaid expansion, E-Verify, campaign contribution limits). Обновлены red-and-blue-states, voter-turnout, electoral-votes, хабы voting-elections, health-healthcare, jobs-wages. Фото из Wikimedia: часть под CC BY / CC BY-SA без подписей на сайте | Данные собраны без NCSL и Ballotpedia (403), сверить шаткое по первичным источникам: voter-id (NE, MO, NH, IA, OK, ME), early-voting даты, primaries (OH, TN, MD, CT, ID, IA, KS), redistricting (MD, OR, IA, ME, VT, NY, RI, UT) и карты 2025-26, recall, election-day holiday, трифекты на октябрь, 2030 (MN, RI), CAWP. Подписи авторов CC BY-фото |
| 2026-10-08 | Завершены выбранные 10 страниц по ranking.md: hairdresser, massage-therapist, librarian, substitute-teacher, school-bus-driver; human-composting, minimum-age-for-state-legislators, marijuana-home-grow, menthol-cigarette-bans, assault-weapons-ban-states. Зарплаты OEWS May 2025 сверены вручную, пропуски сохранены, юридические даты и судебные статусы вынесены в таблицы. Обновлены шесть соответствующих хабов и BACKLOG №140, 143, 145, 622, 647, 649, 935. Все 37 готовых новых страниц рабочего дерева и шесть хабов вернули HTTP 200. Полный список с файлами и URL сохранён в Content/content-pipeline/reports/rankings-written-2026-10-08.md. Контент редактировался вручную | Проверить отображение после публикации, обновлять судебные статусы и будущие даты |
| 2026-10-08 | Дописана следующая параллельная десятка по ranking.md. Профессии BACKLOG №134, 135, 312–314: hairdresser, massage-therapist, dental-assistant, pharmacy-technician, surgical-technologist. В каждой 50 строк, OEWS May 2025, пропуски Virginia, Vermont и Kansas сохранены. Законы: human-composting (14 принятых разрешений, California с 2027), plastic-bag-bans (11 общештатных законов, местные правила Hawaii исключены), right-to-repair (9 общих законов об электронике, Kansas с 2027), salary-history-ban (18 штатов, Virginia 2026), child-support-age (50 обычных возрастов с учебными и другими исключениями). Карты, таблицы, FAQ, первичные источники и ручная сверка. Обновлены Jobs & Wages, Family & Marriage, Housing & Property и BACKLOG. Полный список последних двух партий сохранён в artifacts/rankings-written-2026-10-08.md | Проверить опубликованные страницы после деплоя, обновить будущие юридические даты в 2027 |
| 2026-10-07 | Вторая параллельная пачка из 10 новых страниц по ranking.md. Профессии BACKLOG №129–133: crane-operator, heavy-equipment-operator, construction-laborer, childcare-worker, chef. По 50 штатов, официальные четыре показателя OEWS May 2025, пропуски занятости сохранены. Законы: governor-age (50 штатов, 49 числовых порогов), homebrewing (50 статусов, десять проверенных лимитов), public-records (20 сроков в рабочих днях), voting-leave (15 штатов, двенадцать фиксированных оплачиваемых лимитов), tanning-age (15 проверенных штатов). Карты, таблицы, FAQ и объяснения крайних мест, ссылки и официальные источники. Обновлены пять хабов. Контент и числовая сверка выполнены вручную | Расширить явно ограниченные юридические таблицы после сверки остальных статутов, проверить отображение после публикации |
| 2026-10-07 | Параллельно написаны 10 новых страниц по ranking.md. Профессии из BACKLOG №124–128: carpenter, lineman, diesel-mechanic, auto-mechanic, machinist. В каждой 50 штатов и официальные mean annual, median annual, mean hourly, employment из BLS OEWS May 2025. Законы: small-claims-court-limits (50 штатов), legislative-term-limits (16), gun-purchase-waiting-period (10), bottle-deposit-states (10), covenant-marriage-states (3). Числовые карты, объяснения крайних значений, FAQ, источники и денежные форматы. Данные и актуальные юридические исключения сверены, YAML проверен загрузкой локальных страниц. Обновлены шесть хабов, PLAN №59 и BACKLOG №124–128, 585, 605, 620, 638. Контент редактировался вручную | Проверить отображение после публикации и GSC через 4–6 недель |
| 2026-10-03 | Написаны 10 страниц по ranking.md: Arby's, Five Guys, Panda Express, Panera Bread, Sam's Club, IKEA, Best Buy, Whole Foods, U.S. Bank, PNC Bank. Таблицы, числовые карты, отдельные объяснения лидеров, 5–6 FAQ и внутренние ссылки. Добавлены в Restaurants & Fast Food и Store Locations, BACKLOG #413, 417–419, 475, 484, 486, 506, 538–539 закрыты. Данные официальных каталогов и FDIC, без вымышленных нулей. Panera — fiscal 2025 по транскрипции FDD, IKEA разделена по форматам, Best Buy включает Pacific Sales, Whole Foods — найденные страницы и подтверждённые открытия, Sam's Club — state facts с более ранними датами отчётности | Panera: сверить оригинал FDD при доступности. Whole Foods: дополнить неиндексированные магазины. Sam's Club: обновить даты state facts. Картинки и GSC через 4–6 недель |
| 2026-10-03 | Написаны 10 новых зарплатных страниц: dentist, psychologist, social-worker, correctional-officer, lawyer, paralegal, accountant, financial-analyst, cybersecurity-analyst, web-developer. В каждой 50 штатов, 4 раздела с таблицами, 7 FAQ и зелёная карта. Данные OEWS May 2025 и BEA RPP 2024, пропуски не заполнены вымышленными числами. Уточнены границы профессий, зарплаты сотрудников отделены от self-employment. Проверены цифры, ранги, SEO, YAML, денежные форматы и ссылки. Обновлены BACKLOG и jobs-wages | Проверить отображение после публикации |
| 2026-10-02 | Написаны 10 новых зарплатных страниц из BACKLOG №102–111: licensed-practical-nurse, nursing-assistant, medical-assistant, physician-assistant, radiologic-technologist, respiratory-therapist, occupational-therapist, speech-language-pathologist, veterinarian, veterinary-technician. В каждой 50 штатов, 4 раздела, 7 FAQ и зелёная числовая карта. OEWS May 2025 и BEA RPP 2024, поправка на цены и таблицы занятости. У veterinarian зарплаты Alaska и Delaware не опубликованы, employment сохранён. Добавлены в jobs-wages, YAML и числовые данные проверены | Проверить отображение после публикации |
| 2026-10-02 | Аудит по GSC, составлен план | — |
| 2026-10-02 | Склеены 5 дублей (301): bigfoot, state-fair-attendance, college-graduation-rates, flags-ranked-by-stars, newest-state-flags. Sitemap compare +10 метрик. 40 синих карт → teal, 17 длинных description сокращены | — |
| 2026-10-02 | Теги хабов: без тега было 137 рейтингов, осталось 4. Агро разбито на 6 групп. Всего 28 хабов с текстом (Salaries by State, 6 агро, Geography Facts, Weather, Health, Cost of Living, Cars & Roads, Outdoors, Sports, Pop Culture, Regions, Population) | индексация /rankings/tag/* |
| 2026-10-02 | Переписаны average-height, grammy-winners-by-state (номинации, grammy.com после 2026), states-with-stars-on-the-flag (Oregon 33) | CTR через 4–6 недель |
| 2026-10-02 | Исправлены факты: Bigfoot (Hawaii 0), Delaware borders (3 соседа, удалён мусорный текст), south-states (2-й по площади — Oklahoma), флаг Delaware, даты Texas на one-star flags | — |
| 2026-10-02 | Тест description на 10 borders-страницах | CTR в середине ноября |
| 2026-10-02 | +12 хабов (всего 40: Animals, Food, Business, Energy, Famous People, Religion, Gambling, Weird Laws, Military, Voting, Stores, Restaurants); Store Locations больше не тянет рестораны. Grammy расширен до 35 штатов | индексация /rankings/tag/* |
| 2026-10-02 | Новые законы по ranking.md: right-on-red, open-container, lane-splitting, pets-in-hot-cars, common-law-marriage (move-over отложен). Хабы driving-laws, alcohol, family-marriage, теги RankingTopicTags. Карты категориальные, depth standard — при следующей правке привести к строгому промпту (числовая карта, deep) | индексация, GSC через 4–6 недель |
| 2026-10-02 | Ещё 5 страниц строго по ranking.md (deep, числовая карта): bicycle-helmet-laws, minimum-driving-age, tipped-minimum-wage, state-legislature-size, record-high-temperature. Хабы driving-laws, jobs-wages, weather-disasters, voting-elections. Отложены #6, 8–11, 28, 47, 49 (нет проверяемых данных). economy/minimum-wage-by-state обновлена (см. ниже) | GSC через 4–6 недель |
| 2026-10-02 | Написаны governor-salary-by-state (данные 2025, IN и VT сверены с источниками штатов) и state-constitution-length-by-state (Book of the States через Wikipedia; у CT и IL длина пустая — одинаковые 16 401). Переписана economy/minimum-wage-by-state на данные Минтруда (июль 2026 + Florida $15), синхронизированы compare/stats/economy.yaml (20 штатов). Hero и карта-картинка у minimum-wage убраны (показывали 2025) | новые hero/карта для minimum-wage |
| 2026-10-02 | Переписан largest-airport-by-state на данных FAA CY2025 (было смешение посадок и пассажиропотока); новая коллекция collections/travel/largest-us-airlines (категория travel). 11 dofollow-ссылок на goairports.org (6 + 5). Промпты: collection.md выровнен с ranking.md, в оба добавлены partner_links | CTR и переходы на goairports через 4–6 недель |
| 2026-10-02 | Переписаны по ranking.md 10 топ-страниц: states-neighboring-states, states-with-no-snow, mcdonalds-by-state, vehicle-property-tax-by-state, drinking-age-by-state, wild-west-states, teacher-salary-by-state (зарплаты → числа + C0, без OEWS-полей), rhode-islands-per-state, cigarette-prices-by-state, state-fairs-by-state (14 ярмарок с точными цифрами 2025). Под вопросом данные: снегопад (Alaska < Vermont), vehicle tax (IN, AZ, NV, MI, OK, WA, OH), соседи NY/RI по воде, McDonald's — смесь 2021/2026 | CTR через 4–6 недель |
| 2026-10-02 | Параллельно переписаны следующие 10 страниц очереди, №11–20, по ranking.md. Добавлены объяснения, поисковые H2, FAQ и inline-ссылки, устранены цифры вне таблиц. Пользователь разрешил категориальные карты alcohol-sales-laws, fireworks-laws и radar-detector-legality. У smartest-states три метрики разделены, причинность IQ не установлена. Основные числовые ряды сохранены, юридические исключения не проходили полный аудит всех штатов | CTR через 4–6 недель |
| 2026-10-02 | Новые страницы по ranking.md (deep): законы overtime-laws, paid-sick-leave, meal-and-rest-break-laws, minimum-age-to-work; зарплаты truck-driver, plumber, software-developer (OEWS May 2025 + BEA RPP 2024). Добавлены в хаб jobs-wages (order) и теги Jobs & Wages. Без картинок. Нет колонки «на 1 000 рабочих мест» у truck/software (лимит API BLS) | картинки, Kansas в overtime, Virginia/WV/LA в sick-leave и work permits, GSC через 4–6 недель |
| 2026-11-07 | Ranking-страницы: новый блок Key takeaways строится из таблицы (RankingTakeawaysBuilder), топ/боттом-10 с местами и единицами, Compare-строка, индекс штат→места (StateRankIndexService) и блок «X also stands out in». Distribution скрыт. **Идеи на потом (изучить):** страницы «в чём штат лучший/худший» (сейчас хватает /compare), report card с оценками, OG-картинки рейтингов, корреляции между рейтингами, `higher_is_better` вручную по категориям (crime/taxes/болезни = false; зарплаты/образование = true). |
