[English](../en/evidence_index.md) · **Русский**

# Индекс доказательств

Дата: 16.12.2026. Первые 29 карточек приведены в [материалах второго этапа](stage2.md). При расхождениях см. [уточнения](corrections_stage_2.md).

В карточках фрагменты сокращены и отформатированы. Многоточие может обозначать пропуск либо оператор JavaScript. Хеши относятся к исследованным компонентам целиком. Файлы выдержек имеют другие хеши.

## 1. Условия получения

- Установленный пакет: `Claude_19.9903.1.0_x64__pzs8sxrjxfjjc`, версия 19.9903.1.0.
- Локальная веб-часть: `ion-dist.asar` (SHA-256 `1677f0f5732ab8b874d5631f8e207e721f4c9b6ccc7e194fa963851dc42fb86a`).
- Electron-часть: `app.asar` (SHA-256 `85c7ed7770a4ccd6fe24ce6f4daffc78106717f267ad9fd986f5862fa4162201`).
- Удалённые модули: распакованные тела из локального HTTP-кэша; сетевые запросы не выполнялись.
- Значения аккаунтов, cookie, токенов и переписок не извлекались. В выдержках отсутствуют значения `applicationId`/`clientToken`.
- Полные компоненты в папку не копировались; файлы в `evidence/` — минимальные фрагменты.

## 2. Таблица

| ID | Файл | Компонент | SHA-256 компонента | Ориентир | Метод | Что подтверждает | Ограничения |
|---|---|---|---|---|---|---|---|
| E-030 | [E-030](evidence/E-030_az_wrapper.txt) | `assets_v1_shared-160-B9MDH0Nz.js` | `5b0f20ddd1cd9d27a8995ee57aea9cc45ab7773e7641ec14923c51059a18aa3c` | `az`, `vc` | чтение JS | `az` в shared-160 является обёрткой; вызов `mx.addAction`/`addTiming`; условия `Si/oV/Jh/we/dropAtSend` | показаны не все ветви o11y; отсутствие вызова ≠ отсутствие отправки |
| E-031 | [E-031](evidence/E-031_event_calls.txt) | `index`, `shared-0`, `shared-51` | инд. в файле | вызовы `az` | подсчёт и разбор первого аргумента | 185 литеральных вызовов, 161 имя, 18 динамических вызовов; примеры | статические точки вызова; динамические имена не перечислены полностью |
| E-032 | [E-032](evidence/E-032_consent_functions.txt) | remote `shared-14`, local `index`/`shared-46` | `8205ac5c…`, `72cdcf55…`, `50654060…` | `qS/C5`, `D0o/Ev` | чтение JS | удалённый fail-closed при отсутствии head-данных; локальный — нет; `max-age && ipCountry===null` блокирует | значения head/cookie не читались; `Hq/sl` не полностью раскрыты |
| E-033 | [E-033](evidence/E-033_consent_guard.txt) | remote `shared-14`, local `index` | `8205ac5c…`, `72cdcf55…` | `s0`, `h_`, `shellRum` | чтение init | состав `s0`, приоритет guard над qS, принудительный `not-granted` через `shellRum` | `_E/h$/eA/bY` импортируются; `Xc` не определён |
| E-034 | [E-034](evidence/E-034_launch_read_event.txt) | `shared-51` | `d21558b4…` | `Z6`, `qs` | чтение JS | `app.consent_desktop_launch_read` фиксирует исход чтения, а не analytics; `immediate` | фактическая доставка зависит от RUM init/consent |
| E-035 | [E-035](evidence/E-035_setuser.txt) | `shared-0`, `shared-19` | `ed7b4adf…`, `0ac42a8e…` | `setUser`, appHost | чтение JS | поля setUser; id-ветвление; локальный `hasOwnBackend:()=>!0` | удалённый `K.D()` не раскрыт; значения не извлекались |
| E-036 | [E-036](evidence/E-036_beforesend_ids.txt) | `shared-160`, remote `shared-14` | `5b0f20dd…`, `8205ac5c…` | `lj/Z9/U8/W0/Q9`, `Kaf` | чтение JS + отрицательный поиск | UUID conversation_uuid может сохраняться; `file_uuid`/`message_id` не покрыты отдельной веткой; `usr` не удаляется | `session_ids_reportable`, `Kaf` runtime не проверены |
| E-037 | [E-037](evidence/E-037_essential_telemetry.txt) | local `index`/`shared-51`, remote `shared-14` | `72cdcf55…`, `8205ac5c…` | `datadog-rum`, `telemetryOff` | чтение JS | RUM и crash — essential; `disableNonessential` не отключает RUM; `telemetryOff` читает essential | label не равен пользовательскому UI; `ci` не раскрыт |
| E-038 | [E-038](evidence/E-038_session_replay.txt) | remote `vendor-datadog` | `b8b0cdf9c45a3d6cf75157a125e60e0d0f0b084107ce9a03398f650ee315d6f5` | `sessionReplaySampleRate`, `startSessionReplayRecording` | чтение SDK + поиск вызовов | rate 0 → manual по умолчанию; API с `force`; прикладного вызова нет; encoder-mode ограничивает replay | активность encoder-mode не проверялась |
| E-039 | [E-039](evidence/E-039_rum_route.txt) | local `index` | `72cdcf55…` | `uQY`, `FcX` | чтение JS | proxy `/api/v2/rum` vs direct; fallback event | значение флага и фактический маршрут не проверялись |
| E-040 | [E-040](evidence/E-040_preconsent_queue.txt) | `shared-160`, vendor | `5b0f20dd…`, `b8b0cdf9…` | `mx`, `ob`, `onGrantedOnce` | чтение JS | очередь до 500; RUM init только после granted; при отказе очередь не отправляется | навигация/перезапуск очереди не проверялись |
| E-041 | [E-041](evidence/E-041_text_repr.txt) | `shared-26` | `eb775464e77cced8ef63b5f5e3a28220291ec925eb8f5d9b59a0697ed1e57fff` | `_b`, `chat.code_stream_render` | чтение JS | `text_repr` — категория символов, не текст | относится только к этому атрибуту |
| E-042 | [E-042](evidence/E-042_managed_config.txt) | `app.asar` → `managedConfigSchemas.js` | app.asar `85c7ed77…`; extracted `debe4983…` | `disableEssential/disableNonessential` | извлечение из app.asar | scope 3p, default false, failClosed true, sourceShownInSettings | схема не доказывает фактическую конфигурацию |

## 3. Дополнительные проверки без отдельного файла

- **Сравнение локального и удалённого наборов имён:** литеральные имена извлекались из 27 локальных и 30 удалённых JS-модулей. В удалённой выборке 40 из 161 имени `az`; 8 удалённых имён отсутствуют в локальном наборе. Выборка неполна, сравнение не является полным diff сборок.
- **Отрицательный поиск `startSessionReplayRecording`:** строки найдены только в vendor-коде и в конфигурации SDK; в прикладных не-vendor модулях вызовов нет.
- **Отрицательный поиск удаления `usr`:** в `beforeSend`/scrub-хелперах операций `delete ...usr`, замены `usr` или фильтрации ключей `usr` не обнаружено.
- **Отрицательный поиск отдельного пользовательского RUM-переключателя:** в проверенных файлах не найдено; найден только общий механизм согласия и managed-настройки.
- **Проверка `text_repr`:** helper возвращает только `lineCount`, `textRepr` (`latin1`/`bmp`/`astral`), `twoByteLines`.

## 4. Что не проверялось

- Запуск Claude Desktop, авторизация, профиль пользователя, сетевые запросы.
- Перехват Datadog payloads, наличие исторического pcap.
- Фактические значения `head.dataset`, cookie, `session_ids_reportable`, managed config, feature-флагов.
- Значения `account.uuid`, `install_id`, `organization_id`, `plan`, `org_type`.
- Полная побайтовая сверка всех удалённых чанков.
- Поведение очередей при переходах между страницами и перезапусках.
