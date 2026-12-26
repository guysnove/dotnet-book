-- Sunny Shop database: two tables, linked by product id.
CREATE TABLE products (id INTEGER PRIMARY KEY, name TEXT, price REAL);
CREATE TABLE orders (id INTEGER PRIMARY KEY, product_id INTEGER, quantity INTEGER);

INSERT INTO products VALUES (1, 'Umbrella', 18.50), (2, 'Sunglasses', 24.00), (3, 'Water bottle', 9.99);
INSERT INTO orders VALUES (1001, 2, 3), (1002, 3, 1);
