# MVC-Lab4

## MySQL and Entity Framework Core

The EF Core context maps the existing `fred_hire_a_boat` tables. The application does not create or migrate database tables.

Configure the connection string locally, without committing credentials. For development, use .NET user-secrets with the `ConnectionStrings:FredHireABoat` key, or set the `MYSQL_CONNECTION_STRING` environment variable. The connection string should point to the local database at `127.0.0.1:3306` when running against XAMPP.