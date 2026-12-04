using System.Linq;
using AllaganLib.GameSheets.Caches;
using AllaganLib.GameSheets.ItemSources;
using AllaganLib.GameSheets.Sheets;
using CriticalCommonLib.Services;
using InventoryToolsTesting.Tests.Abstract;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;

namespace InventoryToolsTesting.Tests
{
    [TestFixture]

    public class ItemRowTests : BaseTest
    {
        [Test]
        public void TestGatheringSources()
        {
            var itemSheet = Host.Services.GetRequiredService<ItemSheet>();
            //Earth Shard
            var earthShard = itemSheet.GetRow(5)!;
            var gatheringSources = earthShard.GetSourcesByCategory<ItemGatheringSource>(ItemInfoCategory.Gathering);
            Assert.AreEqual(4, gatheringSources.Count);
        }


    }
}
