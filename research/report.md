[English](../en/report.md) · **Русский**

# Claude Desktop и Datadog RUM — этап 3

Дата: 16.12.2026.
Проект: Claude Desktop — Datadog RUM Privacy Research.
Инициатор и руководитель: krionix. Технический анализ выполнен с помощью DeepSeek Harness.

## 0. Роль этапа и границы

Этап 3 не повторяет аудит и не переписывает отчёты этапов 1–2. Он закрывает оставшиеся технические вопросы и формирует проверяемую доказательную базу для независимой публикации.

Условия: работа только локально и в режиме чтения; Claude Desktop не запускался; авторизация не выполнялась; сетевые запросы не делались; приложение, профиль, сетевые настройки и предыдущие отчёты не изменялись; значения паролей, токенов, cookie, account/install/org ID и содержание переписок не извлекались. Анализировались установленный пакет `Claude_19.9903.1.0_x64__pzs8sxrjxfjjc` (19.9903.1.0), его локальная веб-часть `ion-dist.asar` и доступные удалённые веб-модули из локального HTTP-кэша (10–15.12.2026).

Основной предел сохраняется: нет перехвата Datadog payloads, pcap или журнала реальной сессии. Все выводы о передаче — это выводы о реализованном пути и условиях, а не о конкретном историческом сетевом событии.

## 1. Наиболее значимые новые результаты

### 1.1. Каталог событий

Подтверждены **161 уникальное строковое имя** и **185 литеральных вызовов** по тексту `az`. Дополнительно:

- найдено **18 уникальных нелитеральных вызовов** `az(...)`, то есть события с динамически формируемыми именами, не входящие в 161;
- вне обёртки `az` найдено **162 статических имени** в вызовах других обработчиков (всего 171 уникальное имя, 9 пересекаются с `az`); их путь в Datadog RUM не установлен;
- в доступной выборке удалённых модулей встретилось **40 из 161** имени `az`; **8** удалённых имён отсутствуют в локальном наборе. Это неполная выборка из 30 файлов, поэтому отсутствие имени не доказывает его удаление.

**Уточнение от 17.12.2026.** В исходном наборе 161 имя. У 160 имён нашлись совпадения при проверке импортов. Один вызов с тем же коротким именем относится к `reportSpan`. См. [методику и расширенный подсчёт](method.md).

Подробно: [events_catalog.md](<events_catalog.md>), [events_catalog.csv](<events_catalog.csv>).

### 1.2. Пользовательский контекст после фильтрации

Установлено, что RUM-контекст пользователя задаётся через `setUser`:

```text
id: hasOwnBackend() ? install_id : account.uuid
organization_id: activeOrganization?.uuid
plan: activeOrganization?.rate_limit_tier
org_type: тип организации
```

При отсутствии account вызывается `clearUser()`. В проверенном `beforeSend` **удаления `usr` не обнаружено**. SDK хранит пользовательский контекст как отдельное поле `usr` и сохраняет произвольные ключи переданного объекта. Следовательно, account/install ID, organization_id, plan и org_type могут присутствовать в итоговом событии.

Одновременно выявлены явные ID-атрибуты отдельных событий: `conversation_uuid`, `file_uuid`, `message_id`. Для `conversation_uuid`/`session_id` фильтр не удаляет валидный UUID безусловно; дополнительный фильтр зависит от `telemetry.session_ids_reportable`. Для ключей `file_uuid` и `message_id` отдельной ветки удаления не найдено. Это остаточный риск, а не доказательство фактической отправки.

**Существенная неопределённость:** выбор `account.uuid`/`install_id` зависит от `hasOwnBackend()`. Локальный appHost задаёт `hasOwnBackend:()=>!0`; в удалённой сборке используется `K.D()`, значение которого из доступного кода не раскрыто. Поэтому нельзя утверждать, что обычный потребительский Desktop передаёт именно `account.uuid`. Подробно: [account_linking.md](<account_linking.md>).

### 1.3. Согласие: удалённая сборка строже локальной

В удалённой сборке `qS()` при отсутствии cookie и отсутствии head-метаданных возвращает `false` (fail-closed). Локальная `D0o()` в той же ситуации возвращает `true`. Это различие сборок, а не косметическое: оно меняет поведение при отсутствии/нечитаемости geo-данных.

Условие

```text
e !== null && e.entryCache === "max-age" && e.ipCountry === null
```

подтверждено как блокирующее автоматическое разрешение. Оно используется и в `qS()` (удалённая), и в `D0o()` (локальная). Его назначение: не считать согласие разрешённым, если страница пришла из max-age-кэша без сведений о стране. Это обоснованная техническая гипотеза fail-closed; в коде эффект установлен.

Удалённый init дополнительно имеет guard

```text
s0 = state === "unreadable" || held || _E() || h_() || h$() || eA() !== undefined
final = qS() && !s0
```

Следовательно, даже `qS()===true` не гарантирует `granted`. Семантика `_E()`, `h$()`, `eA()`, `bY()` и `held` полностью не раскрыта; установлено их блокирующее действие. `h_` проверяет путь `${Xc}/panel/`, но `Xc` в доступной выдержке не определён.

`shellRum` — отдельная ветка: при её наличии принудительно ставится `trackingConsent:"not-granted"` и может оборачиваться `beforeSend`. Активность ветки в обычном запуске не подтверждена.

Подробно: [consent_decision_matrix.md](<consent_decision_matrix.md>).

### 1.4. «Essential telemetry» — классификация сети/настройки, а не отказ от согласия

`datadog-rum` и `crash-reports` имеют `toggleKey:"disableEssentialTelemetry"` и label «Essential telemetry». `anthropic-telemetry` имеет `toggleKey:"disableNonessentialTelemetry"` и label «Nonessential telemetry». `telemetryOff()` RUM читает именно `disableEssentialTelemetry`. `disableNonessentialTelemetry` непосредственно RUM не отключает.

В управляемой схеме `app.asar` оба поля описаны для scope `3p`, с default=false, fail-closed=true и `sourceShownInSettings=true`. В проверенных файлах не найдено отдельного пользовательского переключателя Essential telemetry для обычного 1p-клиента. У пользователя остаётся общий механизм analytics consent и GPC; именно они через `qS()/D0o()` задают `trackingConsent` RUM. Поэтому классификация «essential» не означает, что RUM игнорирует отказ analytics.

Подробно: [essential_telemetry.md](<essential_telemetry.md>).

### 1.5. События до согласия и эффект отбора

Обёртка RUM содержит очередь вызовов до установки адаптера (до 500 записей). SDK инициализирует RUM-клиент только после `trackingConsent:"granted"` через `onGrantedOnce`. До этого события, включая `app.consent_desktop_launch_read`, не отправляются; судьба отложенных вызовов при отказе и выгрузке страницы не проверялась.

`app.consent_desktop_launch_read` фиксирует **исход чтения** сохранённого согласия (`attempted`/`succeeded`/`failed`/`timed_out`/`quick_retries_used_up`), surface и `after_failure`, но **не** значение `analytics`. Он может формироваться до завершения расчёта согласия. Поскольку доставка зависит от последующего `granted`, событие систематически хуже отражает отказы: у пользователей, отказавшихся от analytics, RUM может вообще не инициализироваться. Это **HIGHLY LIKELY** следствие кода; фактическая выборка не проверялась.

### 1.6. Session Replay

Для SDK 7.6.0 при `sessionReplaySampleRate:0` по умолчанию включается `startSessionReplayRecordingManually:true`. Автоматической записи нет. Публичный API `startSessionReplayRecording` поддерживает `force`, то есть на уровне SDK ручной запуск возможен. Но в проверенных прикладных (не vendor) модулях вызов `startSessionReplayRecording` не найден; приложение его не вызывает. Ветка encoder-mode явно предупреждает, что Session Replay недоступен, и принудительно ставит rate 0; приложение использует worker/компрессию, но фактический режим конкретного запуска не проверялся.

Следовательно, вывод этапа 2 требует уточнения: «нулевая выборка допускает ручной запуск» верно для API SDK, но не как установленная возможность приложения. Подробно: [build_comparison.md](<build_comparison.md>), E-038.

### 1.7. Данные после фильтрации

`beforeSend` удаляет/изменяет часть context, URL, query, ошибок и ID, но:

- `usr` не удаляется;
- `conversation_uuid` с валидным UUID может сохраняться;
- `file_uuid`/`message_id` не покрыты отдельной веткой удаления;
- `text_repr` в `chat.code_stream_render` — категория символов (`latin1`/`bmp`/`astral`), а не текст;
- систематического сбора текста сообщений как штатного RUM-атрибута не найдено; Session Replay не запускается прикладным кодом; `trackUserInteractions:false`.

Подробно: [data_categories.md](<data_categories.md>).

## 2. Ответы по заданиям

### Задание 1. Полный каталог

Выполнено. 161 имя + 185 вызовов; 18 динамических вызовов; 162 дополнительных имени вне `az`. В CSV колонка `в_исходных_161` отделяет 161 от остальных. Не утверждается, что все 161 фактически отправлялись. Сравнение с удалённой выборкой приведено с оговоркой о неполноте.

### Задание 2. Значимые события

Разобраны 14 указанных событий; их атрибуты и условия сведены в `events_catalog.md`/CSV и в разделах 1.3–1.7. Кратко:

- `app.consent_desktop_launch_read` — исход чтения согласия, не значение;
- `page.settings_route_open` — переход/открытие настроек, `open_path`/`section`/`was_hidden`, duration;
- `page.find_in_page` — поиск, только bucket/trigger, без строки запроса, sample 10%;
- `chat.conversation_search.results` — только `variant`/`result_count`/`zero_results`, без текста запроса и ID;
- `chat.composer_typing_latency` — агрегаты задержек ввода, счётчики, без текста;
- `chat.send_waited_for_attach` — `outcome` + duration;
- `chat.refused_send_files` — только `n_reupload`/`n_dropped`;
- `chat.perceived_first_answer_token` — duration + метаданные чата; состав `cJp(t)` динамический, известного поля с текстом не найдено;
- `page.project_conversations_ready` —duration;
- `auth.forced_logout` — `error_code/status/endpoint/method`, без user id;
- `auth.pending_legal_acceptance` — `outcome/source/note_timed/hold`;
- `app.rum_intake` — диагностика intake, counts/bytes;
- `app.rum_exit` — диагностика завершения;
- `app.rum_intake_fallback` — trigger/status/page_age.

Для остальных 147 имён точное условие возникновения не реконструировалось; это указано в каталоге. Атрибуты извлечены статически; условные spread-объекты могут добавлять ключи.

### Задание 3. Привязка к аккаунту

Выполнено в `account_linking.md`. Установлены поля, путь `setUser`/`clearUser`, сохранение `usr`, условия выхода/смены организации и дополнительные ID. Главная неопределённость — `hasOwnBackend()`/`K.D()`. Дополнительные устойчивые ID: RUM `session.id`/`view.id`, `_dd_s`/`_dd_s_v2`, возможный `anonymous_id`; `ajs_anonymous_id` и `anthropic-device-id` не подтверждены как RUM-поля.

### Задание 4. Essential telemetry

Выполнено в `essential_telemetry.md`. Установлены области действия флагов, defaults, источник (managed config), приоритеты, связь с trackingConsent и то, что `disableNonessentialTelemetry` не отключает RUM. Полное отключение RUM обычным пользователем отдельным переключателем не подтверждено; общий analytics opt-out/GPC влияет.

### Задание 5. Согласие

Выполнено в `consent_decision_matrix.md`. Подтверждено условие `entryCache==="max-age" && ipCountry===null`; описаны `s0`, `held`, `unreadable`, `shellRum`, `_E/h_/h$/eA` (частично UNKNOWN), полная матрица сценариев и механизм событий до согласия.

### Задание 6. Состав данных после фильтрации

Выполнено в `data_categories.md`. Ключевой вывод: фильтрация не удаляет `usr` и не исключает все ID; степень сохранения зависит от ключа/формата/флага.

### Задание 7. Session Replay

Выполнено; см. 1.6 и E-038. SDK-путь ручного запуска существует, прикладной вызов отсутствует; encoder-mode ограничивает replay.

### Задание 8. Сравнение сборок

Выполнено в `build_comparison.md`. Совпадают: базовая конфигурация, `setUser`, essential-классификация, proxy/fallback, отсутствие прикладного replay. Различаются: fail-closed поведение consent при отсутствии head-данных, детали `s0`, `hasOwnBackend`/`K.D()`, доступный набор имён.

### Задание 9. Доказательства

Созданы E-030…E-042 в `evidence/`; см. `evidence_index.md`. В выдержках нет токенов, cookie, account ID, полных компонентов и исходных журналов DeepSeek. Выдержки сокращены и отформатированы. Сведения о компонентах приведены в [индексе](evidence_index.md).

### Задание 10. Проверка выводов

См. `corrections_stage_2.md`: подтверждённые, требующие уточнения, ослабленные, усиленные, исключённые и новые факты.

## 3. Ключевые исправления к этапу 2

1. «161 событие» — это 161 статическое имя в `az`, а не полный перечень событий; есть 18 динамических вызовов и 162 имени вне `az`.
2. `beforeSend` не удаляет `usr`; account/install/org/plan/org_type могут сохраняться.
3. Валидный `conversation_uuid` может сохраняться; `file_uuid`/`message_id` не имеют отдельной ветки удаления.
4. Выбор `account.uuid`/`install_id` в обычном Desktop не установлен из-за `hasOwnBackend`/`K.D()`.
5. Удалённая сборка fail-closed при отсутствии head-данных; локальная — нет.
6. Session Replay: manual-режим и `force` есть в SDK, но прикладного вызова нет; encoder-mode ограничивает.
7. `disableNonessentialTelemetry` не отключает RUM.
8. RUM остаётся связан с analytics consent/GPC, несмотря на классификацию Essential telemetry.

## 4. Уровни достоверности

- **CONFIRMED:** версии/хеши, вызовы и имена, статические атрибуты, наличие функций, конфигурация SDK, поля setUser, отсутствие прикладного вызова replay, наличие managed-полей.
- **HIGHLY LIKELY:** сохранение `usr` в фактическом intake; эффект отбора pre-consent событий; поведение очереди до согласия; частичное сохранение ID.
- **LIKELY:** применимость настроек в конкретных режимах, где нет runtime-проверки; отсутствие отдельного пользовательского переключателя RUM.
- **POSSIBLE:** сохранение `file_uuid`/`message_id`/произвольных атрибутов на практике; отдельные утечки через свободные поля.
- **UNKNOWN:** `hasOwnBackend`/`K.D()`, семантика `_E/h$/eA/bY`, текущие head/cookie/feature-флаги, фактический маршрут RUM, активность `shellRum`, полный diff сборок.

## 5. Ограничения

- Не запускался Claude Desktop; не выполнялись вход, сетевые запросы, перехват.
- Не читались реальные значения идентификаторов, cookie, токенов и переписок.
- Удалённый кэш неполон и мог устареть.
- Не проверялись другие платформы, браузерная версия и самостоятельный Claude Code.
- Не проводилась юридическая оценка; выводы не являются юридическим заключением.
- Утверждения о мотивах Anthropic не делаются.

## 6. Файлы этапа

| Файл | Назначение |
|---|---|
| [report.md](report.md) | основной отчёт |
| [events_catalog.md](events_catalog.md) | каталог 161 + динамические/дополнительные имена |
| [events_catalog.csv](events_catalog.csv) | машиночитаемый каталог (341 строка) |
| [account_linking.md](account_linking.md) | setUser, usr, идентификаторы, сессии |
| [essential_telemetry.md](essential_telemetry.md) | Essential/Nonessential telemetry и применимость |
| [consent_decision_matrix.md](consent_decision_matrix.md) | матрица trackingConsent и событие consent read |
| [data_categories.md](data_categories.md) | категории после beforeSend |
| [build_comparison.md](build_comparison.md) | локальная и удалённая сборки |
| [evidence_index.md](evidence_index.md) | индекс E-030…E-042 |
| [corrections_stage_2.md](corrections_stage_2.md) | проверка выводов этапа 2 |
| `evidence/` | минимальные обезличенные фрагменты |

См. [карточки второго этапа](stage2.md) и [методику](method.md).
