// CurrencyType enum is defined in IdleTD.Core.GameEvents to avoid circular assembly dependencies.
// This file provides Economy-layer utilities for working with currencies.

using IdleTD.Core;

namespace IdleTD.Economy
{
    /// <summary>
    /// Extension methods and utilities for CurrencyType.
    /// </summary>
    public static class CurrencyTypeExtensions
    {
        public static string ToDisplayName(this CurrencyType type)
        {
            return type switch
            {
                CurrencyType.Coins => "Coins",
                CurrencyType.Supplies => "Supplies",
                CurrencyType.Memories => "Memories",
                _ => type.ToString()
            };
        }

        /// <summary>
        /// Returns the CSV key prefix used in economy.csv for this currency's starting value.
        /// </summary>
        public static string ToStartingKey(this CurrencyType type)
        {
            return type switch
            {
                CurrencyType.Coins => "starting_coins",
                CurrencyType.Supplies => "starting_supplies",
                CurrencyType.Memories => "starting_memories",
                _ => $"starting_{type.ToString().ToLowerInvariant()}"
            };
        }
    }
}
