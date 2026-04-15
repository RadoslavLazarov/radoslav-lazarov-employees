# Employee Pair Finder

Finds the pair of employees who worked together on common projects for the longest time.

## Run

**Backend:** `cd backend/EmployeePairs.Api && dotnet run` → `http://localhost:5147`

**Frontend:** `cd frontend && cp .env.example .env && npm install && npm run dev` → `http://localhost:5173`

## CSV Format

```
EmpID, ProjectID, DateFrom, DateTo
143, 12, 2013-11-01, 2014-01-05
218, 10, 2012-05-16, NULL
```

`NULL` DateTo = still working (today). Multiple date formats supported.

## Sample Data

A sample CSV file is provided at `sample-data/employees.csv`. Upload it via the UI to verify the application works correctly. The expected result is employees **218** and **400** as the longest-working pair.
