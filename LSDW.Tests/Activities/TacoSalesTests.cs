using LSDW.Activities;
using LSDW.Drugs;
using LSDW.Leveling;
using LSDW.Services;
using LSDW.Tests.Fakes;

namespace LSDW.Tests.Activities;

/// <summary>
/// What a completed taco sale does when it reaches the bag.
/// </summary>
/// <remarks>
/// Only the empty-bag path is checkable headlessly: a real sale ends in
/// <c>ScriptHelper.WantedLevel</c> once the heat window trips, which is a GTA native.
/// </remarks>
[TestClass]
public sealed class TacoSalesTests
{
  [TestMethod]
  public void SellRandomDrug_EmptyBag_SellsNothing()
  {
    EventService events = new();
    FakeNotificationService notifications = new();
    TacoSales sales = new(events, notifications, new TacoHeatWindow(), new Progression(events), new PlayerStash());

    sales.SellRandomDrug();

    Assert.AreEqual(0, sales.Profit);
    Assert.IsEmpty(notifications.Tickers);
  }
}
