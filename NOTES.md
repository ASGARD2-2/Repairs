# Робочі нотатки

## ЛР 2. Модель предметної області

Основний тип - `Repair` (один ремонт). Чому обрав саме такі типи:

- `Price` і `PartsCost` - `decimal`, бо це гроші. `double` зберігає числа у двійковому
  вигляді й дає похибку (0.1 + 0.2 не дорівнює 0.3), а `decimal` рахує десяткові дроби точно.
- `ReceivedOn` і `CompletedOn` - `DateOnly`, бо час доби мені не потрібен, важливий лише день.
  `CompletedOn` має знак питання: поки ремонт іде, дати завершення ще немає.
- `WarrantyDays` - звичайне `int` (кількість днів), а не `TimeSpan`: SQLite зберігає
  `TimeSpan` текстом, і тоді не вийде нормально сумувати чи порівнювати.
- `Status` - тип-перелік `RepairStatus` (Accepted, InProgress, Done, Issued). У ремонту є
  лише чотири стани. Якби це був рядок, можна було б написати «готово», «Готовий»,
  «зроблено», і згрупувати такі записи вже не вийшло б.
- `Problem` - `string?`, бо опис несправності не завжди потрібен (наприклад, планова чистка).

Дві властивості, які можна порівняти між собою: дати `ReceivedOn` і `CompletedOn`
(завершити ремонт раніше, ніж прийняли пристрій, не можна) і суми `PartsCost` і `Price`
(запчастини не можуть коштувати більше, ніж увесь ремонт). Дата для групування за
місяцями - `ReceivedOn`.

Джерела:
- https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/
- https://learn.microsoft.com/dotnet/csharp/nullable-references
- https://learn.microsoft.com/dotnet/csharp/properties

## ЛР 3. EF Core і SQLite

- Контекст даних - `Data/RepairsContext.cs`, у ньому одна таблиця `Repairs`.
- Контекст реєструю через `AddDbContextFactory`, а не `AddDbContext`. Контекст не можна
  використовувати з кількох операцій одночасно, а фабрика створює окремий контекст на
  кожну операцію. Саме фабрику чекають сторінки, які створює генератор.
- Перетворення `HasConversion<double>()` мені потрібне, бо в моделі дві грошові
  властивості `decimal` (`Price`, `PartsCost`). Без нього EF Core зберіг би їх текстом:
  тоді сортування за ціною йшло б як за рядком ("100" < "20"), а `Sum` у запиті до бази
  не працював би. У коді C# тип лишається `decimal`, змінюється тільки спосіб зберігання.
- Після `dotnet ef database update` відкрив `repairs.db` і перевірив таблицю: стовпці
  збігаються з властивостями, `Price` і `PartsCost` мають тип REAL, дати - TEXT,
  `Problem` і `CompletedOn` - NULL, бо в моделі вони зі знаком питання.
- Засоби `dotnet-ef` і `dotnet-aspnet-codegenerator` поставив у локальний маніфест
  `.config/dotnet-tools.json`, щоб версії були однакові на будь-якому комп'ютері.
  Версію dotnet-ef узяв 10.x, як і пакети EF Core.

Джерела:
- https://learn.microsoft.com/ef/core/
- https://learn.microsoft.com/ef/core/managing-schemas/migrations/
- https://learn.microsoft.com/ef/core/providers/sqlite/limitations
- https://learn.microsoft.com/dotnet/core/extensions/dependency-injection

## ЛР 4. Генератор сторінок

Генератор спершу відмовився працювати з повідомленням, що бракує пакета
`Microsoft.EntityFrameworkCore.Tools`. Я додав цей пакет (версія 10.*), і сторінки створились.

Генератор сам змінив `Program.cs`: дописав `AddInteractiveServerComponents()`,
`AddInteractiveServerRenderMode()` і рядки для сторінки помилок бази. Я повернув
`Program.cs` до попереднього стану, бо в проєкті навмисно немає інтерактивності, а
`UseMigrationsEndPoint` він поставив ще й не в ту гілку (для Production). Також генератор
зробив для `Status` звичайне текстове поле `InputText`, і проєкт не збирався: `InputText`
працює тільки з рядками. Замінив його на `InputSelect` зі списком значень `RepairStatus`.

Пояснення п'яти місць створеного коду:

1. **`@page "/repairs"`** - адреса сторінки. Генератор сам утворив множину від назви типу
   `Repair`, вийшло `repairs`, а решта сторінок - `repairs/create`, `repairs/edit` і т. д.
   Адресу я взяв з першого рядка `Index.razor`, а не вгадував.
2. **Немає `@rendermode`** - отже, сторінка відтворюється статично на сервері: сервер
   збирає готовий HTML і віддає браузеру, а далі вже нічого не чекає. Через це не працюють
   `@onclick` і `Paginator`, тому розбиття на сторінки я зробив звичайними посиланнями
   `repairs?page=2`.
3. **`@inject IDbContextFactory<RepairsContext> DbFactory`** - сторінка не створює фабрику
   сама, а отримує її від платформи. Фабрику я зареєстрував у `Program.cs` у ЛР 3
   (`AddDbContextFactory`), і платформа підставляє її сюди.
4. **`Items` у `QuickGrid`** - туди передається `IQueryable`, тобто ще не виконаний запит.
   Тому `OrderBy`, `Skip` і `Take` перетворюються на SQL з `ORDER BY ... LIMIT ... OFFSET`,
   і з бази читаються лише 10 записів поточної сторінки, а не вся таблиця.
5. **`EditForm` з `FormName` і `[SupplyParameterFromForm]`** - після надсилання форми
   платформа сама заповнює властивість `Repair` значеннями з полів. `FormName` ("create",
   "edit") потрібен, щоб відрізнити форму, якщо їх на сторінці кілька. Метод з
   `OnValidSubmit` викликається тільки тоді, коли перевірка пройшла, зберігає запис і
   через `NavigationManager.NavigateTo("/repairs")` повертає до переліку.

Чого створений код не враховує: підписи англійською (`DeviceName`, `PartsCost`), стан
показується назвою з enum (`InProgress`), немає перевірок (можна зберегти порожню назву
або дату завершення раніше дати прийому), немає сортування й пошуку. Це виправляю в
наступних роботах.

Записи вніс справжні (17 ремонтів з вересня по грудень), перевірив створення,
редагування, видалення і перехід між сторінками.

Джерела:
- https://learn.microsoft.com/aspnet/core/fundamentals/tools/dotnet-aspnet-codegenerator
- https://learn.microsoft.com/aspnet/core/blazor/components/quickgrid
- https://learn.microsoft.com/aspnet/core/blazor/fundamentals/routing

## ЛР 5. Власний компонент

- Компонент `Components/RepairCard.razor` - картка одного ремонту: назва пристрою,
  позначка стану, опис несправності, дати, вартість і гарантія.
- `Repair` - параметр даних, позначений `[Parameter, EditorRequired]`: без нього картці
  нема чого показувати. `EditorRequired` дає лише попередження в середовищі розробки, під
  час роботи застосунок він не зупиняє.
- `Caption` і `ShowDetails` - параметри вигляду. Вони не обов'язкові, тому без
  `EditorRequired`, а `ShowDetails` має типове значення `true`.
- Картку використав на двох сторінках: у `Details.razor` повна картка з підписом
  «Подробиці запису», у `Delete.razor` - коротка (`ShowDetails="false"`) з підписом
  «Перевірте, що видаляєте». Раніше на обох сторінках була однакова розмітка `<dl>` з
  вісьмома парами «підпис - значення», тепер вона описана в одному місці.
- `= default!` означає: значення зараз немає, але я знаю, що його передадуть, тому не
  треба попереджати. Знак `?` у типі навпаки дозволяє відсутність значення.
- Стан ремонту на картці показую українською через метод розширення
  `RepairStatusExtensions.ToUkrainian()`, а колір позначки залежить від стану.
- До `Components/_Imports.razor` додав `@using Repairs.Models`, інакше компоненти не
  бачать тип `Repair`.

Джерела:
- https://learn.microsoft.com/aspnet/core/blazor/components/
- https://learn.microsoft.com/aspnet/core/mvc/views/razor
