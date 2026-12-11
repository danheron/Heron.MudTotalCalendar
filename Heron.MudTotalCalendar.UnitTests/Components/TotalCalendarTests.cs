using System;
using System.Globalization;
using FluentAssertions;
using Heron.MudCalendar;
using Heron.MudTotalCalendar.UnitTests.Viewer.TestComponents.TotalCalendar;
using MudBlazor;
using MudBlazor.Extensions;

namespace Heron.MudTotalCalendar.UnitTests.Components;

[SetCulture("en-GB")]
public class TotalCalendarTests : BunitTest
{
    [Test]
    public void SimpleTest()
    {
        var cut = Context.Render<TotalCalendarTest>();

        cut.FindAll("div.mud-calendar").Count.Should().Be(1);
    }

    [Test]
    [SetCulture("en-US")]
    public void WeekStartSunday()
    {
        var cut = Context.Render<TotalCalendarTest>();
        var comp = cut.FindComponent<MudTotalCalendar<CalendarItem>>();
        
        comp.Render(parameters => parameters.Add(x => x.CurrentDay, new DateTime(2023, 2, 1)));

        var firstDayDate = comp.FindAll("div.mud-drop-zone")[0].Attributes["identifier"]!.TextContent;
        DateTime.Parse(firstDayDate, CultureInfo.InvariantCulture).DayOfWeek.Should().Be(DayOfWeek.Sunday);
    }

    [Test]
    public void ShowDayView()
    {
        var cut = Context.Render<TotalCalendarViewTest>();
        var comp = cut.FindComponent<MudTotalCalendar<CalendarItem>>();

        comp.FindComponent<EnumSwitch<CalendarView>>().Find("div").ClassList.Should().NotContain("d-none");
        comp.FindComponent<EnumSwitch<CalendarView>>().FindAll("button")[2].TextContent.Should().Be("Day");
    }
    
    [Test]
    public void ShowWeekView()
    {
        var cut = Context.Render<TotalCalendarViewTest>();
        var comp = cut.FindComponent<MudTotalCalendar<CalendarItem>>();

        comp.FindComponent<EnumSwitch<CalendarView>>().Find("div").ClassList.Should().NotContain("d-none");
        comp.FindComponent<EnumSwitch<CalendarView>>().FindAll("button")[1].TextContent.Should().Be("Week");
    }
    
    [Test]
    public void CellClick()
    {
        var cut = Context.Render<TotalCalendarEventsTest>();
        var comp = cut.FindComponent<MudTotalCalendar<CalendarItem>>();
        var textField = cut.FindComponent<MudTextField<string>>();
        
        // Month View
        comp.Render(parameters => parameters.Add(x => x.CurrentDay, new DateTime(2023, 1, 1)));
        comp.Find("div.mud-drop-zone a").Click();
        textField.Instance.GetState(x => x.Text).Should().Be("26");
        
        // Week View
        comp.Render(parameters => parameters
            .Add(x => x.View, CalendarView.Week)
            .Add(x => x.CurrentDay, new DateTime(2023, 1, 13)));
        comp.Find("div.mud-cal-week-layer a").Click();
        textField.Instance.GetState(x => x.Text).Should().Be("9");
        
        // Day View
        comp.Render(parameters => parameters
            .Add(x => x.View, CalendarView.Day)
            .Add(x => x.CurrentDay, new DateTime(2023, 1, 8)));
        comp.Find("div.mud-cal-week-layer a").Click();
        textField.Instance.GetState(x => x.Text).Should().Be("8");
    }
}