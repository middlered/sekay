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
        // Async MoveNext: 1092 bytes, 67 blocks, 29 conditional branches.
        // Async call: Sekai.Menu.Transition.Common..ctor x1
        // Async call: Sekai.Menu.Transition.Common.Transtion x1
        // Generated implementations: 2, 1104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Setup()
    {
        // Generated implementations: 1, 212 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<MenuSettingData>(/* … */);
        if (x20 == 0) goto B14;
        MenuSettingData.Initialize(/* … */);
        if (x23 == 0) goto B14;
        // cmp w8, #1
        if (x0 == 0) goto B11;
        if (ArmCondition.LT) goto B12;

    B7:
        if (x26 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B14;
        MenuDialogCell.Setup(/* … */);
        // cmp w24, w8
        if (ArmCondition.LT) goto B7;
        goto B12;

    B11:
        if (ArmCondition.GE) goto B13;

    B12:
        return;

    B13:

    B14:
        UnresolvedCall();
    }

}
