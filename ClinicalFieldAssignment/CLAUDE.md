# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project

Student assignment system (מערכת שיבוץ) for clinical field internships. .NET Core 8 MVC with jQuery frontend, Hebrew RTL interface. Database: SQL Server (`InternClinicalFields`).

## Build & Run

Open `ClinicalFieldAssignment.csproj` in Visual Studio. No CLI SDK installed — build and run from VS only. Target: `net8.0-windows8.0`, x64.

## Architecture

### Routing
Custom `RouteTransformer` in `Program.cs` makes action default to controller name. Default route: `{controller=Home}/{action=Home}/{id?}`. A page at `/Student` maps to `StudentController.Student()`.

### Controllers
All controllers inherit `RootController`, which sets `Session`, `Configuration`, and `Logger` in `OnActionExecuting`. Return `View()` for pages, `Json()` for AJAX endpoints.

### Data Access
`DataAccess/DataAccess.cs` is a partial `internal` class managing `SqlConnection`. Entity-specific files extend it as partial classes (e.g., `DataAccess/Student.cs`). Uses Dapper with stored procedures — never inline SQL.

### Frontend Init Pattern
`wwwroot/js/shared/init.js` auto-discovers and calls `Init[PageName]()` on document ready based on the URL. For `/Student`, it calls `InitStudent()` from `wwwroot/js/student/student.js`. Each page has its own JS/CSS folder under `wwwroot/js/` and `wwwroot/css/`.

### Bundling
WebOptimizer bundles all `css/**/*.css` into `/css/bundle.css` and all `js/**/*.js` into `/js/bundle.js`. In development, individual lib files are loaded separately with Razor runtime compilation enabled.

### Authentication
Windows Authentication (Negotiate). No login flow — app assumes authenticated domain user.

### Libraries (client-side)
Bootstrap 5, jQuery + Unobtrusive AJAX, DataTables.NET (Hebrew locale), Tempus Dominus (date pickers, Hebrew locale), SweetAlert2, Choices.js, Font Awesome.

## Naming & Coding Conventions

- **ViewModels**: Always use a VM class (suffix `VM`) for the `@model` declaration in Views, even when the VM is empty or contains only one primitive property. Place in the entity's model folder (e.g., `Models/Student/StudentVM.cs`).
- **Models**: No "Model" suffix. File name = entity name (e.g., `Student.cs`).
- **DataAccess files**: Entity name only (e.g., `DataAccess/Student.cs`, not `StudentDA.cs`).
- **Stored procedures**: No underscores, camelCase after `sp` prefix (e.g., `spStudentGetAll`). Each SP in its own `.sql` file under `SQL/`.
- **Dapper usage**: No `DynamicParameters`. DA methods keep typed signatures; use anonymous objects internally for Dapper binding. Controller passes raw values (primitives or model objects).
- **Controller page actions**: Declare the ViewModel variable at the start of the action. `return View(vm)` must be the last line — all data fetching happens above it. For AJAX actions returning JSON, `return Json(...)` should also be the last line, with the result variable declared above.
- **Controller style**: Always use bracket-block `using (var da = ...) { }`, never `using var`.
- **AJAX pattern**: Use Unobtrusive AJAX forms (`data-ajax="true"`) instead of `$.ajax`. Place hidden forms at the start of the View, fill via jQuery, then `$('#form').submit()`.
- **AJAX callback naming**: Prefix callbacks with the page name to avoid collisions in the shared JS bundle. Format: `[PageName][Action]Success` / `[PageName][Action]Failure`. Example: on the Unit page, `frmUnitCoordInsert` → `data-ajax-success="UnitCoordinatorInsertSuccess"` and `data-ajax-failure="UnitCoordinatorInsertFailure"`. This is required because all `js/**/*.js` files are bundled into one file — duplicate global function names would override each other.
- **CRUD table pattern**: Wrap each CRUD table in a container `<div>` (e.g., `<div id="unitTableContainer">`). Render the table content as a **partial view** (e.g., `Views/Unit/UnitTable.cshtml`). Every CRUD action (Insert, Update, Delete) in the controller performs the DB operation, re-fetches the updated data, and returns `PartialView("PartialName", model)` instead of `Json(...)`. The AJAX form uses `data-ajax-update="#container"` to automatically replace the container content with the fresh server-rendered HTML — no client-side JSON-to-HTML rebuilding or success callbacks needed for the table refresh.
- **Partial view naming**: Do not use underscore prefix on partial view names (except layouts). E.g., `UnitTable.cshtml` not `_UnitTable.cshtml`.
- **Collection types**: Prefer `List<T>` over `IEnumerable<T>` for ViewModel properties and method return types when possible.
- **JavaScript variables**: Use `let` (or `const`) instead of `var`. Do not declare variables outside of functions — declare all page-scoped state as `let` variables inside `Init[PageName]()`, define internal helper functions as closures within it, and assign only the functions that must be global (AJAX callbacks) to `window` from inside `Init[PageName]()`. The `init.js` auto-discovery mechanism (`window["Init" + CurrentPage]()`) handles page-load execution, so no IIFEs or `$(function(){})` wrappers are needed in page JS files.
- **Views**: Prefer tag helpers (`asp-controller`, `asp-action`) and HTML helpers. Layout is RTL (`dir="rtl"`, `lang="he"`).
- **Inline table editing**: Prefer inline row editing over slide-down forms or modals for edit operations. Pre-render edit inputs (hidden with `cell-edit` class) alongside display elements (`cell-display` class) in each table cell — toggle visibility with show/hide instead of dynamically creating inputs in JS. Only one row editable at a time. Support Enter to save and Escape to cancel. For date columns, use Tempus Dominus date pickers — initialize them when entering edit mode and destroy them when editing ends.
- **Input text alignment**: Right-align text in inputs by default (Hebrew UI). Only left-align fields that exclusively contain English characters (e.g., email). Date pickers (Tempus Dominus) are wrapped in `dir="ltr"` containers, so they require an explicit `text-align: right` via the `.td-date-time-picker input` rule in `css/shared/tempus-dominus.css`.
- **Page header layout**: The page title (`<h4>`) is centered (`text-center`) on its own line. The add button sits below it, right-aligned via `d-flex justify-content-start` (start = right in RTL). Pattern: `<h4 class="fw-bold text-center mb-3">Title</h4><div class="d-flex justify-content-end mb-3"><button class="btn btn-rounded">...</button></div>`.
- **Editing panel buttons**: Save/Cancel buttons at the bottom of editing panels use the `btn-panel` class for uniform sizing. The button row uses `d-flex justify-content-center gap-3` for centered layout and `btn-row` for top margin. Pattern: `<div class="row btn-row"><div class="col d-flex justify-content-center gap-3"><button class="btn btn-primary btn-panel">...</button><button class="btn btn-secondary btn-panel">...</button></div></div>`.
- **Font Awesome icon spacing**: When placing a Font Awesome icon (`<i>`) before text inside an element, always include a space between the closing `</i>` tag and the text (e.g., `<i class="fas fa-plus me-1"></i> הוספה`, not `</i>הוספה`).
- **DataTables HTML classes**: Always include `table-bordered` in the class list for `<table>` elements used with DataTables. Standard classes: `table table-striped table-bordered w-100`.
- **No inline `<script>` in views**: Do not use `<script>` tags in `.cshtml` pages (except layout files). To pass server data to JS, render it as hidden HTML elements with `data-*` attributes (e.g., `<div style="display:none" data-value="@Model.Prop">`) and read them from JS. All JavaScript belongs in `.js` files under `wwwroot/js/`.
