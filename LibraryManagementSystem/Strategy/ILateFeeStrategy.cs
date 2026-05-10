namespace LibraryManagementSystem.Strategy
{
    // Strategy Interface
    // Gecikme cezası hesaplama davranışını tanımlar

    public interface ILateFeeStrategy
    {
        // Gecikme gününe göre ceza hesaplar
        double CalculateLateFee(int lateDays);
    }
}