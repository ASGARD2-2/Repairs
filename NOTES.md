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
