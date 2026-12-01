// Sekai.MusicScoreMaker.Ingame.Views.InvalidPlacementMarkersView
namespace Sekai.MusicScoreMaker.Ingame.Views;

class InvalidPlacementMarkersView
{
    public InvalidPlacementMarkersView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Clear()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        MusicScoreMaker.Ingame.Views.InvalidPlacementMarkersView.SetActiveRange(/* … */);

    B2:
        return;
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B24;
        if (x0 == 0) goto B25;
        goto B7;

    B5:
        UnityEngine.Object.Destroy(/* … */);

    B6:
        if (x0 == 0) goto B25;

    B7:
        // cmp w20, w8
        if (ArmCondition.GE) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        goto B12;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B12:
        if (x21 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        goto B17;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B17:
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B19:
        UnresolvedCall();
        if (w0 == 0) goto B22;
        // cmp w2, #1
        if (ArmCondition.LT) goto B23;
        System.Array.Clear(/* … */);
        goto B23;

    B22:

    B23:
        UnresolvedCall();
        UnresolvedCall();

    B24:
        return;

    B25:
        UnresolvedCall();
    }

    private RectTransform GetOrCreate(int index, RectTransform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B27;
        // cmp w8, w19
        if (ArmCondition.LE) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B6:
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B26;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B19;
        // cmp x9, x8
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B20;
        goto B22;

    B19:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B22;

    B20:
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B27;
        UnityEngine.Transform.SetParent(/* … */);

    B22:
        if (x0 == 0) goto B27;
        // cmp w8, w19
        if (ArmCondition.LE) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B26;

    B25:
        UnresolvedCall();

    B26:
        return Result();

    B27:
        UnresolvedCall();
    }

    private static bool IsRangeType(InvalidPlacementType type)
    {
        // cmp w0, #8
        return Result();
    }

    private void OnDestroy()
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.InvalidPlacementMarkersView.Dispose);
    }

    private void ResetCache()
    {
        return;
    }

    private void SetActiveRange(int activeCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        goto B5;

    B4:
        if (x0 == 0) goto B15;

    B5:
        // cmp w21, w8
        if (ArmCondition.GE) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        goto B10;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B10:
        if (x22 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        // cmp w21, w19
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w25, w0
        if (ArmCondition.EQ) goto B4;
        // cmp w21, w19
        UnityEngine.GameObject.SetActive(/* … */);
        goto B4;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B5;

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;

    B3:
        // cmp x9, x8
        // cmp x9, x8
        goto B7;

    B4:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;

    B5:
        _ = UnityEngine.Component.transform;
        if (x0 != 0) goto B3;

    B6:

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;
        MusicScoreMaker.Ingame.Views.InvalidPlacementMarkersView.SetActiveRange(/* … */);

    B9:
        return;
    }

    public void Setup(RectTransform container, GameObject prefab, float height)
    {
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;

    B2:
        MusicScoreMaker.Ingame.Views.InvalidPlacementMarkersView.SetActiveRange(/* … */);
        return;
    }

    private bool ShouldSkipUpdate(long startTicks, long endTicks, int count, int visiblePlacementsHash)
    {
        // cmp x8, x1
        if (ArmCondition.NE) goto B4;
        // cmp x8, x2
        if (ArmCondition.NE) goto B4;
        // cmp w8, w3
        if (ArmCondition.NE) goto B4;
        // cmp w8, w4
        return Result();

    B4:
        return Result();
    }

    private void UpdateCache(long startTicks, long endTicks, int count, int visiblePlacementsHash)
    {
        return;
    }

    public void UpdateMarkers(MusicScoreMakerData musicScore, long startTicks, long endTicks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B55;
        if (w9 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if (x22 != 0) goto B7;
        goto B20;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (x22 == 0) goto B20;

    B7:
        if ((w0 & (1UL << 0)) != 0) goto B20;
        if (x22 == 0) goto B20;
        // cmp w24, #1
        if (ArmCondition.LT) goto B21;
        goto B13;

    B11:

    B12:
        // cmp w24, w23
        if (ArmCondition.EQ) goto B22;

    B13:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B56;
        // cmp w10, #7
        // ccmp w10, #0, #4, ls
        if (ArmCondition.EQ) goto B18;
        // cmp x9, x20
        // ccmp x11, x21, #8, le
        if (ArmCondition.LT) goto B12;

    B16:
        if (w10 == 0) goto B11;
        goto B11;

    B18:
        // cmp x9, x20
        // ccmp x9, x21, #8, le
        if (ArmCondition.LT) goto B12;
        goto B16;

    B20:
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.InvalidPlacementMarkersView.SetActiveRange);

    B21:

    B22:
        // cmp x8, x21
        if (ArmCondition.NE) goto B26;
        // cmp x8, x20
        if (ArmCondition.NE) goto B26;
        // cmp w8, w24
        if (ArmCondition.NE) goto B26;
        // cmp w8, w26
        if (ArmCondition.EQ) goto B55;

    B26:
        if (w8 == 0) goto B30;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;

    B28:
        if (x26 != 0) goto B33;
        goto B56;

    B30:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;

    B31:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B56;
        // cmp x9, x8
        if (ArmCondition.NE) goto B56;

    B33:
        _ = UnityEngine.RectTransform.rect;
        _ = UnityEngine.RectTransform.anchoredPosition;
        // cmp w24, #1
        if (ArmCondition.LT) goto B53;
        goto B36;

    B35:
        // cmp w8, w25
        if (ArmCondition.EQ) goto B54;

    B36:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B56;
        // cmp w9, #3
        if (ArmCondition.LO) goto B35;
        // cmp w8, #7
        // ccmp w8, #0, #4, ls
        if (ArmCondition.EQ) goto B51;
        // cmp x27, x8
        // ccmp x28, x8, #8, le
        if (ArmCondition.LT) goto B35;

    B40:
        MusicScoreMaker.Ingame.Views.InvalidPlacementMarkersView.GetOrCreate(/* … */);
        if (w20 == 0) goto B46;
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcPreviewCenterXAndWidth(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcPreviewPositionYFromTicks(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcPreviewPositionYFromTicks(/* … */);
        // fcmp s0, s2
        goto B49;

    B46:
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcPreviewCenterXAndWidth(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcPreviewPositionYFromTicks(/* … */);

    B49:
        if (x26 == 0) goto B56;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        goto B35;

    B51:
        // cmp x27, x8
        // ccmp x27, x8, #8, le
        if (ArmCondition.LT) goto B35;
        goto B40;

    B53:

    B54:
        MusicScoreMaker.Ingame.Views.InvalidPlacementMarkersView.SetActiveRange(/* … */);

    B55:
        return;

    B56:
        UnresolvedCall();
    }

}
