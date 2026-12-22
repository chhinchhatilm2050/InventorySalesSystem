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

## Order & Salse Flow

- **Orders (Shopkeeper)**
  - `/Orders` list, create, details, cancel (scoped to current shop).
  - Customer order with dynamic line items and status flow (`Pending`, `Confirmed`, `Completed`, `Cancelled`).
- **Sales (Shopkeeper)**
  - `/Sales` list, create direct sale, details/printable receipt (scoped to current shop).
  - Walk-in/customer sale with warehouse, line items, discount.
  - Stock validation, inventory deduction, and `SALE` movement logging in a transaction.
- **Order to Sale Conversion**
  - Convert from `/Orders/Details/{id}` by selecting a fulfilling warehouse.
  - Create sale + sale details linked to order, deduct stock, log movements, mark order `Completed`.
- **Shop Dashboard & Final Polish**
  - Shop dashboard KPI cards (total products, low stock, today's sales, pending orders).
  - Recent stock movements summary on dashboard.
  - Final role-based navigation polish and end-to-end verification.

## Notes

- Use the UI and SQL checks in DBeaver on the `InventorySalesSystem` database for verification.
