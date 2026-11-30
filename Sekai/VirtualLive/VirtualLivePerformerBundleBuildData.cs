// Sekai.VirtualLive.VirtualLivePerformerBundleBuildData
namespace Sekai.VirtualLive;

class VirtualLivePerformerBundleBuildData
{
    public VirtualLivePerformerBundleBuildData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.ScriptableObject..ctor);
    }

    public Vector3 GetPosition(string key)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public void Initialize()
    {
        // Generated implementations: 2, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        System.Linq.Enumerable.Union<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B8;
        if (x21 == 0) goto B9;

    B5:
        if (w8 == 0) goto B12;

    B6:
        if (x22 != 0) goto B16;
        goto B13;

    B8:
        UnresolvedCall();
        if (x21 != 0) goto B5;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B12:
        UnresolvedCall();
        if (x22 != 0) goto B16;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B17:
        UnresolvedCall();
    }

    public List<PerformerStandingPositionData> get_PerformerStandingPositionDatas()
    {
        return Result();
    }

    public List<PerformerStandingPositionData> get_StandingPositionList()
    {
        return Result();
    }

    public void set_PerformerStandingPositionDatas(List<PerformerStandingPositionData> value)
    {
        TailCall(Unresolved);
    }

    public void set_StandingPositionList(List<PerformerStandingPositionData> value)
    {
        TailCall(Unresolved);
    }

}
