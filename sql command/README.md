# Shop Item Management (C# Windows Forms + SQL Server)

A Windows Forms program that displays, inserts, updates and deletes items in the `Shop` table, using `DataTable`, `SqlDataAdapter` and `SqlCommandBuilder`.

## Requirements

- Visual Studio with a Windows Forms project
- SQL Server
- These lines at the top of the form:

```csharp
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
```

- A `SqlConnection` named `con`, declared inside the form class

## How it works

The program copies the `Shop` table into memory (`DataTable`), works on the copy, then sends the changes back to the database (`da.Update`). `try` and `catch` show an error message instead of letting the program crash.

## Database table

Example table (change the types if yours are different):

```sql
CREATE TABLE Shop
(
    ItemId   INT IDENTITY(1,1) PRIMARY KEY,
    ItemName NVARCHAR(100),
    Price    DECIMAL(10,2),
    Quantity INT
);
```

`ItemId` is created by the database (IDENTITY). It must be the primary key so that Update and Delete work.

## Form controls

| Control | Use |
|---|---|
| `txtItemId` | Item ID (for Update and Delete) |
| `txtItemName` | Item name |
| `txtPrice` | Price |
| `txtQuantity` | Quantity |
| `dataGridView1` | Shows the table |

Put each code block below inside the click event of its button.

## 1. Display

![Read button](images/read.jpeg)

**READ button:** loads the table and shows it in the grid. Here there are three items (ID 2, 3 and 4). Nothing in the database changes.

```csharp
// try: run the code; if an error happens, jump to catch
try
{
    // Table in memory
    DataTable dt = new DataTable();

    // Adapter runs the SELECT on the Shop table
    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Shop", con);

    // Fill the table with data from the database
    da.Fill(dt);

    // Show the data in the grid
    dataGridView1.DataSource = dt;
}
// catch: runs only if an error happened inside try
catch (Exception ex)
{
    // Show the error message
    MessageBox.Show(ex.Message);
}
```

## 2. Insert

![Add button](images/add.jpeg)

**ADD button:** `bariis`, price 34, quantity 3 is saved and the message **Item Added Successfully** appears. The new item got ID 5 although the Item ID box shows 6, because Insert ignores that box and the database creates the ID.

```csharp
try
{
    // Table in memory
    DataTable dt = new DataTable();

    // Adapter runs the SELECT on the Shop table
    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Shop", con);

    // Builder creates the INSERT command automatically
    SqlCommandBuilder cb = new SqlCommandBuilder(da);

    // Load the table and its columns
    da.Fill(dt);

    // Create a new empty row
    DataRow row = dt.NewRow();

    // Do NOT set ItemId, the database creates it (IDENTITY)
    row["ItemName"] = txtItemName.Text;   // item name
    row["Price"]    = txtPrice.Text;      // price
    row["Quantity"] = txtQuantity.Text;   // quantity

    // Add the row to the table (memory only)
    dt.Rows.Add(row);

    // Send the INSERT to the database
    da.Update(dt);

    // Reload the table so the new ItemId appears
    dt.Clear();
    da.Fill(dt);

    // Show the table in the grid
    dataGridView1.DataSource = dt;

    // Tell the user
    MessageBox.Show("Item Added Successfully");
}
// catch: runs only if an error happened inside try
catch (Exception ex)
{
    // Show the error message
    MessageBox.Show(ex.Message);
}
```

## 3. Update

![Update button](images/update.jpeg)

**UPDAT button:** type the ID (5) and the new values. The program finds item 5 with `Find()`, changes `bariis` to `suugo` (price 23, quantity 5) and shows **Updated Successfully**.

```csharp
// try: run the code; if an error happens, jump to catch
try
{
    // Table in memory
    DataTable dt = new DataTable();

    // Adapter runs the SELECT on the Shop table
    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Shop", con);

    // Builder creates the UPDATE command automatically
    SqlCommandBuilder cb = new SqlCommandBuilder(da);

    // Load the primary key so Find() works
    da.MissingSchemaAction = MissingSchemaAction.AddWithKey;

    // Fill the table with data from the database
    da.Fill(dt);

    // Find the item whose ItemId matches the textbox
    DataRow row = dt.Rows.Find(int.Parse(txtItemId.Text));

    // If the item exists
    if (row != null)
    {
        // Change the item name (from the textbox)
        row["ItemName"] = txtItemName.Text;

        // Change the price (from the textbox)
        row["Price"] = txtPrice.Text;

        // Change the quantity (from the textbox)
        row["Quantity"] = txtQuantity.Text;

        // Send the UPDATE to the database
        da.Update(dt);

        // Show the updated table in the grid
        dataGridView1.DataSource = dt;

        // Tell the user
        MessageBox.Show("Updated Successfully");
    }
    // If no item has this Id
    else
    {
        // Tell the user
        MessageBox.Show("Item Not Found");
    }
}
// catch: runs only if an error happened inside try
catch (Exception ex)
{
    // Show the error message
    MessageBox.Show(ex.Message);
}
```

## 4. Delete

![Delete button](images/delete.jpeg)

**DELET button:** only the ID is needed. Item 5 is found, marked with `row.Delete()`, removed from the database, and **Deleted Successfully** appears. The grid now shows only items 2, 3 and 4.

```csharp
// try: run the code; if an error happens, jump to catch
try
{
    // Table in memory
    DataTable dt = new DataTable();

    // Adapter runs the SELECT on the Shop table
    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Shop", con);

    // Builder creates the DELETE command automatically
    SqlCommandBuilder cb = new SqlCommandBuilder(da);

    // Load the primary key so Find() works
    da.MissingSchemaAction = MissingSchemaAction.AddWithKey;

    // Fill the table with data from the database
    da.Fill(dt);

    // Find the item whose ItemId matches the textbox
    DataRow row = dt.Rows.Find(int.Parse(txtItemId.Text));

    // If the item exists
    if (row != null)
    {
        // Mark the row as deleted (memory only)
        row.Delete();

        // Send the DELETE to the database
        da.Update(dt);

        // Show the updated table in the grid
        dataGridView1.DataSource = dt;

        // Tell the user
        MessageBox.Show("Deleted Successfully");
    }
    // If no item has this Id
    else
    {
        // Tell the user
        MessageBox.Show("Item Not Found");
    }
}
// catch: runs only if an error happened inside try
catch (Exception ex)
{
    // Show the error message
    MessageBox.Show(ex.Message);
}
```
