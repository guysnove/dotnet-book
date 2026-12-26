-- Sunny Café: a small database for the practice exercises.
-- Prices are stored in cents (whole numbers), so sums are always exact.
CREATE TABLE MenuItems (
    Id          INTEGER PRIMARY KEY,
    Name        TEXT    NOT NULL UNIQUE,
    Category    TEXT    NOT NULL CHECK (Category IN ('Drink', 'Cake', 'Food')),
    PriceCents  INTEGER NOT NULL CHECK (PriceCents > 0)
);

CREATE TABLE Orders (
    Id        INTEGER PRIMARY KEY,
    Customer  TEXT NOT NULL,
    OrderedOn TEXT NOT NULL              -- 'YYYY-MM-DD'
);

CREATE TABLE OrderLines (
    Id          INTEGER PRIMARY KEY,
    OrderId     INTEGER NOT NULL REFERENCES Orders (Id),
    MenuItemId  INTEGER NOT NULL REFERENCES MenuItems (Id),
    Quantity    INTEGER NOT NULL CHECK (Quantity > 0)
);

INSERT INTO MenuItems (Name, Category, PriceCents) VALUES
    ('Tea', 'Drink', 180), ('Coffee', 'Drink', 220), ('Hot chocolate', 'Drink', 290),
    ('Lemon tart', 'Cake', 375), ('Carrot cake', 'Cake', 350), ('Toastie', 'Food', 550);

INSERT INTO Orders (Customer, OrderedOn) VALUES
    ('Ana', '2026-11-06'), ('Ben', '2026-11-06'), ('Ana', '2026-11-07');

INSERT INTO OrderLines (OrderId, MenuItemId, Quantity) VALUES
    (1, 2, 2), (1, 4, 1),             -- Ana: 2 coffees, 1 lemon tart
    (2, 1, 1), (2, 6, 1),             -- Ben: 1 tea, 1 toastie
    (3, 2, 1), (3, 5, 2);             -- Ana again: 1 coffee, 2 carrot cakes

SELECT COUNT(*) AS MenuItems FROM MenuItems;
