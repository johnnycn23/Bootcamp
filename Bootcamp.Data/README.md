# Bootcamp.Data

## Running the `Scaffold-SQL.bat` Script

To scaffold the database context and models, you need to run the `Scaffold-SQL.bat` script. This script automates the Entity Framework Core scaffolding process.

### Steps to Run

1. **Open Visual Studio.**
2. **Open the Package Manager Console**
	- Go to `Tools` > `NuGet Package Manager` > `Package Manager Console`.

3. **Run the following command in the console:**
	- If write db, then `Start-Process -FilePath Bootcamp.Data\Scaffold-SQL.bat -ArgumentList "BootcampWriteContext"`
	- If read db, then `Start-Process -FilePath Bootcamp.Data\Scaffold-SQL.bat -ArgumentList "BootcampReadContext"`

4. **Wait for the process to complete.**  
The script will execute and generate or update the EF Core models and context based on your database.

### Notes

- Ensure you have the necessary permissions and prerequisites installed (such as EF Core tools).
- If you encounter issues, check the output window for error messages.
