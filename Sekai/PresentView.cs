// Sekai.PresentView
namespace Sekai;

class PresentView
{
    public PresentView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnClickAdRewardRecieve()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        AdRewardManager.CheckDailyLimit(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        AdRewardManager.GetDailyCount(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterAdReward(/* … */);
        UnresolvedCall();
        TailJumpIndirect(x4);

    B6:
        UnresolvedCall();
    }

    protected virtual void OnCreateCell(ListViewItem item, int listIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B18;
        // cmp w10, w9
        if (ArmCondition.LO) goto B14;
        // cmp x8, x1
        if (ArmCondition.NE) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w19 == 0) goto B11;

    B7:
        if (x0 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UI.PresentCell.Setup(/* … */);
        return;

    B18:
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if (w19 != 0) goto B13;

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B13;
        TailCall(Sekai.UI.PresentCell.SetupAdReward);

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

    private void OnInstantiate(ListViewItem item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        // cmp w10, w9
        if (ArmCondition.LO) goto B6;
        // cmp x9, x1
        if (ArmCondition.NE) goto B6;
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    private void SetAllReceiveButton(bool ret)
    {
        // Generated implementations: 2, 72 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w20 & (1UL << 0)) == 0) goto B7;
        if (x8 == 0) goto B21;
        if (w8 == 0) goto B9;
        if (x21 != 0) goto B13;
        goto B10;

    B7:
        if (x0 == 0) goto B21;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B9:
        UnresolvedCall();
        if (x21 != 0) goto B13;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w20 == 0) goto B20;
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B21;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    private void SetCellData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        if (x21 != 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B5:
        if (x20 == 0) goto B12;
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        UI.ListView.CreateViewItem(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x19 == 0) goto B12;
        TailCall(Sekai.UI.ListView.SetContentPosition);

    B12:
        UnresolvedCall();
    }

    public override void Show(UserPresent userPresent, Action<string, int> onClickReceive)
    {
        // Generated implementations: 1, 24 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.SetActive(/* … */);

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        AdRewardManager.CheckDailyLimit(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        AdRewardManager.GetDailyCount(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        MasterDataManager.GetMasterAdReward(/* … */);
        UnresolvedCall();
        // cmp w25, #1
        if (ArmCondition.NE) goto B12;
        if (x0 == 0) goto B33;
        UnresolvedCall();

    B12:
        if (x20 == 0) goto B33;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x23 != 0) goto B19;
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B19:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        PresentView.SetCellData(/* … */);
        if (x20 == 0) goto B28;
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);

    B28:
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B33;
        UI.CustomTextMesh.SetText(/* … */);
        // cmp w20, #0
        PresentView.SetAllReceiveButton(/* … */);
        if (x0 == 0) goto B33;
        // cmp w20, #1
        UI.CustomTextMesh.SetActive(/* … */);
        return;

    B33:
        UnresolvedCall();
    }

}
