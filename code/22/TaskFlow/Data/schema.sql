-- TaskFlow's first table. One row per task.
CREATE TABLE Tasks (
    Id        INTEGER PRIMARY KEY,                -- a unique number for each row
    Title     TEXT    NOT NULL,                   -- required
    Priority  TEXT    NOT NULL DEFAULT 'Medium'
              CHECK (Priority IN ('High', 'Medium', 'Low')),
    Due       TEXT,                               -- 'YYYY-MM-DD', or NULL: no due date
    Done      INTEGER NOT NULL DEFAULT 0,         -- 0 = to do, 1 = done
    Notes     TEXT
);
