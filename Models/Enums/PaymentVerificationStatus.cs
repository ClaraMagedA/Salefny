namespace SalefnyMVC.Models.Enums
{
    /// <summary>
    /// State of the manual transfer proof. Cash-on-delivery needs no proof, so it stays
    /// <see cref="NotRequired"/>; every wallet or card transfer starts as
    /// <see cref="PendingVerification"/> and only an admin can mark it <see cref="Verified"/>.
    /// </summary>
    public enum PaymentVerificationStatus
    {
        NotRequired,
        PendingVerification,
        Verified,
        Rejected
    }
}
