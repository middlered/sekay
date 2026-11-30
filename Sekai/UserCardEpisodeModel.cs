// Sekai.UserCardEpisodeModel
namespace Sekai;

class UserCardEpisodeModel
{
    public UserCardEpisodeModel(UserCardEpisode userData)
    {
        // Generated implementations: 1, 116 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B36;
        // cmp x9, #0
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        goto B6;

    B5:
        System.String.Intern(/* … */);

    B6:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x21 == 0) goto B10;
        if (w8 == 0) goto B15;
        if (x22 != 0) goto B19;
        goto B16;

    B10:
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B15:
        UnresolvedCall();
        if (x22 != 0) goto B19;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Converter<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B19:
        System.Array.ConvertAll<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B26;
        goto B30;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B22:
        if (w8 == 0) goto B13;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        if (w8 == 0) goto B30;

    B26:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        MasterDataManager.GetMasterCardEpisode(/* … */);
        if (x0 == 0) goto B30;
        if (w9 != 0) goto B31;

    B29:
        goto B35;

    B30:
        if (w9 == 0) goto B29;

    B31:
        // cmp w9, #1
        if (ArmCondition.NE) goto B34;
        if (x8 == 0) goto B35;
        // cmp w8, #0
        goto B35;

    B34:

    B35:

    B36:
        return Result();

    B37:
        UnresolvedCall();
    }

    public int get_CardEpisodeId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public bool get_IsAlreadyRead()
    {
        // cmp w8, #3
        return Result();
    }

    public bool get_IsLockedScenario()
    {
        return Result();
    }

    public bool get_IsReleased()
    {
        // cmp w8, #2
        return Result();
    }

    public bool get_IsSkipped()
    {
        // cmp w8, #3
        if (ArmCondition.NE) goto B3;
        if (x8 == 0) goto B4;
        // cmp w8, #0
        return Result();

    B3:
        return Result();

    B4:
        return Result();
    }

    public EpisodeStatus get_ScenarioStatus()
    {
        return Result();
    }

    public EpisodeStatusReason[] get_ScenarioStatusReasons()
    {
        return Result();
    }

    private void set_ScenarioStatusReasons(EpisodeStatusReason[] value)
    {
        TailCall(Unresolved);
    }

}
