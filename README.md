# ANDtr Portal

A web application for ANDtr employees to search a dataset of medical device safety and recall notices,
collect the relevant ones into risk reviews, comment on them, and share the findings with customers.

Built with ASP.NET Core MVC (.NET 10), Entity Framework Core with SQLite, and ASP.NET Core Identity.

## Running it

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
cd ANDtr
dotnet run
```

Then open the address shown in the terminal (e.g. `http://localhost:5xxx`).

On first start the app creates `ANDtr/andtr.db`, applies the migrations and loads the notices from
`ANDtr/Data/FDAdataset.xlsx`. Nothing needs setting up by hand.

## Logging in

| Account | How to get one |
|---|---|
| Employee | `employee@andtr.test` / `Employee123!` (created on startup in Development, from `appsettings.Development.json`) |
| Customer | Use **Sign Up** on the home page. Every sign-up is a customer account. |

## What employees can do

- **Search**: keyword search across trade name, product code name, product description, firm, recall
  reason and recall number. All words must match. Filter by recall class and product code.
- **My Reviews**: create, edit and delete risk reviews. Add notices to a review from the search page.
  Comment on each notice, and remove notices again.
- **Share**: share a review with one or more customer accounts, or stop sharing it.
- **Customers**: see every customer account and which of your reviews they can see.
- **Report**: a printable report of a review (Print / Save as PDF from the browser).

## What customers can do

- **Shared with me**: see every review an employee has shared with them.
- **Review a shared review**: read its notices (full details included) and ANDtr's comments.
- **Comment**: add, and delete, their own comments on each notice. Customers never see another
  customer's comments, because one review can be shared with several companies.
- **Report**: print or save the shared review as a PDF.

Customers lose access as soon as an employee stops sharing the review.

## Project layout

| Folder | Contents |
|---|---|
| `ANDtr/Controllers` | `Home`, `Login` (sign up / log in / out), `Employee` (search, customers), `Review` (reviews, notices, comments, sharing, report), `Customer` (shared reviews, customer comments, report) |
| `ANDtr/Models` | Entities (`Product`, `RiskReview`, `ReviewNotice`, `Comment`, `ReviewShare`, `AppUser`), forms and view models |
| `ANDtr/Views` | Razor views, one folder per controller, plus shared partials |
| `ANDtr/Data` | `DatabaseContext`, the spreadsheet importer (`DbSeeder`) and the roles/employee seeder |
| `ANDtr/Migrations` | EF Core migrations |

## Changing the database

After changing an entity or `DatabaseContext`:

```bash
cd ANDtr
dotnet tool restore
dotnet ef migrations add DescribeTheChange
```

The migration is applied automatically the next time the app starts.
