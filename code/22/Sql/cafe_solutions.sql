-- 1. Drinks under 2.50, cheapest first
SELECT Name, printf('%.2f', PriceCents / 100.0) AS Price
FROM MenuItems
WHERE Category = 'Drink' AND PriceCents < 250
ORDER BY PriceCents;
-- 2. How many items in each category
SELECT Category, COUNT(*) AS Items
FROM MenuItems
GROUP BY Category
ORDER BY Category;
-- 3. Everything Ana has ordered
SELECT Orders.OrderedOn, MenuItems.Name, OrderLines.Quantity
FROM Orders
JOIN OrderLines ON OrderLines.OrderId = Orders.Id
JOIN MenuItems ON MenuItems.Id = OrderLines.MenuItemId
WHERE Orders.Customer = 'Ana'
ORDER BY Orders.OrderedOn, MenuItems.Name;
-- 4. The total of each order
SELECT Orders.Id, Orders.Customer,
       printf('%.2f', SUM(OrderLines.Quantity * MenuItems.PriceCents) / 100.0) AS Total
FROM Orders
JOIN OrderLines ON OrderLines.OrderId = Orders.Id
JOIN MenuItems ON MenuItems.Id = OrderLines.MenuItemId
GROUP BY Orders.Id
ORDER BY Orders.Id;
-- 5. The best seller (by quantity)
SELECT MenuItems.Name, SUM(OrderLines.Quantity) AS Sold
FROM OrderLines
JOIN MenuItems ON MenuItems.Id = OrderLines.MenuItemId
GROUP BY MenuItems.Id
ORDER BY Sold DESC
LIMIT 1;
-- 6. Items nobody has ordered yet
SELECT MenuItems.Name
FROM MenuItems
LEFT JOIN OrderLines ON OrderLines.MenuItemId = MenuItems.Id
WHERE OrderLines.Id IS NULL;
-- 7. Cakes go up by 10% (rounded to whole cents), then check
UPDATE MenuItems
SET PriceCents = CAST(ROUND(PriceCents * 1.10) AS INTEGER)
WHERE Category = 'Cake';
SELECT Name, printf('%.2f', PriceCents / 100.0) AS Price
FROM MenuItems
WHERE Category = 'Cake';
