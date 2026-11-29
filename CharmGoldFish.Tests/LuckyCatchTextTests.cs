using CharmGoldFish.Domain;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CharmGoldFish.Tests
{
	[TestClass]
	public class LuckyCatchTextTests
	{
		[TestMethod]
		public void Describe_NamesTheChanceAndTheFullPrice()
		{
			Assert.AreEqual(
				"In your pocket: 20% chance to duplicate valuables you find first. The fish pays their value.",
				LuckyCatchText.Describe(20f, 100f));
		}

		[TestMethod]
		public void Describe_NamesAPartialPrice()
		{
			Assert.AreEqual(
				"In your pocket: 12.5% chance to duplicate valuables you find first. The fish pays 50% of their value.",
				LuckyCatchText.Describe(12.5f, 50f));
		}

		[TestMethod]
		public void Describe_SaysNothingAboutAPriceWhenCopiesAreFree()
		{
			Assert.AreEqual(
				"In your pocket: 20% chance to duplicate valuables you find first.",
				LuckyCatchText.Describe(20f, 0f));
		}
	}
}
