// Sekai.MusicScoreMaker.Ingame.Views.ClipboardCachePreview
namespace Sekai.MusicScoreMaker.Ingame.Views;

class ClipboardCachePreview
{
    public ClipboardCachePreview()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.ClipboardCachePreview.Setup);
    }

    private void CalculateDisplayRange(List<MusicScoreNoteBase> notes, List<MusicScoreEventData> events)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        if (w8 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;
        goto B7;

    B6:
        // cmp w21, w8
        if (ArmCondition.GE) goto B13;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B15;
        // cmp x8, x23
        if (ArmCondition.GE) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B15;
        goto B6;

    B11:
        goto B14;

    B12:

    B13:

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private float CalculateScale()
    {
        if (ArmCondition.LE) goto B2;

    B2:
        return Result();
    }

    private void ClearPreview()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B6:
        if (x0 == 0) goto B10;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearNoteList(/* … */);
        if (x0 == 0) goto B17;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearEventList(/* … */);
        if (x0 == 0) goto B17;
        MusicScoreMaker.Ingame.Views.NotesPreview.UpdateView(/* … */);

    B10:
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B12:
        if (x20 == 0) goto B17;
        if (x0 == 0) goto B17;
        _ = UnityEngine.RectTransform.rect;
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.BarLinePreview.DisplayBarAndBeatLines);

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    private void CreateTempMusicScoreMakerData(ClipboardCacheData cacheData, bool isFlipHorizontal)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 != 0) goto B4;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Models.MusicScoreMakerData>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B4:
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearNotes(/* … */);
        if (x23 == 0) goto B35;
        UnresolvedCall();
        if (w0 == 0) goto B8;
        // cmp w2, #1
        if (ArmCondition.LT) goto B9;
        System.Array.Clear(/* … */);
        goto B9;

    B8:

    B9:
        if (x20 == 0) goto B35;
        if (w22 == 0) goto B29;
        if (x0 == 0) goto B35;

    B13:
        // cmp w22, w8
        if (ArmCondition.GE) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B35;
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.Clone(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B19;
        if (w8 == 0) goto B20;

    B17:
        if (x24 != 0) goto B21;
        goto B35;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B20:
        UnresolvedCall();
        if (x24 == 0) goto B35;

    B21:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B24;
        // cmp w8, #2
        if (ArmCondition.NE) goto B26;
        goto B25;

    B24:

    B25:

    B26:
        if (x0 == 0) goto B35;
        UnresolvedCall();
        if (x0 != 0) goto B13;
        goto B35;

    B29:
        if (x0 == 0) goto B35;

    B31:
        // cmp w22, w8
        if (ArmCondition.GE) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B35;
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.Clone(/* … */);
        if (x0 == 0) goto B35;
        UnresolvedCall();
        if (x0 != 0) goto B31;

    B35:
        UnresolvedCall();

    B36:
        if (x0 == 0) goto B35;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.AddNoteRange(/* … */);
        if (x0 == 0) goto B35;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearEventList(/* … */);
        if (x1 == 0) goto B41;
        if (x0 == 0) goto B35;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.AddEventRange(/* … */);

    B41:
        if (x0 == 0) goto B35;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearSelectedNotes(/* … */);
        if (x0 == 0) goto B35;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearSelectedTemporaryNotes(/* … */);
        if (x0 == 0) goto B35;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearSelectedEvents(/* … */);
        if (x0 == 0) goto B35;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearSelectedTemporaryEvents(/* … */);
        if (x0 == 0) goto B35;
        UnresolvedCall();
        return;
    }

    private void DisableRaycastTargets()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B5:
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        // cmp w20, w8
        if (ArmCondition.LT) goto B5;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void FlipNoteDirection(MusicScoreNoteBase note)
    {
        if (x1 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B4;
        // cmp w8, #2
        if (ArmCondition.NE) goto B6;
        goto B5;

    B4:

    B5:

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private static void FlipNoteLanePosition(MusicScoreNoteBase note)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x19 == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x19 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (x0 == 0) goto B9;
        MusicScoreMaker.Ingame.Views.NotesPreview.Dispose(/* … */);

    B8:
        UnresolvedCall();
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;

    B5:
        if (w8 == 0) goto B19;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B20;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;

    B12:
        if (x0 == 0) goto B23;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B12;

    B14:

    B15:
        return;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B17:
        if (x0 == 0) goto B23;
        MusicScoreMaker.Ingame.Views.NotesPreview.Setup(/* … */);
        if (w8 != 0) goto B6;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B20:
        if (x0 == 0) goto B23;
        MusicScoreMaker.Ingame.Views.BarLinePreview.Setup(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B23:
        UnresolvedCall();
    }

    public void UpdatePreview(ClipboardCacheData cacheData, bool isFlipHorizontal = false)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        UnresolvedCall();
        if (x20 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        MusicScoreMaker.Ingame.Views.ClipboardCachePreview.Setup(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B13;

    B6:
        if (x8 == 0) goto B13;
        if (w8 == 0) goto B13;
        MusicScoreMaker.Ingame.Views.ClipboardCachePreview.CreateTempMusicScoreMakerData(/* … */);
        MusicScoreMaker.Ingame.Views.ClipboardCachePreview.CalculateDisplayRange(/* … */);
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;

    B10:
        if (w8 == 0) goto B17;

    B11:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;
        goto B27;

    B13:
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.ClipboardCachePreview.ClearPreview);

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B15:
        if (x0 == 0) goto B28;
        MusicScoreMaker.Ingame.Views.NotesPreview.UpdateView(/* … */);
        if (w8 != 0) goto B11;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B27;

    B18:
        if (x0 == 0) goto B28;
        _ = UnityEngine.RectTransform.rect;
        if (ArmCondition.LE) goto B21;
        // fcmp s0, #0.0
        goto B22;

    B21:

    B22:
        if (x8 == 0) goto B28;
        if (x19 == 0) goto B28;
        if (w9 == 0) goto B27;
        if (x0 == 0) goto B28;
        _ = UnityEngine.RectTransform.rect;
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.BarLinePreview.DisplayBarAndBeatLines);

    B27:
        return;

    B28:
        UnresolvedCall();
    }

}
