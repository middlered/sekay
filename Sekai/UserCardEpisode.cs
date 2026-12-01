// Sekai.UserCardEpisode
namespace Sekai;

class UserCardEpisode
{
    public UserCardEpisode()
    {
        TailCall(System.Object..ctor);
    }

    public UserCardEpisode(UserCardEpisode source)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B13;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        goto B6;

    B5:
        System.String.Intern(/* … */);

    B6:
        UnresolvedCall();
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x8 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B13;

    B16:
        // cmp x22, x9
        if (ArmCondition.GE) goto B14;
        if (x9 == 0) goto B13;
        // cmp x22, x10
        if (ArmCondition.HS) goto B15;
        UnresolvedCall();
        if (x8 != 0) goto B16;

    B13:
        UnresolvedCall();

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        goto B5;

    B4:
        System.String.Intern(/* … */);

    B5:
        UnresolvedCall();
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public bool get_IsAlreadyRead()
    {
        // cmp w8, #3
        return Result();
    }

    public bool get_IsReleased()
    {
        // cmp w8, #2
        return Result();
    }

    public EpisodeStatus get_ScenarioStatus()
    {
        return Result();
    }

    public EpisodeStatusReason[] get_ScenarioStatusReasons()
    {
        // Generated implementations: 1, 116 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (w8 == 0) goto B7;
        if (x20 != 0) goto B11;
        goto B8;

    B6:
        return Result();

    B7:
        UnresolvedCall();
        if (x20 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Converter<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        TailCall(System.Array.ConvertAll<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>);
    }

    private void set_ScenarioStatus(EpisodeStatus value)
    {
        return;
    }

}
