namespace LibraryManagementSystem.Strategy
{
    // Magazine için ceza hesaplama stratejisi
    public class MagazineLateFeeStrategy : ILateFeeStrategy
    {
        public double CalculateLateFee(int lateDays)
        {
            // Magazine için günlük 3 TL ceza
            return lateDays * 3;
        }
    }
}
