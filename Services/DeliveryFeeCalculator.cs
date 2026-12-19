namespace ParcelTrack.Services
{
    public class DeliveryFeeCalculator : IDeliveryFeeCalculator
    {
        public decimal Calculate(double weightKg, string parish)
        {
            
            decimal whole_kg = (decimal)Math.Ceiling(weightKg);

            
            decimal fee = 500m + (whole_kg * 150m);

            
            bool near = string.Equals(parish, "Kingston", StringComparison.OrdinalIgnoreCase)
                     || string.Equals(parish, "St Andrew", StringComparison.OrdinalIgnoreCase);
            if (!near)
            {
                fee += 300m;
            }

            return fee;
        }
    }
}

