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
        if (x0 == 0) goto B6;
        Mysekai.ScreenLayerMysekaiDeliveryModel.GetSelectedBirthdayDeliveryData(/* … */);
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiDeliveryPresenter.SetupViewContents);

    B6:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        if (x20 == 0) goto B6;
        if (x0 == 0) goto B6;
        Mysekai.DeliveryActionButton.Dispose(/* … */);
        if (x0 == 0) goto B6;
        Mysekai.MysekaiDeliveryCharacterCellGroup.Dispose(/* … */);
        if (x0 == 0) goto B6;
        Mysekai.MysekaiDeliveryGaugeContents.Dispose(/* … */);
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
        if (x0 == 0) goto B12;
        Mysekai.ScreenLayerMysekaiDeliveryModel.GetSelectedBirthdayDeliveryData(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiDeliveryPresenter.SetupView);

    B9:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        TailCall(UnityEngine.Debug.LogError);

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
        // Generated implementations: 1, 104 bytes total.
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
        CallConstructor<Mysekai.ScreenLayerMysekaiDeliveryModel>(/* … */);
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
        Mysekai.MysekaiBirthdayDeliveryViewData.GetDeliveryGaugeFill(/* … */);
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
        if (x20 == 0) goto B51;
        // cmp w11, w10
        if (ArmCondition.LO) goto B51;
        // cmp x9, x8
        if (ArmCondition.NE) goto B51;
        if (x0 == 0) goto B33;
        Mysekai.ScreenLayerMysekaiDeliveryModel.ChangeActionState(/* … */);
        if (w8 != 0) goto B13;
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        Mysekai.MysekaiDeliveryGaugeContents.HideAddDeliveryText(/* … */);

    B13:
        if (x0 == 0) goto B33;
        Mysekai.ScreenLayerMysekaiDeliveryModel.GetSelectedBirthdayDeliveryData(/* … */);
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        Mysekai.ScreenLayerMysekaiDeliveryView.UpdateEnableButtons(/* … */);
        if (x0 == 0) goto B33;
        Mysekai.ScreenLayerMysekaiDeliveryModel.UpdateViewData(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B51;
        if (x0 == 0) goto B33;
        Mysekai.ScreenLayerMysekaiDeliveryModel.GetCharacterCellViewDataList(/* … */);
        if (x20 == 0) goto B33;
        if (x0 == 0) goto B33;
        Mysekai.MysekaiDeliveryCharacterCellGroup.UpdateView(/* … */);
        if (x21 == 0) goto B33;
        Mysekai.MysekaiBirthdayDeliveryViewData.GetDeliveryGaugeFill(/* … */);
        if (x23 == 0) goto B33;
        if (x0 == 0) goto B33;
        Mysekai.MysekaiDeliveryGaugeContents.UpdateFill(/* … */);
        if (x0 == 0) goto B33;
        Mysekai.MysekaiDeliveryGaugeContents.UpdateRemainingPoint(/* … */);
        if (x0 == 0) goto B33;
        Mysekai.MysekaiDeliveryGaugeContents.UpdateAddedDeliveryPoint(/* … */);
        if (x0 == 0) goto B33;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiDeliveryModel.ResetAnimationTime);

    B51:
        return;

    B33:
        UnresolvedCall();
    }

}
