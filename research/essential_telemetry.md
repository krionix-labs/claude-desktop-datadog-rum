[English](../en/essential_telemetry.md) · **Русский**

# Классификация Essential telemetry и применимость настроек

Дата: 16.12.2026. Установленный пакет: `Claude_19.9903.1.0_x64__pzs8sxrjxfjjc`.

## 1. Где найдены определения

В списке сетевых направлений приложения (`ion-dist.asar` и удалённая сборка) присутствуют два разных класса телеметрии:

```text
datadog-rum        toggleKey: disableEssentialTelemetry     label: Essential telemetry
crash-reports      toggleKey: disableEssentialTelemetry     label: Essential telemetry
anthropic-telemetry toggleKey: disableNonessentialTelemetry label: Nonessential telemetry
```

`datadog-rum` описывает два маршрута: `/api/v2/rum` на хосте Anthropic и прямые intake-хосты `browser-intake-*-datadoghq.com`. Следовательно, классификация «Essential telemetry» относится и к Datadog RUM, и к crash reporting, а не только к RUM.

В управляемой схеме `.vite/build/managedConfigSchemas.js` (Electron-часть `app.asar`) поля описаны как:

| Поле | Заголовок схемы | Scope | Default | Fail-closed | Источник |
|---|---|---|---|---|---|
| `disableEssentialTelemetry` | Block essential telemetry | `3p` | `false` | `true` | managed config |
| `disableNonessentialTelemetry` | Block nonessential telemetry | `3p` | `false` | `true` | managed config |

Оба поля имеют `readers:["desktop","code"]`, `sourceShownInSettings:true`, `remotePolicy:{default:true,applyUnverified:true}`. В доступной схеме они заявлены для третьесторонних (`3p`) развёртываний и версии с 1.2581.0. Это не пользовательский переключатель обычного 1p-клиента.

## 2. Что именно отключает каждый флаг

### `disableEssentialTelemetry`

1. `telemetryOff()` для RUM: `!!cM()?.disableEssentialTelemetry || B$()?.ci === true` (локально) и аналогичная ветвь в удалённой сборке.
2. Список разрешённых сетевых направлений: удаляет `datadog-rum` и `crash-reports`.
3. `canSendDeviceSignals()` дополнительно требует `deploymentMode==="1p"` и отсутствия обоих флагов.
4. В коде `Ei`/`TO` (mojito/visitor) при наличии managed/enterprise config учитывается как один из двух флагов; при отсутствии конфигурации действует отдельная ветка для Electron.

### `disableNonessentialTelemetry`

1. `telemetry.canSend()` — отправка собственных событий Anthropic (`/api/event_logging/...`).
2. `_pV()`/`_Kj()` — согласие и отправка аналитических событий.
3. Генерация/использование `ajs_anonymous_id` и других несущественных идентификаторов.
4. Очистка части локальных очередей/хранилищ.
5. **Не** входит в `datadog-rum` toggleKey: в таблице направлений RUM относится к essential. В проверенном коде `disableNonessentialTelemetry` не отключает `telemetryOff()` RUM.

**Вывод:** прямое отключение RUM — только через `disableEssentialTelemetry` (или `trackingConsent`/`telemetryOff`). `disableNonessentialTelemetry` на RUM непосредственно не влияет.

## 3. Пользовательский контроль

- В установленном пакете и удалённой сборке не найдено отдельного UI-переключателя «Datadog RUM» или «Essential telemetry» для обычного потребительского аккаунта.
- Управляемая схема относит `disableEssentialTelemetry` к scope `3p`, а не к пользовательским настройкам 1p.
- У пользователя остаётся общий механизм согласия (`anthropic-consent-preferences`, `analytics:false`): он влияет на `trackingConsent` RUM через `qS()`/`D0o()`. Это не отдельный переключатель RUM, но фактически останавливает инициализацию/сбор, если предпочтение передано и учтено.
- GPC (`navigator.globalPrivacyControl` или `gpcDetected`) также приводит к `qS()===false`, то есть к отказу RUM.

**Уровень:** CONFIRMED для кода; наличие конкретного UI-элемента в обычном клиенте не проверялось.

## 4. Приоритеты

Для RUM в проверенном коде приоритет выстраивается так:

1. **`telemetryOff()`** (в частности `disableEssentialTelemetry`): инициализация RUM не выполняется.
2. **Маршрут/хост-ограничения**: `oBz()` (список хостов), `Si()`/`shellVisit`/отдельные route-ветки могут прекратить инициализацию.
3. **`s0` guard**: нечитаемое/held состояние согласия или импортированные предикаты `_E/h_/h$/eA` → итоговый `not-granted`.
4. **`qS()`/`D0o()`**: GPC, `C5/Ev` (max-age без ipCountry), cookie `analytics:false`, отсутствие cookie/данных → `not-granted`; `analytics:true` или разрешающие geo-данные → `granted`.
5. **`shellRum`**: принудительный `trackingConsent:"not-granted"` и возможная обёртка `beforeSend` (`keeps`).
6. **Datadog SDK**: `trackingConsent` и `beforeSend`.

Соответственно, фраза «RUM является essential telemetry» не означает, что он игнорирует пользовательский отказ analytics. В коде `trackingConsent` для RUM вычисляется из `qS()/D0o()`, то есть из analytics-предпочтения и geo/GPC-условий.

## 5. Применимость по режимам

| Режим | Что видно в коде | Можно ли отключить RUM настройкой | Доказанность |
|---|---|---|---|
| Обычный потребительский Claude Desktop (1p, нет managed config) | `disableEssentialTelemetry` читается, но в схеме это 3p-only поле; пользовательского RUM-переключателя не найдено | Отдельным переключателем — нет; через общий analytics opt-out/GPC — да, если согласие передаётся в RUM | HIGHLY LIKELY для отсутствия отдельного UI; CONFIRMED для кода consent |
| Pro / Max | отдельной ветки по тарифу в проверенных настройках RUM нет | как в обычном 1p; тариф сам по себе не отключает RUM | LIKELY |
| Team / Enterprise (1p) | код читает managed config, но scope в схеме указан `3p`; конкретная политика не проверялась | зависит от управляемой конфигурации; без неё — как 1p | UNKNOWN |
| Управляемое корпоративное развёртывание (3p) | `disableEssentialTelemetry` — штатное поле; default false, fail-closed true | да, администратор может запретить RUM | CONFIRMED (схема и telemetryOff) |
| Сторонний backend (custom-3p) | та же схема и локальная веб-часть; `hasOwnBackend`/`install_id` могут менять id | да, через 3p managed config | HIGHLY LIKELY |
| Локальная веб-часть (`ion-dist.asar`) | тот же список направлений и `telemetryOff`; локальный appHost | да, если в конфигурации выставлен флаг | CONFIRMED |
| Удалённая веб-часть | те же поля и `telemetryOff`; конфигурация загружается с сервера | да, если сервер/хост выставил флаг | CONFIRMED |

## 6. Ограничения

- Не проверялось, какие значения реально передаёт `window.desktopManagedConfig`, `desktopEnterpriseConfig`, `desktopTelemetryConfig` в текущей установке: это была бы проверка конфигурации/реестра, но она не входила в данный этап. Схема и код чтения установлены.
- `ci` в `telemetryOff()` (`B$()?.ci===true`) не раскрыт: его семантика в доступном коде не установлена. Это дополнительное условие остановки RUM, помимо `disableEssentialTelemetry`.
- `shellRum` в обычном запуске не наблюдался; его наличие в конкретной ветке не доказано.
- Классификация «Essential telemetry» — строка интерфейса/сети. Она не является юридической оценкой и не доказывает, что сбор необходим для работы продукта.
- Наличие `disableNonessentialTelemetry` не отключает RUM; обратное утверждение не подтверждается.
