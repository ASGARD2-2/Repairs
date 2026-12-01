# Repairs - журнал ремонтів комп'ютерної техніки

Навчальний проєкт з дисципліни «Програмування на платформі .NET».

**Тема:** облік ремонтів комп'ютерної техніки.

Застосунок зберігає історію ремонтів: який пристрій прийняли, що з ним було,
коли його прийняли й віддали, скільки коштував ремонт і запчастини.
Він призначений для невеликої майстерні або для людини, яка сама ремонтує
комп'ютери й ноутбуки знайомим і хоче бачити всі роботи в одному місці.

**Технології:** .NET 10, Blazor Web App (статичне відтворення на сервері), Entity Framework Core,
SQLite, мінімальний вебсервіс з описом OpenAPI, модульні тести xUnit.

## Особливість проєкту: гарантія на ремонт

На кожен ремонт дається гарантія на певну кількість днів. Застосунок сам рахує,
до якої дати діє гарантія (дата завершення ремонту плюс кількість днів), і показує
окрему сторінку з ремонтами, на які гарантія ще діє. Ремонти, у яких гарантія
закінчується найближчими днями, позначено окремо. Так можна швидко перевірити,
чи має клієнт, який повернувся з тим самим пристроєм, право на безкоштовний ремонт.

## Як запустити

Потрібен **.NET SDK 10** (https://dotnet.microsoft.com/download) і Git.

```
git clone https://github.com/ASGARD2-2/Repairs.git
cd Repairs/Repairs
dotnet run
```

У консолі з'явиться адреса на кшталт `http://localhost:5280` - її треба відкрити в браузері.
Окремо створювати базу не потрібно: файл `repairs.db` з'явиться сам під час першого
запуску, бо застосунок застосовує міграції під час старту. Спершу база порожня: додайте
кілька типів пристроїв і видів послуг, а потім ремонти.

Модульні тести запускаються з кореневого каталогу репозиторію:

```
dotnet test
```

### Налаштування

У файлі `Repairs/appsettings.json`:

| Ключ | Що задає |
|---|---|
| `ConnectionStrings:Default` | рядок підключення до бази SQLite |
| `Repairs:PageSize` | кількість ремонтів на одній сторінці переліку |
| `Repairs:Title` | назва застосунку в заголовку меню |
| `Repairs:WarrantyWarnDays` | за скільки днів до кінця гарантії позначати її як «скоро закінчиться» |

### Публікація

```
cd Repairs
dotnet publish -c Release -o ../publish
cd ../publish
dotnet Repairs.dll
```

Опублікована збірка працює в середовищі Production і створює свою, порожню базу.
Сторінка `/scalar` і опис `/openapi/v1.json` там не публікуються.

### Контейнер

Образ збирається засобами .NET SDK, без файлу Dockerfile. Якщо Docker встановлено:

```
cd Repairs
dotnet publish -c Release --os linux --arch x64 -p:ContainerImageTag=latest /t:PublishContainer
docker volume create repairs-data
docker run --rm -p 8080:8080 -v repairs-data:/home/app/data -e ConnectionStrings__Default="Data Source=/home/app/data/repairs.db" repairs:latest
```

Застосунок відкривається за адресою http://localhost:8080. База лежить у томі
`repairs-data`, тому записи не зникають після перезапуску контейнера. Якщо контейнер
пише «unable to open database file», до `docker run` треба додати `--user root`
(Docker створює каталог тому від імені root).

Без Docker образ можна зібрати в архів і потім завантажити на машині з Docker:

```
dotnet publish -c Release --os linux --arch x64 -p:ContainerImageTag=latest -p:ContainerArchiveOutputPath=../publish/repairs-image.tar.gz /t:PublishContainer
docker load -i ../publish/repairs-image.tar.gz
```

## Вебсервіс

Дані застосунку доступні у форматі JSON:

| Адреса | Що повертає |
|---|---|
| `GET /api/repairs` | перелік усіх ремонтів (нові спочатку) |
| `GET /api/repairs/{id}` | один ремонт за ідентифікатором; якщо його немає - код 404 |
| `GET /api/summary` | зведення: кількість і сума ремонтів за типами пристроїв |
| `GET /api/warranty` | ремонти, на які гарантія діє сьогодні, і скільки днів лишилось |

Опис вебсервісу у форматі OpenAPI - `/openapi/v1.json`, сторінка перегляду - `/scalar`
(обидві доступні лише в середовищі Development). Приклади звертань до кожної адреси
лежать у файлі `Repairs/Repairs.http`.

## Знімки екрана

Перелік ремонтів з пошуком, фільтром за типом пристрою і впорядкуванням:

![Перелік ремонтів](docs/repairs-list.png)

Зведення за типами пристроїв і за місяцями:

![Зведення](docs/summary.png)

Ремонти з чинною гарантією (особливість проєкту):

![Гарантія](docs/warranty.png)

## Діаграма класів

```mermaid
classDiagram
    class Repair {
        +int Id
        +string DeviceName
        +string? Problem
        +DateOnly ReceivedOn
        +DateOnly? CompletedOn
        +decimal Price
        +decimal PartsCost
        +int WarrantyDays
        +RepairStatus Status
        +string DeviceNameSearch
        +int DeviceTypeId
        +int ServiceTypeId
    }
    class DeviceType {
        +int Id
        +string Name
    }
    class ServiceType {
        +int Id
        +string Name
    }
    class RepairStatus {
        <<enumeration>>
        Accepted
        InProgress
        Done
        Issued
    }
    DeviceType "1" --> "*" Repair : тип пристрою
    ServiceType "1" --> "*" Repair : вид послуги
    Repair ..> RepairStatus
```
