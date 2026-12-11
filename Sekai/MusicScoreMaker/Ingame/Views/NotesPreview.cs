// Sekai.MusicScoreMaker.Ingame.Views.NotesPreview
namespace Sekai.MusicScoreMaker.Ingame.Views;

class NotesPreview
{
    public NotesPreview()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        MusicScoreMaker.Ingame.Views.NotePreviewPool.Dispose(/* … */);
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void EnsureRaycastControlCanvasGroup()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B7;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B6:
        UnityEngine.Component.TryGetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B7:
        return;

    B8:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

    public RectTransform GetNoteInstanceRectTransform()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, #1
        if (ArmCondition.LT) goto B3;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;
        if (x20 == 0) goto B16;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return Result();

    B16:
        UnresolvedCall();
    }

    private static int LowerBoundIndexByTicks(IList<MusicScoreNoteBase> noteList, long startTicks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B20;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.LT) goto B19;

    B8:

    B9:
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        goto B15;

    B14:

    B15:
        CallIndirect(x8);
        if (x0 == 0) goto B20;
        // cmp x8, x19
        // cmp w21, w22
        if (ArmCondition.LT) goto B9;
        return Result();

    B18:
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.GE) goto B8;

    B19:
        return Result();

    B20:
        UnresolvedCall();
    }

    public void MarkSiblingIndicesDirty()
    {
        if (x8 == 0) goto B2;

    B2:
        return;
    }

    private void ProcessSelectedNoteTarget(int noteId, MusicScoreMakerData MusicScoreMakerData, long startTicks, long endTicks, Nullable<float> customMusicScoreScale)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        if (x21 == 0) goto B16;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.FindNote(/* … */);
        if (x0 == 0) goto B15;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcNoteOperation(/* … */);
        // cmp x8, x22
        if (ArmCondition.LT) goto B10;
        // cmp x8, x20
        if (ArmCondition.LE) goto B13;

    B10:
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B15;

    B13:
        if (x0 == 0) goto B16;
        MusicScoreMaker.Ingame.Views.NotePreviewPool.UpdateOrSpawn(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public void Refresh()
    {
        if (x0 == 0) goto B2;
        MusicScoreMaker.Ingame.Views.NotePreviewPool.ReleaseAll(/* … */);
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public void RefreshNoteDrawingOrder()
    {
        if (x8 == 0) goto B3;
        // cmp w9, #1
        if (ArmCondition.NE) goto B3;
        MusicScoreMaker.Ingame.Views.NotePreviewPool.UpdateSiblingIndices(/* … */);

    B3:
        if (x0 == 0) goto B5;
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.LongNoteLinesPreview.EnsureDrawOrderBehindNotes);

    B5:
        return;
    }

    public void SetHideNoInGameSprite(bool hide)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.NotePreviewPool.SetHideNoInGameSprite);

    B2:
        return;
    }

    public void SetInteractive(bool isInteractive)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (x20 == 0) goto B19;
        goto B6;

    B17:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        goto B24;
        goto B24;
        goto B24;
        goto B24;

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B18;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetNoteScaleMultiplier(float multiplier)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.NotePreviewPool.SetNoteScaleMultiplier);

    B2:
        return;
    }

    public void SetNotesRaycastEnabled(bool isEnabled)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, w19
        if (ArmCondition.EQ) goto B10;
        MusicScoreMaker.Ingame.Views.NotesPreview.EnsureRaycastControlCanvasGroup(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B9;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B7:
        if (x0 == 0) goto B11;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);

    B9:

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void Setup(int notePoolCount = 50, int linePoolCount = 10)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        MusicScoreMaker.Ingame.Views.LongNoteLinesPreview.Setup(/* … */);
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B8;

    B6:
        MusicScoreMaker.Ingame.Views.NotesPreview.EnsureRaycastControlCanvasGroup(/* … */);
        return;

    B7:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B6;

    B8:
        _ = UnityEngine.Component.transform;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Views.NotePreviewPool>(/* … */);
        UnresolvedCall();
        goto B6;

    B9:
        UnresolvedCall();
    }

    private void UpdateNotes(MusicScoreMakerData MusicScoreMakerData, long startTicks, long endTicks, Nullable<float> customMusicScoreScale)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B114;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B114;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B114;
        MusicScoreMaker.Ingame.Views.NotePreviewPool.RefreshParentRectCache(/* … */);
        if (x22 == 0) goto B114;
        if (x24 == 0) goto B114;
        if (w8 == 0) goto B26;
        MusicScoreMaker.Ingame.Views.NotesPreview.LowerBoundIndexByTicks(/* … */);
        MusicScoreMaker.Ingame.Views.NotesPreview.UpperBoundIndexByTicks(/* … */);
        // cmp w25, w0
        if (ArmCondition.GE) goto B22;
        goto B12;

    B10:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B11:
        // cmp w26, w25
        if (ArmCondition.EQ) goto B22;

    B12:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x27 == 0) goto B114;
        if (x0 == 0) goto B114;
        MusicScoreMaker.Ingame.Views.NotePreviewPool.UpdateOrSpawn(/* … */);
        if (x0 == 0) goto B114;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B114;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        // cmn w8, #1
        if (ArmCondition.EQ) goto B19;
        if (x0 == 0) goto B114;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B19:
        // cmn w8, #1
        if (ArmCondition.EQ) goto B11;
        if (x0 != 0) goto B10;
        goto B114;

    B22:
        if (x20 == 0) goto B114;
        UnresolvedCall();
        if (w0 == 0) goto B30;
        // cmp w2, #1
        if (ArmCondition.LT) goto B31;
        System.Array.Clear(/* … */);
        goto B31;

    B26:
        if (x19 == 0) goto B114;
        UnresolvedCall();
        if (w0 == 0) goto B91;
        // cmp w2, #1
        if (ArmCondition.LT) goto B92;
        System.Array.Clear(/* … */);
        goto B92;

    B30:

    B31:
        if (x8 == 0) goto B114;
        if (x0 == 0) goto B114;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B34:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B69;
        if ((w9 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B39;
        goto B40;

    B38:
        if ((w9 & (1UL << 0)) != 0) goto B40;

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B44;
        goto B45;

    B43:
        if ((w9 & (1UL << 0)) != 0) goto B45;

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B116;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B34;
        if (x26 == 0) goto B62;
        if ((w9 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B52;
        goto B53;

    B51:
        if ((w9 & (1UL << 0)) != 0) goto B53;

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B119;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B34;
        if ((w9 & (1UL << 0)) != 0) goto B58;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B59;
        goto B60;

    B58:
        if ((w9 & (1UL << 0)) != 0) goto B60;

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B121;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B34;

    B62:
        if ((w9 & (1UL << 0)) != 0) goto B65;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B66;
        goto B67;

    B65:
        if ((w9 & (1UL << 0)) != 0) goto B67;

    B66:
        UnresolvedCall();

    B67:
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B120;
        UnresolvedCall();
        goto B34;

    B69:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B70:
        if (x0 == 0) goto B114;

    B72:
        // cmp w24, w8
        if (ArmCondition.GE) goto B76;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x25 == 0) goto B114;
        MusicScoreMaker.Ingame.Views.NotePreviewPool.Release(/* … */);
        if (x0 != 0) goto B72;
        goto B114;

    B76:
        if (x0 == 0) goto B114;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B78:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B89;
        if ((w9 & (1UL << 0)) != 0) goto B82;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B83;
        goto B84;

    B82:
        if ((w9 & (1UL << 0)) != 0) goto B84;

    B83:
        UnresolvedCall();

    B84:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B115;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B78;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.FindNote(/* … */);
        if (x1 == 0) goto B78;
        if (x0 == 0) goto B118;
        MusicScoreMaker.Ingame.Views.NotePreviewPool.UpdateOrSpawn(/* … */);
        goto B78;

    B89:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B90:
        MusicScoreMaker.Ingame.Views.NotesPreview.UpdateSelectedNoteTarget(/* … */);
        return;

    B91:

    B92:
        if (x8 == 0) goto B114;
        if (x0 == 0) goto B114;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B95:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B108;
        if ((w9 & (1UL << 0)) != 0) goto B99;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B100;
        goto B101;

    B99:
        if ((w9 & (1UL << 0)) != 0) goto B101;

    B100:
        UnresolvedCall();

    B101:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B104;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B105;
        goto B106;

    B104:
        if ((w9 & (1UL << 0)) != 0) goto B106;

    B105:
        UnresolvedCall();

    B106:
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B117;
        UnresolvedCall();
        goto B95;

    B108:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B109:
        if (x0 == 0) goto B114;

    B111:
        // cmp w24, w8
        if (ArmCondition.GE) goto B90;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x25 == 0) goto B114;
        MusicScoreMaker.Ingame.Views.NotePreviewPool.Release(/* … */);
        if (x0 != 0) goto B111;

    B114:
        UnresolvedCall();

    B115:
        UnresolvedCall();
        goto B122;

    B116:
        UnresolvedCall();
        goto B122;

    B117:
        UnresolvedCall();
        goto B122;

    B118:
        UnresolvedCall();
        goto B122;

    B119:
        UnresolvedCall();
        goto B122;

    B120:
        UnresolvedCall();
        goto B122;

    B121:
        UnresolvedCall();

    B122:
        goto B148;
        goto B148;
        goto B148;
        goto B148;
        goto B148;
        goto B148;
        goto B152;
        goto B152;
        goto B152;
        goto B142;
        goto B142;
        goto B148;
        goto B148;
        goto B148;
        goto B148;
        goto B152;
        goto B152;
        goto B148;
        goto B152;
        goto B142;

    B142:
        // cmp w1, #1
        if (ArmCondition.NE) goto B146;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x24 == 0) goto B109;
        goto B154;

    B146:
        UnresolvedCall();
        goto B156;
        goto B148;

    B148:
        // cmp w1, #1
        if (ArmCondition.NE) goto B151;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x24 == 0) goto B70;
        goto B154;

    B151:
        UnresolvedCall();
        goto B156;

    B152:
        // cmp w1, #1
        if (ArmCondition.NE) goto B155;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x24 == 0) goto B90;

    B154:
        UnresolvedCall();

    B155:
        UnresolvedCall();

    B156:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateSelectedNoteTarget(MusicScoreMakerData MusicScoreMakerData, long startTicks, long endTicks, Nullable<float> customMusicScoreScale)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B13;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B13;

    B6:
        // cmp w24, w8
        if (ArmCondition.GE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        MusicScoreMaker.Ingame.Views.NotesPreview.ProcessSelectedNoteTarget(/* … */);
        if (x0 != 0) goto B6;
        goto B13;

    B9:
        if (x0 == 0) goto B13;

    B11:
        // cmp w24, w8
        if (ArmCondition.GE) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        MusicScoreMaker.Ingame.Views.NotesPreview.ProcessSelectedNoteTarget(/* … */);
        if (x0 != 0) goto B11;

    B13:
        UnresolvedCall();

    B14:
        return;
    }

    public void UpdateView(MusicScoreMakerData MusicScoreMakerData, long startTicks, long endTicks)
    {
        if (x1 == 0) goto B4;
        if (x8 == 0) goto B4;
        MusicScoreMaker.Ingame.Views.NotesPreview.UpdateNotes(/* … */);
        if (x0 == 0) goto B5;
        MusicScoreMaker.Ingame.Views.LongNoteLinesPreview.UpdateView(/* … */);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void UpdateView(MusicScoreMakerData MusicScoreMakerData, long startTicks, long endTicks, Nullable<float> customMusicScoreScale)
    {
        if (x1 == 0) goto B4;
        if (x8 == 0) goto B4;
        MusicScoreMaker.Ingame.Views.NotesPreview.UpdateNotes(/* … */);
        if (x0 == 0) goto B5;
        MusicScoreMaker.Ingame.Views.LongNoteLinesPreview.UpdateView(/* … */);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    private static int UpperBoundIndexByTicks(IList<MusicScoreNoteBase> noteList, long endTicks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B20;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.LT) goto B19;

    B8:

    B9:
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        goto B15;

    B14:

    B15:
        CallIndirect(x8);
        if (x0 == 0) goto B20;
        // cmp x8, x19
        // cmp w21, w22
        if (ArmCondition.LT) goto B9;
        return Result();

    B18:
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.GE) goto B8;

    B19:
        return Result();

    B20:
        UnresolvedCall();
    }

    public LongNoteLinesPreview get_LongNoteLinesPreview()
    {
        return Result();
    }

    public Dictionary<int, NotePreview> get_NoteDict()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public RectTransform get_RectTransform()
    {
        return Result();
    }

}
