# Code Generator
A small Windows tool that connects to a SQL Server database and generates C# data access and business layer code for its tables.
Built with C# and Windows Forms.

## Why
Writing the same data access and business classes for every table is repetitive. I wrote this to generate that boilerplate from the table structure, as a way to practice layered design and working with database metadata.

## How it works
1. Pick a SQL Server database on the select-database screen.
2. Choose a table.
3. The tool reads the columns and generates matching C# code for the data access and business layers.

## Structure
```
BusinessLayer/   generation logic for business and data access code
DataAccess/      reads database and table metadata
frmSelectDatabase / frmMain   the two screens
```

## Getting started
1. Clone the repo.
2. Open `CodeGenerator.sln` in Visual Studio and build.
3. Set your SQL Server connection in `ConnectionSettings.config`, then run.

## Notes
The generated code follows the 3-tier style I learned on the ProgrammingAdvices roadmap. Review generated code before using it in a real project.

## Author
Ahmad AbdulRahim
