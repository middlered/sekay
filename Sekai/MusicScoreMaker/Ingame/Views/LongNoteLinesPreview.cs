// Sekai.MusicScoreMaker.Ingame.Views.LongNoteLinesPreview
namespace Sekai.MusicScoreMaker.Ingame.Views;

class LongNoteLinesPreview
{
    public LongNoteLinesPreview()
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void AddOrUpdateLineForMusicScoreNote(MusicScoreNoteBase note, MusicScoreNoteBase nextNote, long startTicks, long endTicks, Sprite sprite, MusicScoreMakerData MusicScoreMakerData, Vector2 parentSize, int index, int indexMax)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B19;
        // cmp x8, x25
        if (ArmCondition.GE) goto B6;
        if (x23 == 0) goto B19;
        // cmp x8, x26
        goto B7;

    B6:

    B7:
        if (x24 == 0) goto B19;
        _ = MusicScoreMaker.Ingame.Models.MusicScoreMakerData.SelectedNoteTargetIdSet;
        if (x0 == 0) goto B19;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        goto B14;

    B11:
        _ = MusicScoreMaker.Ingame.Models.MusicScoreMakerData.SelectedNoteTargetIdSet;
        if (x23 == 0) goto B19;
        if (x0 == 0) goto B19;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B14:
        MusicScoreMaker.Ingame.Views.LongNoteLinesPreview.CalcPreviewEdgePositionsForMusicScoreNote(/* … */);
        MusicScoreMaker.Ingame.Views.LongNoteLinesPreview.CalcPreviewEdgePositionsForMusicScoreNote(/* … */);
        if (x23 == 0) goto B19;
        UnresolvedCall();
        MusicScoreMaker.Ingame.Views.LongNoteLinesPreview.GetOrCreateLine(/* … */);
        if (x0 == 0) goto B19;
        MusicScoreMaker.Ingame.Views.LongNoteLinePreview.UpdateView(/* … */);
        if (x0 == 0) goto B19;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    private void AddSpriteToCache(NoteType noteType, NoteCategory noteCategory, LongNoteLinesPreview.LongNoteType longNoteType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B5:
        if (x10 == 0) goto B12;
        // cmp w11, w22
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B8:
        goto B10;

    B9:

    B10:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    private ValueTuple<Vector2, Vector2> CalcPreviewEdgePositionsForMusicScoreNote(MusicScoreNoteBase note, long startTicks, long endTicks, Vector2 parentSizeDelta, MusicScoreMakerData MusicScoreMakerData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (x22 == 0) goto B8;

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcNoteOperation(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcNormalizedPositionFromTicks(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (x22 != 0) goto B3;

    B8:
        UnresolvedCall();
    }

    private LongNoteLinePreview CreateNewLineInstance()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B6;
        MusicScoreMaker.Ingame.Views.LongNoteLinePreview.Setup(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public void EnsureDrawOrderBehindNotes()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B6:
        if (x19 == 0) goto B9;
        UnityEngine.Transform.GetSiblingIndex(/* … */);
        if (w0 == 0) goto B4;
        UnityEngine.Transform.SetAsFirstSibling(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public int FindRayHitNoteLine(PointerEventData pointerEventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B17;
        MusicScoreMaker.Ingame.Views.LongNoteLinePreview.IsPointerOver(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        goto B15;

    B14:

    B15:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        return Result();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        goto B22;
        goto B22;
        goto B22;

    B22:
        // cmp w1, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B25;
        goto B16;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private LongNoteLinePreview GetOrCreateLine(int id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x0 == 0) goto B11;
        if (ArmCondition.LT) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        if (x0 == 0) goto B11;

    B8:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B9:
        return Result();

    B10:
        MusicScoreMaker.Ingame.Views.LongNoteLinesPreview.CreateNewLineInstance(/* … */);
        if (x0 != 0) goto B8;

    B11:
        UnresolvedCall();
    }

    private Sprite GetSpriteForMusicScoreNote(NoteType noteType, NoteCategory noteCategory)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0
        return Result();

    B4:
        UnresolvedCall();
    }

    public void HideAllLines()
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
        if (x0 == 0) goto B38;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B87;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B75;

    B13:
        if ((w9 & (1UL << 0)) != 0) goto B75;

    B14:
        UnresolvedCall();

    B75:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B80;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);

    B80:
        if ((w9 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B81;

    B19:
        if ((w9 & (1UL << 0)) != 0) goto B81;

    B20:
        UnresolvedCall();

    B81:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B84;
        UnresolvedCall();

    B84:
        if (x21 == 0) goto B35;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B26;
        goto B86;

    B25:
        if ((w9 & (1UL << 0)) != 0) goto B86;

    B26:
        UnresolvedCall();

    B86:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B36;
        UnresolvedCall();
        goto B4;

    B87:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B30:
        if (x0 == 0) goto B38;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B38;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B38;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        return;

    B34:
        UnresolvedCall();
        goto B37;

    B35:
        UnresolvedCall();
        goto B37;

    B36:
        UnresolvedCall();

    B37:

    B38:
        UnresolvedCall();
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;

    B45:
        // cmp w1, #1
        if (ArmCondition.NE) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B30;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void HidePreviouslyActiveLines()
    {
        if ((w8 & (1UL << 0)) != 0) goto B67;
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

    B67:
        if (x20 == 0) goto B31;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x0 == 0) goto B31;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B9:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B68;
        if ((w9 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B13:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B33;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x0 == 0) goto B34;
        UnresolvedCall();
        goto B9;

    B68:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:
        if (x0 == 0) goto B31;
        goto B24;

    B22:
        UnresolvedCall();

    B23:
        if (x0 == 0) goto B31;

    B24:
        // cmp w20, w8
        if (ArmCondition.GE) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B23;
        if (x22 == 0) goto B31;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B75;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);

    B75:
        if (x22 == 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B78;
        UnresolvedCall();

    B78:
        if (x22 == 0) goto B31;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x0 != 0) goto B22;

    B31:
        UnresolvedCall();

    B32:
        return;

    B33:
        UnresolvedCall();
        goto B35;

    B34:
        UnresolvedCall();

    B35:
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;

    B40:
        // cmp w1, #1
        if (ArmCondition.NE) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void InitializeLinePool()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        // cmp w8, #0
        if (ArmCondition.GT) goto B10;
        if (x0 == 0) goto B11;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, #0
        if (ArmCondition.GT) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B8:
        MusicScoreMaker.Ingame.Views.LongNoteLinesPreview.CreateNewLineInstance(/* … */);
        if (x0 == 0) goto B11;
        UnresolvedCall();
        // cmp w20, w8
        if (ArmCondition.LT) goto B8;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void InitializeSpriteCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        MusicScoreMaker.Ingame.Views.LongNoteLinesPreview.AddSpriteToCache(/* … */);
        MusicScoreMaker.Ingame.Views.LongNoteLinesPreview.AddSpriteToCache(/* … */);
        MusicScoreMaker.Ingame.Views.LongNoteLinesPreview.AddSpriteToCache(/* … */);
        MusicScoreMaker.Ingame.Views.LongNoteLinesPreview.AddSpriteToCache(/* … */);
        MusicScoreMaker.Ingame.Views.LongNoteLinesPreview.AddSpriteToCache(/* … */);
        MusicScoreMaker.Ingame.Views.LongNoteLinesPreview.AddSpriteToCache(/* … */);
        MusicScoreMaker.Ingame.Views.LongNoteLinesPreview.AddSpriteToCache(/* … */);
        MusicScoreMaker.Ingame.Views.LongNoteLinesPreview.AddSpriteToCache(/* … */);
        MusicScoreMaker.Ingame.Views.LongNoteLinesPreview.AddSpriteToCache(/* … */);
        MusicScoreMaker.Ingame.Views.LongNoteLinesPreview.AddSpriteToCache(/* … */);
        MusicScoreMaker.Ingame.Views.LongNoteLinesPreview.AddSpriteToCache(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.LongNoteLinesPreview.AddSpriteToCache);
    }

    private void OnEnable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B5;
        UnityEngine.Component.GetComponentInParent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;

    B5:
        UnresolvedCall();
    }

    public void Setup(int linePoolCount = 10)
    {
        MusicScoreMaker.Ingame.Views.LongNoteLinesPreview.InitializeLinePool(/* … */);
        MusicScoreMaker.Ingame.Views.LongNoteLinesPreview.InitializeSpriteCache(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.LongNoteLinesPreview.EnsureDrawOrderBehindNotes);
    }

    public void UpdateView(List<MusicScoreNoteBase> musicScoreNotes, long startTicks, long endTicks, MusicScoreMakerData MusicScoreMakerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B33;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x24 == 0) goto B7;
        if (w8 == 0) goto B7;
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B10;

    B7:
        MusicScoreMaker.Ingame.Views.LongNoteLinesPreview.HidePreviouslyActiveLines(/* … */);
        if (x0 == 0) goto B33;
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear);

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B10:
        if (x0 == 0) goto B33;
        _ = UnityEngine.RectTransform.rect;
        if (x22 == 0) goto B33;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetNoteIdCacheOrRebuild(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();

    B14:
        // cmp w23, #1
        if (ArmCondition.LT) goto B32;

    B16:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B33;
        // cmp x8, x9
        // cmp w22, w23
        if (ArmCondition.LT) goto B16;
        // cmp w22, #1
        if (ArmCondition.LT) goto B32;
        goto B21;

    B20:
        // cmp w26, w22
        if (ArmCondition.EQ) goto B32;

    B21:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x27 == 0) goto B33;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        // cmn w8, #1
        if (ArmCondition.NE) goto B20;
        // cmn w8, #1
        if (ArmCondition.EQ) goto B20;
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindConnectedNotes(/* … */);
        MusicScoreMaker.Ingame.Views.LongNoteLinesPreview.GetSpriteForMusicScoreNote(/* … */);
        if (x8 == 0) goto B33;
        // cmp w23, #1
        if (ArmCondition.LT) goto B20;

    B28:
        if (x0 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        MusicScoreMaker.Ingame.Views.LongNoteLinesPreview.AddOrUpdateLineForMusicScoreNote(/* … */);
        // cmp w24, w23
        if (ArmCondition.NE) goto B28;
        goto B20;

    B32:
        MusicScoreMaker.Ingame.Views.LongNoteLinesPreview.HidePreviouslyActiveLines(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return;

    B33:
        UnresolvedCall();
    }

    private static int UpperBoundIndexByTicks(List<MusicScoreNoteBase> noteList, long endTicks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        // cmp w23, #1
        if (ArmCondition.LT) goto B8;

    B5:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B10;
        // cmp x8, x19
        // cmp w21, w23
        if (ArmCondition.LT) goto B5;
        goto B9;

    B8:

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

}
