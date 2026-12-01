// Sekai.ApiData.UserCustomMusicScorePublishedResponse
namespace Sekai.ApiData;

class UserCustomMusicScorePublishedResponse
{
    public UserCustomMusicScorePublishedResponse()
    {
        TailCall(System.Object..ctor);
    }

    public MusicClearStatus GetClearStatus()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.MusicUtility.GetClearStatusFromPlayResult);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.MusicUtility.GetClearStatusFromPlayResult);
    }

    public string get_ResolvedUserName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        if (x8 == 0) goto B5;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B6;

    B5:

    B6:
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        // cmp x21, x20
        if (ArmCondition.NE) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        if (x0 == 0) goto B19;
        _ = UserInformationModel.UserName;
        if (x0 == 0) goto B19;
        return Result();

    B19:
        return Result();
    }

}
