// Sekai.LiveMissionCell
namespace Sekai;

class LiveMissionCell
{
    public LiveMissionCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void Setup(LiveMissionViewDataMap viewDataMap, Action<LiveMissionViewData> OnClickCell, bool hasReleasedMysekaiMission)
    {
        UnresolvedCall();
        if (x8 == 0) goto B41;
        System.Int32.ToString(/* … */);
        if (x23 == 0) goto B41;
        CallIndirect(x9);
        if (x23 == 0) goto B41;
        if ((w8 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();

    B63:
        if (x0 == 0) goto B41;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0
        // ccmp x8, #0, #4, ne
        if (ArmCondition.EQ) goto B71;
        if (x26 == 0) goto B41;
        if ((w8 & (1UL << 0)) != 0) goto B68;
        UnresolvedCall();

    B68:
        if (x0 == 0) goto B41;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (x23 == 0) goto B41;
        // cmp w0, #0
        LiveMissionCellComponent.Setup(/* … */);

    B71:
        if (x23 == 0) goto B41;
        if ((w8 & (1UL << 0)) != 0) goto B74;
        UnresolvedCall();

    B74:
        if (x0 == 0) goto B41;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (x26 == 0) goto B41;
        if ((w8 & (1UL << 0)) != 0) goto B80;
        UnresolvedCall();

    B80:
        if (x0 == 0) goto B41;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (x23 == 0) goto B41;
        // cmp w0, #0
        LiveMissionCellComponent.Setup(/* … */);

    B25:
        if (w19 == 0) goto B38;
        if (x22 == 0) goto B41;
        if ((w8 & (1UL << 0)) != 0) goto B86;
        UnresolvedCall();

    B86:
        if (x0 == 0) goto B41;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B38;
        if (x8 == 0) goto B38;
        if (x25 == 0) goto B41;
        if ((w8 & (1UL << 0)) != 0) goto B92;
        UnresolvedCall();

    B92:
        if (x0 == 0) goto B41;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (x22 == 0) goto B41;
        // cmp w0, #0
        LiveMissionCellComponent.Setup(/* … */);

    B38:
        if (x0 == 0) goto B41;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B41;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B41:
        UnresolvedCall();
    }

    private LiveMissionViewDataMap get_viewData()
    {
        return Result();
    }

    private void set_viewData(LiveMissionViewDataMap value)
    {
        TailCall(Unresolved);
    }

}
