// Sekai.VirtualBoothShop.CollectionGachaPageView
namespace Sekai.VirtualBoothShop;

class CollectionGachaPageView
{
    public CollectionGachaPageView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void InstantiateSpinButtons(int count)
    {
        if (x20 == 0) goto B2;
        VirtualBoothShop.CollectionBox.CollectionBoxSpinButtonContainer.DestroyAll(/* … */);
        TailCall(Sekai.VirtualBoothShop.CollectionBox.CollectionBoxSpinButtonContainer.InstantiateSpinButtonCore);

    B2:
        UnresolvedCall();
    }

    private void RegisterViewHandler(CollectionGachaPageView.ViewModel viewModel, CollectionGachaPageView.ICollectionGachaPageViewHandler handler)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        VirtualBoothShop.CollectionGachaPageView.RemoveViewHandler(/* … */);
        if (x8 == 0) goto B42;
        UnresolvedCall();
        if (x12 == 0) goto B42;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 != 0) goto B11;
        goto B42;

    B10:
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B42;

    B11:
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x24 == 0) goto B42;
        if (x8 == 0) goto B42;
        if (x20 == 0) goto B42;
        VirtualBoothShop.CollectionBox.CollectionBoxSpinButtonContainer.DestroyAll(/* … */);
        VirtualBoothShop.CollectionBox.CollectionBoxSpinButtonContainer.InstantiateSpinButtonCore(/* … */);
        if (x8 == 0) goto B42;

    B16:
        if (x20 == 0) goto B42;
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp x22, w0, sxtw
        if (ArmCondition.LT) goto B24;
        goto B43;

    B23:
        CallIndirect(x8);
        // cmp x22, w0, sxtw
        if (ArmCondition.GE) goto B43;

    B24:
        if (x8 == 0) goto B42;
        if (x20 == 0) goto B42;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B33;
        goto B42;

    B32:
        CallIndirect(x8);
        if (x8 == 0) goto B42;

    B33:
        // cmp x22, x9
        if (ArmCondition.HS) goto B44;
        UnresolvedCall();
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B36;

    B38:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 != 0) goto B41;
        goto B42;

    B40:
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B42;

    B41:
        VirtualBoothShop.CollectionGachaSpinButton.Setup(/* … */);
        if (x8 != 0) goto B16;

    B42:
        UnresolvedCall();

    B43:
        return;

    B44:
        UnresolvedCall();
    }

    private void RemoveViewHandler()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B46;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B46;
        if (x19 == 0) goto B46;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B12;

    B11:

    B12:
        CallIndirect(x8);

    B13:
        if (x19 == 0) goto B43;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B20;

    B19:

    B20:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        if (x19 == 0) goto B44;
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        goto B28;

    B27:

    B28:
        CallIndirect(x8);
        if (x0 == 0) goto B42;
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B42;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        UnresolvedCall();
        goto B13;

    B32:
        if (x20 == 0) goto B40;

    B33:
        if (x9 == 0) goto B37;

    B35:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B35;

    B37:
        UnresolvedCall();
        goto B39;

    B38:

    B39:
        CallIndirect(x8);

    B40:
        if (x19 != 0) goto B47;
        return;

    B42:
        UnresolvedCall();
        goto B45;

    B43:
        UnresolvedCall();
        goto B45;

    B44:
        UnresolvedCall();

    B45:

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        goto B56;
        goto B56;
        goto B56;
        goto B56;

    B56:
        // cmp w1, #1
        if (ArmCondition.NE) goto B58;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B33;
        goto B40;

    B58:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(CollectionGachaPageView.ViewModel viewModel, CollectionGachaPageView.ICollectionGachaPageViewHandler handler)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        VirtualBoothShop.CollectionGachaPageView.RegisterViewHandler(/* … */);
        if (x19 == 0) goto B5;
        VirtualBoothShop.CollectionGachaPageView.ShowEndTime(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.UITextureLoader.Load);

    B5:
        UnresolvedCall();
    }

    private void ShowEndTime(Nullable<DateTime> dateTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B26;
        if (x20 == 0) goto B30;
        UnresolvedCall();
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        _ = System.DateTime.Year;
        UnresolvedCall();
        if (x21 == 0) goto B30;
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B31;

    B11:
        if (w8 == 0) goto B29;
        UnresolvedCall();
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        _ = System.DateTime.Month;
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B31;

    B14:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B29;
        UnresolvedCall();
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        _ = System.DateTime.Day;
        UnresolvedCall();
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B31;

    B17:
        // cmp w8, #2
        if (ArmCondition.LS) goto B29;
        UnresolvedCall();
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        _ = System.DateTime.Hour;
        UnresolvedCall();
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B31;

    B20:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B29;
        UnresolvedCall();
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        _ = System.DateTime.Minute;
        UnresolvedCall();
        if (x0 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B31;

    B23:
        // cmp w8, #4
        if (ArmCondition.LS) goto B29;
        UnresolvedCall();
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B30;
        goto B28;

    B26:
        if (x0 == 0) goto B30;

    B28:
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void TearDown()
    {
        TailCall(Sekai.VirtualBoothShop.CollectionGachaPageView.RemoveViewHandler);
    }

    private IReadOnlyList<CollectionGachaSpinButton> get_SpinButtons()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

}
