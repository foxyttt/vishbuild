# ВышBuild

Учебная микросервисная система для приёма домашних работ, хранения
загруженных архивов и их первичной эвристической проверки.

## Содержание

-   [Назначение](#назначение)
-   [Архитектура](#архитектура)
-   [Сценарии работы](#сценарии-работы)
-   [Алгоритм анализа](#алгоритм-анализа)
-   [Визуализация отчётов](#визуализация-отчётов)
-   [API](#api)
-   [Запуск](#запуск)
-   [Обработка ошибок](#обработка-ошибок)
-   [Использование ИИ](#использование-ии)

## Назначение

ВышBuild принимает сдачу домашней работы: идентификатор студента,
идентификатор задания и ZIP-файл с решением. Система сохраняет файл,
запускает эвристический анализ и возвращает отчёт. Преподаватель может
получить список сдач и отчётов по конкретному заданию как в JSON, так и
в виде HTML-страницы.

В MVP нет регистрации, аутентификации и разделения прав студента и
преподавателя. Идентификаторы передаются клиентом.

Система не выполняет настоящую компиляцию произвольного кода. Анализ
проверяет, что файл непустой и что он читается как ZIP-архив с файлами.
Это предварительная эвристическая проверка, а не подтверждение того, что
проект собирается.

## Архитектура

Решение состоит из трёх независимо запускаемых ASP.NET Core сервисов.

| Компонент | Ответственность | Данные, которыми владеет |
|---|---|---|
| **API Gateway** | Единая точка входа. Принимает сдачи, координирует сохранение файла и анализ, собирает сводку и отдаёт HTML-визуализацию. | `Submission` |
| **File Storing Service** | Сохраняет загруженные файлы, метаданные и выдаёт содержимое и метаданные по идентификатору. | `Artifact`, содержимое файла и metadata |
| **File Analysis Service** | Получает метаданные и содержимое артефакта, выполняет проверки, сохраняет и выдаёт BuildReport. | `BuildReport` |

### Взаимодействие сервисов

```mermaid
flowchart TD
    Client[Клиент: студент / преподаватель]
    Gateway[API Gateway]
    Store[File Storing Service]
    Analysis[File Analysis Service]
    Submission[(Submission JSON)]
    Artifact[(Artifact: ZIP + metadata)]
    Reports[(BuildReport JSON)]

    Client -->|POST /api/submissions| Gateway
    Gateway -->|POST /api/files| Store
    Store -->|artifactId| Gateway
    Gateway -->|POST /api/reports| Analysis
    Analysis -->|"GET /api/files/{fileId}"| Store
    Analysis -->|"GET /api/files/{fileId}/content"| Store
    Store -->|Metadata + ZIP stream| Analysis
    Analysis -->|BuildReport| Gateway
    Gateway --> Submission
    Analysis --> Reports
    Gateway -->|"Submission + BuildReport"| Client

    Client -->|"GET /api/assignments/{id}/reports"| Gateway
    Gateway --> Submission
    Gateway -->|"GET /api/assignments/{id}/reports"| Analysis
    Analysis -->|Reports| Gateway
    Gateway -->|JSON summary| Client
    Client -->|"GET /reports/{id}"| Gateway
    Gateway -->|HTML report page| Client
```

Межсервисное взаимодействие реализовано по HTTP с использованием Refit.
Данные API передаются в JSON; содержимое файла передаётся как поток.

### Структура решения

-   `ApiGateway/` - шлюз, доменная модель Submission, сценарии приёма
    сдачи и получения сводки, HTTP-клиенты к бизнес-сервисам, HTML
    endpoint визуализации.
-   `FileStoringService/` - модель Artifact, сценарии сохранения и
    получения метаданных/содержимого, файловое хранилище.
-   `FileAnalysisService/` - модель BuildReport, анализатор, сценарии
    запуска анализа и получения отчётов.
-   `docker-compose.yaml` - конфигурация запуска всех сервисов.
-   `vishbuild.slnx` - файл решения .NET.

В каждом сервисе код разделён на проекты `Models`, `UseCases`,
`Infrastructure`, `Presentation` и `Host`.

## Сценарии работы

### 1. Студент отправляет работу

Клиент отправляет multipart/form-data запрос в API Gateway:

1.  Gateway проверяет обязательные идентификаторы и имя файла на уровне
    сценария приложения.
2.  Gateway вызывает File Storing Service и передаёт файл.
3.  Store сохраняет содержимое и JSON-метаданные артефакта, затем
    возвращает `artifactId`.
4.  Gateway вызывает File Analysis Service, передавая `assignmentId` и
    `artifactId`.
5.  Analysis запрашивает метаданные артефакта у Store по HTTP.
6.  Analysis запрашивает содержимое файла у Store и получает поток
    ZIP-архива.
7.  `FileAnalyzer` выполняет проверки и возвращает результаты.
8.  Analysis создаёт BuildReport, сохраняет его и возвращает Gateway.
9.  Gateway создаёт Submission со ссылкой на `artifactId` и `reportId`,
    сохраняет Submission и возвращает клиенту идентификаторы вместе с
    отчётом.


### 2. Преподаватель запрашивает JSON-сводку

1.  Клиент вызывает Gateway:
    `GET /api/assignments/{assignmentId}/reports`.
2.  Gateway получает из своего хранилища все Submission для задания.
3.  Gateway запрашивает у File Analysis Service отчёты по тому же
    `assignmentId`.
4.  Gateway связывает Submission и BuildReport по
    `Submission.BuildReportId == BuildReport.ReportId`.
5.  Gateway возвращает сдачи с соответствующими отчётами.

### 3. Преподаватель открывает HTML-визуализацию

1.  Клиент открывает `GET /reports/{assignmentId}` в браузере.
2.  Gateway использует тот же `IGetAssignmentSubmissionsRequestHandler`,
    что и JSON endpoint.
3.  Полученные данные форматируются в HTML и возвращаются браузеру.
4.  Страница отображает сдачи, идентификаторы, общий статус BuildReport
    и результаты отдельных проверок с сообщениями.

Страница формируется на сервере.

## Алгоритм анализа

Текущая реализация `FileAnalyzer` выполняет две проверки:

| Проверка | Условие успеха | Возможный результат |
|---|---|---|
| `FileSizeCheck` | Размер файла больше 0 байт | `File is not empty.` / `File is empty.` |
| `ZipCheck` | Архив читается как ZIP и содержит хотя бы одну запись-файл (не только каталог) | `File is a valid ZIP archive.` / `ZIP archive does not contain any files.` / сообщение об ошибке формата или чтения |

Для `ZipCheck` используется `System.IO.Compression.ZipArchive` в режиме
чтения. Ошибки `InvalidDataException` и `IOException` преобразуются в
неуспешный результат проверки.

Итоговый статус отчёта вычисляется по результатам проверок:

-   `Success` - все проверки успешны;
-   `Failed` - хотя бы одна проверка завершилась неуспешно.

Проверка ZIP подтверждает только то, что архив удалось прочитать как ZIP
и в нём есть записи-файлы. Она не распаковывает и не проверяет
содержимое каждого файла, не проверяет структуру конкретного проекта,
наличие требуемых исходников и корректность кода, а также не запускает
компилятор. Непустой корректный ZIP не обязательно содержит собираемый
проект.

## Визуализация отчётов

Для просмотра отчётов в браузере предусмотрен HTML endpoint API Gateway:

``` text
GET /reports/{assignmentId}
```

Страница показывает: 
- идентификатор задания;
- идентификаторы сдачи и студента;
- дату и время сдачи;
- идентификатор BuildReport;
- общий статус `Success` или `Failed`;
- название, статус и сообщение каждой проверки.

Если BuildReport для сдачи отсутствует, страница отображает сообщение о
недоступности отчёта. Значения текстовых полей проверок HTML-кодируются
перед вставкой в страницу.

Пример для тестового задания:

``` text
http://localhost:5002/reports/22222222-2222-2222-2222-222222222222
```

## API

После запуска Docker Compose Swagger UI доступен по адресам:

| Сервис | Swagger UI | Порт хоста |
|---|---|---:|
| API Gateway | `http://localhost:5002/swagger` | 5002 |
| File Analysis Service | `http://localhost:5000/swagger` | 5000 |
| File Storing Service | `http://localhost:5001/swagger` | 5001 |

### API Gateway

#### `POST /api/submissions`

Принимает сдачу. Тип запроса - `multipart/form-data`.

Поля формы:

| Поле | Тип | Описание |
|---|---|---|
| `studentId` | UUID | Идентификатор студента |
| `assignmentId` | UUID | Идентификатор задания |
| `file` | файл | Загружаемый ZIP-архив |

Пример тестовых значений:

``` text
studentId:    11111111-1111-1111-1111-111111111111
assignmentId: 22222222-2222-2222-2222-222222222222
file:         путь к ZIP-архиву с решением
```

Успешный ответ содержит `submissionId`, `artifactId` и `buildReport`, в
том числе `reportId`, `status`, `createdAt` и массив `checks`.

#### `GET /api/assignments/{assignmentId}/reports`

Возвращает сдачи по заданию вместе с соответствующими BuildReport.

Пример:

``` http
GET http://localhost:5002/api/assignments/22222222-2222-2222-2222-222222222222/reports
```

Ответ содержит `assignmentId` и массив `submissions`. У каждой сдачи
есть `submissionId`, `studentId`, `artifactId`, `submittedAt` и
вложенный `buildReport`.

#### `GET /reports/{assignmentId}`

Возвращает HTML-страницу с визуализацией сдач и результатов проверок по
заданию. Предназначен для открытия в браузере.

### File Storing Service

#### `POST /api/files`

Принимает файл через `multipart/form-data` (поле `file`), сохраняет его
и возвращает идентификатор артефакта.

#### `GET /api/files/{fileId}`

Возвращает метаданные сохранённого артефакта: `id`, `fileName`, `size`,
`createdAt`.

#### `GET /api/files/{fileId}/content`

Возвращает бинарное содержимое сохранённого файла с типом
`application/zip`.

### File Analysis Service

#### `POST /api/reports`

Принимает JSON с идентификаторами задания и файла:

``` json
{
  "assignmentId": "22222222-2222-2222-2222-222222222222",
  "fileId": "cb601fed-9ad7-4a4e-8543-9f5b25e25f61"
}
```

Получает метаданные и содержимое файла из Store, выполняет анализ,
сохраняет BuildReport и возвращает его.

#### `GET /api/assignments/{assignmentId}/reports`

Возвращает отчёты File Analysis Service по указанному заданию. Ответ
имеет объект-обёртку с массивом `reports`.

## Запуск

### Требования

-   Docker Engine;
-   Docker Compose;
-   доступ к интернету при первой сборке образов, чтобы загрузить
    базовые .NET images и NuGet-зависимости.

Установка .NET SDK на хостовую машину для запуска через Docker Compose
не требуется.

### Запуск всей системы

Из корневой директории репозитория выполните:

``` bash
docker compose up --build -d
```

Проверить состояние контейнеров:

``` bash
docker compose ps
```

Посмотреть логи:

``` bash
docker compose logs -f
```

Остановить контейнеры:

``` bash
docker compose down
```

Данные хранятся в именованных Docker volumes и сохраняются после
`docker compose down` и повторного запуска. Для полного удаления
контейнеров вместе с данными используется `docker compose down -v` -
эту команду следует выполнять только если данные больше не нужны.

### Порты и адреса внутри Docker

| Сервис | Порт внутри контейнера | Порт хоста |
|---|---:|---:|
| File Storing Service | 8080 | 5001 |
| File Analysis Service | 8080 | 5000 |
| API Gateway | 8080 | 5002 |

Внутри Docker Compose сервисы обращаются друг к другу по DNS-именам
Compose-сервисов:

-   Gateway → Store: `http://file-storing-service:8080`;
-   Gateway → Analysis: `http://file-analysis-service:8080`;
-   Analysis → Store: `http://file-storing-service:8080`.

Адреса `localhost` в `appsettings.json` предназначены для запуска
сервисов вне Docker; значения для контейнерного окружения задаются через
переменные окружения в `docker-compose.yaml`.

### Хранилища Docker

Compose создаёт три независимых именованных volume:

-   `file_storing_data` - файлы и метаданные артефактов;
-   `file_analysis_data` - JSON-файлы BuildReport;
-   `api_gateway_data` - JSON-файлы Submission.

## Обработка ошибок

-   Gateway использует глобальный обработчик исключений и возвращает
    `ProblemDetails`.
-   Ошибки валидации, представленные `ArgumentException`, преобразуются
    в HTTP 400.
-   Ошибки HTTP-взаимодействия с зависимыми сервисами
    (`HttpRequestException`) преобразуются Gateway в HTTP 502 Bad
    Gateway с сообщением о временной недоступности сервиса.
-   Необработанные ошибки преобразуются в HTTP 500 с общим описанием;
    подробности записываются в лог.
-   File Analysis Service различает ситуацию, когда артефакт не найден в
    Store, и ситуацию недоступности Store на уровне своего клиента к
    Store.

## Использование ИИ

ИИ использовался как вспомогательный инструмент при разработке: для
обсуждения архитектуры и разделения ответственности сервисов, разбора
межсервисного HTTP-взаимодействия и Refit, диагностики проблем сборки и
запуска Docker-контейнеров, а также подготовки и редактуры документации.
