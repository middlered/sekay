// Sekai.Mysekai.LayoutEditorStateBase
namespace Sekai.Mysekai;

class LayoutEditorStateBase
{
    protected LayoutEditorStateBase(SiteLayoutEditor controller)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailJumpIndirect(x2);
    }

    protected bool CanFinishTutorialGuide(FixtureController target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B8;
        Mysekai.TutorialGuideController.CanFinishTutorialGuide(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B5:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B6:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B8:
        if ((w9 & (1UL << 0)) == 0) goto B6;

    B15:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected void CantPutFixture(FixtureController fixtureController)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x19 == 0) goto B13;
        Mysekai.FixtureController.SetVisible(/* … */);
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        TailCall(Sekai.Mysekai.FixtureManager.RemoveFixture);

    B13:
        UnresolvedCall();
    }

    public void FillHidedFixtureGrid(MysekaiLayoutType layoutType)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.SiteLayoutEditor.FillHidedFixtureGrid);

    B5:
        UnresolvedCall();
    }

    protected bool IsAllowedToApplyPlacementInTutorial(FixtureController target)
    {
        Mysekai.LayoutEditorStateBase.IsTutorialGuid(/* … */);
        if (w0 == 0) goto B2;
        Mysekai.LayoutEditorStateBase.CanFinishTutorialGuide(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B3;

    B2:
        return Result();

    B3:
        Mysekai.LayoutEditorStateBase.IsTutorialNotAnimationNavigation(/* … */);
        return Result();
    }

    protected bool IsTutorialGuid()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B8;
        Mysekai.TutorialGuideController.IsTutorialGuid(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B5:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B6:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B8:
        if ((w9 & (1UL << 0)) == 0) goto B6;

    B12:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected bool IsTutorialNotAnimationNavigation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B8;
        Mysekai.TutorialGuideController.IsNotAnimation(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B5:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B6:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B8:
        if ((w9 & (1UL << 0)) == 0) goto B6;

    B12:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void LockCamera(bool isLock)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    private void OnReceiveDragEventData(GestureEventData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        _ = Mysekai.FieldCameraManager.View;
        if (x20 == 0) goto B13;
        _ = UnityEngine.Screen.width;
        _ = UnityEngine.Screen.height;
        if (x21 == 0) goto B13;
        UnityEngine.Camera.ViewportPointToRay(/* … */);
        // cmp w8, #2
        if (ArmCondition.EQ) goto B9;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B14;
        if (w8 != 0) goto B11;
        goto B15;

    B14:
        CallIndirect(x9);

    B11:
        return;

    B9:

    B15:
        CallIndirect(x9);
        return;

    B13:
        UnresolvedCall();
    }

    protected virtual void OnReceiveDuoDragEventData(GestureEventData data)
    {
        return;
    }

    protected virtual void OnReceiveDuoTapEventData(GestureEventData data)
    {
        return;
    }

    public void OnReceiveGesture(GestureEventData data)
    {
        if (x1 == 0) goto B24;
        // cmp w8, #0x10
        if (ArmCondition.LE) goto B6;
        // cmp w8, #0x20
        if (ArmCondition.EQ) goto B22;
        // cmp w8, #0x40
        if (ArmCondition.EQ) goto B20;
        // cmp w8, #0x80
        if (ArmCondition.NE) goto B19;
        TailCall(Sekai.Mysekai.LayoutEditorStateBase.OnReceiveLongTapEventData);

    B6:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B23;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B21;
        // cmp w8, #0x10
        if (ArmCondition.NE) goto B19;
        TailCall(Sekai.Mysekai.LayoutEditorStateBase.OnReceiveDragEventData);

    B19:
        return;

    B20:
        TailJumpIndirect(x3);

    B21:
        TailJumpIndirect(x3);

    B22:
        TailJumpIndirect(x3);

    B23:
        TailCall(Sekai.Mysekai.LayoutEditorStateBase.OnReceiveTapEventData);

    B24:
        UnresolvedCall();
    }

    public void OnReceiveLayoutEditAction(LayoutEditEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x19 == 0) goto B10;
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B9;
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B10;
        CallIndirect(x9);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void OnReceiveLongTapEventData(GestureEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        _ = Mysekai.FieldCameraManager.View;
        if (x19 == 0) goto B6;
        _ = UnityEngine.Screen.width;
        _ = UnityEngine.Screen.height;
        if (x21 == 0) goto B6;
        UnityEngine.Camera.ViewportPointToRay(/* … */);
        CallIndirect(x9);
        return;

    B6:
        UnresolvedCall();
    }

    protected virtual void OnReceivePinchInOutEventData(GestureEventData data)
    {
        return;
    }

    private void OnReceiveTapEventData(GestureEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        _ = Mysekai.FieldCameraManager.View;
        if (x19 == 0) goto B6;
        _ = UnityEngine.Screen.width;
        _ = UnityEngine.Screen.height;
        if (x21 == 0) goto B6;
        UnityEngine.Camera.ViewportPointToRay(/* … */);
        CallIndirect(x9);
        return;

    B6:
        UnresolvedCall();
    }

    protected void RegisterLayoutCheckCallback()
    {
        // Generated implementations: 1, 156 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B8;

    B3:
        if (x20 == 0) goto B9;

    B4:
        if (x19 == 0) goto B12;

    B5:
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B3;

    B8:
        UnresolvedCall();
        if (x20 != 0) goto B4;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B5;

    B12:
        UnresolvedCall();
    }

    private void RemoveFixtureIfNeeded()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B12;
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = Mysekai.FixtureController.UId;
        if (x20 == 0) goto B13;
        Mysekai.MysekaiSiteModel.GetPlacedLayoutType(/* … */);
        Mysekai.BitUtility.HasFlag<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 == 0) goto B12;
        if (x8 == 0) goto B13;
        if (x9 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = Mysekai.FixtureController.UId;
        if (x19 == 0) goto B13;
        Mysekai.MysekaiSiteView.RemoveFixture(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public virtual void SelectFixture(FixtureController fixtureController)
    {
        return;
    }

    public void SelectFixtureIfNeeded(Ray ray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if (w0 == 0) goto B7;
        Mysekai.LayoutEditorStateBase.UnSelectFixture(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateEditActionSelectorEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        Mysekai.EventDispatcher.Publish(/* … */);
        goto B8;

    B7:
        CallIndirect(x9);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void SetFocus(IList<GridBound> highlightBounds, MysekaiLayoutType layoutType, bool canPlaceFixture = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x1 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailCall(Sekai.Mysekai.HUD.MysekaiGridController.SetFocus);

    B7:
        UnresolvedCall();
    }

    public void SetFocus(MysekaiLayoutType layoutType, bool canPlaceFixture = false, FixtureController fixture)
    {
        if (x1 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.HUD.MysekaiGridController.SetFocus);

    B3:
        UnresolvedCall();
    }

    public void UnSelectFixture()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B11;
        _ = Mysekai.FixtureController.FixtureId;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        Mysekai.MysekaiFixtureUtility.GetPutLayoutType(/* … */);
        Mysekai.LayoutEditorStateBase.RemoveFixtureIfNeeded(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.LayoutEditEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        Mysekai.EventDispatcher.Publish(/* … */);
        UnresolvedCall();
        if (x1 == 0) goto B11;
        if (x0 == 0) goto B11;
        TailCall(Sekai.Mysekai.HUD.MysekaiGridController.SetFocus);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    protected LayoutEditData get_EditTarget()
    {
        return Result();
    }

    protected SiteLayoutEditor get_Owner()
    {
        return Result();
    }

    protected void set_EditTarget(LayoutEditData value)
    {
        TailCall(Unresolved);
    }

    private void set_Owner(SiteLayoutEditor value)
    {
        TailCall(Unresolved);
    }

}
