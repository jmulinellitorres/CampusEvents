namespace CampusEvents.Services;

public sealed class ApplicationTimeProvider : TimeProvider
{
	private readonly TimeProvider _clock;
	private readonly TimeZoneInfo _applicationTimeZone;

	public ApplicationTimeProvider(
			TimeProvider clock,
			TimeZoneInfo applicationTimeZone)
	{
		_clock = clock;
		_applicationTimeZone = applicationTimeZone;

		if (_applicationTimeZone.SupportsDaylightSavingTime)
		{
			throw new InvalidOperationException(
					"The current application-time policy requires a time zone without daylight-saving adjustments.");
		}
	}

	public override TimeZoneInfo LocalTimeZone =>
			_applicationTimeZone;

	public override DateTimeOffset GetUtcNow() =>
			_clock.GetUtcNow();

	public override long GetTimestamp() =>
			_clock.GetTimestamp();

	public override long TimestampFrequency =>
			_clock.TimestampFrequency;

	public override ITimer CreateTimer(
			TimerCallback callback,
			object? state,
			TimeSpan dueTime,
			TimeSpan period)
	{
		return _clock.CreateTimer(
				callback, state, dueTime, period);
	}
}