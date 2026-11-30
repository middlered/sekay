// Sekai.SuperVirtualLive.LiveGroup.LiveGroupChannelGenerator
namespace Sekai.SuperVirtualLive;

class LiveGroup.LiveGroupChannelGenerator
{
    public LiveGroupChannelGenerator()
    {
        TailCall(System.Object..ctor);
    }

    public string GenerateName(ref JoinGroupPayload data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    public string GenerateName(string matchingName, int scheduleId, int channelNo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();
    }

}
