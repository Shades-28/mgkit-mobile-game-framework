using System;

namespace Rinval.MSKit
{
    public static class ConsentManager
    {
        public static event Action<ConsentStatus> ConsentChanged;

        public static ConsentStatus GdprStatus => UmpHelper.Status;
        public static AttStatus AttStatus => AttHelper.CurrentStatus;

        public static void RequestAll(string privacyPolicyUrl, Action onComplete = null)
        {
            UmpHelper.RequestConsent(privacyPolicyUrl, gdpr =>
            {
                ConsentChanged?.Invoke(gdpr);
                if (AttHelper.IsSupported)
                {
                    AttHelper.RequestAuthorization(_ => onComplete?.Invoke());
                }
                else
                {
                    onComplete?.Invoke();
                }
            });
        }

        public static void Grant()
        {
            UmpHelper.SetStatus(ConsentStatus.Obtained);
            ConsentChanged?.Invoke(ConsentStatus.Obtained);
        }

        public static void Deny()
        {
            UmpHelper.SetStatus(ConsentStatus.Denied);
            ConsentChanged?.Invoke(ConsentStatus.Denied);
        }

        public static void Reset()
        {
            UmpHelper.Reset();
            ConsentChanged = null;
        }

    }
}
