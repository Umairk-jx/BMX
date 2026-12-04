namespace BMX.Gameplay.Cameras
{
    /// <summary>Pure CM_Stunt eligibility (§4.10): a high enough jump, not yet inside the return window, not already returned this jump.</summary>
    public static class StuntCameraRule
    {
        public static bool IsEligible(float apexHeight, float apexThreshold, float airtimeRemaining, float returnLeadTime, bool returnedThisJump) =>
            !returnedThisJump && apexHeight >= apexThreshold && airtimeRemaining > returnLeadTime;
    }
}
