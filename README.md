# Responsi Junior Project

Developer Team Performance Tracker (Windows Forms, C#) backed by PostgreSQL. Built for the Junior Project practical exam (Database Engineering and Object-Oriented Programming).

**Diffie Alfierie Iswanto**
24/533049/TK/59056

## Features

- Developer CRUD with Fulltime/Freelance status and many-to-many project assignment
- Performance score and salary calculated in PostgreSQL
- Project budget validation on developer inserts and edits
- Monochrome Windows Forms interface
- Abstract tracker form base with inherited UI and polymorphic data-loading overrides

## Calculation rules

- Fulltime score: `max(0, 10 × features − 5 × bugs)`.
- Freelance score: `max(0, 100 × (1 − 2 × bugs / (3 × features)))`; when features are zero, score is 0.
- Freelance salary is Rp 0. Fulltime total salary is assumed to be the Rp 5,000,000 base plus a per-feature amount: Rp 500,000 at score ≥ 80, Rp 400,000 at score 50–79.99, or Rp 250,000 below 50.
- For budget checks, each developer's salary is split evenly among their assigned projects. A save is rejected if any affected project's allocated salaries exceed its budget.

## Tech stack

- C# / .NET Framework 4.8 (Windows Forms)
- PostgreSQL 16 with PL/pgSQL functions
- [Npgsql](https://www.npgsql.org/) 8.x data provider (restored through NuGet)

## Getting started

1. Create a PostgreSQL database named `JunproDiffie`.
2. Run [`database.sql`](database.sql) against it to create or update the project/developer schema and install the calculation, listing, save, and delete functions.
3. Add project rows to the `project` table, including their budgets, before using the project dropdown.
4. Open `Diffie_ResponsiJunpro.sln` in Visual Studio and build (NuGet packages restore automatically).
5. If your PostgreSQL credentials differ, edit `connString` in `Diffie_ResponsiJunpro/Form1.cs`.

## Project layout

```
.
├── Diffie_ResponsiJunpro.sln
├── Diffie_ResponsiJunpro/      # Windows Forms project
├── docs/Worksheet.docx         # Practical exam worksheet
└── database.sql                # Schema and PostgreSQL functions
