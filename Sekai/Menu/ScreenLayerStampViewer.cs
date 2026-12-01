// Sekai.Menu.ScreenLayerStampViewer
namespace Sekai.Menu;

class ScreenLayerStampViewer
{
    public ScreenLayerStampViewer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private Vector2 CalcMoveValue(PointerEventData eventData, bool isInputEnd)
    {
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B31:
        if (x0 == 0) goto B12;

    B4:
        // cmp w22, w8
        if (ArmCondition.GE) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B33:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        // cmp x8, x19
        if (ArmCondition.EQ) goto B19;
        if (x0 != 0) goto B4;

    B12:
        UnresolvedCall();

    B13:
        if ((w20 & (1UL << 0)) != 0) goto B36;
        if (x19 == 0) goto B12;
        CallConstructor<System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B36:
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        goto B30;

    B19:
        if ((w9 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B38:
        if ((w9 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if ((w20 & (1UL << 0)) != 0) goto B29;
        CallConstructor<System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();

    B29:

    B30:
        return Result();
    }

    private IEnumerator Initialize(string assetBundleName, string fileName)
    {
        // Generated implementations: 6, 1364 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected virtual void OnBeginDrag(PointerEventData eventData)
    {
        TailCall(Sekai.Menu.ScreenLayerStampViewer.CalcMoveValue);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        ScreenLayer.ScreenBootDone(/* … */);
        if (w8 == 0) goto B10;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;

    B3:
        if (x1 == 0) goto B12;
        // cmp w11, w9
        if (ArmCondition.LO) goto B13;
        // cmp x10, x8
        if (ArmCondition.NE) goto B13;
        // cmp w11, w9
        if (ArmCondition.LO) goto B13;
        // cmp x9, x8
        if (ArmCondition.NE) goto B13;
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
        UnresolvedCall();
        ScreenLayer.ScreenBootDone(/* … */);
        if (w8 != 0) goto B2;

    B10:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B11:
        UnresolvedCall();

    B12:
        TailCall(Unresolved);

    B13:
        UnresolvedCall();
    }

    private void OnClick()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        HeaderUtility.ShowHeader(/* … */);
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.BackUIScreen);

    B4:
        UnresolvedCall();
        HeaderUtility.ShowHeader(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    protected virtual void OnDrag(PointerEventData eventData)
    {
        TailCall(Sekai.Menu.ScreenLayerStampViewer.CalcMoveValue);
    }

    protected virtual void OnEndDrag(PointerEventData eventData)
    {
        TailCall(Sekai.Menu.ScreenLayerStampViewer.CalcMoveValue);
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        return;
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if (x8 == 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B4:
        UnresolvedCall();
    }

    private void OnInputAction(PointerEventData eventData, bool isInputEnd)
    {
        TailCall(Sekai.Menu.ScreenLayerStampViewer.CalcMoveValue);
    }

    private void OnMove(Vector2 move)
    {
        return;
    }

    private void OnPinchScale(PointerGestureData data)
    {
        if (x1 == 0) goto B18;
        // fcmp s0, #0.0
        if (ArmCondition.NE) goto B3;

    B2:
        return;

    B3:
        if (x0 == 0) goto B18;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Transform.localScale;
        UnityEngine.Transform.set_localScale(/* … */);
        _ = ClientConfig.Archive.ArchiveStampPinchOutMinScale;
        if (x0 == 0) goto B18;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Transform.localScale;
        // fcmp s8, s0
        if (ArmCondition.LE) goto B11;
        if (x0 == 0) goto B18;
        _ = UnityEngine.UI.Graphic.rectTransform;
        _ = ClientConfig.Archive.ArchiveStampPinchOutMinScale;
        _ = ClientConfig.Archive.ArchiveStampPinchOutMinScale;
        if (x19 == 0) goto B18;
        goto B17;

    B11:
        if (x0 == 0) goto B18;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Transform.localScale;
        _ = ClientConfig.Archive.ArchiveStampPinchOutMaxScale;
        // fcmp s8, s0
        if (ArmCondition.LE) goto B2;
        if (x0 == 0) goto B18;
        _ = UnityEngine.UI.Graphic.rectTransform;
        _ = ClientConfig.Archive.ArchiveStampPinchOutMaxScale;
        _ = ClientConfig.Archive.ArchiveStampPinchOutMaxScale;
        if (x19 == 0) goto B18;

    B17:
        TailCall(UnityEngine.Transform.set_localScale);

    B18:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    public void TweenKill()
    {
        if (x0 == 0) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        TailCall(Sekai.HeaderUtility.ShowBackUIScreen);
    }

    public Action get_OnBackKey()
    {
        return Result();
    }

    public void set_OnBackKey(Action value)
    {
        TailCall(Unresolved);
    }

}
