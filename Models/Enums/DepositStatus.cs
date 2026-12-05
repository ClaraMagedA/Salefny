namespace SalefnyMVC.Models.Enums
{
    public enum DepositStatus
    {
        NotHeld,
        Held,
        Released,
        Frozen,
        Deducted,

        // Cash on delivery: the deposit is due at handover and has not been collected yet,
        // so it must never be reported as held.
        PendingCollection
    }
}
