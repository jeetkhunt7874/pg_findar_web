# PG Finder - Admin Panel (CE545 project)

## How to run
1. Open `pg_findar_web.slnx` in Visual Studio and press **F5** (needs SQL Server LocalDB, which ships with Visual Studio).
2. On the first admin request the app creates the `pg_findar_db` database, the 4 tables and demo data
   (same schema as `Database/pg_findar_db.sql`).
   | Admin ID / Email | Password |
   |---|---|
   | `admin` or `admin@pgfinder.com` | `Admin@123` (or `admin123`) |
   | `p.kapur@pgfinder.com` | `Admin@123` |

   You are taken to `/Pages/Admin/Dashboard.aspx`. Normal users still sign in with their user credentials.

## Pages (match the Figma wireframes)
| Wireframe | Page |
|---|---|
| Admin Dashboard | `Pages/Admin/Dashboard.aspx` |
| All Users | `Pages/Admin/Users.aspx` |
| Property Management | `Pages/Admin/Properties.aspx` |
| All Bookings | `Pages/Admin/Bookings.aspx` |
| Review page | `Pages/Admin/Reviews.aspx` |
| Settings (sidebar link) | `Pages/Admin/Settings.aspx` |

Shared layout: `MasterPages/Admin.Master` + `css/admin.css`; reusable pager: `Controls/Pager.ascx`.

## Where each TSEE rubric item lives
| Rubric item | Where to point the examiner |
|---|---|
| Implementation of layouts | the 6 admin pages above + `Admin.Master` |
| Database connectivity | `Data/DbHelper.cs` (ADO.NET, parameterised), `Data/DbInitializer.cs`, `Repositories/*` - full CRUD on Users, Properties, Bookings, Reviews |
| OOP + collections | **Abstraction** `BaseEntity`, `BaseRepository<T>`, `AdminBasePage`; **Inheritance** `AppUser/PgProperty/PgBooking/PgReview : BaseEntity`, repositories : `BaseRepository<T>`, pages : `AdminBasePage`; **Polymorphism** overridden `StatusCssClass` per entity, `IRepository<T>`; **Encapsulation** private fields with validating setters (`AppUser.Email`, `PgReview.Rating`); **Collections** `List<T>`, `Dictionary<string,int>`, `SortedSet<int>`, LINQ |
| State management | **Session** admin identity + flash messages (`Helpers/AdminSession.cs`); **ViewState** grid page index and edit id (`AdminBasePage`); **Application** active sessions / page views / start time (`Global.asax`, shown on Settings); **QueryString** `?action=add`, `?status=Pending` |
| Version control | Git history in this repo (`git log --oneline`) |
