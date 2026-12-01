// Sekai.Mysekai.FixtureEditHeadUpDisplay
namespace Sekai.Mysekai;

class FixtureEditHeadUpDisplay
{
    public FixtureEditHeadUpDisplay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void ActiveLayoutGroup()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B3:
        if (w8 == 0) goto B11;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B5:
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B9:
        if (x0 == 0) goto B13;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w8 != 0) goto B4;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void AdjustCameraPitch()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B14;
        // cmp x9, x8
        if (x0 != 0) goto B15;
        goto B24;

    B14:
        if (x0 == 0) goto B24;

    B15:
        _ = Mysekai.FieldCamera.CurrentState;
        // cmp w0, #2
        if (ArmCondition.NE) goto B25;
        if (x0 == 0) goto B24;
        _ = Mysekai.FieldCamera.Pitch;
        if (x20 == 0) goto B24;
        goto B23;

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x20 == 0) goto B24;

    B23:
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B24:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B5;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B5;
        Mysekai.EventDispatcher.Remove(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    private void InactiveLayoutGroup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnityEngine.Canvas.ForceUpdateCanvases(/* … */);
        if (x20 == 0) goto B15;
        _ = UnityEngine.RectTransform.rect;
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B5:
        if (w8 == 0) goto B11;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;
        goto B14;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B9:
        if (x0 == 0) goto B15;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w8 != 0) goto B6;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B12:
        if (x0 == 0) goto B15;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B14:
        UnityEngine.RectTransform.SetSizeWithCurrentAnchors(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    public void Initialize(FieldCamera fieldCamera, Action onRemoveFixture, Action onClickDecideButton, Action onClickEditCancelButton)
    {
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        Mysekai.EventDispatcher.Register(/* … */);
        Mysekai.HeadUpDisplayBase.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B6;
        UI.CustomButton.SetActive(/* … */);
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();
    }

    private void LayoutEditAction(EditActionType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.LayoutEditEventData>(/* … */);
        if (x21 == 0) goto B4;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B4:
        UnresolvedCall();
    }

    private void OnClickCancelButton()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private void OnClickDecideButton()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private void OnDestroy()
    {
        TailCall(Sekai.Mysekai.FixtureEditHeadUpDisplay.Dispose);
    }

    private void OnReceiveEditActionSelectorEventData(MysekaiEventDataBase eventDataBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B17;

    B5:
        return;

    B17:
        UnresolvedCall();
        Mysekai.FixtureEditHeadUpDisplay.ActiveLayoutGroup(/* … */);
        // cmp w8, #0
        CallIndirect(x8);
        if (x0 == 0) goto B16;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B16;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B16;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.Behaviour.set_enabled(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        CallIndirect(x9);

    B15:
        TailCall(Sekai.Mysekai.FixtureEditHeadUpDisplay.InactiveLayoutGroup);

    B16:
        UnresolvedCall();
    }

    private void OnReceiveTutorialSetupEditSelectorEventData(MysekaiEventDataBase eventDataBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        return;
    }

    private void OnRemoveFixture()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private void SetEnableCancelButton(bool enable)
    {
        if (x0 == 0) goto B3;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B3:
        UnresolvedCall();
    }

    private void SetEnableDecideButton(bool enable)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    private void SetEnableDeleteButton(bool enable)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B2:
        UnresolvedCall();
    }

    private void SetEnableRotateButton(bool enable)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B2:
        UnresolvedCall();
    }

    private void SetVisibleDeleteButton(bool visible)
    {
        if (x0 == 0) goto B3;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B3:
        UnresolvedCall();
    }

    private void SetVisibleHUD(bool visible)
    {
        // cmp w1, #0
        TailJumpIndirect(x2);
    }

    private void SetVisibleRotateButton(bool visible)
    {
        if (x0 == 0) goto B3;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B3:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        Mysekai.FixtureEditHeadUpDisplay.AdjustCameraPitch(/* … */);
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        goto B9;

    B4:
        UnresolvedCall();
        Mysekai.FixtureEditHeadUpDisplay.AdjustCameraPitch(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B11:
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Transform.position;
        TailJumpIndirect(x2);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public override void UpdatePosition(Vector3 followTargetPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B17;
        UnityEngine.Camera.WorldToScreenPoint(/* … */);
        if (w8 == 0) goto B20;
        if (x20 != 0) goto B10;
        goto B21;

    B20:
        UnresolvedCall();
        if (x20 == 0) goto B21;

    B10:
        // cmp x8, x1
        if (ArmCondition.NE) goto B18;

    B21:
        UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(/* … */);
        _ = UnityEngine.Screen.width;
        _ = UnityEngine.Screen.height;
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B17;
        // cmp x9, x8
        if (ArmCondition.NE) goto B17;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B17;
        UnityEngine.Transform.set_localPosition(/* … */);

    B16:
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
    }

    public CustomButton get_DecideButton()
    {
        return Result();
    }

}
