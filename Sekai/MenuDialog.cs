// Sekai.MenuDialog
namespace Sekai;

class MenuDialog
{
    public MenuDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public override void Close()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        SoundManager.PlaySEOneShot(/* … */);
        TailCall(Sekai.SubWindowDialog.Close);

    B4:
        UnresolvedCall();
    }

    private UniTask OnMenuTransitionCallBack(MenuSettingData.Setting setting)
    {
        // Async MoveNext: 1036 bytes, 64 blocks, 26 conditional branches.
        // Async call: Sekai.Menu.Transition.Common..ctor x1
        // Async call: Sekai.Menu.Transition.Common.Transtion x1
        // Generated implementations: 2, 1048 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Setup()
    {
        // Generated implementations: 1, 196 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        TimeUtility.GetCurrentTimestamp(/* … */);
        UnresolvedCall();
        CallConstructor<MenuSettingData>(/* … */);
        if (x21 == 0) goto B14;
        MenuSettingData.Initialize(/* … */);
        if (x24 == 0) goto B14;
        // cmp w8, #1
        if (x0 == 0) goto B11;
        if (ArmCondition.LT) goto B25;

    B23:
        if (x27 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B14;
        MenuDialogCell.Setup(/* … */);
        // cmp w26, w8
        if (ArmCondition.LT) goto B23;
        goto B25;

    B11:
        if (ArmCondition.GE) goto B13;

    B25:
        if (w8 == 0) goto B28;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B29;
        goto B31;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B31;

    B29:
        HomeMemberIllustConstants.IsHomeMemberIllustPublished(/* … */);
        if (x19 == 0) goto B14;
        CardMemorialUnpublishedLayout.Apply(/* … */);

    B31:
        HomeMemberIllustConstants.RefreshHeaderMenuBadge(/* … */);
        return;

    B13:

    B14:
        UnresolvedCall();
    }

}
