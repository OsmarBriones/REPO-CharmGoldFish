using System.Globalization;

namespace CharmGoldFish.Domain
{
	/// <summary>The sentence the player reads while holding the Gold Fish, built from the settings in force.</summary>
	internal static class LuckyCatchText
	{
		internal static string Describe(float chancePercent, float wearPercent)
		{
			string power = $"In your pocket: {Number(chancePercent)}% chance to duplicate valuables you find first.";
			if (wearPercent <= 0f)
			{
				return power;
			}

			return wearPercent == 100f
				? power + " The fish pays their value."
				: power + $" The fish pays {Number(wearPercent)}% of their value.";
		}

		private static string Number(float value) => value.ToString("0.##", CultureInfo.InvariantCulture);
	}
}
