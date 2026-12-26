# InventorySalesSystem

ASP.NET Core MVC multi-shop inventory and sales system using SQL Server (`InventorySalesSystem`).

## Requirements (What You Need)

- **.NET 8 SDK** installed.
- **SQL Server / SQL Server Express** running.
- A SQL Server database named **`InventorySalesSystem`** with the required tables.
- Correct connection string in `InventorySalesSystem/appsettings.json` (`ConnectionStrings:DefaultConnection`).
- Existing/seeded login accounts in the `Users` table:
  - **DeveloperAdmin** user (`Role = DeveloperAdmin`, `ShopId = NULL`)
  - **ShopOwner** or **Staff** user (`Role = ShopOwner` or `Staff`, `ShopId = <existing ShopId>`)
- User passwords must be stored as **ASP.NET Core Identity `PasswordHasher<User>`** hashes.
- At least one active shop in `Shops` for shop users.
- For current code, DB schema must match the app (multi-shop `ShopId` fields on shop-scoped tables). Do not drop existing data; align schema/migrate carefully.

## How to Run

```powershell
dotnet restore .\InventorySalesSystem.slnx
dotnet run --project .\InventorySalesSystem\InventorySalesSystem.csproj
```

Open the URL shown in terminal (example: `http://localhost:5xxx`).

## System Features & How to Use

### 1. Login / Logout
- Open `/Account/Login`.
- Enter email and password.
- After login:
  - `DeveloperAdmin` -> redirected to `/Admin` (Developer dashboard)
  - `ShopOwner` / `Staff` -> redirected to `/` (Shop dashboard)
- Use **Logout** from the top menu to sign out.

### 2. Developer Admin Features (Platform)
> Role required: `DeveloperAdmin`

#### Dashboard (`/Admin`)
- View platform summary: total shops, active/inactive shops, user counts.
- Use quick links to manage shops and users.

#### Shops Management (`/Admin/Shops`)
- **Create shop**: add shop name/phone/address and set active status.
- **Create initial owner (optional)**: when creating a shop, fill owner name/email/password to create a `ShopOwner` account.
- **Edit shop**: update shop profile.
- **Activate/Deactivate shop**: toggle shop status.
- **View shop users**: open the shop’s user list.

#### Users Management (`/Admin/Users`)
- **Create user**: select shop, role (`ShopOwner`/`Staff`), name, email, password.
- **Activate/Deactivate user**: enable/disable login access.

### 3. Shopkeeper Features (Shop Operations)
> Roles required: `ShopOwner` or `Staff`  
> Data is automatically scoped to your own `ShopId` (from login session).

#### Master Setup
- **Categories** (`/Categories`): create/edit/toggle active categories (name must be unique in the same shop).
- **Warehouses** (`/Warehouses`): create/edit/toggle active warehouses (code must be unique in the same shop).
- **Suppliers** (`/Suppliers`): create/edit/toggle active suppliers.
- **Customers** (`/Customers`): create/edit/view customer details (includes order/sale history).
- **Products** (`/Products`): create/edit/view details/toggle active products.
  - SKU must be unique in the same shop.
  - Category/Supplier must belong to the same shop.
  - Use search/category filter on product list.

#### Inventory
- **Stock View** (`/Inventories`): view stock by product and warehouse.
  - Filter by warehouse/product.
  - Use low-stock filter to see items at/below reorder level.
- **Adjust Stock** (`/Inventories/Adjust`): manually add/reduce stock.
  - Select product, warehouse, quantity change (+/-), and notes.
  - System updates inventory and records an `ADJUSTMENT` movement in one transaction.
  - Negative resulting stock is blocked.
- **Stock Movements** (`/InventoryMovements`): view read-only audit log.
  - Filter by product, warehouse, movement type, and date range.

#### Purchases (Stock In)
- **Purchases List** (`/Purchases`): view purchases and status.
- **Create Purchase** (`/Purchases/Create`):
  - Select supplier and warehouse.
  - Add one or more product lines (quantity, unit cost).
  - Save as pending purchase.
- **Purchase Details / Complete** (`/Purchases/Details/{id}`):
  - Review purchase lines and totals.
  - Click **Complete Purchase** to:
    - mark purchase as `Completed`
    - increase inventory stock in the selected warehouse
    - create `PURCHASE` inventory movement records
  - Completion runs in a database transaction.

#### Orders (Customer Orders)
- **Orders List** (`/Orders`): view orders and status.
- **Create Order** (`/Orders/Create`): select customer, add dynamic product lines, save as `Pending`.
- **Order Details** (`/Orders/Details/{id}`): review lines, **Cancel** order, or **Convert to Sale**.

#### Sales (Outbound)
- **Sales List** (`/Sales`): view sales.
- **Create Sale** (`/Sales/Create`): walk-in or customer sale with warehouse, dynamic line items, and discount.
  - Validates stock, deducts `Inventories`, and logs `SALE` movements in a transaction.
- **Sale Details** (`/Sales/Details/{id}`): printable receipt view.

#### Convert Order to Sale
- From `/Orders/Details/{id}`, choose a fulfilling warehouse in the same shop.
- Creates `Sales` + `SaleDetails` linked to the order, deducts stock, logs `SALE` movements, and marks the order `Completed`.

#### Shop Dashboard (`/`)
- KPI cards: Total Products, Low Stock Items, Today's Sales, Pending Orders.
- Low-stock alerts and recent stock movements scoped to the active shop.

#### Self-Service Shop Registration (`/Account/Register`)
- Creates a new `Shop` and its initial `ShopOwner` account in one transaction, then redirects to `/Account/Login`.
- Note: `DeveloperAdmin` accounts cannot be created from the UI; seed the first one directly in `Users` (`Role = 'DeveloperAdmin'`, `ShopId = NULL`, Identity-hashed password).

## Features To Complete (Phase 11–14 UI Polish)

- Design system theme (`wwwroot/css/site.css`), redesigned navbar/footer, `_Alerts.cshtml`, `_EmptyState.cshtml`.
- UI polish for dashboards, master setup lists, inventory views, create/edit forms, transaction forms, details/receipts, and auth pages.
- Full responsive and print verification.

## Notes

- Use the UI and SQL checks in DBeaver on the `InventorySalesSystem` database for verification.
