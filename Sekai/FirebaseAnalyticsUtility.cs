// Sekai.FirebaseAnalyticsUtility
namespace Sekai;

class FirebaseAnalyticsUtility
{
    public FirebaseAnalyticsUtility()
    {
        TailCall(System.Object..ctor);
    }

    public static void TrackEvent(string eventName, string key, string value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Firebase.Analytics.FirebaseAnalytics.LogEvent(/* … */);
        return;
        // cmp w1, #1
        if (ArmCondition.NE) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        TailCall(CP.LogUtility.LogException);

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
    }

}
