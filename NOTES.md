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
