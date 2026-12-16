[English](../en/consent_decision_matrix.md) · **Русский**

# Матрица принятия решения о trackingConsent

Дата: 16.12.2026. Установленный пакет: `Claude_19.9903.1.0_x64__pzs8sxrjxfjjc`.
Объект: Claude Desktop и RUM. Значения cookie и geo-заголовков текущего запуска не читались.

## 1. Псевдокод принятия решения

### Удалённая сборка (последняя доступная)

```text
qS = () => {
  e = bT();                         // head-dataset: ipCountry, gpcDetected, entryCache, ...
  if (F.globalPrivacyControl || e?.gpcDetected || C5(e)) return false;
  r = cookie("anthropic-consent-preferences");
  if (r) return parse(r).analytics === true;
  return e !== null && !Hq(e.ipCountry);
}
C5 = e => e !== null && e.entryCache === "max-age" && e.ipCountry === null;
```

### Локальная веб-часть

```text
D0o = () => {
  e = WO4();
  if (navigator.globalPrivacyControl || e?.gpcDetected || Ev(e)) return false;
  r = cookie("anthropic-consent-preferences");
  if (r) return JSON.parse(r).analytics === true;
  return e === null || !sl(e.ipCountry);
}
Ev = e => e !== null && e.entryCache === "max-age" && e.ipCountry === null;
```

Ключевое различие: при отсутствии head-метаданных (`e === null`) удалённая сборка возвращает `false` (fail-closed), локальная — `true`. При наличии метаданных и известной/разрешённой страны без cookie обе сборки могут вернуть `true` (автоматическое разрешение).

### Guard и финальное значение

В удалённой сборке перед передачей в RUM вычисляется:

```text
e = bY(); r = eA();
s0 = e.state === "unreadable" || e.held || _E() || h_() || h$() || r !== undefined;
r = qS();
...
final = r && !s0;
trackingConsent = final ? "granted" : "not-granted";
```

В локальной сборке:

```text
let t = hgU(), n = D0o();
...
final = n && !t;
trackingConsent = final ? "granted" : "not-granted";
```

`hgU()` — локальный guard; его состав из доступного кода полностью не раскрыт. В удалённой сборке guard явно включает:

- `bY().state === "unreadable"` — состояние согласия нечитаемо;
- `bY().held` — согласие удерживается;
- `_E()`, `h_()`, `h$()` — импортированные предикаты (частично не раскрыты);
- `eA() !== undefined` — ещё один внешний предикат/маркер.

`h_` проверяет, что путь начинается с `${Xc}/panel/`; `Xc` в доступной выдержке не определён. `h$` используется и в логике редиректов входа; его внутреннее условие не установлено. `_E` и `eA` импортируются из других модулей и в доступном кэше не раскрыты. Поэтому точная семантика этих трёх условий — **UNKNOWN**; установлено только, что любое из них блокирует автоматическое разрешение RUM.

`shellRum` — отдельная ветка: при её наличии инициализация принудительно задаёт `trackingConsent:"not-granted"` и может обернуть `beforeSend` через `shellRum.keeps`. Активность этой ветки в обычном потребительском запуске не подтверждена.

## 2. Матрица сценариев

Обозначения: `qS` — результат согласия; `s0` — guard; `final = qS && !s0`. «RUM» — итоговый `trackingConsent`, передаваемый SDK, при условии, что RUM вообще инициализируется (`telemetryOff` не сработал).

| № | Сценарий | qS (remote) | qS (local) | s0 | Итог RUM | Основание/ограничение |
|---:|---|---|---|---|---|---|
| 1 | Первый запуск, cookie нет, head-метаданные есть, страна известна и разрешена | true (если нет GPC/C5) | true | обычно false | granted | автоматическое разрешение по geo-умолчанию; фактический head-dataset не читался |
| 2 | Нет cookie и нет head-метаданных | false | true | зависит от guard | remote: not-granted; local: возможно granted | ключевое различие сборок |
| 3 | Нет cookie, есть метаданные, ipCountry равен null вне случая max-age | зависит от Hq(null) | зависит от sl(null) | зависит от guard | UNKNOWN | Обе проверки региона раскрыты не полностью. Случай max-age см. ниже |
| 4 | `entryCache==="max-age"` и `ipCountry===null` | false | false | — | not-granted | подтверждено условием `C5/Ev` |
| 5 | Cookie `analytics:true` | true (если нет GPC/C5) | true | обычно false | granted | cookie-значение имеет приоритет над geo-умолчанием |
| 6 | Cookie `analytics:false` | false | false | — | not-granted | отзыв/отказ |
| 7 | Cookie отсутствует, но `gpcDetected`/`globalPrivacyControl` | false | false | — | not-granted | GPC имеет приоритет над geo и cookie |
| 8 | Cookie/состояние нечитаемо (parse error) | false | false | `unreadable` может быть true | not-granted | `catch` → false; guard дополнительно блокирует |
| 9 | Состояние согласия `held` | зависит от qS | зависит | true | not-granted | guard |
| 10 | Cookie `analytics:true`, но `s0=true` | true | true | true | not-granted | guard имеет приоритет над qS |
| 11 | Изменение предпочтения analytics (true→false) | пересчёт qS false | пересчёт false | — | not-granted | приложение вызывает `setTrackingConsent` через обёртку; код изменения подтверждён |
| 12 | Отзыв согласия | false | false | — | not-granted | SDK получает `setTrackingConsent("not-granted")`; сессия/очереди очищаются по правилам SDK |
| 13 | Повторный запуск | cookie/geo переоцениваются | то же | — | зависит от cookie/geo/GPC/C5 | согласие не является «вечным»; cookie и geo влияют заново |
| 14 | Выход из аккаунта | не меняется само по себе | не меняется | — | как до выхода | `clearUser` очищает `usr`, но не `trackingConsent` |
| 15 | `shellRum` активен | — | — | — | принудительно not-granted | ветка кода; активность не подтверждена |
| 16 | `disableEssentialTelemetry` | — | — | — | RUM не инициализируется | `telemetryOff` выше согласия |
| 17 | `disableNonessentialTelemetry` | не влияет на qS | не влияет | — | RUM может остаться granted | RUM относится к essential |

### Автоматическое согласие

Сценарий 1 — это автоматическое разрешение analytics/RUM при первом запуске без cookie, если head-метаданные содержат страну, не входящую в блокирующий список, и нет GPC и `C5`. Это установленный кодом путь, но его фактическое срабатывание зависит от состава head-dataset конкретной страницы. Если head-метаданные отсутствуют, удалённая сборка отказывает; локальная — разрешает. **Уровень:** CONFIRMED для кода; POSSIBLE/HIGHLY LIKELY для конкретного первого запуска без проверки страницы.

## 3. Событие `app.consent_desktop_launch_read`

Событие формируется функцией `Z6`/`qs` в модуле согласия Desktop:

- `outcome`: `attempted`, `succeeded`, `failed`, `timed_out`, `quick_retries_used_up`;
- `surface`: `desktop_app`, `desktop_timed`, `plain_web` или `cross_site_embed`;
- `after_failure`: дополнительный признак, если предыдущая попытка не удалась;
- `immediate: true` — выбирает немедленный путь обёртки `az`.

Оно фиксирует **исход чтения сохранённого согласия**, а не значение `analytics` и не user id. `succeeded` означает, что чтение согласия завершилось, а не что пользователь дал согласие. `failed`/`timed_out` относятся к операции чтения/восстановления, а не к выбору пользователя.

**Может ли возникать до согласия:** да. `attempted` и `failed`/`timed_out` формируются в процессе чтения/ожидания, до финального решения. Например, таймер на 5 с вызывает `m("timed_out")`; `m("attempted")` вызывается при старте попытки. Это не означает, что событие будет доставлено.

**Зависит ли регистрация от состояния RUM:** да, через обёртку `az`:
- при `Si()` (telemetryOff) или `oV(e)` событие не регистрируется;
- `mx.addAction` до установки RUM-адаптера помещается в очередь;
- адаптер устанавливается только после инициализации RUM, которая в SDK ожидает `trackingConsent==="granted"` (`onGrantedOnce`);
- при отказе/нечитаемом согласии RUM не инициализируется, очередь остаётся в памяти страницы и не отправляется.

**Фиксируется ли результат чтения:** да, но только как `outcome`/`after_failure` и surface. Значение `analytics` (true/false) в это событие не входит. Следовательно, по нему нельзя напрямую восстановить, сколько пользователей отказались от аналитики; к тому же отказ может не привести к инициализации RUM. Это создаёт существенный эффект отбора: события чтения согласия у отказывающихся могут вообще не попасть в Datadog. **Уровень:** HIGHLY LIKELY (следствие кода очереди/`onGrantedOnce`); фактическая доставка не проверялась.

## 4. Механизм регистрации до завершения согласия

Установлены два уровня:

1. **Обёртка RUM (`mx`/`ve`)**: вызовы API до установки адаптера складываются в очередь `YpT`. При переполнении (>500) удаляется первая запись, не являющаяся `setTrackingConsent`. Это очередь в памяти.
2. **Datadog SDK**: `init` вызывает `tryToInit(trackingConsent)` и `onGrantedOnce(...)`. Инициализация RUM-клиента откладывается до `granted`. Поэтому события, сформированные до согласия (включая `app.consent_desktop_launch_read`), не отправляются, пока согласие не станет `granted`.

После отказа: RUM-клиент не инициализируется; очередь не отправляется и исчезает при выгрузке страницы. Если согласие позже станет `granted`, очередь может быть обработана; судьба старых записей зависит от момента и переполнения. Уровень: CONFIRMED для кода; HIGHLY LIKELY для фактического неотправления при отказе.

## 5. Что осталось неизвестным

- Семантика `_E()`, `h$()`, `eA()`, `bY()` и значение `K.D()`/`hasOwnBackend` для обычного Desktop.
- Фактический `head.dataset` (ipCountry, gpcDetected, entryCache) и cookie в текущем профиле.
- Фактическое значение `session_ids_reportable`.
- Наличие/активность `shellRum`.
- UI-доступность общего переключателя analytics в обычном клиенте.
- Поведение очередей при переходах/перезапусках.
