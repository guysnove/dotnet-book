-- A second table, and a link between the two.
CREATE TABLE Projects (
    Id    INTEGER PRIMARY KEY,
    Name  TEXT NOT NULL UNIQUE
);
INSERT INTO Projects (Name) VALUES ('Office move'), ('Quarterly report'), ('Team events');

-- Each task may belong to one project: ProjectId points at Projects.Id.
ALTER TABLE Tasks ADD COLUMN ProjectId INTEGER REFERENCES Projects (Id);

UPDATE Tasks SET ProjectId = 2 WHERE Title = 'Write report';
UPDATE Tasks SET ProjectId = 1 WHERE Title IN ('Call supplier', 'Renew licence');
UPDATE Tasks SET ProjectId = 3 WHERE Title = 'Plan team lunch';

SELECT * FROM Projects;
SELECT Id, Title, ProjectId FROM Tasks;
