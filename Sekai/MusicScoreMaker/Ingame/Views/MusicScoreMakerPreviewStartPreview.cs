// Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerPreviewStartPreview
namespace Sekai.MusicScoreMaker.Ingame.Views;

class MusicScoreMakerPreviewStartPreview
{
    public MusicScoreMakerPreviewStartPreview()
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

    private void Awake()
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerPreviewStartPreview.Setup);
    }

    private long CalculateActualFocusTicks(long targetFocusTicks, long startTicks, long endTicks)
    {
        if (x1 != 0) goto B3;
        if ((x2 & (1UL << 63)) == 0) goto B3;
        return Result();

    B3:
        // fcmp s0, s1
        return Result();
    }

    private float CalculateScale()
    {
        if (ArmCondition.LE) goto B2;

    B2:
        return Result();
    }

    public void ClearPreview()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B22;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B22;

    B6:
        if (x0 == 0) goto B22;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearNoteList(/* … */);
        if (x0 == 0) goto B16;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearEventList(/* … */);
        if (x20 == 0) goto B16;
        if (x21 == 0) goto B22;
        if (x8 == 0) goto B22;
        MusicScoreMaker.Ingame.Views.NotesPreview.UpdateNotes(/* … */);
        if (x0 == 0) goto B16;
        MusicScoreMaker.Ingame.Views.LongNoteLinesPreview.UpdateView(/* … */);

    B22:
        if (w9 == 0) goto B24;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B12:
        if (x0 == 0) goto B16;
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.BarLinePreview.UpdateView);

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    private void CreateTempMusicScoreMakerData(MusicScoreMakerData sourceData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 != 0) goto B4;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Models.MusicScoreMakerData>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B23;

    B4:
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearNoteList(/* … */);
        if (x20 == 0) goto B23;
        if (x0 == 0) goto B23;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.AddNoteRange(/* … */);
        if (x0 == 0) goto B23;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearEventList(/* … */);
        if (x1 == 0) goto B10;
        if (x0 == 0) goto B23;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.AddEventRange(/* … */);

    B10:
        if (x8 == 0) goto B23;
        if (x21 == 0) goto B23;
        UnresolvedCall();
        if (w0 == 0) goto B15;
        // cmp w2, #1
        if (ArmCondition.LT) goto B16;
        System.Array.Clear(/* … */);
        goto B16;

    B15:

    B16:
        if (x8 == 0) goto B23;
        if (x19 == 0) goto B23;
        UnresolvedCall();
        if (w0 == 0) goto B21;
        // cmp w2, #1
        if (ArmCondition.LT) goto B22;
        TailCall(System.Array.Clear);

    B21:

    B22:
        return;

    B23:
        UnresolvedCall();
    }

    private long GetBarStartTicks(int bar)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (x20 == 0) goto B8;
        if (w8 == 0) goto B8;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateTicksFromBarAndProgress);

    B8:
        return Result();
    }

    private float GetEffectivePreviewScale()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B7;
        _ = UnityEngine.Transform.localScale;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetCurrentMusicScoreScale(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    private long GetFocusPositionTicks(long startTicks, long endTicks)
    {
        // fcmp s0, s1
        return Result();
    }

    public void Initialize(Action<int> onBarChanged)
    {
        TailCall(Unresolved);
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B3:
        if (w8 == 0) goto B12;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;

    B5:
        if (w8 == 0) goto B15;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B20;
        goto B18;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B10:
        if (x0 == 0) goto B19;
        MusicScoreMaker.Ingame.Input.ToolInputHandler.RemoveAllListeners(/* … */);
        if (w8 != 0) goto B4;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B13:
        if (x0 == 0) goto B19;
        UI.CustomSlider.RemoveAllListeners(/* … */);
        if (w8 != 0) goto B6;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B20:
        if (x20 == 0) goto B19;
        if (x0 == 0) goto B23;
        MusicScoreMaker.Ingame.Views.NotePreviewPool.Dispose(/* … */);
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B19:
        UnresolvedCall();
    }

    private void OnDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        if (x20 == 0) goto B14;
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B6:
        if (x0 == 0) goto B14;
        _ = UnityEngine.RectTransform.rect;
        // cmp x8, #1
        if (ArmCondition.GE) goto B11;
        goto B13;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B10:
        // cmp x8, #1
        if (ArmCondition.LT) goto B13;

    B11:
        // fcmp s3, #0.0
        if (ArmCondition.LS) goto B13;
        // fcmp s0, s1
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerPreviewStartPreview.UpdatePreviewFromFocusTicks);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void OnScrollSliderValueChanged(float value)
    {
        // cmp w8, #1
        // fcmp s0, s1
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (x20 == 0) goto B8;
        if (w8 == 0) goto B8;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateTicksFromBarAndProgress(/* … */);
        goto B9;

    B8:

    B9:
        MusicScoreMaker.Ingame.Views.MusicScoreMakerPreviewStartPreview.UpdatePreviewFromFocusTicks(/* … */);
        // cmp w8, w21
        if (ArmCondition.EQ) goto B12;
        if (x9 == 0) goto B12;
        CallIndirect(x8);

    B12:
        return;
    }

    public void SetAutoMode(bool isAutoMode)
    {
        return;
    }

    public void SetFeverStartBar(int feverStartBar)
    {
        // cmp w1, #1
        return;
    }

    public void SetMaxBar(int maxBar)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w20, #1
        // cmp w8, #1
        if (ArmCondition.EQ) goto B7;
        if (w8 == 0) goto B12;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B5:
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.UI.Slider.set_maxValue);

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ShowFocusTicksRate;
        if (w8 != 0) goto B4;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B26;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B29;
        goto B5;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B29:
        if (x0 == 0) goto B27;
        MusicScoreMaker.Ingame.Views.NotesPreview.Setup(/* … */);
        if (x0 == 0) goto B27;
        MusicScoreMaker.Ingame.Views.NotesPreview.SetInteractive(/* … */);
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B5;
        MusicScoreMaker.Ingame.Views.NotePreviewPool.SetNoteScaleMultiplier(/* … */);

    B5:
        if (w9 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;

    B7:
        if (w9 == 0) goto B18;

    B8:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B19;
        goto B21;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B16:
        if (x0 == 0) goto B27;
        MusicScoreMaker.Ingame.Views.BarLinePreview.Setup(/* … */);
        if (w9 != 0) goto B8;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;

    B19:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Input.ToolInputHandler.OnDragEvent>(/* … */);
        if (x20 == 0) goto B27;
        MusicScoreMaker.Ingame.Input.ToolInputHandler.RemoveAllAndAddListener(/* … */);

    B21:
        MusicScoreMaker.Ingame.Views.MusicScoreMakerPreviewStartPreview.SetupScrollSlider(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ShowFocusTicksRate;

    B26:
        return;

    B27:
        UnresolvedCall();
    }

    private void SetupScrollSlider()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B12;
        UnityEngine.UI.Slider.set_wholeNumbers(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.UI.Slider.set_minValue(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.UI.Slider.set_maxValue(/* … */);
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        TailCall(Sekai.UI.CustomSlider.RemoveAllAndAddListener);

    B12:
        UnresolvedCall();
    }

    private void UpdateCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ShowFocusTicksRate;
        return;
    }

    private void UpdateCachedMaxTicks()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (x20 == 0) goto B8;
        if (w8 == 0) goto B8;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateTicksFromBarAndProgress(/* … */);
        return;

    B8:
        return;
    }

    private void UpdateFocusTickLine()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        goto B11;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B10:
        return;

    B11:
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();

    B14:
        if (x8 == 0) goto B23;
        if (x20 == 0) goto B23;
        if (w8 == 0) goto B23;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateTicksFromBarAndProgress(/* … */);
        // cmp x0, x8
        if (ArmCondition.GE) goto B24;
        goto B25;

    B21:
        // cmp x20, x8
        if (ArmCondition.GE) goto B24;
        goto B25;

    B23:
        // cmp x20, x8
        if (ArmCondition.LT) goto B25;

    B24:
        // cmp x20, x8
        if (ArmCondition.LE) goto B28;

    B25:
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        TailCall(UnityEngine.GameObject.SetActive);

    B28:
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B34;
        _ = UnityEngine.RectTransform.rect;
        // cmp x8, #1
        if (ArmCondition.LT) goto B10;
        if (x19 == 0) goto B34;
        _ = UnityEngine.RectTransform.anchoredPosition;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B34:
        UnresolvedCall();
    }

    private void UpdatePreview(MusicScoreMakerData musicScoreMakerData, long startTicks, long endTicks, int bar)
    {
        // fcmp s0, s1
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerPreviewStartPreview.UpdatePreview);
    }

    private void UpdatePreview(MusicScoreMakerData musicScoreMakerData, long startTicks, long endTicks, int bar, long focusTicks)
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B2:
        if (x20 == 0) goto B13;

    B3:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B14;
        if (x21 == 0) goto B14;
        if (w8 == 0) goto B14;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateTicksFromBarAndProgress(/* … */);
        goto B15;

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B12:
        MusicScoreMaker.Ingame.Views.MusicScoreMakerPreviewStartPreview.Setup(/* … */);
        if (x20 != 0) goto B3;

    B13:
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerPreviewStartPreview.ClearPreview);

    B14:

    B15:
        MusicScoreMaker.Ingame.Views.MusicScoreMakerPreviewStartPreview.CreateTempMusicScoreMakerData(/* … */);
        MusicScoreMaker.Ingame.Views.MusicScoreMakerPreviewStartPreview.GetEffectivePreviewScale(/* … */);
        if (w8 == 0) goto B23;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B24;

    B40:
        if (w9 == 0) goto B48;

    B41:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B28;

    B19:
        MusicScoreMaker.Ingame.Views.MusicScoreMakerPreviewStartPreview.UpdateFocusTickLine(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B20:
        if (w9 == 0) goto B34;

    B21:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        goto B38;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B40;

    B24:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x20 == 0) goto B39;
        if (x23 == 0) goto B46;
        if (x8 == 0) goto B46;
        MusicScoreMaker.Ingame.Views.NotesPreview.UpdateNotes(/* … */);
        if (x0 == 0) goto B39;
        MusicScoreMaker.Ingame.Views.LongNoteLinesPreview.UpdateView(/* … */);

    B46:
        if (x0 == 0) goto B39;
        MusicScoreMaker.Ingame.Views.NotesPreview.SetInteractive(/* … */);
        if (w9 != 0) goto B41;

    B48:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B28:
        if (ArmCondition.LE) goto B30;

    B30:
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        MusicScoreMaker.Ingame.Views.BarLinePreview.UpdateView(/* … */);
        MusicScoreMaker.Ingame.Views.MusicScoreMakerPreviewStartPreview.UpdateFocusTickLine(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B33:
        UnresolvedCall();
        if (w9 != 0) goto B21;

    B34:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B38;

    B35:
        if ((w8 & (1UL << 0)) != 0) goto B38;
        if (x0 == 0) goto B39;
        CallIndirect(x9);

    B38:
        return;

    B39:
        UnresolvedCall();
    }

    public void UpdatePreviewFromBar(MusicScoreMakerData musicScoreMakerData, int bar)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B13;

    B6:
        if (x22 == 0) goto B13;
        if (w8 == 0) goto B13;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateTicksFromBarAndProgress(/* … */);
        if ((x0 & (1UL << 63)) == 0) goto B14;

    B11:
        if (x21 != 0) goto B15;
        goto B20;

    B13:
        if ((x0 & (1UL << 63)) != 0) goto B11;

    B14:
        // cmp x0, x8
        if (x21 == 0) goto B20;

    B15:
        if (x8 == 0) goto B20;
        if (w8 == 0) goto B20;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateBarAndProgressFromTicks(/* … */);
        goto B21;

    B20:

    B21:
        // fcmp s0, s1
        // cmp w9, #1
        MusicScoreMaker.Ingame.Views.MusicScoreMakerPreviewStartPreview.UpdatePreview(/* … */);
        return;
    }

    private void UpdatePreviewFromFocusTicks(long targetFocusTicks, bool shouldInvokeBarChanged)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B16;
        if ((x22 & (1UL << 63)) != 0) goto B5;
        // cmp x8, x22
        goto B6;

    B5:

    B6:
        // fcmp s0, s1
        if (x8 == 0) goto B11;
        if (w8 == 0) goto B11;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateBarAndProgressFromTicks(/* … */);
        goto B12;

    B11:

    B12:
        // cmp w9, #1
        MusicScoreMaker.Ingame.Views.MusicScoreMakerPreviewStartPreview.UpdatePreview(/* … */);
        if (w20 == 0) goto B16;
        // cmp w24, w26
        if (ArmCondition.EQ) goto B16;
        if (x8 == 0) goto B16;
        CallIndirect(x9);

    B16:
        return;
    }

    private void UpdateScrollSliderValue()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B7;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B6:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B7:
        return;

    B8:
        if (x0 == 0) goto B10;
        TailJumpIndirect(x2);

    B10:
        UnresolvedCall();
    }

}
