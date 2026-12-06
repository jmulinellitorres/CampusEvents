using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Text;
using CampusEvents.Models;
using CampusEvents.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CampusEvents.Data;

public static class AdministratorBootstrap
{
	public static async Task<int> RunAsync(IServiceProvider services)
	{
		if (Console.IsInputRedirected)
		{
			Console.Error.WriteLine("An interactive terminal is required.");
			return 1;
		}

		using var scope = services.CreateScope();

		var context = scope.ServiceProvider
				.GetRequiredService<ApplicationDbContext>();

		var userManager = scope.ServiceProvider
				.GetRequiredService<UserManager<ApplicationUser>>();

		var roleManager = scope.ServiceProvider
				.GetRequiredService<RoleManager<IdentityRole>>();

		var connection = context.Database.GetDbConnection();

		Console.WriteLine("CEMS Administrator Bootstrap");
		Console.WriteLine($"Server: {connection.DataSource}");
		Console.WriteLine($"Database: {connection.Database}");

		Console.Write("Type BOOTSTRAP to confirm the target: ");

		if (Console.ReadLine() != "BOOTSTRAP")
		{
			Console.WriteLine("Operation cancelled.");
			return 1;
		}

		try
		{
			if (await roleManager.RoleExistsAsync(RoleNames.Administrator))
			{
				var administrators = await userManager.GetUsersInRoleAsync(
						RoleNames.Administrator);

				if (administrators.Count > 0)
				{
					Console.WriteLine("An Administrator already exists.");
					return 1;
				}
			}

			Console.Write("Administrator email: ");
			var email = ReadPassword().Trim();

			if (string.IsNullOrWhiteSpace(email) ||
					!new EmailAddressAttribute().IsValid(email))
			{
				Console.Error.WriteLine("Invalid email address.");
				return 1;
			}

			Console.Write("Display name: ");
			var displayName = Console.ReadLine()?.Trim();

			if (string.IsNullOrWhiteSpace(displayName))
			{
				Console.Error.WriteLine("Display name is required.");
				return 1;
			}

			Console.Write("Password: ");
			var password = ReadPassword();

			Console.Write("Confirm password: ");
			var confirmation = ReadPassword();

			if (password.Length < 12 || password != confirmation)
			{
				Console.Error.WriteLine(
						"Passwords must match and contain at least 12 characters.");

				return 1;
			}

			await using var transaction =
					await context.Database.BeginTransactionAsync(
							IsolationLevel.Serializable);

			foreach (var roleName in new[]
			{
								RoleNames.Administrator,
								RoleNames.Organizer
						})
			{
				if (!await roleManager.RoleExistsAsync(roleName))
				{
					EnsureSucceeded(
							await roleManager.CreateAsync(
									new IdentityRole(roleName)));
				}
			}

			var existingAdministrators =
					await userManager.GetUsersInRoleAsync(
							RoleNames.Administrator);

			if (existingAdministrators.Count > 0)
			{
				Console.Error.WriteLine("An Administrator already exists.");
				return 1;
			}

			if (await userManager.FindByEmailAsync(email) is not null ||
					await userManager.FindByNameAsync(email) is not null)
			{
				Console.Error.WriteLine(
						"The account already exists. No changes were made.");

				return 1;
			}

			var user = new ApplicationUser
			{
				UserName = email,
				Email = email,
				DisplayName = displayName
			};

			EnsureSucceeded(
					await userManager.CreateAsync(user, password));

			EnsureSucceeded(
					await userManager.AddToRoleAsync(
							user,
							RoleNames.Administrator));

			await transaction.CommitAsync();

			Console.WriteLine("Administrator created successfully.");

			return 0;
		}
		catch (Exception)
		{
			Console.Error.WriteLine(
					"Administrator bootstrap failed. Review the target and configuration before retrying.");

			return 1;
		}
	}

	private static void EnsureSucceeded(IdentityResult result)
	{
		if (result.Succeeded)
		{
			return;
		}

		foreach (var error in result.Errors)
		{
			Console.Error.WriteLine(error.Code);
		}

		throw new InvalidOperationException(
				"Identity operation failed.");
	}

	private static string ReadPassword()
	{
		var password = new StringBuilder();

		while (true)
		{
			var key = Console.ReadKey(intercept: true);

			if (key.Key == ConsoleKey.Enter)
			{
				Console.WriteLine();
				return password.ToString();
			}

			if (key.Key == ConsoleKey.Backspace)
			{
				if (password.Length > 0)
				{
					password.Length--;
				}

				continue;
			}

			if (!char.IsControl(key.KeyChar))
			{
				password.Append(key.KeyChar);
			}
		}
	}
}