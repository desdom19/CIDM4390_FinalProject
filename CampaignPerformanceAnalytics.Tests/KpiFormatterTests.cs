using System.Globalization;
using CampaignPerformanceAnalytics.Services;
using Xunit.Abstractions;

namespace CampaignPerformanceAnalytics.Tests;

/// <summary>
/// Pure unit tests of KpiFormatter; they touch no database. They sit in the "Test database"
/// collection only to share its VerificationReport. Expected text comes from the dashboard,
/// campaign-details and goal-alerts specs' tables.
/// </summary>
[Collection(TestDatabaseCollection.Name)]
public sealed class KpiFormatterTests(VerificationReport report, ITestOutputHelper output)
{
    // A decimal can't be an attribute argument, so money inputs are written as invariant-culture text.
    [Theory]
    [InlineData("1234567.5", "$1,234,567.50")]
    [InlineData("0", "$0.00")]
    public void Money_is_dollars_with_commas_and_two_decimals(string input, string expected)
    {
        var value = decimal.Parse(input, CultureInfo.InvariantCulture);
        Check("01", $"Money {input}", expected, KpiFormatter.Money(value));
    }

    [Theory]
    [InlineData(0L, "0")]
    [InlineData(4995183L, "4,995,183")]
    public void Count_is_a_whole_number_with_commas(long input, string expected) =>
        Check("01", $"Count {input}", expected, KpiFormatter.Count(input));

    // ROI inputs are written as invariant-culture text too; null stands for "no ROI" (total spend is 0).
    [Theory]
    [InlineData("0.813640", "81.4%")]
    [InlineData("0.81350", "81.4%")]     // a midpoint rounds away from zero
    [InlineData("-0.12345", "-12.3%")]   // a loss keeps its minus sign
    [InlineData("-0.0004", "0.0%")]      // rounds to zero: never "-0.0%"
    [InlineData(null, "N/A (spend is 0)")]
    public void Roi_is_a_percentage_with_one_decimal(string? input, string expected)
    {
        decimal? value = input is null ? null : decimal.Parse(input, CultureInfo.InvariantCulture);
        Check("02", $"ROI {input ?? "null"}", expected, KpiFormatter.Roi(value));
    }

    // Dates are written as yyyy-MM-dd text, since a DateOnly can't be an attribute argument. Expected text
    // comes from the campaign-details spec's table; a one-day Campaign still shows both dates.
    [Theory]
    [InlineData("2026-09-01", "2026-09-30", "Sep 1, 2026 – Sep 30, 2026")]
    [InlineData("2026-12-31", "2027-01-01", "Dec 31, 2026 – Jan 1, 2027")]
    [InlineData("2026-09-01", "2026-09-01", "Sep 1, 2026 – Sep 1, 2026")]
    public void Date_range_is_both_dates_joined_by_an_en_dash(string start, string end, string expected)
    {
        var startDate = DateOnly.ParseExact(start, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        var endDate = DateOnly.ParseExact(end, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        Check(ReportFeature.CampaignDetails, "01", $"Date range {start} to {end}", expected,
            KpiFormatter.DateRange(startDate, endDate));
    }

    // ROI Goal inputs are invariant-culture text; null stands for a Campaign with no ROI Goal set.
    // Expected text comes from the campaign-details spec's table.
    [Theory]
    [InlineData(null, "Not set")]
    [InlineData("0.25", "25.0%")]
    [InlineData("-0.1", "-10.0%")]
    [InlineData("0", "0.0%")]
    public void Roi_Goal_is_Not_set_or_a_percentage_with_one_decimal(string? input, string expected)
    {
        decimal? value = input is null ? null : decimal.Parse(input, CultureInfo.InvariantCulture);
        Check(ReportFeature.CampaignDetails, "02", $"ROI Goal {input ?? "null"}", expected, KpiFormatter.RoiGoal(value));
    }

    // The Set ROI Goal field's starting text: the Goal as a percentage to one decimal, with no % sign and no
    // commas (so it can be saved again unchanged), or empty when there is no Goal. From the goal-alerts spec.
    [Theory]
    [InlineData("0.500", "50.0")]
    [InlineData("0.753", "75.3")]
    [InlineData("-0.100", "-10.0")]
    [InlineData("-1.000", "-100.0")]
    [InlineData("10.000", "1000.0")]   // no comma: "1,000.0" would be refused as not a number
    [InlineData("0.000", "0.0")]
    [InlineData(null, "")]             // no Goal: empty, never 0
    public void Roi_Goal_entry_is_a_percentage_to_one_decimal_or_empty(string? input, string expected)
    {
        decimal? value = input is null ? null : decimal.Parse(input, CultureInfo.InvariantCulture);
        Check(ReportFeature.GoalAlerts, "02", $"ROI Goal entry {input ?? "null"}", expected, KpiFormatter.RoiGoalEntry(value));
    }

    /// <param name="sourceTicket">The dashboard-kpi-tiles ticket whose behaviour the test covers, e.g. "01".</param>
    private void Check(string sourceTicket, string title, string expected, string actual) =>
        Check(ReportFeature.DashboardKpiTiles, sourceTicket, title, expected, actual);

    /// <param name="sourceTicket">The ticket, in <paramref name="feature"/>'s folder, whose behaviour the test covers.</param>
    private void Check(ReportFeature feature, string sourceTicket, string title, string expected, string actual)
    {
        var checks = report.StartTest(feature, sourceTicket, $"Formatter: {title}", output);
        checks.Equal("display text", expected, actual);
        checks.AssertAll();
    }
}
