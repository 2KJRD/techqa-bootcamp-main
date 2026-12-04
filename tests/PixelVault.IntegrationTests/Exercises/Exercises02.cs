using System.ComponentModel.DataAnnotations;
using NUnit.Framework;
using PixelVault.Catalog.Domain;
using static RestAssured.Dsl;

namespace PixelVault.IntegrationTests.Exercises;

[TestFixture]
public class Exercises02 : CatalogApiTestBase
{
    /*
     * The three tests below call the same endpoint ({CatalogBaseUrl}/games/[gameId])
     * with a different game id, and verify the stock status of that game.
     * They only differ in the game id and the expected stock status.
     */
    [Test]
    public void GetGame6_VerifyStockStatus_ShouldBeOutOfStock()
    {
        Given()
            .PathParam("gameId", 6)
            .When()
            .Get($"{CatalogBaseUrl}/games/[gameId]")
            .Then()
            .AssertThat()
            .Body("$.stockStatus", NHamcrest.Is.EqualTo("OutOfStock"));
    }

    [Test]
    public void GetGame12_VerifyStockStatus_ShouldBeLowStock()
    {
        Given()
            .PathParam("gameId", 12)
            .When()
            .Get($"{CatalogBaseUrl}/games/[gameId]")
            .Then()
            .AssertThat()
            .Body("$.stockStatus", NHamcrest.Is.EqualTo("LowStock"));
    }

    [Test]
    public void GetGame20_VerifyStockStatus_ShouldBePreOrder()
    {
        Given()
            .PathParam("gameId", 20)
            .When()
            .Get($"{CatalogBaseUrl}/games/[gameId]")
            .Then()
            .AssertThat()
            .Body("$.stockStatus", NHamcrest.Is.EqualTo("PreOrder"));
    }

    /*
     * TODO: refactor the three tests above into a single parameterized test using [TestCase].
     * The test method should take the game id and the expected stock status as parameters.
     * Give every test case a readable name using TestName.
     */
    [TestCase(6, "OutOfStock", TestName = "Game 6 is Out of Stock")]
    [TestCase(12, "LowStock", TestName = "Game 12 is Low")]
    [TestCase(20, "PreOrder", TestName = "Game 20 is for Pre-Order")]
    public void Get_Game_And_Verify_Status(int ID, string status)
    {
    Given()
        .PathParam("gameId", ID)
        .When()
        .Get($"{CatalogBaseUrl}/games/[gameId]")
        .Then()
        .AssertThat()
        .Body("$.stockStatus", NHamcrest.Is.EqualTo(status));
    }


    /*
     * TODO: refactor the three tests above into a single parameterized test using [TestCaseSource].
     * Create a private static method named GameIdAndExpectedStockStatus that returns an IEnumerable<TestCaseData>,
     * with one TestCaseData object per test case. Give every test case a readable name using SetName().
     */

    [Test, TestCaseSource(nameof(GameAndStatus))]
    public void Alt_Get_Game_And_Verify_Status(int ID, string status)
    {
        Given()
        .PathParam("gameId", ID)
        .When()
        .Get($"{CatalogBaseUrl}/games/[gameId]")
        .Then()
        .AssertThat()
        .Body("$.stockStatus", NHamcrest.Is.EqualTo(status));
    }

    private static IEnumerable<TestCaseData> GameAndStatus()
    {
        yield return new TestCaseData(6, "OutOfStock").SetName("Game with ID 6 is Out Of Stock - using TestCaseSource");
        yield return new TestCaseData(12, "LowStock").SetName("Game with ID 12 is Low - using TestCaseSource");
        yield return new TestCaseData(20, "PreOrder").SetName("Game with ID 20 is Pre-Order - using TestCaseSource");
    }

}
