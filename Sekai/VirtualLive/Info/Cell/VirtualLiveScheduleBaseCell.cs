// Sekai.VirtualLive.Info.Cell.VirtualLiveScheduleBaseCell
namespace Sekai.VirtualLive.Info.Cell;

class VirtualLiveScheduleBaseCell
{
    public VirtualLiveScheduleBaseCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(List<VirtualLiveInfoScheduleData.Setting> settings)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (w8 == 0) goto B6;
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B7;
        CallIndirect(x9);
        VirtualLive.Info.Cell.VirtualLiveScheduleBaseCell.SetupCore(/* … */);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void SetupCore(List<VirtualLiveInfoScheduleData.Setting> settings)
    {
        // Generated implementations: 1, 132 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B4;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach);

    B4:
        UnresolvedCall();
    }

    public void SetupForHasAfterLive(List<VirtualLiveInfoScheduleData.Setting> settings)
    {
        // Generated implementations: 1, 32 bytes total.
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x21 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B21;
        CallIndirect(x9);
        if ((w22 & (1UL << 0)) == 0) goto B15;
        if (x21 == 0) goto B21;
        CallIndirect(x9);
        System.String.Concat(/* … */);
        CallIndirect(x9);
        if (x21 == 0) goto B21;
        CallIndirect(x9);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        goto B20;

    B15:
        if (x21 == 0) goto B21;
        CallIndirect(x9);
        System.String.Concat(/* … */);
        CallIndirect(x9);
        if (x21 == 0) goto B21;
        CallIndirect(x9);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:

    B20:
        WordingManager.Get(/* … */);
        System.String.Concat(/* … */);
        CallIndirect(x9);
        VirtualLive.Info.Cell.VirtualLiveScheduleBaseCell.SetupCore(/* … */);
        return;

    B21:
        UnresolvedCall();
    }

}
