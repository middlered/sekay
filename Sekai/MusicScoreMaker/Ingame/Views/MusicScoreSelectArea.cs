// Sekai.MusicScoreMaker.Ingame.Views.MusicScoreSelectArea
namespace Sekai.MusicScoreMaker.Ingame.Views;

class MusicScoreSelectArea
{
    static MusicScoreSelectArea()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        return Result();
    }

    public MusicScoreSelectArea()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private Rect CalcSelectionRect(out Vector2 startPos, out Vector2 endPos)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B11;
        // cmp x9, x8
        if (w8 != 0) goto B6;

    B5:
        UnresolvedCall();

    B6:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcScrollDiffTicksToPreviewY(/* … */);
        if (x0 == 0) goto B13;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcLocalPoint(/* … */);
        if (x0 == 0) goto B13;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcLocalPoint(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        System.Math.Min(/* … */);
        System.Math.Max(/* … */);
        System.Math.Min(/* … */);
        System.Math.Max(/* … */);
        return Result();

    B11:
        if (w8 != 0) goto B6;
        goto B5;

    B13:
        UnresolvedCall();
    }

    public void Dispose()
    {
        MusicScoreMaker.Ingame.Views.MusicScoreSelectArea.DisposeEventDispatcher(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void DisposeEventDispatcher()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>);

    B4:
        UnresolvedCall();
    }

    public void SetActiveSelectArea(bool value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w19 & (1UL << 0)) == 0) goto B12;
        if (w8 == 0) goto B13;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;

    B7:
        if (w9 == 0) goto B17;

    B8:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B9:
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        TailCall(UnityEngine.GameObject.SetActive);

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B14:
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w9 != 0) goto B8;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    public void SetSelectAreaRect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B13;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B7:
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B11:
        if (x8 == 0) goto B18;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B15;

    B13:

    B14:
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreSelectArea.SetActiveSelectArea);

    B15:
        MusicScoreMaker.Ingame.Views.MusicScoreSelectArea.CalcSelectionRect(/* … */);
        if (x0 == 0) goto B18;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B18;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        MusicScoreMaker.Ingame.Views.MusicScoreSelectArea.UpdateMarkerPositionsFromRect(/* … */);
        goto B14;

    B18:
        UnresolvedCall();
    }

    public void SetSelectAreaRect(PointerEventData eventData)
    {
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreSelectArea.SetSelectAreaRect);
    }

    public void Setup(MusicScorePreview musicScorePreview)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        if (x8 == 0) goto B12;
        UnresolvedCall();
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x20 == 0) goto B12;
        UnityEngine.RectTransform.set_anchorMin(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.RectTransform.set_anchorMax(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x20 == 0) goto B12;
        UnityEngine.RectTransform.set_pivot(/* … */);
        MusicScoreMaker.Ingame.Views.MusicScoreSelectArea.SetupMarkers(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreSelectArea.SetupEventDispatcher);

    B12:
        UnresolvedCall();
    }

    private void SetupEventDispatcher()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>);

    B4:
        UnresolvedCall();
    }

    private void SetupMarkers()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B48;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B26;
        // cmp x9, x8
        if (w8 == 0) goto B27;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B28;

    B6:
        if (w9 == 0) goto B46;

    B7:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B47;

    B8:
        if (x0 == 0) goto B48;
        UnityEngine.Transform.SetParent(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x20 == 0) goto B48;
        UnityEngine.RectTransform.set_anchorMin(/* … */);
        if (x0 == 0) goto B48;
        UnityEngine.RectTransform.set_anchorMax(/* … */);
        if (x0 == 0) goto B48;
        UnityEngine.RectTransform.set_pivot(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x20 == 0) goto B48;
        UnityEngine.RectTransform.set_anchoredPosition3D(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x20 == 0) goto B48;
        UnityEngine.Transform.set_localRotation(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x20 == 0) goto B48;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B48;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B48;
        TailCall(UnityEngine.GameObject.SetActive);

    B26:
        if (w8 != 0) goto B5;

    B27:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B28:
        if (x0 == 0) goto B48;
        UnityEngine.Transform.SetParent(/* … */);
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        if (x21 == 0) goto B48;
        UnityEngine.RectTransform.set_anchorMin(/* … */);
        if (x0 == 0) goto B48;
        UnityEngine.RectTransform.set_anchorMax(/* … */);
        if (x0 == 0) goto B48;
        UnityEngine.RectTransform.set_pivot(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        if (x21 == 0) goto B48;
        UnityEngine.RectTransform.set_anchoredPosition3D(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        if (x21 == 0) goto B48;
        UnityEngine.Transform.set_localRotation(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();

    B42:
        if (x21 == 0) goto B48;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B48;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B48;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w9 != 0) goto B7;

    B46:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B47:
        return;

    B48:
        UnresolvedCall();
    }

    public void UpdateAreaRect()
    {
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B5;
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreSelectArea.SetSelectAreaRect);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void UpdateMarkerPositionsFromRect(Rect selectionRect, Vector2 startPos, Vector2 endPos)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // fcmp s15, s14
        if (ArmCondition.LS) goto B7;
        // fcmp s15, s14
        // fcmp s11, s10
        if (ArmCondition.LS) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        if (w8 != 0) goto B8;
        goto B14;

    B7:
        if (w8 == 0) goto B14;

    B8:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;

    B9:
        if (w8 == 0) goto B17;

    B10:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B11:
        if (x0 == 0) goto B19;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B13:
        // fcmp s11, s10
        // tst w9, w8
        if (w8 != 0) goto B8;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B15:
        if (x0 == 0) goto B19;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (w8 != 0) goto B10;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    private void UpdateMusicScoreSelectArea(UpdateMusicScoreSelectAreaEvent obj)
    {
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B5;
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreSelectArea.SetSelectAreaRect);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

}
