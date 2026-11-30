// Sekai.StreamingLive.LiveGroup.LiveGroupChannelGenerator
namespace Sekai.StreamingLive;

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

    B6:
        System.Int32.ToString(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Format(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    public string GenerateName(string matchingName, int scheduleId, int channelNo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Int32.ToString(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Format(/* … */);
        return Result();
    }

}
