-- The SQL that each ITaskRepository method needs (Chapter 22).
-- Words starting with $ are parameters: the values are sent separately, never pasted in.
-- Try them in sqlite3 with:  .param set $id 2

-- GetAll(): unfinished first, then by due date, tasks without a date last
SELECT Id, Title, Priority, Due, Done, Notes
FROM Tasks
ORDER BY Done, Due IS NULL, Due;

-- Find(id)
SELECT Id, Title, Priority, Due, Done, Notes
FROM Tasks
WHERE Id = $id;

-- Add(input): the database chooses the new Id
INSERT INTO Tasks (Title, Priority, Due, Notes)
VALUES ($title, $priority, $due, $notes);
SELECT last_insert_rowid() AS NewId;

-- Update(id, input): false if changes() is 0
UPDATE Tasks
SET Title = $title, Priority = $priority, Due = $due, Notes = $notes
WHERE Id = $id;
SELECT changes() AS RowsChanged;

-- MarkDone(id): false if changes() is 0
UPDATE Tasks SET Done = 1 WHERE Id = $id;
SELECT changes() AS RowsChanged;
