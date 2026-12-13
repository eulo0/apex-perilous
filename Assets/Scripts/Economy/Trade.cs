using EliteClone.Ship;

namespace EliteClone.Economy
{
    /// <summary>Buy/sell transactions between the player's wallet + cargo and a station market. No UI here.</summary>
    public static class Trade
    {
        public enum Result { Ok, NotEnoughCredits, NoCargoSpace, NotEnoughInHold, InvalidQuantity }

        /// <summary>Most tons of <paramref name="c"/> the player can buy right now (credits and space).</summary>
        public static int MaxBuy(StationMarket market, Cargo cargo, Wallet wallet, CommodityData c)
        {
            int price = market.BuyPrice(c);
            int affordable = price > 0 ? wallet.Credits / price : 0;
            return System.Math.Max(0, System.Math.Min(affordable, cargo.Free));
        }

        public static Result Buy(StationMarket market, Cargo cargo, Wallet wallet, CommodityData c, int quantity, out int cost)
        {
            cost = 0;
            if (quantity <= 0) return Result.InvalidQuantity;
            if (quantity > cargo.Free) return Result.NoCargoSpace;
            cost = market.BuyPrice(c) * quantity;
            if (!wallet.CanAfford(cost)) return Result.NotEnoughCredits;
            wallet.TrySpend(cost);
            cargo.Add(c, quantity, cost);
            return Result.Ok;
        }

        /// <summary>Sell tons. <paramref name="profit"/> = income minus what those tons had cost.</summary>
        public static Result Sell(StationMarket market, Cargo cargo, Wallet wallet, CommodityData c, int quantity, out int income, out int profit)
        {
            income = 0;
            profit = 0;
            if (quantity <= 0) return Result.InvalidQuantity;
            if (cargo.Quantity(c) < quantity) return Result.NotEnoughInHold;
            income = market.SellPrice(c) * quantity;
            int cost = cargo.Remove(c, quantity);
            wallet.Add(income);
            profit = income - cost;
            return Result.Ok;
        }
    }
}
