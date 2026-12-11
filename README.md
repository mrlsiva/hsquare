# H Square Real Estate – Layout Sales Manager
ASP.NET Core 8 MVC + Entity Framework Core + SQL Server, built from the **H_Square_-_Eswar_Nager.xlsx** workbook.

## Run it
1. Install the .NET 8 SDK and SQL Server (or Express / LocalDB).
2. Edit `ConnectionStrings:DefaultConnection` in `appsettings.json`.
3. `dotnet run` and open the site. With `Database:AutoCreate = true` the database/tables are created and the
   workbook's existing rows are loaded on first start.
4. **Login:** `admin` / `Admin@123` (change it under *user menu ▸ Change password*, or change `DefaultAdmin` in appsettings before the first run).

Upgrading an earlier copy? The app adds the broker and multi-layout tables/columns automatically when `Database:AutoCreate` is enabled.

Prefer SQL scripts? Set `Database:AutoCreate` to `false`, run `Database/01_Schema.sql` then `02_SeedData.sql`, then `dotnet run`.

## Roles
| Role | Access |
|---|---|
| Admin | All layouts and administration screens, including users, brokers and commissions |
| Accountant | Selected-layout finance screens, plots, sales, receipts, expenses, owner payments, project funding and reports |
| Broker | Separate login; can view only their assigned customers, customer payment details, own commissions and commission payment history |

## Income & Expense report (Reports menu)
Filters: date range, type (income/expense), category, payment mode, customer, free-text search, and an option to include owner (land) payments as expense.
Shows totals, by-category and by-month summaries and full detail. Export: **CSV, Excel (.xls), standalone HTML, Print/PDF** – all honour the current filters.
Income = customer receipts (refunds negative); Expense = Expenses sheet (+ owner payments if ticked).

## One plot = one customer
* Customer form lists only free plots (not assigned to another customer, not Sold / Cancelled / On Hold).
* Server-side check rejects a plot already assigned to another customer or already booked/sold to someone else.
* A unique database index (`UX_Customer_PlotId`) enforces it even if two people save at the same moment.
* Assigning a plot marks it *Reserved*; changing/removing it releases it back to *Available*.
* The Sales screen applies the same rule.


## Multi-layout, broker and commission modules

This version supports multiple layouts. Admin users maintain layouts under **Layout Master**. After login, Admin/Accountant selects a layout; the administration dashboard and layout-owned records are scoped to that selected Layout ID. Use **Switch Layout** to change projects.

### Broker workflow
- Admin creates a broker under **Broker Master** and sets the broker login username and temporary password.
- Admin assigns the broker to customer records using the optional Broker field. Leave it blank for a Direct Customer. Broker users creating customers are automatically assigned to their own Broker ID.
- Admin records a plot sale, then creates a plot-wise commission under **Broker Commission**. Choose Percentage or Fixed; the calculated commission is saved with the plot sale, plot, customer and broker.
- Use Record Payment for full or partial payments. The application prevents paying more than the pending amount. Admin can view the payment history.
- Brokers sign in separately and can see only their customers, those customers' payment details, their commissions and commission payment history.

### Database tables
The existing workbook tables are retained for compatibility. `PropertyLayout` is the Layouts master; `AppUser` is Users; `Broker`, `Plot`, `Customer`, `CustomerTransaction`, `PlotSale`, `BrokerCommission`, `BrokerCommissionPayment`, `OwnerPayment` and `Expense` cover the requested tables. `FinancePerson` and `FinanceTransaction` together provide the Project Funding ledger. Every layout-owned record carries `LayoutId`.

### Upgrade / run
- For an existing database, back it up first, then start the application with `Database:AutoCreate` enabled so the idempotent upgrade runs, or execute `Database/03_MultiLayoutBrokerUpgrade.sql`. Existing rows are assigned to Layout ID 1 by the upgrade script. `01_Schema.sql` is for a new database.
- On a fresh database, `Database:AutoCreate=true` creates the EF Core schema and seeds the initial `H Square Layout`.
- Change the default Admin password immediately after first login. Create broker logins from Broker Master; do not share Admin credentials.
