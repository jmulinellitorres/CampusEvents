using CampusEvents.Data;
using CampusEvents.Models;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CampusEvents.Tests;

public class DevelopmentSeedTests
{
	private const string SeedOwnerId = "seed-organizer-001";
	private const string OtherOwnerId = "existing-organizer";
	private const string SampleTitle = "Library Research Night";
	private static readonly DateTime ExistingStart = new(2030, 1, 15, 18, 0, 0);

	[Theory]
	[InlineData(false, false)]
	[InlineData(true, false)]
	[InlineData(false, true)]
	public async Task SeedAsync_IsIdempotentWithEmptyAndPartialDevelopmentData(
		bool hasOtherOwnerEvent, bool hasSeedEvent)
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		int? existingCategoryId = null;
		int? otherEventId = null;
		int? seedEventId = null;

		if (hasOtherOwnerEvent || hasSeedEvent)
		{
			await using var setup = database.CreateContext();
			var category = new Category { Name = "Academic" };
			Event? otherEvent = null;
			if (hasOtherOwnerEvent)
			{
				var otherOwner = new ApplicationUser { Id = OtherOwnerId, DisplayName = "Existing organizer" };
				otherEvent = ExistingEvent(otherOwner, category, "Existing other-owner location");
				setup.Events.Add(otherEvent);
			}

			Event? seedEvent = null;
			if (hasSeedEvent)
			{
				var seedOwner = new ApplicationUser { Id = SeedOwnerId, DisplayName = "Existing seed organizer" };
				seedEvent = ExistingEvent(seedOwner, category, "Existing seed location");
				setup.Events.Add(seedEvent);
			}

			await setup.SaveChangesAsync();
			existingCategoryId = category.Id;
			otherEventId = otherEvent?.Id;
			seedEventId = seedEvent?.Id;
		}

		var first = await InitializeAndReadAsync(database);
		var second = await InitializeAndReadAsync(database);

		Assert.Equal(new[] { "Academic", "Career", "Social" }, first.Categories.Select(category => category.Name));
		Assert.Equal(new[] { SeedOwnerId }, first.Owners.Where(id => id == SeedOwnerId));
		Assert.Equal(
			new[] { "Alumni Panel Archive", "Career Networking Lunch", SampleTitle, "Outdoor Movie Night", "Welcome Mixer Planning Draft" },
			first.Events.Where(item => item.Owner == SeedOwnerId).Select(item => item.Title).OrderBy(title => title));
		if (existingCategoryId.HasValue)
		{
			Assert.Equal(existingCategoryId.Value, first.Categories.Single(category => category.Name == "Academic").Id);
		}

		var otherEvents = first.Events.Where(item => item.Owner != SeedOwnerId);
		if (hasOtherOwnerEvent)
		{
			var otherEvent = Assert.Single(otherEvents);
			Assert.Equal(EventStatus.Draft, otherEvent.Status);
			Assert.Equal((otherEventId!.Value, OtherOwnerId, SampleTitle, "Existing other-owner location", ExistingStart),
				(otherEvent.Id, otherEvent.Owner, otherEvent.Title, otherEvent.Location, otherEvent.Start));
		}
		else
		{
			Assert.Empty(otherEvents);
		}

		var library = first.Events.Single(item => item.Owner == SeedOwnerId && item.Title == SampleTitle);
		if (hasSeedEvent)
		{
			Assert.Equal((seedEventId!.Value, "Existing seed location", ExistingStart),
				(library.Id, library.Location, library.Start));
		}
		else
		{
			Assert.Equal("Main Library, Room 204", library.Location);
		}

		Assert.Equal(first.Categories, second.Categories);
		Assert.Equal(first.Owners, second.Owners);
		Assert.Equal(first.Events, second.Events);
	}

	private static async Task<SeedSnapshot> InitializeAndReadAsync(IsolatedSqlServerDatabase database)
	{
		await using (var context = database.CreateContext())
		{
			await DbInitializer.SeedAsync(context, TimeProvider.System);
		}

		await using var read = database.CreateContext();
		return new SeedSnapshot(
			await read.Categories.OrderBy(category => category.Name)
				.Select(category => new CategorySnapshot(category.Id, category.Name)).ToArrayAsync(),
			await read.Users.OrderBy(user => user.Id).Select(user => user.Id).ToArrayAsync(),
			await read.Events.OrderBy(item => item.Id).Select(item => new EventSnapshot(
				item.Id, item.OrganizerId, item.Title, item.Location, item.StartDateTime, item.Status)).ToArrayAsync());
	}

	private static Event ExistingEvent(ApplicationUser owner, Category category, string location) => new()
	{
		Organizer = owner,
		Category = category,
		Title = SampleTitle,
		Description = "Existing Development event",
		Location = location,
		StartDateTime = ExistingStart,
		EndDateTime = ExistingStart.AddHours(2),
		Capacity = 25,
		Status = EventStatus.Draft,
		CreatedAt = ExistingStart.AddDays(-10)
	};

	private sealed record CategorySnapshot(int Id, string Name);
	private sealed record EventSnapshot(int Id, string Owner, string Title, string Location, DateTime Start, EventStatus Status);
	private sealed record SeedSnapshot(CategorySnapshot[] Categories, string[] Owners, EventSnapshot[] Events);
}
