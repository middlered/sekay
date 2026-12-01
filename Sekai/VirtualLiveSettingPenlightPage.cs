// Sekai.VirtualLiveSettingPenlightPage
namespace Sekai;

class VirtualLiveSettingPenlightPage
{
    public VirtualLiveSettingPenlightPage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void CreateData()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B29;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        if (x23 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;

    B11:
        UnresolvedCall();
        CallConstructor<AvatarPenlightCell.ViewData>(/* … */);
        if (x22 == 0) goto B29;
        if (x21 == 0) goto B29;
        if (x0 == 0) goto B29;
        UnresolvedCall();
        // cmp w24, w8
        if (ArmCondition.LT) goto B11;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x22 != 0) goto B21;
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B21:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B24;
        if (x21 != 0) goto B28;
        goto B25;

    B24:
        UnresolvedCall();
        if (x21 != 0) goto B28;

    B25:
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B28:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;

    B29:
        UnresolvedCall();
    }

    public override void Decide()
    {
        TailCall(Sekai.VirtualLiveSettingPenlightPage.ExecuteAPI);
    }

    private void ExecuteAPI()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UserPenlightRequest>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x20 == 0) goto B9;
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<PatchUserPenlight>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B9;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public AvatarPenlightCell.ViewData GetCurrentData()
    {
        return Result();
    }

    public override string GetName()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    public override void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public override void InitializeData()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        TailCall(Sekai.VirtualLiveSettingPenlightPage.CreateData);

    B2:
        return;
    }

    private void InitializeList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        UI.ListView.CreateViewItem(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x19 == 0) goto B10;
        TailCall(Sekai.UI.ListView.SetContentPosition);

    B10:
        UnresolvedCall();
    }

    private void OnClickCell(AvatarPenlightCell cell)
    {
        // Generated implementations: 1, 136 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B21;
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x9 == 0) goto B21;
        if (x8 == 0) goto B21;
        // cmp w9, w10
        if (ArmCondition.EQ) goto B20;
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B21;
        if (w8 == 0) goto B13;
        if (x23 == 0) goto B14;

    B11:
        if (x22 != 0) goto B17;
        goto B21;

    B13:
        UnresolvedCall();
        if (x23 != 0) goto B11;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B21;

    B17:
        UI.ListView.OnExcuteAllCell(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B21;
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    private void OnFinishAPI(APICore<UserPenlightRequest, UserPenlightResponse> param)
    {
        if (x1 == 0) goto B4;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B3;
        CallIndirect(x9);
        VirtualLiveSettingPenlightPage.InitializeList(/* … */);
        TailCall(CP.SystemUtility.SafeCallback);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    private void OnInstantiateCell(ListViewItem item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    private void OnSetupCell(ListViewItem item, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        // cmp w11, w10
        if (ArmCondition.LO) goto B7;
        // cmp x9, x8
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        AvatarPenlightCell.Setup(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private void RefreshList()
    {
        CallIndirect(x9);
        TailCall(Sekai.VirtualLiveSettingPenlightPage.InitializeList);
    }

    public override void Setup()
    {
        CallIndirect(x9);
        TailCall(Sekai.VirtualLiveSettingPenlightPage.InitializeList);
    }

    public override void Show()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 == 0) goto B8;
        UI.ListView.SetContentPosition(/* … */);
        if (x8 == 0) goto B8;
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

}
