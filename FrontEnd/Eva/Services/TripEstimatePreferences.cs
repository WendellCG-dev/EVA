namespace Eva.Services
{
    public static class TripEstimatePreferences
    {
        const string KeyWh = "eva_trip_wh_per_km";

        public static double GetWhPerKm()
        {
            double d = Preferences.Get(KeyWh, 165.0);
            return d is >= 30 and <= 600 ? d : 165.0;
        }

        public static void SetWhPerKm(double value)
        {
            if (value is >= 30 and <= 600)
            {
                Preferences.Set(KeyWh, value);
            }
        }

    }
}
