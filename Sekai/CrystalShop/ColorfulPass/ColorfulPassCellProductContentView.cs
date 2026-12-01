// Sekai.CrystalShop.ColorfulPass.ColorfulPassCellProductContentView
namespace Sekai.CrystalShop.ColorfulPass;

class ColorfulPassCellProductContentView
{
    public ColorfulPassCellProductContentView()
    {
        TailCall(Sekai.ColorfulPassCellContentBase..ctor);
    }

    public void Initialize()
    {
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        TailJumpIndirect(x2);

    B4:
        UnresolvedCall();
    }

    public void SetActive(bool active)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void SetOnClickBuyButton(Action<IColorfulPassCellContent> action)
    {
        // Generated implementations: 1, 52 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B5:
        UnresolvedCall();
    }

    public void SetOnClickDetailButton(Action<ColorfulPassTier> action)
    {
        // Generated implementations: 1, 260 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B4:
        UnresolvedCall();
    }

    public void SetOnClickOfflineEventEntryDetailButton(Action action)
    {
        // Generated implementations: 2, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B13;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B7:
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B9:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B14;
        ColorfulPassCellContinuousBonusView.SetOnClickShowRegisterEventButton(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B14;
        TailCall(Sekai.ColorfulPassCellContinuousBonusView.SetOnClickShowRegisterEventButton);

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public override UniTask SetupAsync(IColorfulPassCellContent content)
    {
        // Async MoveNext: 3036 bytes, 259 blocks, 112 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.ColorfulPassCellContinuousBonusView.Setup x2
        // Async call: Sekai.ColorfulPassCellContinuousBonusViewModel..ctor x1
        // Async call: Sekai.ColorfulPassCellContinuousBonusViewModel.EnabledContinuousBonusView x1
        // Async call: Sekai.CrystalShop.ColorfulPass.ColorfulPassCellBuyButton.SetPriceText x1
        // Async call: Sekai.UI.CustomButton.HideCover x2
        // Async call: Sekai.UI.CustomButton.ShowCover x2
        // Async call: Sekai.UIPartsBalloon.set_Enable x4
        // Async call: Sekai.UIPartsBalloon.set_MessageText x2
        // Async call: Sekai.UserColorfulPassV2.get_HasColorfulPass x1
        // Async call: Sekai.UserColorfulPassV2.get_IsUnPurchased x1
        // Async call: Sekai.UserDataManager.get_UserColorfulPassV2 x2
        // Async call: UnityEngine.Behaviour.set_enabled x4
        // Async call: UnityEngine.Component.get_gameObject x9
        // Async call: UnityEngine.GameObject.SetActive x18
        // Async call: UnityEngine.Object.op_Inequality x3
        // Generated implementations: 2, 3048 bytes total.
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

    private bool get_HasGettableLimitedFirstBonus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        _ = UserDataManager.UserColorfulPassV2;
        if (x0 == 0) goto B5;
        TailCall(Sekai.UserColorfulPassV2.get_IsUnPurchased);

    B5:
        UnresolvedCall();
    }

}
