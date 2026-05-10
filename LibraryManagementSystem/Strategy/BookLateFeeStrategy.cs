namespace LibraryManagementSystem.Strategy
{
    // Book için ceza hesaplama stratejisi
    public class BookLateFeeStrategy : ILateFeeStrategy
    {
        public double CalculateLateFee(int lateDays)
        {
            // Kitap için günlük 5 TL ceza
            return lateDays * 5;
        }
    }
}
