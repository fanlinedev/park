# Спецификация REST API АС «Парковка» № 61

## 1. Общие сведения об API

| Параметр | Значение |
| --- | --- |
| Наименование системы | АС «Парковка» № 61 |
| Базовый URL и формат | `/api`, JSON (`application/json`). Ошибки — `application/problem+json` |
| Авторизация | JWT Bearer. Для всех методов, кроме входа, нужен заголовок `Authorization: Bearer <token>` |
| Роли | `operator` оформляет въезд, расчёт, оплату и выезд. `admin` управляет пользователями, автомобилями, местами и тарифами, смотрит журналы и отчёты |
| Исключения из CRUD | Тарифы и платежи нельзя менять или удалять, чтобы сохранить историю. Сессии меняются только через расчёт, оплату и выезд. Удалять их нельзя. Журналы заполняет система, поэтому доступен только GET |

### Таблица А.1 — Реестр эндпоинтов API

| № | Группа | Метод | URL | Назначение | Роли | Коды |
| ---: | --- | --- | --- | --- | --- | --- |
| [1](#op-1) | Вход | POST | `/api/auth/login` | Получить JWT | Все | 200, 400, 401 |
| [2](#op-2) | CRUD | GET | `/api/users` | Список пользователей | admin | 200, 400, 401, 403 |
| [3](#op-3) | CRUD | GET | `/api/users/{id}` | Получить пользователя | admin | 200, 400, 401, 403, 404 |
| [4](#op-4) | CRUD | POST | `/api/users` | Добавить пользователя | admin | 201, 400, 401, 403, 409 |
| [5](#op-5) | CRUD | PUT | `/api/users/{id}` | Изменить пользователя | admin | 200, 400, 401, 403, 404, 409 |
| [6](#op-6) | CRUD | DELETE | `/api/users/{id}` | Удалить пользователя | admin | 204, 400, 401, 403, 404, 409 |
| [7](#op-7) | CRUD | GET | `/api/vehicles` | Список автомобилей | operator, admin | 200, 400, 401, 403 |
| [8](#op-8) | CRUD | GET | `/api/vehicles/{id}` | Получить автомобиль | operator, admin | 200, 400, 401, 403, 404 |
| [9](#op-9) | CRUD | POST | `/api/vehicles` | Добавить автомобиль | operator, admin | 201, 400, 401, 403, 409 |
| [10](#op-10) | CRUD | PUT | `/api/vehicles/{id}` | Изменить автомобиль | admin | 200, 400, 401, 403, 404, 409 |
| [11](#op-11) | CRUD | DELETE | `/api/vehicles/{id}` | Удалить автомобиль | admin | 204, 400, 401, 403, 404, 409 |
| [12](#op-12) | CRUD | GET | `/api/parking-spaces` | Список парковочных мест | operator, admin | 200, 400, 401, 403 |
| [13](#op-13) | CRUD | GET | `/api/parking-spaces/{id}` | Получить место | operator, admin | 200, 400, 401, 403, 404 |
| [14](#op-14) | CRUD | POST | `/api/parking-spaces` | Добавить место | admin | 201, 400, 401, 403, 409 |
| [15](#op-15) | CRUD | PUT | `/api/parking-spaces/{id}` | Изменить место | admin | 200, 400, 401, 403, 404, 409 |
| [16](#op-16) | CRUD | DELETE | `/api/parking-spaces/{id}` | Удалить место | admin | 204, 400, 401, 403, 404, 409 |
| [17](#op-17) | Ф1 | GET | `/api/parking-spaces/availability` | Проверить свободные места | operator, admin | 200, 400, 401, 403 |
| [18](#op-18) | Тарифы | GET | `/api/tariffs` | Просмотреть ставки | operator, admin | 200, 400, 401, 403 |
| [19](#op-19) | Тарифы | GET | `/api/tariffs/{id}` | Получить тариф | operator, admin | 200, 400, 401, 403, 404 |
| [20](#op-20) | Ф5 | POST | `/api/tariffs` | Установить новую ставку | admin | 201, 400, 401, 403, 409 |
| [21](#op-21) | Ф2 | GET | `/api/parking-sessions` | Список парковочных сессий | operator, admin | 200, 400, 401, 403 |
| [22](#op-22) | Сессии | GET | `/api/parking-sessions/{id}` | Получить состояние сессии | operator, admin | 200, 400, 401, 403, 404 |
| [23](#op-23) | Ф1 | POST | `/api/parking-sessions` | Оформить въезд | operator | 201, 400, 401, 403, 409 |
| [24](#op-24) | Ф2 | POST | `/api/parking-sessions/{id}/calculate` | Зафиксировать сумму | operator | 200, 400, 401, 403, 404, 409 |
| [25](#op-25) | Платежи | GET | `/api/payments` | Список платежей | operator, admin | 200, 400, 401, 403 |
| [26](#op-26) | Платежи | GET | `/api/payments/{id}` | Получить платёж | operator, admin | 200, 400, 401, 403, 404 |
| [27](#op-27) | Ф3 | POST | `/api/payments` | Внести результат терминала | operator | 201, 200, 400, 401, 403, 404, 409 |
| [28](#op-28) | Ф4 | POST | `/api/parking-sessions/{id}/exit` | Подтвердить выезд | operator | 200, 400, 401, 403, 404, 409 |
| [29](#op-29) | Журнал | GET | `/api/operation-logs` | Проверить операции парковки | admin | 200, 400, 401, 403 |
| [30](#op-30) | Журнал | GET | `/api/operation-logs/{id}` | Получить запись об операции | admin | 200, 400, 401, 403, 404 |
| [31](#op-31) | Журнал | GET | `/api/data-change-logs` | Просмотреть историю изменений | admin | 200, 400, 401, 403 |
| [32](#op-32) | Журнал | GET | `/api/data-change-logs/{id}` | Получить запись об изменении | admin | 200, 400, 401, 403, 404 |
| [33](#op-33) | Ф5 | GET | `/api/reports/activity` | Посчитать въезды, выезды и оплату | admin | 200, 400, 401, 403 |
| [34](#op-34) | Отчёт | GET | `/api/reports/daily` | Сравнить начисления и оплату | admin | 200, 400, 401, 403 |
| [35](#op-35) | Отчёт | GET | `/api/reports/payments-by-operator` | Сверить платежи операторов | admin | 200, 400, 401, 403 |

## 2. Контракты эндпоинтов

### Общие правила

- **Path** — `{id}` в URL означает обязательный ID записи (int > 0). Все ID положительные.
- **Query** — для списков и отчётов можно указать `page` (int от 1, по умолчанию 1), `pageSize` (int от 1 до 100, по умолчанию 20) и `sort` (string). Знак `-` перед полем задаёт убывание.
- **Даты** — `date` в формате `YYYY-MM-DD`, `datetime` в формате `YYYY-MM-DDTHH:mm:ss` по времени парковки. В отчётах период от `from` до `to` включает обе даты.
- **Запрос** — если пример содержит только метод и URL, тело не требуется. Время операции и сотрудника определяет сервер.
- **Ответ** — все поля присутствуют, `?` после типа допускает `null`. Суммы указаны в рублях. Примеры независимы. Пароли и их хеши в ответы не входят.
- **Список** — `Page<T>` содержит `items` (массив T), `page`, `pageSize` и `total` (int). В `total` указано число записей до разбивки на страницы. Если ничего не найдено, `items` пуст.

### Ошибки

| Код | Причина |
| --- | --- |
| 400 | Неверные параметры, пропущено обязательное поле или `from > to` |
| 401 | Неверный логин или пароль, учётная запись отключена, токен отсутствует или недействителен |
| 403 | У пользователя нет доступа к методу |
| 404 | Запись с указанным ID не найдена |
| 409 | Операция невозможна, причина указана в описании метода |
| 503 | База данных недоступна. Возможен для всех методов |

Пример ответа при отказе во въезде

```json
{
  "type": "about:blank",
  "title": "Въезд невозможен",
  "status": 409,
  "detail": "Свободных мест нет.",
  "instance": "/api/parking-sessions"
}
```

### 2.1. Вход и учётные записи

`UserDto` — `id` (int), `login` (string, 1–50), `lastName` и `firstName` (string, 1–60), `middleName` (string?, до 60), `roleName` (string, `operator` или `admin`), `isActive` (bool).

<a id="op-1"></a>

#### POST /api/auth/login — Получить JWT (без токена)

- **Поля запроса** — обязательны `login` (string, 1–50) и `password` (string, непустой).
- **Запрос** — `{"login": "operator11", "password": "Example-Only-11"}`
- **Ответ 200** — `accessToken` (string, JWT), `tokenType` (string, `Bearer`), `expiresIn` (int, срок в секундах), `userId` (int), `roleName` (string, `operator` или `admin`). `{"accessToken": "<JWT>", "tokenType": "Bearer", "expiresIn": 3600, "userId": 11, "roleName": "operator"}`
- **Ошибки** — `400`, `401`.

<a id="op-2"></a>

#### GET /api/users — Список пользователей (Роль — admin)

- **Сортировка** — `login`, `id`, `lastName`, по умолчанию `login`.
- **Запрос** — `GET /api/users`
- **Ответ 200** — `Page<UserDto>`.

  ```json
  {"items": [{"id": 11, "login": "operator11", "lastName": "Смирнов",
  "firstName": "Илья", "middleName": null, "roleName": "operator", "isActive": true}],
  "page": 1, "pageSize": 20, "total": 1}
  ```

- **Ошибки** — `400`, `401`, `403`.

<a id="op-3"></a>

#### GET /api/users/{id} — Получить пользователя (Роль — admin)

- **Запрос** — `GET /api/users/11`
- **Ответ 200** — `UserDto`. `{"id": 11, "login": "operator11", "lastName": "Смирнов", "firstName": "Илья", "middleName": null, "roleName": "operator", "isActive": true}`
- **Ошибки** — `400`, `401`, `403`, `404`.

<a id="op-4"></a>

#### POST /api/users — Добавить пользователя (Роль — admin)

- **Поля запроса** — обязательны `login` (string, 1–50), `lastName` и `firstName` (string, 1–60), `roleName` (string, `operator` или `admin`) и `password` (string, непустой). `isActive` (bool) по умолчанию `true`. `middleName` (string?, до 60) необязательно.
- **Запрос** —

  ```json
  {"login": "operator11", "lastName": "Смирнов", "firstName": "Илья", "middleName": null,
  "roleName": "operator", "isActive": true, "password": "Example-Only-11"}
  ```

- **Ответ 201** — `UserDto`. `{"id": 11, "login": "operator11", "lastName": "Смирнов", "firstName": "Илья", "middleName": null, "roleName": "operator", "isActive": true}`
- **Ошибки** — `400`, `401`, `403`, `409` — логин занят.

<a id="op-5"></a>

#### PUT /api/users/{id} — Изменить пользователя (Роль — admin)

- **Поля запроса** — обязательны `login` (string, 1–50), `lastName` и `firstName` (string, 1–60), `roleName` (string, `operator` или `admin`) и `isActive` (bool). `password` (string) нужен только при смене пароля. `middleName` (string?, до 60) необязательно.
- **Запрос** — `PUT /api/users/11` `{"login": "operator11", "lastName": "Смирнов", "firstName": "Илья", "middleName": null, "roleName": "operator", "isActive": false}`
- **Ответ 200** — `UserDto`. `{"id": 11, "login": "operator11", "lastName": "Смирнов", "firstName": "Илья", "middleName": null, "roleName": "operator", "isActive": false}`
- **Ошибки** — `400`, `401`, `403`, `404`, `409` — логин занят или попытка отключить себя либо лишить систему последнего активного администратора.

<a id="op-6"></a>

#### DELETE /api/users/{id} — Удалить пользователя (Роль — admin)

- **Запрос** — `DELETE /api/users/11`
- **Ответ 204** — без тела.
- **Ошибки** — `400`, `401`, `403`, `404`, `409` — есть связанные операции, удаляется собственная запись или последний активный администратор.

### 2.2. Автомобили

`VehicleDto` — `id` (int) и `plateNumber` (string, 1–20 символов, госномер с регионом). Перед сравнением и записью сервер удаляет пробелы и приводит буквы к верхнему регистру.

<a id="op-7"></a>

#### GET /api/vehicles — Список автомобилей (Роли — operator, admin)

- **Сортировка** — `plateNumber`, `id`, по умолчанию `plateNumber`.
- **Запрос** — `GET /api/vehicles`
- **Ответ 200** — `Page<VehicleDto>`. `{"items": [{"id": 15, "plateNumber": "Т999ТТ77"}], "page": 1, "pageSize": 20, "total": 1}`
- **Ошибки** — `400`, `401`, `403`.

<a id="op-8"></a>

#### GET /api/vehicles/{id} — Получить автомобиль (Роли — operator, admin)

- **Запрос** — `GET /api/vehicles/15`
- **Ответ 200** — `VehicleDto`. `{"id": 15, "plateNumber": "Т999ТТ77"}`
- **Ошибки** — `400`, `401`, `403`, `404`.

<a id="op-9"></a>

#### POST /api/vehicles — Добавить автомобиль (Роли — operator, admin)

- **Поля запроса** — обязателен `plateNumber` (string, 1–20 символов после нормализации, с регионом).
- **Запрос** — `{"plateNumber": "Т999ТТ77"}`
- **Ответ 201** — `VehicleDto`. `{"id": 15, "plateNumber": "Т999ТТ77"}`
- **Ошибки** — `400`, `401`, `403`, `409` — госномер уже занят.

<a id="op-10"></a>

#### PUT /api/vehicles/{id} — Изменить автомобиль (Роль — admin)

- **Поля запроса** — обязателен `plateNumber` (string, 1–20 символов после нормализации, с регионом).
- **Запрос** — `PUT /api/vehicles/15` `{"plateNumber": "Т998ТТ77"}`
- **Ответ 200** — `VehicleDto`. `{"id": 15, "plateNumber": "Т998ТТ77"}`
- **Ошибки** — `400`, `401`, `403`, `404`, `409` — госномер уже занят или автомобиль уже участвовал в сессии.

<a id="op-11"></a>

#### DELETE /api/vehicles/{id} — Удалить автомобиль (Роль — admin)

- **Запрос** — `DELETE /api/vehicles/15`
- **Ответ 204** — без тела.
- **Ошибки** — `400`, `401`, `403`, `404`, `409` — автомобиль связан с сессией.

### 2.3. Парковочные места и занятость

`SpaceDto` — `id` (int), `spaceNumber` (int > 0, уникальный номер) и `isOccupied` (bool, вычисляется по наличию незакрытой сессии).

<a id="op-12"></a>

#### GET /api/parking-spaces — Список парковочных мест (Роли — operator, admin)

- **Сортировка** — `spaceNumber`, `id`, по умолчанию `spaceNumber`.
- **Запрос** — `GET /api/parking-spaces`
- **Ответ 200** — `Page<SpaceDto>`. `{"items": [{"id": 21, "spaceNumber": 21, "isOccupied": false}], "page": 1, "pageSize": 20, "total": 1}`
- **Ошибки** — `400`, `401`, `403`.

<a id="op-13"></a>

#### GET /api/parking-spaces/{id} — Получить место (Роли — operator, admin)

- **Запрос** — `GET /api/parking-spaces/21`
- **Ответ 200** — `SpaceDto`. `{"id": 21, "spaceNumber": 21, "isOccupied": false}`
- **Ошибки** — `400`, `401`, `403`, `404`.

<a id="op-14"></a>

#### POST /api/parking-spaces — Добавить место (Роль — admin)

- **Поля запроса** — обязателен `spaceNumber` (int > 0).
- **Запрос** — `{"spaceNumber": 21}`
- **Ответ 201** — `SpaceDto`. `{"id": 21, "spaceNumber": 21, "isOccupied": false}`
- **Ошибки** — `400`, `401`, `403`, `409` — номер места занят.

<a id="op-15"></a>

#### PUT /api/parking-spaces/{id} — Изменить место (Роль — admin)

- **Поля запроса** — обязателен `spaceNumber` (int > 0).
- **Запрос** — `PUT /api/parking-spaces/21` `{"spaceNumber": 51}`
- **Ответ 200** — `SpaceDto`. `{"id": 21, "spaceNumber": 51, "isOccupied": false}`
- **Ошибки** — `400`, `401`, `403`, `404`, `409` — номер места занят или место уже использовалось.

<a id="op-16"></a>

#### DELETE /api/parking-spaces/{id} — Удалить место (Роль — admin)

- **Запрос** — `DELETE /api/parking-spaces/21`
- **Ответ 204** — без тела.
- **Ошибки** — `400`, `401`, `403`, `404`, `409` — есть связанные сессии.

<a id="op-17"></a>

#### GET /api/parking-spaces/availability — Проверить свободные места (Роли — operator, admin)

Места с сессиями `open` и `paid` заняты. Число свободных мест равно разнице между вместимостью и числом занятых мест.

- **Запрос** — `GET /api/parking-spaces/availability`
- **Ответ 200** — `capacity` (int, количество мест), `occupied` (int, занято), `available` (int, свободно). `{"capacity": 50, "occupied": 49, "available": 1}`
- **Ошибки** — `400`, `401`, `403`.

### 2.4. Тарифы

`TariffDto` — `id` (int), `hourlyRate` (decimal(10,2) > 0, руб./ч), `validFrom` (datetime, начало действия), `createdBy` (int, ID администратора).

<a id="op-18"></a>

#### GET /api/tariffs — Просмотреть ставки (Роли — operator, admin)

- **Сортировка** — `validFrom`, `hourlyRate`, `id`, по умолчанию `-validFrom`.
- **Запрос** — `GET /api/tariffs`
- **Ответ 200** — `Page<TariffDto>`. `{"items": [{"id": 11, "hourlyRate": 100, "validFrom": "2026-12-15T08:00:00", "createdBy": 1}], "page": 1, "pageSize": 20, "total": 1}`
- **Ошибки** — `400`, `401`, `403`.

<a id="op-19"></a>

#### GET /api/tariffs/{id} — Получить тариф (Роли — operator, admin)

- **Запрос** — `GET /api/tariffs/11`
- **Ответ 200** — `TariffDto`. `{"id": 11, "hourlyRate": 100, "validFrom": "2026-12-15T08:00:00", "createdBy": 1}`
- **Ошибки** — `400`, `401`, `403`, `404`.

<a id="op-20"></a>

#### POST /api/tariffs — Установить новую ставку (Роль — admin)

Новая ставка применяется только к въездам с момента `validFrom`.

- **Поля запроса** — `hourlyRate` (decimal > 0, обязательно), `validFrom` (datetime, по умолчанию текущее время). Дата начала не может быть в прошлом.
- **Запрос** — `{"hourlyRate": 100, "validFrom": "2026-12-15T08:00:00"}`
- **Ответ 201** — `TariffDto`. `{"id": 11, "hourlyRate": 100, "validFrom": "2026-12-15T08:00:00", "createdBy": 1}`
- **Ошибки** — `400`, `401`, `403`, `409` — на это время уже назначена ставка.

### 2.5. Въезд, сессии и расчёт

`SessionDto` объединяет `parking_session` с автомобилем, местом и ставкой на момент въезда.

| Поля | Тип | Значение |
| --- | --- | --- |
| `id`, `vehicleId`, `spaceId`, `tariffId` | int | Сессия, автомобиль, место и закреплённый тариф |
| `plateNumber`, `spaceNumber`, `hourlyRate` | string, int, decimal(10,2) | Госномер с регионом, номер места и ставка в рублях за час |
| `enteredAt`, `enteredBy` | datetime, int | Время въезда и ID оператора |
| `calculatedAt`, `amountDue` | datetime?, decimal(12,2)? | Время первого расчёта и сумма к оплате. До расчёта оба поля равны `null` |
| `paymentId` | int? | ID подтверждённого платежа либо `null` до оплаты |
| `exitedAt`, `exitedBy` | datetime?, int? | Время и оператор выезда. До закрытия оба поля равны `null` |
| `status` | string | `open` — ожидает оплаты, `paid` — оплачена, `closed` — автомобиль выехал |

<a id="op-21"></a>

#### GET /api/parking-sessions — Список парковочных сессий (Роли — operator, admin)

Для расчёта оператор выбирает из списка открытую сессию по госномеру.

- **Сортировка** — `enteredAt`, `id`, `amountDue`, по умолчанию `-enteredAt`.
- **Запрос** — `GET /api/parking-sessions`
- **Ответ 200** — `Page<SessionDto>`.

  ```json
  {"items": [{"id": 31, "vehicleId": 15, "plateNumber": "Т999ТТ77", "spaceId": 21,
  "spaceNumber": 21, "tariffId": 11, "hourlyRate": 100,
  "enteredAt": "2026-12-15T09:00:00", "enteredBy": 11, "calculatedAt": null,
  "amountDue": null, "paymentId": null, "exitedAt": null, "exitedBy": null,
  "status": "open"}], "page": 1, "pageSize": 20, "total": 1}
  ```

- **Ошибки** — `400`, `401`, `403`.

<a id="op-22"></a>

#### GET /api/parking-sessions/{id} — Получить состояние сессии (Роли — operator, admin)

- **Запрос** — `GET /api/parking-sessions/31`
- **Ответ 200** — `SessionDto`.

  ```json
  {"id": 31, "vehicleId": 15, "plateNumber": "Т999ТТ77", "spaceId": 21,
  "spaceNumber": 21, "tariffId": 11, "hourlyRate": 100,
  "enteredAt": "2026-12-15T09:00:00", "enteredBy": 11, "calculatedAt": null,
  "amountDue": null, "paymentId": null, "exitedAt": null, "exitedBy": null,
  "status": "open"}
  ```

- **Ошибки** — `400`, `401`, `403`, `404`.

<a id="op-23"></a>

#### POST /api/parking-sessions — Оформить въезд (Роль — operator)

Сервер находит или добавляет автомобиль, выбирает свободное место с наименьшим номером и закрепляет текущий тариф. Сессия получает статус `open`.

- **Поля запроса** — обязателен `plateNumber` (string, 1–20 символов, госномер с регионом).
- **Запрос** — `{"plateNumber": "Т999ТТ77"}`
- **Ответ 201** — `SessionDto`.

  ```json
  {"id": 31, "vehicleId": 15, "plateNumber": "Т999ТТ77", "spaceId": 21,
  "spaceNumber": 21, "tariffId": 11, "hourlyRate": 100,
  "enteredAt": "2026-12-15T09:00:00", "enteredBy": 11, "calculatedAt": null,
  "amountDue": null, "paymentId": null, "exitedAt": null, "exitedBy": null,
  "status": "open"}
  ```

- **Ошибки** — `400`, `401`, `403`, `409` — нет мест, нет действующего тарифа или автомобиль уже на парковке.

<a id="op-24"></a>

#### POST /api/parking-sessions/{id}/calculate — Зафиксировать сумму (Роль — operator)

Оплачивается каждый начатый час, минимум один. При ставке 100 руб./ч за 1 ч 1 мин начисляется 200 руб. Повторный расчёт до оплаты возвращает ту же сумму и время.

- **Запрос** — `POST /api/parking-sessions/31/calculate`
- **Ответ 200** — `sessionId` (int), `calculatedAt` (datetime), `billableHours` (int, число оплачиваемых часов), `hourlyRate` (decimal(10,2)), `amountDue` (decimal(12,2)), `status` (string, `open`). `{"sessionId": 31, "calculatedAt": "2026-12-15T10:01:00", "billableHours": 2, "hourlyRate": 100, "amountDue": 200, "status": "open"}`
- **Ошибки** — `400`, `401`, `403`, `404`, `409` — сессия уже оплачена или закрыта.

### 2.6. Платежи и фактический выезд

`PaymentDto` содержит `id` (int), `sessionId` (int, из связанной сессии), `terminalOperationNumber` (string, 1–64), `amount` (decimal(12,2) > 0), `registeredAt` (datetime), `registeredBy` (int, ID оператора). В `payment` хранятся только подтверждённые операции.

<a id="op-25"></a>

#### GET /api/payments — Список платежей (Роли — operator, admin)

- **Сортировка** — `registeredAt`, `amount`, `id`, по умолчанию `-registeredAt`.
- **Запрос** — `GET /api/payments`
- **Ответ 200** — `Page<PaymentDto>`.

  ```json
  {"items": [{"id": 18, "sessionId": 31, "terminalOperationNumber": "TERM-018",
  "amount": 200, "registeredAt": "2026-12-15T10:03:00", "registeredBy": 11}], "page": 1,
  "pageSize": 20, "total": 1}
  ```

- **Ошибки** — `400`, `401`, `403`.

<a id="op-26"></a>

#### GET /api/payments/{id} — Получить платёж (Роли — operator, admin)

- **Запрос** — `GET /api/payments/18`
- **Ответ 200** — `PaymentDto`. `{"id": 18, "sessionId": 31, "terminalOperationNumber": "TERM-018", "amount": 200, "registeredAt": "2026-12-15T10:03:00", "registeredBy": 11}`
- **Ошибки** — `400`, `401`, `403`, `404`.

<a id="op-27"></a>

#### POST /api/payments — Внести результат терминала (Роль — operator)

При совпадении суммы с расчётом сервер сохраняет платёж и меняет статус сессии на `paid`. Повтор той же операции возвращает прежний платёж с кодом `200`. При отказе терминала сессия остаётся открытой, оплату можно повторить.

- **Поля запроса** — обязательны `sessionId` (int) и `result` (string, `success` или `failure`). При `success` обязательны `terminalOperationNumber` (string, 1–64, уникальный) и `amount` (decimal(12,2) > 0). При `failure` вместо них можно передать `details` (string, до 255 символов).
- **Запрос** — `{"sessionId": 31, "result": "success", "terminalOperationNumber": "TERM-018", "amount": 200}`
- **Ответ 201** — `PaymentDto`. `{"id": 18, "sessionId": 31, "terminalOperationNumber": "TERM-018", "amount": 200, "registeredAt": "2026-12-15T10:03:00", "registeredBy": 11}`
- **Отказ терминала** — `{"sessionId": 31, "result": "failure", "details": "Операция отклонена терминалом"}`. Ответ `409`, причина сохраняется в журнале.
- **Ошибки** — `400`, `401`, `403`, `404`, `409` — отказ терминала, нет расчёта, сумма отличается, номер использован с другими данными или сессия уже оплачена другой операцией.

<a id="op-28"></a>

#### POST /api/parking-sessions/{id}/exit — Подтвердить выезд (Роль — operator)

После фактического выезда оператор закрывает оплаченную сессию. Статус меняется на `closed`, место освобождается. При повторе время выезда сохраняется.

- **Поля запроса** — обязательное поле `confirmed` (bool, только `true`).
- **Запрос** — `POST /api/parking-sessions/31/exit` `{"confirmed": true}`
- **Ответ 200** — `SessionDto`.

  ```json
  {"id": 31, "vehicleId": 15, "plateNumber": "Т999ТТ77", "spaceId": 21,
  "spaceNumber": 21, "tariffId": 11, "hourlyRate": 100,
  "enteredAt": "2026-12-15T09:00:00", "enteredBy": 11,
  "calculatedAt": "2026-12-15T10:01:00", "amountDue": 200, "paymentId": 18,
  "exitedAt": "2026-12-15T10:05:00", "exitedBy": 11, "status": "closed"}
  ```

- **Ошибки** — `400`, `401`, `403`, `404`, `409` — оплата не подтверждена.

### 2.7. Журналы

`OperationLogDto` — `id` (int), `occurredAt` (datetime), `userId` (int), `operationType` (string, `entry`, `calculation`, `payment`, `exit` или `tariff_change`), `result` (string, `success` или `failure`), `sessionId` (int?), `tariffId` (int?), `details` (string?, до 255 символов). Сервер сохраняет результат каждой операции.

<a id="op-29"></a>

#### GET /api/operation-logs — Проверить операции парковки (Роль — admin)

- **Сортировка** — `occurredAt`, `id`, по умолчанию `-occurredAt`.
- **Запрос** — `GET /api/operation-logs`
- **Ответ 200** — `Page<OperationLogDto>`.

  ```json
  {"items": [{"id": 41, "occurredAt": "2026-12-15T10:02:00", "userId": 11,
  "operationType": "payment", "result": "failure", "sessionId": 31, "tariffId": null,
  "details": "Операция отклонена терминалом"}], "page": 1, "pageSize": 20, "total": 1}
  ```

- **Ошибки** — `400`, `401`, `403`.

<a id="op-30"></a>

#### GET /api/operation-logs/{id} — Получить запись об операции (Роль — admin)

- **Запрос** — `GET /api/operation-logs/41`
- **Ответ 200** — `OperationLogDto`.

  ```json
  {"id": 41, "occurredAt": "2026-12-15T10:02:00", "userId": 11,
  "operationType": "payment", "result": "failure", "sessionId": 31, "tariffId": null,
  "details": "Операция отклонена терминалом"}
  ```

- **Ошибки** — `400`, `401`, `403`, `404`.

`ChangeLogDto` — `id` (int), `occurredAt` (datetime), `userId` (int?, после удаления автора может быть `null`), `actorLogin` (string, 1–50), `tableName` (string, имя исходной таблицы до 64 символов), `rowId` (int), `actionType` (string, `insert`, `update` или `delete`), `details` (string?, до 255 символов).

<a id="op-31"></a>

#### GET /api/data-change-logs — Просмотреть историю изменений (Роль — admin)

- **Сортировка** — `occurredAt`, `id`, по умолчанию `-occurredAt`.
- **Запрос** — `GET /api/data-change-logs`
- **Ответ 200** — `Page<ChangeLogDto>`.

  ```json
  {"items": [{"id": 86, "occurredAt": "2026-12-15T10:03:00", "userId": 11,
  "actorLogin": "operator11", "tableName": "payment", "rowId": 18,
  "actionType": "insert", "details": null}], "page": 1, "pageSize": 20, "total": 1}
  ```

- **Ошибки** — `400`, `401`, `403`.

<a id="op-32"></a>

#### GET /api/data-change-logs/{id} — Получить запись об изменении (Роль — admin)

- **Запрос** — `GET /api/data-change-logs/86`
- **Ответ 200** — `ChangeLogDto`.

  ```json
  {"id": 86, "occurredAt": "2026-12-15T10:03:00", "userId": 11,
  "actorLogin": "operator11", "tableName": "payment", "rowId": 18,
  "actionType": "insert", "details": null}
  ```

- **Ошибки** — `400`, `401`, `403`, `404`.

### 2.8. Отчёты за период

**Query** — для всех трёх отчётов обязательны даты `from` и `to` (date).

`ActivityDto` содержит `date` (date), `entries` и `exits` (int, количество въездов и выездов), `totalPaid` (decimal, сумма подтверждённых платежей).

<a id="op-33"></a>

#### GET /api/reports/activity — Посчитать въезды, выезды и оплату (Роль — admin)

По каждому дню считаются въезды и выезды (COUNT) и сумма оплат (SUM). Каждое событие учитывается в день, когда оно произошло.

- **Сортировка** — `date`, `entries`, `exits`, `totalPaid`, по умолчанию `date`.
- **Запрос** — `GET /api/reports/activity?from=2026-12-15&to=2026-12-15`
- **Ответ 200** — `Page<ActivityDto>`. `{"items": [{"date": "2026-12-15", "entries": 1, "exits": 1, "totalPaid": 200}], "page": 1, "pageSize": 20, "total": 1}`
- **Ошибки** — `400`, `401`, `403`.

`DailyDto` содержит `entryDate` (date), `sessionCount` (int), `averageCharge` и `maximumCharge` (decimal?, среднее и максимум начислений), `totalCharged` и `totalPaid` (decimal, начислено и оплачено по этим сессиям).

<a id="op-34"></a>

#### GET /api/reports/daily — Сравнить начисления и оплату (Роль — admin)

Сессии группируются по дате въезда. Для каждой даты считаются число сессий (COUNT), среднее и максимальное начисления (AVG, MAX), суммы начислений и оплат (SUM).

- **Сортировка** — `entryDate`, `sessionCount`, `totalCharged`, `totalPaid`, по умолчанию `-entryDate`.
- **Запрос** — `GET /api/reports/daily?from=2026-12-15&to=2026-12-15`
- **Ответ 200** — `Page<DailyDto>`.

  ```json
  {"items": [{"entryDate": "2026-12-15", "sessionCount": 1, "averageCharge": 200,
  "maximumCharge": 200, "totalCharged": 200, "totalPaid": 200}], "page": 1,
  "pageSize": 20, "total": 1}
  ```

- **Ошибки** — `400`, `401`, `403`.

`OperatorPaymentsDto` содержит `registeredBy` (int, ID оператора), `paymentCount` (int), `totalPaid`, `averagePayment` и `maximumPayment` (decimal, сумма, средний и максимальный платёж).

<a id="op-35"></a>

#### GET /api/reports/payments-by-operator — Сверить платежи операторов (Роль — admin)

Платежи за период группируются по оператору. Для каждого оператора считаются количество (COUNT), сумма (SUM), средний и максимальный платёж (AVG, MAX).

- **Сортировка** — `totalPaid`, `registeredBy`, `paymentCount`, по умолчанию `-totalPaid`.
- **Запрос** — `GET /api/reports/payments-by-operator?from=2026-12-15&to=2026-12-15`
- **Ответ 200** — `Page<OperatorPaymentsDto>`.

  ```json
  {"items": [{"registeredBy": 11, "paymentCount": 1, "totalPaid": 200,
  "averagePayment": 200, "maximumPayment": 200}], "page": 1, "pageSize": 20, "total": 1}
  ```

- **Ошибки** — `400`, `401`, `403`.
