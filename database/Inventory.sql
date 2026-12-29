CREATE TABLE dbo.Inventory
(
    [Stock Number] nchar(10) NOT NULL PRIMARY KEY,
    [Item Name] nchar(10) NOT NULL,
    [Quantity] int NOT NULL,
    [Description] nchar(10) NULL,
    [Unit Price] money NOT NULL,
    [Department] nchar(10) NOT NULL
);
