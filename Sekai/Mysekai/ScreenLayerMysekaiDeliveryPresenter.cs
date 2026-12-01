// Sekai.Mysekai.ScreenLayerMysekaiDeliveryPresenter
namespace Sekai.Mysekai;

class ScreenLayerMysekaiDeliveryPresenter
{
    public ScreenLayerMysekaiDeliveryPresenter()
    {
        TailCall(System.Object..ctor);
    }

    private void ChangeSelectCharacter(int index)
    {
        if (x0 == 0) goto B6;
        Mysekai.ScreenLayerMysekaiDeliveryModel.ChangeSelectedCellIndex(/* … */);
        if (x20 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        Mysekai.ScreenLayerMysekaiDeliveryPresenter.SetupViewContents(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        Mysekai.ScreenLayerMysekaiDeliveryView.Dispose(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        TailCall(Sekai.Mysekai.EventDispatcher.Remove);

    B6:
        UnresolvedCall();
    }

    private void OnCollisionDeliveryObject(MysekaiEventDataBase eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B10;
        if (w8 != 0) goto B5;
        if (x0 == 0) goto B13;
        // cmp w8, #0
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiDeliveryView.SetActiveDeliveryContents);

    B10:
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        // cmp w8, #0
        TailJumpIndirect(x3);

    B13:
        UnresolvedCall();
    }

    private void OnSetup(IReadOnlyList<BirthdayPartySiteData> siteDataArray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        Mysekai.ScreenLayerMysekaiDeliveryModel.Setup(/* … */);
        if (x20 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x1 == 0) goto B9;
        Mysekai.ScreenLayerMysekaiDeliveryPresenter.SetupView(/* … */);
        return;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Debug.LogError(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    public void RegisterDeliveryEndAction(Action action)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.DeliveryActionButton.RegisterDeliveryEndAction);

    B3:
        UnresolvedCall();
    }

    public void RegisterDeliveryStartAction(Action<int> action)
    {
        // Generated implementations: 1, 176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.DeliveryActionButton.RegisterDeliveryStartAction);

    B6:
        UnresolvedCall();
    }

    public void RemoveAllAndAddInformationListener(Action action)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailJumpIndirect(x3);

    B3:
        UnresolvedCall();
    }

    public void Setup(ScreenLayerMysekaiDeliveryView view)
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();
        if (x8 != 0) goto B17;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();

    B17:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.SetupDeliveryScreenLayerEventData>(/* … */);
        if (x22 == 0) goto B13;
        Mysekai.EventDispatcher.Publish(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B13;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B13;
        Mysekai.EventDispatcher.Register(/* … */);
        if (x0 == 0) goto B13;
        Mysekai.ScreenLayerMysekaiDeliveryView.SetActiveDeliveryContents(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        TailJumpIndirect(x3);

    B13:
        UnresolvedCall();
    }

    private void SetupView(MysekaiBirthdayDeliveryViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        Mysekai.ScreenLayerMysekaiDeliveryView.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B9;
        if (x0 == 0) goto B9;
        Mysekai.MysekaiDeliveryCharacterCellGroup.RegisterCharacterChangeAction(/* … */);
        if (x0 == 0) goto B9;
        Mysekai.ScreenLayerMysekaiDeliveryModel.GetCharacterCellViewDataList(/* … */);
        if (x21 == 0) goto B9;
        if (x0 == 0) goto B9;
        Mysekai.MysekaiDeliveryCharacterCellGroup.Setup(/* … */);
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiDeliveryPresenter.SetupViewContents);

    B9:
        UnresolvedCall();
    }

    private void SetupViewContents(MysekaiBirthdayDeliveryViewData viewData)
    {
        if (x1 == 0) goto B6;
        UnresolvedCall();
        // fcmp s0, s1
        // fcmp s0, #0.0
        if (x21 == 0) goto B6;
        if (x0 == 0) goto B6;
        Mysekai.MysekaiDeliveryGaugeContents.Setup(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiDeliveryView.UpdateEnableButtons);

    B6:
        UnresolvedCall();
    }

    private void UpdateModel(MysekaiEventDataBase eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B32;
        // cmp w11, w10
        if (ArmCondition.LO) goto B32;
        // cmp x9, x8
        if (ArmCondition.NE) goto B32;
        if (x21 == 0) goto B33;
        if (w8 != 0) goto B11;
        if (x8 == 0) goto B33;
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        UI.CustomTextMesh.Hide(/* … */);
        if (x21 == 0) goto B33;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x0 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        Mysekai.ScreenLayerMysekaiDeliveryView.UpdateEnableButtons(/* … */);
        if (x0 == 0) goto B33;
        Mysekai.ScreenLayerMysekaiDeliveryModel.UpdateViewData(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B32;
        if (x0 == 0) goto B33;
        Mysekai.ScreenLayerMysekaiDeliveryModel.GetCharacterCellViewDataList(/* … */);
        if (x20 == 0) goto B33;
        if (x0 == 0) goto B33;
        Mysekai.MysekaiDeliveryCharacterCellGroup.UpdateView(/* … */);
        if (x21 == 0) goto B33;
        UnresolvedCall();
        // fcmp s0, s1
        // fcmp s0, #0.0
        if (x25 == 0) goto B33;
        if (x0 == 0) goto B33;
        Mysekai.MysekaiDeliveryGaugeContents.UpdateFill(/* … */);
        if (x0 == 0) goto B33;
        Mysekai.MysekaiDeliveryGaugeContents.UpdateRemainingPoint(/* … */);
        if (x0 == 0) goto B33;
        Mysekai.MysekaiDeliveryGaugeContents.UpdateAddedDeliveryPoint(/* … */);
        if (x19 == 0) goto B33;
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        if (x0 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B33;

    B32:
        return;

    B33:
        UnresolvedCall();
    }

}
