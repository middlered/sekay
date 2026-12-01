// Sekai.MusicScoreMaker.Ingame.Views.MusicScorePreview
namespace Sekai.MusicScoreMaker.Ingame.Views;

class MusicScorePreview
{
    static MusicScorePreview()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.IsEditRestrictedEvent>(/* … */);
        TailCall(Unresolved);
    }

    public MusicScorePreview()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void CalculateSelectedObjectsBounds(MusicScoreMakerData musicScore, long startTicks, long endTicks, out Nullable<Vector2> anchoredPosition, out Nullable<Vector2> sizeDelta)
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
        if (x23 == 0) goto B92;
        _ = MusicScoreMaker.Ingame.Models.MusicScoreMakerData.SelectedNoteTargetIdSet;
        if (x0 == 0) goto B92;
        _ = MusicScoreMaker.Ingame.Models.MusicScoreMakerData.SelectedEventTargetIdSet;
        if (x0 == 0) goto B92;
        // cmp w22, #0
        if (ArmCondition.GT) goto B7;
        // cmp w27, #1
        if (ArmCondition.LT) goto B89;

    B7:
        if (x8 == 0) goto B92;
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        goto B89;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B89;

    B12:
        if (x25 == 0) goto B92;
        _ = UnityEngine.RectTransform.rect;
        if (w8 == 0) goto B46;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B47;

    B15:
        if (w9 == 0) goto B49;

    B16:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B50;

    B17:
        // cmp w22, #1
        if (ArmCondition.LT) goto B52;

    B18:
        _ = MusicScoreMaker.Ingame.Models.MusicScoreMakerData.SelectedNoteTargetIdSet;
        if (x0 == 0) goto B92;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B20:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B43;
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.FindNote(/* … */);
        if (x0 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.NE) goto B34;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetNoteIdCacheOrRebuild(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindPrevNote(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindNextNote(/* … */);
        if (x26 == 0) goto B20;
        if (x0 == 0) goto B20;
        if (w8 != 0) goto B154;
        UnresolvedCall();

    B154:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcSkipNoteLane(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B156;
        goto B38;

    B34:
        if (w8 != 0) goto B155;
        UnresolvedCall();

    B155:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcNoteOperation(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B38;

    B156:
        UnresolvedCall();

    B38:
        if (w8 != 0) goto B157;
        UnresolvedCall();

    B157:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcPreviewPositionYFromTicks(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();

    B42:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcPreviewCenterXAndWidth(/* … */);
        goto B20;

    B43:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B44:
        if ((w8 & (1UL << 0)) == 0) goto B89;

    B45:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B89;

    B46:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B15;

    B47:
        if (x0 == 0) goto B92;
        MusicScoreMaker.Ingame.Views.NotesPreview.GetNoteInstanceRectTransform(/* … */);
        UnresolvedCall();
        if (w9 != 0) goto B16;

    B49:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B50:
        if (x0 == 0) goto B92;
        _ = UnityEngine.RectTransform.rect;
        // cmp w22, #1
        if (ArmCondition.GE) goto B18;

    B52:
        // cmp w27, #0
        if (ArmCondition.LE) goto B89;
        if (x8 == 0) goto B92;
        if (w8 != 0) goto B56;
        UnresolvedCall();

    B56:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B89;
        if (x25 == 0) goto B92;
        _ = UnityEngine.RectTransform.rect;
        _ = MusicScoreMaker.Ingame.Models.MusicScoreMakerData.SelectedEventTargetIdSet;
        if (x0 == 0) goto B92;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B61;

    B60:
        if (x27 != 0) goto B76;

    B61:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B87;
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
        if (x0 == 0) goto B90;

    B69:
        // cmp w27, w8
        if (ArmCondition.GE) goto B60;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B91;
        // cmp w8, w26
        if (ArmCondition.EQ) goto B74;
        if (x0 != 0) goto B69;
        goto B90;

    B74:
        if (x0 == 0) goto B93;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x27 == 0) goto B61;

    B76:
        if (w8 != 0) goto B78;
        UnresolvedCall();

    B78:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcEventOperation(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B80;
        UnresolvedCall();

    B80:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcPreviewPositionYFromTicks(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcMusicScoreEventPreviewPositionX(/* … */);
        if (x0 == 0) goto B94;
        MusicScoreMaker.Ingame.Views.MusicScoreEventsPreview.FindBalloonRectTransformFromId(/* … */);
        if (w8 != 0) goto B83;
        UnresolvedCall();

    B83:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B86;
        if (x26 == 0) goto B95;
        _ = UnityEngine.RectTransform.rect;
        _ = UnityEngine.RectTransform.rect;

    B86:
        goto B61;

    B87:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B88:
        if ((w28 & (1UL << 0)) != 0) goto B45;

    B89:
        return;

    B90:
        UnresolvedCall();
        goto B96;

    B91:
        UnresolvedCall();
        goto B96;

    B92:
        UnresolvedCall();

    B93:
        UnresolvedCall();
        goto B96;

    B94:
        UnresolvedCall();
        goto B96;

    B95:
        UnresolvedCall();

    B96:
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B132;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B131;
        goto B132;
        goto B131;
        goto B131;
        goto B125;
        goto B125;
        goto B125;
        goto B125;
        goto B125;

    B125:
        // cmp w1, #1
        if (ArmCondition.NE) goto B129;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B44;
        goto B134;

    B129:
        UnresolvedCall();
        goto B136;
        goto B132;

    B131:
        goto B132;

    B132:
        // cmp w1, #1
        if (ArmCondition.NE) goto B135;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B88;

    B134:
        UnresolvedCall();

    B135:
        UnresolvedCall();

    B136:
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void CalculateVisibleTicksRange(out long startTicks, out long endTicks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetCurrentMusicScoreStartTicks(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetShowTicksRange(/* … */);
        return;
    }

    private UniTask DelayedUpdateAsync()
    {
        // Async MoveNext: 1316 bytes, 85 blocks, 40 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitForEndOfFrame x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Views.MusicScorePreview.PerformActualUpdate x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 1328 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        MusicScoreMaker.Ingame.Views.MusicScorePreview.DisposeEventDispatcher(/* … */);
        if (x20 == 0) goto B18;
        if (x0 == 0) goto B30;
        MusicScoreMaker.Ingame.Views.NotePreviewPool.Dispose(/* … */);
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B18;
        MusicScoreMaker.Ingame.Views.MusicScoreEventsPreview.Dispose(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B10;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B8:
        if (x0 == 0) goto B18;
        MusicScoreMaker.Ingame.Views.MusicScoreMinimapView.Dispose(/* … */);

    B10:
        if (x0 == 0) goto B18;
        MusicScoreMaker.Ingame.Input.ToolInputHandler.RemoveAllListeners(/* … */);
        if (w9 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;
        goto B17;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B15:
        if (x0 == 0) goto B18;
        MusicScoreMaker.Ingame.Views.InvalidPlacementMarkersView.Dispose(/* … */);
        UnresolvedCall();

    B17:
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B18:
        UnresolvedCall();
    }

    public void DisposeEventDispatcher()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>);

    B6:
        UnresolvedCall();
    }

    private static bool GetIsShowChange(MusicScoreMakerData musicScore, bool hasSelectedNotes)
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

    B2:
        if (w20 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B30;
        _ = MusicScoreMaker.Ingame.Models.MusicScoreMakerData.SelectedNoteTargetIdSet;
        if (x0 == 0) goto B30;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B21;

    B7:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        if ((w9 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B11:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.FindNote(/* … */);
        if (x1 == 0) goto B7;
        UnresolvedCall();
        goto B7;

    B15:
        if ((w9 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B18:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.FindNote(/* … */);
        if (x0 != 0) goto B29;

    B21:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B15;

    B22:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B23:
        if (x20 == 0) goto B30;
        if (w8 == 0) goto B28;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetNoteIdCacheOrRebuild(/* … */);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsSameNoteGroup(/* … */);
        return Result();

    B28:
        return Result();

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;

    B37:
        // cmp w1, #1
        if (ArmCondition.NE) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B23;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static bool GetIsShowCopy(MusicScoreMakerData musicScore, bool hasSelectedNotes, bool hasSelectedEvents)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B8;
        if ((w19 & (1UL << 0)) != 0) goto B8;
        if (x0 == 0) goto B9;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetNoteIdCacheOrRebuild(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CanCopySelectedNotes);

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    private static bool GetIsShowExpand(MusicScoreMakerData musicScore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        _ = MusicScoreMaker.Ingame.Models.MusicScoreMakerData.SelectedNoteTargetIdSet;
        if (x0 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        _ = MusicScoreMaker.Ingame.Models.MusicScoreMakerData.SelectedNoteTargetIdSet;
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.FindNote(/* … */);
        if (x0 == 0) goto B7;
        // cmp w8, #0

    B7:
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    private static bool GetIsShowSelectAllConnectedNotes(MusicScoreMakerData musicScore, bool hasSelectedNotes, bool hasSelectedEvents)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w19 == 0) goto B7;
        if (x0 == 0) goto B8;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetNoteIdCacheOrRebuild(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.HasPartiallySelectedConnectedNotes);

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private void InvalidateSubWindowCache()
    {
        TailCall(Unresolved);
    }

    private bool IsDialogOrSubWindowActive()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        _ = ScreenManager.Instance;
        if (w9 == 0) goto B7;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B14;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (w9 != 0) goto B3;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B27;
        ScreenManager.ExistsDialog(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;

    B13:
        return Result();

    B14:
        if (x8 == 0) goto B28;
        if (x9 == 0) goto B28;

    B17:
        // cmp w22, w9
        if (ArmCondition.GE) goto B13;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B29;
        if (x8 == 0) goto B27;
        // cmp w22, w9
        if (ArmCondition.HS) goto B31;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B30;
        if (x8 != 0) goto B17;

    B27:
        UnresolvedCall();

    B28:
        return Result();

    B29:
        UnresolvedCall();
        return Result();

    B30:
        return Result();

    B31:
        UnresolvedCall();
    }

    private void OnClick(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.OnMusicScorePreviewClickEvent>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        if (x20 == 0) goto B5;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B5:
        UnresolvedCall();
    }

    private void OnDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.OnMusicScorePreviewDragEvent>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        if (x20 == 0) goto B5;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B5:
        UnresolvedCall();
    }

    private void OnPinch(float pinchDelta)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B6;
        goto B7;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B6:
        MusicScoreMaker.Ingame.Views.MusicScorePreview.IsDialogOrSubWindowActive(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B7:
        return;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // fcmp s8, #0.0
        if (ArmCondition.LE) goto B11;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.ZoomOutTimelineEvent>(/* … */);
        if (x19 == 0) goto B14;
        goto B13;

    B11:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.ZoomInTimelineEvent>(/* … */);
        if (x19 == 0) goto B14;

    B13:
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B14:
        UnresolvedCall();
    }

    private void OnPointerDown(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.OnMusicScorePreviewPointerDownEvent>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B4:
        UnresolvedCall();
    }

    private void OnPointerUp(PointerEventData eventData, bool isLongPress, bool isDragging)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.OnMusicScorePreviewPointerUpEvent>(/* … */);
        if (x23 == 0) goto B5;
        UnresolvedCall();
        if (x22 == 0) goto B5;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B5:
        UnresolvedCall();
    }

    private void PerformActualUpdate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetMusicScoreMakerData(/* … */);
        if (x0 != 0) goto B6;
        goto B47;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetMusicScoreMakerData(/* … */);
        if (x0 == 0) goto B47;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B51;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B11;
        MusicScoreMaker.Ingame.Views.NotesPreview.SetNotesRaycastEnabled(/* … */);

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        MusicScoreMaker.Ingame.Views.MusicScorePreview.UpdateInvalidPlacementIfNeeded(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.EnableInvalidPlacementCheck;
        if (w0 == 0) goto B19;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.RecalculateInvalidTimeSignaturePlacements(/* … */);

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetCurrentMusicScoreStartTicks(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetShowTicksRange(/* … */);
        if (w8 != 0) goto B97;
        UnresolvedCall();

    B97:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetCurrentMusicScoreScale(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetFocusTicks(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.BeginFloatTicksScope(/* … */);
        MusicScoreMaker.Ingame.Views.MusicScorePreview.PerformRefreshIfRequested(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.EnsureNoteListTicksOrderIfNeeded(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ConsumeDrawingOrderDirty(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x24 == 0) goto B111;
        if (x8 == 0) goto B101;
        MusicScoreMaker.Ingame.Views.NotesPreview.UpdateNotes(/* … */);
        if (x0 == 0) goto B111;
        MusicScoreMaker.Ingame.Views.LongNoteLinesPreview.UpdateView(/* … */);

    B101:
        if (x0 == 0) goto B54;
        MusicScoreMaker.Ingame.Views.MusicScoreEventsPreview.UpdateView(/* … */);
        if (x0 == 0) goto B29;
        MusicScoreMaker.Ingame.Views.MusicScoreMinimapView.UpdateView(/* … */);

    B29:
        if (x0 == 0) goto B49;
        MusicScoreMaker.Ingame.Views.BarLinePreview.UpdateView(/* … */);
        if (x0 == 0) goto B49;
        MusicScoreMaker.Ingame.Views.LaneLinePreview.UpdateView(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B103;
        if (x0 == 0) goto B55;
        MusicScoreMaker.Ingame.Views.InvalidPlacementMarkersView.UpdateMarkers(/* … */);

    B103:
        MusicScoreMaker.Ingame.Views.MusicScorePreview.PublishInvalidPlacementCount(/* … */);
        MusicScoreMaker.Ingame.Views.MusicScorePreview.PublishSelectedObjectEditUIViewEvent(/* … */);
        if ((w23 & (1UL << 0)) == 0) goto B107;
        if (x19 == 0) goto B44;
        if (x8 == 0) goto B39;
        goto B39;

    B107:
        if (x19 == 0) goto B44;

    B39:
        if (x0 == 0) goto B41;
        // cmp w8, #1
        if (ArmCondition.NE) goto B41;
        MusicScoreMaker.Ingame.Views.NotePreviewPool.UpdateSiblingIndices(/* … */);

    B41:
        if (x0 == 0) goto B43;
        MusicScoreMaker.Ingame.Views.LongNoteLinesPreview.EnsureDrawOrderBehindNotes(/* … */);

    B43:

    B44:
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.EndFloatTicksScope(/* … */);
        if (x19 != 0) goto B52;

    B47:
        // cmp x9, x8
        if (ArmCondition.NE) goto B50;
        return;

    B49:
        UnresolvedCall();
        goto B56;

    B111:
        UnresolvedCall();
        goto B56;

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();

    B52:
        UnresolvedCall();
        goto B56;

    B54:
        UnresolvedCall();
        goto B56;

    B55:
        UnresolvedCall();

    B56:
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;

    B65:
        // cmp w1, #1
        if (ArmCondition.NE) goto B68;
        UnresolvedCall();
        UnresolvedCall();
        goto B44;

    B68:
        UnresolvedCall();
        goto B71;
        if (w1 == 0) goto B71;
        UnresolvedCall();

    B71:
        UnresolvedCall();
    }

    private void PerformRefreshIfRequested(MusicScoreMakerData musicScore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (x21 == 0) goto B11;
        if (x0 == 0) goto B11;
        MusicScoreMaker.Ingame.Views.NotePreviewPool.ReleaseAll(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;
        MusicScoreMaker.Ingame.Views.MusicScoreEventsPreview.Refresh(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B9;
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.EnableInvalidPlacementCheck;
        if (w0 == 0) goto B10;

    B7:
        if (x19 == 0) goto B11;
        TailCall(Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData.RecalculateInvalidPlacementsForTicks);

    B9:
        UnresolvedCall();
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.EnableInvalidPlacementCheck;
        if (w0 != 0) goto B7;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void PublishInvalidPlacementCount(MusicScoreMakerData musicScore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        if (x9 == 0) goto B6;
        goto B7;

    B5:
        return;

    B6:

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.ValidateViewEvent>(/* … */);
        if (x20 == 0) goto B10;
        if (x19 == 0) goto B10;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B10:
        UnresolvedCall();
    }

    private void PublishSelectedObjectEditUIViewEvent(MusicScoreMakerData musicScore, long startTicks, long endTicks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B31;
        _ = MusicScoreMaker.Ingame.Models.MusicScoreMakerData.SelectedNoteTargetIdSet;
        if (x0 == 0) goto B31;
        _ = MusicScoreMaker.Ingame.Models.MusicScoreMakerData.SelectedEventTargetIdSet;
        if (x0 == 0) goto B31;
        // cmp w22, #0
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        // cmp w28, #0
        MusicScoreMaker.Ingame.Views.MusicScorePreview.GetIsShowExpand(/* … */);
        MusicScoreMaker.Ingame.Views.MusicScorePreview.GetIsShowChange(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w22 != 0) goto B14;
        if (w28 == 0) goto B14;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetNoteIdCacheOrRebuild(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CanCopySelectedNotes(/* … */);

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (w28 == 0) goto B24;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetNoteIdCacheOrRebuild(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.HasPartiallySelectedConnectedNotes(/* … */);
        if (w22 == 0) goto B21;

    B20:
        MusicScoreMaker.Ingame.Views.MusicScorePreview.CalculateSelectedObjectsBounds(/* … */);

    B21:
        if (w28 == 0) goto B26;
        _ = MusicScoreMaker.Ingame.Models.MusicScoreMakerData.SelectedNoteTargetIdSet;
        if (x0 == 0) goto B31;
        // cmp w8, #1
        goto B27;

    B24:
        if (w22 != 0) goto B20;
        goto B21;

    B26:

    B27:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.ShowSelectedObjectEditUIViewEvent>(/* … */);
        if (x21 == 0) goto B31;
        // cmp w22, #0
        if (x8 == 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B31:
        UnresolvedCall();
    }

    private void RefreshMusicScoreEvent(RefreshMusicScoreEvent obj)
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScorePreview.UpdateMusicScoreEvent);
    }

    private void RefreshNoteDrawingOrderEvent(RefreshNoteDrawingOrderEvent obj)
    {
        if (x19 == 0) goto B3;
        if (x0 == 0) goto B15;
        MusicScoreMaker.Ingame.Views.NotePreviewPool.UpdateSiblingIndices(/* … */);

    B15:
        if (x0 == 0) goto B3;
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.LongNoteLinesPreview.EnsureDrawOrderBehindNotes);

    B3:
        return;
    }

    public void SetHideNoInGameNotes(bool hide)
    {
        if (x8 == 0) goto B2;
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.NotePreviewPool.SetHideNoInGameSprite);

    B2:
        return;
    }

    public void Setup(int notePoolCount = 50, int linePoolCount = 10)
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

    B2:
        if (x0 == 0) goto B22;
        MusicScoreMaker.Ingame.Views.NotesPreview.Setup(/* … */);
        if (x0 == 0) goto B22;
        MusicScoreMaker.Ingame.Views.MusicScoreEventsPreview.Setup(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;
        goto B14;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B12:
        if (x0 == 0) goto B22;
        MusicScoreMaker.Ingame.Views.MusicScoreMinimapView.Setup(/* … */);

    B14:
        if (x0 == 0) goto B22;
        MusicScoreMaker.Ingame.Views.BarLinePreview.Setup(/* … */);
        if (x0 == 0) goto B22;
        MusicScoreMaker.Ingame.Views.LaneLinePreview.Setup(/* … */);
        MusicScoreMaker.Ingame.Views.MusicScorePreview.SetupEventDispatcher(/* … */);
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Input.ToolInputHandler.OnClickEvent>(/* … */);
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Input.ToolInputHandler.OnPointerUpEvent>(/* … */);
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Input.ToolInputHandler.OnDragEvent>(/* … */);
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Input.ToolInputHandler.OnPointerDownEvent>(/* … */);
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Input.ToolInputHandler.OnPinchEvent>(/* … */);
        if (x20 == 0) goto B22;
        MusicScoreMaker.Ingame.Input.ToolInputHandler.RemoveAllAndAddListener(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        UnityEngine.Object.FindObjectsByType<object>(/* … */);
        TailCall(Unresolved);

    B22:
        UnresolvedCall();
    }

    public void SetupEventDispatcher()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>);

    B6:
        UnresolvedCall();
    }

    private static void UpdateInvalidPlacementIfNeeded(MusicScoreMakerData musicScore)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.EnableInvalidPlacementCheck;
        if (w0 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.EnableInvalidPlacementCheck;
        if (w0 == 0) goto B11;

    B6:
        if (w8 == 0) goto B10;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetRecentlyEditedTicks(/* … */);
        if (x0 == 0) goto B11;

    B8:
        if (x19 == 0) goto B12;
        TailCall(Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData.RecalculateInvalidPlacementsForTicks);

    B10:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetRecentlyEditedTicks(/* … */);
        if (x0 != 0) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void UpdateInvalidPlacementMarkersIfNeeded(MusicScoreMakerData musicScore, long startTicks, long endTicks)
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.InvalidPlacementMarkersView.UpdateMarkers);

    B8:
        UnresolvedCall();
    }

    private static void UpdateInvalidTimeSignaturePlacementIfNeeded(MusicScoreMakerData musicScore)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.EnableInvalidPlacementCheck;
        if (w0 == 0) goto B7;

    B3:
        if (x19 == 0) goto B8;
        TailCall(Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData.RecalculateInvalidTimeSignaturePlacements);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.EnableInvalidPlacementCheck;
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void UpdateMusicScoreEvent(UpdateMusicScoreEvent event)
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B4:
        return;
    }

    private void UpdateSubWindowCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.FindObjectsByType<object>(/* … */);
        TailCall(Unresolved);
    }

    public void UpdateView(float currentMusicScoreScale, long startTicks, long endTicks, MusicScoreMakerData musicScore)
    {
        if (x3 == 0) goto B4;
        if (x0 == 0) goto B4;
        MusicScoreMaker.Ingame.Views.BarLinePreview.UpdateView(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.LaneLinePreview.UpdateView);

    B4:
        UnresolvedCall();
    }

    public RectTransform get_EventsViewRectTransform()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public MusicScoreEventsPreview get_MusicScoreEventsPreview()
    {
        return Result();
    }

    public NotesPreview get_NotesPreview()
    {
        return Result();
    }

    public RectTransform get_NotesViewRectTransform()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public RectTransform get_RectTransform()
    {
        return Result();
    }

}
