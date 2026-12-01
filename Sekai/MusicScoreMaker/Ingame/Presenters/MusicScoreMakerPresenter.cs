// Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter
namespace Sekai.MusicScoreMaker.Ingame.Presenters;

class MusicScoreMakerPresenter
{
    static MusicScoreMakerPresenter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.GetFocusTicksEvent>(/* … */);
        TailCall(Unresolved);
    }

    private MusicScoreMakerPresenter(MusicScoreMakerModel model, MusicScoreMakerView view, Action<Action, Action> finishTransitionCallback)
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
        CallConstructor<MusicScoreMaker.Ingame.Events.SetFocusTicksEvent>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateTimelineSliderValueWithoutNotifyEvent>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private static void AddEditedTicksForNoteDataChange(List<MusicScoreMakerPresenter.NoteDataSnapshot> snapshots, List<MusicScoreMakerPresenter.ConnectedNoteTypeChangeInfo> connectedNotesForTypeChange, List<MusicScoreMakerPresenter.ConnectedNoteGuideConversionInfo> connectedNotesForGuideConversion)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;
        goto B6;

    B5:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTick(/* … */);
        // cmp w22, w8
        if (ArmCondition.GE) goto B9;

    B6:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B24;
        if (w8 != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B9:
        if (x20 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;
        goto B13;

    B12:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTick(/* … */);
        // cmp w21, w8
        if (ArmCondition.GE) goto B16;

    B13:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B24;
        if (w8 != 0) goto B12;
        UnresolvedCall();
        goto B12;

    B16:
        if (x19 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.LT) goto B23;
        goto B20;

    B19:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTick(/* … */);
        // cmp w20, w8
        if (ArmCondition.GE) goto B23;

    B20:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B24;
        if (w9 != 0) goto B19;
        UnresolvedCall();
        goto B19;

    B23:
        return;

    B24:
        UnresolvedCall();
    }

    private void AddMusicScoreEventData(AddMusicScoreEventDataDialog dialog, MusicScoreMakerData data, int id, MusicScoreEventType eventType, long ticks, bool isUpdate)
    {
        // Generated implementations: 4, 1712 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B28:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.<>c__DisplayClass48_0>(/* … */);
        if (x20 == 0) goto B27;
        UnresolvedCall();
        if (x2 == 0) goto B27;
        // cmp w8, #3
        if (ArmCondition.NE) goto B6;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.SnapTicksForTimeSignatureEvent(/* … */);

    B6:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Models.MusicScoreEventData>(/* … */);
        if (x25 == 0) goto B27;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMaxFocusableTicks(/* … */);
        // cmp x24, x0
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetEventChangeValue(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;
        if (w8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B10:
        if (x22 != 0) goto B14;
        goto B20;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B20;

    B14:
        // cmp w8, #1
        if (ArmCondition.LT) goto B20;
        goto B17;

    B16:
        // cmp w24, w8
        if (ArmCondition.GE) goto B20;

    B17:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x1 == 0) goto B16;
        // cmp w8, w21
        if (ArmCondition.NE) goto B16;
        goto B21;

    B20:

    B21:
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B24;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.TryApplyBpmChangeWithNotesBeyondRangeConfirmation(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;

    B24:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PushUndoableActionAndDoAction(/* … */);

    B26:
        return;

    B27:
        UnresolvedCall();
    }

    private void AddNote(float lane, long ticks)
    {
        // Generated implementations: 4, 1348 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B29;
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

    B29:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.<>c__DisplayClass114_0>(/* … */);
        if (x19 == 0) goto B27;
        UnresolvedCall();
        // fcmp s8, #0.0
        if (ArmCondition.MI) goto B6;
        if (w8 == 0) goto B7;
        // fcmp s0, s8
        if (ArmCondition.PL) goto B8;

    B6:
        return;

    B7:
        UnresolvedCall();
        // fcmp s0, s8
        if (ArmCondition.MI) goto B6;

    B8:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMaxFocusableTicks(/* … */);
        // cmp x21, x0
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GenerateNote(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B15;
        // cmp w8, #2
        if (ArmCondition.LT) goto B13;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ValidateLongNoteTicks(/* … */);
        if (w0 == 0) goto B6;

    B13:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PushUndoableActionAndDoAction);

    B15:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B17:
        if (w8 == 0) goto B25;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        CP.LogUtility.LogError(/* … */);
        return;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B27:
        UnresolvedCall();
    }

    private void AddNoteList(AddNoteListEvent obj)
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.TryAddNoteList);
    }

    private void AddSliderValue(AddMusicScoreTimeSliderValue value)
    {
        if (x8 == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B3;
        return;

    B3:
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.MoveSliderValueByQuantizeUnit);

    B4:
        UnresolvedCall();
    }

    private void AddToolTypeConnectionNote(OnMusicScorePreviewClickEvent onMusicScorePreviewClickEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B30;
        if (x20 == 0) goto B30;
        if (x0 == 0) goto B30;
        _ = MusicScoreMaker.Ingame.Views.MusicScoreMakerView.NotesViewRectTransform;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcLocalPoint(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewStartTicks(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewEndTicks(/* … */);
        if (x0 == 0) goto B30;
        _ = MusicScoreMaker.Ingame.Views.MusicScoreMakerView.NotesViewRectTransform;
        if (x0 == 0) goto B30;
        _ = UnityEngine.RectTransform.rect;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcTapPositionToTicks(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcTapPositionToLane(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B29;
        if (w8 == 0) goto B13;
        // cmp w22, w8
        if (ArmCondition.LE) goto B14;
        goto B29;

    B13:
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.GT) goto B29;

    B14:
        if (x0 == 0) goto B30;
        _ = MusicScoreMaker.Ingame.Views.MusicScoreMakerView.NotesViewRectTransform;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.TryFindRayHitLongNote(/* … */);
        if (w0 == 0) goto B29;
        if (x8 == 0) goto B30;
        if (x9 == 0) goto B30;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.AddNoteListEvent>(/* … */);
        if (x20 == 0) goto B30;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.TryAddNoteList(/* … */);
        if (w0 == 0) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();

    B22:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        goto B28;

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();

    B26:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;

    B28:
        SoundManager.PlaySEOneShot(/* … */);

    B29:
        return;

    B30:
        UnresolvedCall();
    }

    private void AddToolTypeNote(OnMusicScorePreviewClickEvent obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B18;
        if (x20 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = MusicScoreMaker.Ingame.Views.MusicScoreMakerView.NotesViewRectTransform;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcLocalPoint(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewStartTicks(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewEndTicks(/* … */);
        if (x0 == 0) goto B18;
        _ = MusicScoreMaker.Ingame.Views.MusicScoreMakerView.NotesViewRectTransform;
        if (x0 == 0) goto B18;
        _ = UnityEngine.RectTransform.rect;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcTapPositionToTicks(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcTapPositionToLane(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B17;
        if (w8 == 0) goto B16;
        // fcmp s8, s0
        if (ArmCondition.GT) goto B17;

    B12:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.AddNote(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B16:
        UnresolvedCall();
        // fcmp s8, s0
        if (ArmCondition.LE) goto B12;

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    private void AdjustLongNoteStartTicksToFit(ref long ticks, long lengthTicks)
    {
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMaxFocusableTicks(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMaxFocusableTicks(/* … */);
        // cmp x23, x0
        // cmp x9, x20
        // cmp x9, x8
        if (ArmCondition.GT) goto B3;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMaxFocusableTicks(/* … */);
        if ((x0 & (1UL << 63)) != 0) goto B3;
        // cmp x8, x0

    B3:
        return;
    }

    private void ApplyAreaSelection()
    {
        // Generated implementations: 2, 460 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.<>c__DisplayClass238_0>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if (x9 == 0) goto B13;
        if (x0 == 0) goto B13;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearSelectedTemporaryNotes(/* … */);
        if (x0 == 0) goto B13;
        MusicScoreMaker.Ingame.Views.MusicScoreMakerView.SetActiveSelectArea(/* … */);
        // cmp w21, #1
        if (ArmCondition.LT) goto B12;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PushUndoableActionAndDoAction);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private static void ApplyGuideConversion(MusicScoreNoteBase note, NoteCategory afterCategory, NoteDirection afterDirection, NoteType afterType, NoteLineType afterLineType, bool afterIsSkip, Dictionary<int, MusicScoreNoteBase> noteIdCache)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x26 == 0) goto B27;
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindStartNote(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindEndNote(/* … */);
        if (x24 == 0) goto B26;
        if (x0 == 0) goto B26;
        if (w9 == 0) goto B11;
        // cmp w23, #6
        if (ArmCondition.LE) goto B12;

    B7:
        // cmp w23, #7
        if (ArmCondition.EQ) goto B15;
        // cmp w23, #9
        if (ArmCondition.EQ) goto B16;
        // cmp w23, #0xa
        if (ArmCondition.NE) goto B19;
        goto B17;

    B11:
        UnresolvedCall();
        // cmp w23, #6
        if (ArmCondition.GT) goto B7;

    B12:
        // cmp w23, #1
        if (ArmCondition.EQ) goto B18;
        // cmp w23, #6
        if (ArmCondition.NE) goto B19;
        goto B25;

    B15:
        goto B21;

    B16:

    B17:
        goto B25;

    B18:
        goto B24;

    B19:
        // cmp w23, #4
        if (ArmCondition.EQ) goto B22;
        // cmp w23, #5
        if (ArmCondition.NE) goto B23;

    B21:
        goto B25;

    B22:
        goto B24;

    B23:

    B24:

    B25:

    B26:
        return;

    B27:
        UnresolvedCall();
    }

    private static void ApplyInfoScoreOverlay(int musicId, MusicScoreMakerData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B15;
        // cmp w20, #1
        if (ArmCondition.LT) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (w9 != 0) goto B11;
        goto B10;

    B9:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (w9 != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        AssetBundleNames.GetLiveMusicScoreName(/* … */);
        Live.MusicScoreFactory.GetInfoSusText(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        CallConstructor<SUS.Converter>(/* … */);
        if (x21 == 0) goto B16;
        SUS.Converter.Convert(/* … */);
        if (x0 == 0) goto B15;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.DiscardDifficultyScoreInfo(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ApplyInfoOverlay(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    private UniTask ApplyMusicSelectorDialog(MusicScoreMakerMusicSelectorDialog dialog)
    {
        // Async MoveNext: 2168 bytes, 143 blocks, 60 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.CreateMusicScore x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.MusicReady x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerMusicSelectorDialog.GetSelectedDifficulty x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerMusicSelectorDialog.GetSelectedMusicId x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerMusicSelectorDialog.GetSelectedVocalId x1
        // Async call: System.String.IsNullOrEmpty x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 2180 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static void ApplyNormalChange(MusicScoreNoteBase note, NoteCategory afterCategory, NoteDirection afterDirection, NoteType afterType, NoteLineType afterLineType, bool afterIsSkip, Dictionary<int, MusicScoreNoteBase> noteIdCache, List<MusicScoreNoteBase> connectedNotesBuffer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B13;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetNoteBaseTypeForSingleCategoryChange(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (w27 == 0) goto B12;
        if ((w22 & (1UL << 0)) != 0) goto B12;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcSkipNoteLaneForMusicScoreNoteBase(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private static void ApplyNoteChanges(List<MusicScoreMakerPresenter.NoteDataSnapshot> snapshots, NoteCategory afterCategory, NoteDirection afterDirection, NoteType afterType, NoteLineType afterLineType, bool afterIsSkip, Dictionary<int, MusicScoreNoteBase> noteIdCache, List<MusicScoreNoteBase> connectedNotesBuffer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x24 == 0) goto B32;
        // cmp w26, #0xa
        if (ArmCondition.NE) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B31;
        goto B7;

    B6:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ApplyNormalChange(/* … */);
        // cmp w26, w8
        if (ArmCondition.GE) goto B31;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();
        if (w8 != 0) goto B6;
        UnresolvedCall();
        goto B6;

    B10:
        // cmn w9, #3
        if (ArmCondition.HI) goto B25;
        // cmp w8, #1
        if (ArmCondition.LT) goto B31;
        goto B17;

    B13:
        if (w8 == 0) goto B16;

    B14:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ApplyNormalChange(/* … */);
        // cmp w27, w8
        if (ArmCondition.LT) goto B17;
        goto B31;

    B16:
        UnresolvedCall();
        goto B14;

    B17:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B20;
        // cmn w9, #2
        if (ArmCondition.LO) goto B13;
        goto B21;

    B20:
        UnresolvedCall();
        // cmn w9, #2
        if (ArmCondition.LO) goto B13;

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ApplyGuideConversion(/* … */);
        // cmp w27, w8
        if (ArmCondition.LT) goto B17;
        goto B31;

    B25:
        // cmp w8, #1
        if (ArmCondition.LT) goto B31;
        goto B28;

    B27:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ApplyGuideConversion(/* … */);
        // cmp w25, w8
        if (ArmCondition.GE) goto B31;

    B28:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B27;
        UnresolvedCall();
        if (w8 != 0) goto B27;
        UnresolvedCall();
        goto B27;

    B31:
        return;

    B32:
        UnresolvedCall();
    }

    private void ApplyOperationData(Dictionary<int, ValueTuple<NoteOperation, NoteOperation>> noteDataDict, Dictionary<int, ValueTuple<EventOperation, EventOperation>> eventDataDict, bool useAfter, long focusTicks)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B69;
        if (x8 == 0) goto B69;
        if (x0 == 0) goto B69;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B16;
        // cmp w22, #0

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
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
        if (x24 == 0) goto B78;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.SetData(/* … */);
        goto B7;

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B70;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        if (x8 == 0) goto B69;
        if (x8 == 0) goto B69;
        if (x0 == 0) goto B69;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x23 == 0) goto B32;

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        if ((w9 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B28;
        goto B29;

    B27:
        if ((w9 & (1UL << 0)) != 0) goto B29;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B83;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        // cmp w22, #0
        MusicScoreMaker.Ingame.Models.MusicScoreEventData.SetData(/* … */);
        goto B23;

    B32:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B72;

    B33:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B34:
        if (x8 == 0) goto B69;
        if (x0 == 0) goto B69;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.EnsureTicksOrder(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMaxFocusableTicks(/* … */);
        if (x21 == 0) goto B69;
        // cmp x8, x0
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ShouldCleanupAndCleanupSelectionState(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B40;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent>(/* … */);
        if (x22 == 0) goto B69;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);

    B40:
        if (x8 == 0) goto B69;
        if ((w8 & (1UL << 0)) != 0) goto B46;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicPlayTimePreviewEvent>(/* … */);
        if (x8 == 0) goto B69;
        if (x22 == 0) goto B69;
        if (x21 == 0) goto B69;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.UpdateMusicTimeTextEventFromFocusTicks(/* … */);

    B46:
        if (x19 == 0) goto B69;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, #1
        if (ArmCondition.LT) goto B67;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B49:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B62;
        if ((w9 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B54;
        goto B55;

    B53:
        if ((w9 & (1UL << 0)) != 0) goto B55;

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();
        UnresolvedCall();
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
        if (x20 == 0) goto B68;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B49;

    B62:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B63:
        if (w8 != 0) goto B65;
        UnresolvedCall();

    B65:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTicks(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.RecheckJudgmentNoteGapEvent>(/* … */);
        if (x20 == 0) goto B69;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);

    B67:
        return;

    B68:
        UnresolvedCall();
        goto B86;

    B69:
        UnresolvedCall();

    B70:
        if ((w9 & (1UL << 0)) != 0) goto B74;
        UnresolvedCall();
        goto B75;

    B72:
        if ((w9 & (1UL << 0)) != 0) goto B79;
        UnresolvedCall();
        goto B80;

    B74:

    B75:
        if ((w9 & (1UL << 0)) != 0) goto B77;
        UnresolvedCall();

    B77:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B84;

    B78:
        UnresolvedCall();
        goto B86;

    B79:

    B80:
        if ((w9 & (1UL << 0)) != 0) goto B82;
        UnresolvedCall();

    B82:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B85;

    B83:
        UnresolvedCall();
        goto B86;

    B84:
        UnresolvedCall();
        goto B86;

    B85:
        UnresolvedCall();

    B86:
        goto B109;
        goto B113;
        goto B109;
        goto B113;
        goto B109;
        goto B113;
        goto B109;
        goto B113;
        goto B105;
        goto B105;
        goto B105;
        goto B109;
        goto B113;
        goto B109;
        goto B113;
        goto B105;
        goto B109;
        goto B113;
        goto B105;

    B105:
        // cmp w1, #1
        if (ArmCondition.NE) goto B108;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B63;
        UnresolvedCall();

    B108:
        UnresolvedCall();
        goto B117;

    B109:
        // cmp w1, #1
        if (ArmCondition.NE) goto B112;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B34;
        UnresolvedCall();

    B112:
        UnresolvedCall();
        goto B117;

    B113:
        // cmp w1, #1
        if (ArmCondition.NE) goto B116;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x24 == 0) goto B18;
        UnresolvedCall();

    B116:
        UnresolvedCall();

    B117:
        UnresolvedCall();
        UnresolvedCall();
    }

    private static bool AreListsEqual(List<int> a, List<int> b)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        if (x19 == 0) goto B12;
        // cmp w8, w9
        if (ArmCondition.NE) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w23, w8
        if (ArmCondition.NE) goto B10;
        // cmp w21, w8
        if (ArmCondition.LT) goto B7;

    B9:

    B10:
        return Result();

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    private void AutoSaveMusicScore(AutoSaveMusicScoreEvent e)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        MusicScoreMaker.Common.MusicScoreMakerRepository.GenerateAutoSaveFileName(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.SaveMusicScore(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.UpdateAutoSavedDataHash);

    B7:
        UnresolvedCall();
    }

    private List<MusicScoreNoteBase> BuildRemoveNoteListFromSelectedNotes(List<MusicScoreNoteBase> selectedNotes)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B45;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;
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
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.FindRemoveNoteListForSingleNote(/* … */);
        if (x0 == 0) goto B42;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B19;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B16:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B12;

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B23;

    B20:

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B4;
        goto B43;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        goto B44;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;

    B33:
        // cmp w1, #1
        if (ArmCondition.NE) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        goto B21;

    B35:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B55;

    B36:
        // cmp w21, #6
        if (ArmCondition.EQ) goto B38;
        if (w21 != 0) goto B39;

    B38:
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);

    B39:
        return Result();

    B40:

    B41:
        UnresolvedCall();
        goto B53;

    B42:
        UnresolvedCall();
        goto B44;

    B43:
        UnresolvedCall();

    B44:

    B45:
        UnresolvedCall();
        goto B41;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;

    B52:

    B53:
        // cmp w20, #1
        if (ArmCondition.NE) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B36;

    B55:
        UnresolvedCall();

    B56:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private List<MusicScoreEventData> BuildSimulatedEventList(List<MusicScoreEventData> sourceList, int excludeId, MusicScoreEventData addEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        if (x20 == 0) goto B20;
        goto B7;

    B5:
        if (x20 == 0) goto B20;

    B7:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;
        if (x22 != 0) goto B17;

    B9:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B20;
        // cmp w8, w21
        if (ArmCondition.NE) goto B21;
        // cmp w23, w8
        if (ArmCondition.LT) goto B9;

    B12:
        if (x19 == 0) goto B15;
        if (x22 == 0) goto B20;
        UnresolvedCall();

    B15:
        return Result();

    B16:
        // cmp w23, w8
        if (ArmCondition.GE) goto B12;

    B17:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B20;
        // cmp w8, w21
        if (ArmCondition.EQ) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        goto B16;

    B20:
        UnresolvedCall();

    B21:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
    }

    private Dictionary<int, ValueTuple<EventOperation, EventOperation>> CalcBeforeAfterEventData(long deltaTicks)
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
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B32;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetEventIdCacheOrRebuild(/* … */);
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B32;
        _ = MusicScoreMaker.Ingame.Models.MusicScoreMakerData.SelectedEventTargetIdSet;
        if (x0 == 0) goto B32;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x22 == 0) goto B24;

    B9:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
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
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        if (x8 == 0) goto B30;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateSnapQuantizedTicks(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMaxFocusableTicks(/* … */);
        // cmp x8, x0
        if (x0 == 0) goto B31;
        MusicScoreMaker.Ingame.Models.MusicScoreEventData.GetData(/* … */);
        if (x8 == 0) goto B28;
        CallConstructor<MusicScoreMaker.Ingame.Models.EventOperation>(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B9;

    B23:
        goto B26;

    B24:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B34;

    B26:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B33;
        return Result();

    B28:
        UnresolvedCall();
        goto B39;

    B29:
        UnresolvedCall();
        goto B39;

    B30:
        UnresolvedCall();
        goto B39;

    B31:
        UnresolvedCall();
        goto B39;

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();

    B34:
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();

    B39:
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;

    B54:
        // cmp w1, #1
        if (ArmCondition.NE) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        goto B26;

    B56:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void CalcBeforeAfterNoteData(SelectedTargetOperation selectedTargetOperation, int noteId, Dictionary<int, ValueTuple<NoteOperation, NoteOperation>> result)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.FindNote(/* … */);
        if (x0 == 0) goto B9;
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.GetCurrentNoteOperation(/* … */);
        if (x8 == 0) goto B10;
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.CalcMoveOperation(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMaxFocusableTicks(/* … */);
        // cmp x25, x0
        CallConstructor<MusicScoreMaker.Ingame.Models.NoteOperation>(/* … */);
        MusicScoreMaker.Ingame.Models.NoteOperation.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private Dictionary<int, ValueTuple<NoteOperation, NoteOperation>> CalcBeforeAfterNotesData(SelectedTargetOperation selectedTargetOperation)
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
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B43;
        if (x0 == 0) goto B43;
        if (x22 == 0) goto B43;
        if (x21 == 0) goto B43;
        // cmn w9, w8
        if (ArmCondition.EQ) goto B42;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetNoteIdCacheOrRebuild(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        if (x24 == 0) goto B44;
        goto B12;

    B10:

    B11:
        // cmp w25, w8
        if (ArmCondition.GE) goto B18;

    B12:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B11;
        if (x26 == 0) goto B10;
        if (x8 == 0) goto B43;
        // cmp x9, x10
        if (ArmCondition.LT) goto B10;
        goto B11;

    B17:

    B18:
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;
        if (x24 == 0) goto B45;
        goto B23;

    B21:

    B22:
        // cmp w25, w8
        if (ArmCondition.GE) goto B28;

    B23:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B22;
        if (x26 == 0) goto B21;
        if (x8 == 0) goto B43;
        // cmp x9, x10
        if (ArmCondition.LT) goto B21;
        goto B22;

    B28:
        if (x23 == 0) goto B43;
        if (x26 == 0) goto B34;
        if (x24 == 0) goto B34;
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateSnapQuantizedTicks(/* … */);

    B34:
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CreateSelectedOperation(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B39;

    B38:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.CalcBeforeAfterNoteData(/* … */);
        // cmp w24, w8
        if (ArmCondition.LT) goto B38;

    B39:
        // cmp w8, #1
        if (ArmCondition.LT) goto B42;

    B41:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.CalcBeforeAfterNoteData(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B41;

    B42:
        return Result();

    B43:
        UnresolvedCall();

    B44:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();

    B45:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
    }

    private static void CalcSkipNoteLaneStartEndPosition(bool wasSkip, bool afterIsSkip, MusicScoreNoteBase note, Dictionary<int, MusicScoreNoteBase> noteIdCache, List<MusicScoreNoteBase> connectedNotesBuffer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w23 == 0) goto B8;
        if ((w22 & (1UL << 0)) != 0) goto B8;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcSkipNoteLaneForMusicScoreNoteBase(/* … */);
        if (x19 == 0) goto B9;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private UniTask<Nullable<float>> CalculateBaseCustomScoreChangeRateAsync(string baseMusicScoreId, CancellationToken ct)
    {
        // Async MoveNext: 2056 bytes, 90 blocks, 31 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.CalculateMinNoteChangeRateFromBaseAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreDataFactory.CreateMusicScoreMakerDataAsync x1
        // Async call: Sekai.Service.CustomMusicScorePublishedSearchByIdService..ctor x1
        // Async call: Sekai.Service.CustomMusicScorePublishedSearchByIdService.ExecuteAsync x1
        // Async call: System.String.Format x1
        // Async call: System.String.IsNullOrEmpty x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Generated implementations: 2, 2148 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static int CalculateBpmAndTimeSignatureEventHash(List<MusicScoreEventData> eventList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        goto B7;

    B5:

    B6:
        // cmp w20, w8
        if (ArmCondition.GE) goto B12;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B13;
        // cmp w23, #3
        // ccmp w23, #0, #4, ne
        if (ArmCondition.NE) goto B6;
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        goto B5;

    B11:

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    private void CallTutorial(CallTutorialEvent e)
    {
        TailCall(Sekai.MusicScoreMakerTutorialSlideDialog.Show);
    }

    private void CancelScrollInertia()
    {
        return;
    }

    private void CaptureSelectionState(out List<int> selectedNoteIdListCopy, out List<int> selectedEventIdListCopy, out List<int> selectedTemporaryEventIdListCopy)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    private ValueTuple<Action, Action> ChangeLongNoteCategory(ChangeNoteCategoryEvent obj, MusicScoreNoteBase startNote, MusicScoreNoteBase endNote, MusicScoreNoteBase targetNote, NoteCategory afterStartNoteCategory, NoteCategory afterEndNoteCategory, NoteCategory connectedNoteCategory)
    {
        // Generated implementations: 4, 1780 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B31;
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

    B31:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.<>c__DisplayClass135_0>(/* … */);
        if (x19 == 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B29;
        // cmp w8, #9
        if (ArmCondition.HI) goto B7;
        // cmp w8, #9
        if (ArmCondition.LS) goto B8;

    B6:
        goto B9;

    B7:
        // cmp w8, #9
        if (ArmCondition.HI) goto B6;

    B8:

    B9:
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetNoteIdCacheOrRebuild(/* … */);
        if (x21 == 0) goto B29;
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindConnectedNotes(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x1 != 0) goto B20;
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B20:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x21 != 0) goto B28;
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B28:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B29:
        UnresolvedCall();
    }

    private void ChangeNoteCategory(ChangeNoteCategoryEvent obj)
    {
        // Generated implementations: 3, 816 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B40;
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

    B40:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.<>c__DisplayClass134_0>(/* … */);
        if (x20 == 0) goto B38;
        UnresolvedCall();
        if (x8 == 0) goto B38;
        if (x8 == 0) goto B38;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B17;
        if (x9 == 0) goto B38;
        if (w8 == 0) goto B26;
        // cmp w8, #2
        // ccmp w9, #1, #0, hs
        if (ArmCondition.HI) goto B27;

    B9:
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetNoteIdCacheOrRebuild(/* … */);
        if (x0 == 0) goto B38;
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindStartNote(/* … */);
        if (x0 == 0) goto B38;
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindEndNote(/* … */);
        if (w8 == 0) goto B32;
        // cmp w8, #8
        if (ArmCondition.HI) goto B33;

    B15:
        if ((w9 & (1UL << 0)) == 0) goto B34;
        goto B34;

    B17:
        if (x9 == 0) goto B38;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B20:
        if (w8 == 0) goto B30;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        CP.LogUtility.LogError(/* … */);
        return;

    B26:
        UnresolvedCall();
        // cmp w8, #2
        // ccmp w9, #1, #0, hs
        if (ArmCondition.LS) goto B9;

    B27:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        goto B36;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B32:
        UnresolvedCall();
        // cmp w8, #8
        if (ArmCondition.LS) goto B15;

    B33:

    B34:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ChangeLongNoteCategory(/* … */);
        if (x21 == 0) goto B38;

    B36:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PushUndoableActionAndDoAction(/* … */);
        return;

    B38:
        UnresolvedCall();
    }

    private void ChangeNoteData(ChangeNoteDataEvent obj)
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        if (x21 == 0) goto B31;
        if (w8 == 0) goto B15;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetNoteIdCacheOrRebuild(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.CollectSnapshotsForChangeNoteData(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.CreateUndoActionForChangeNoteData(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.CreateDoActionForChangeNoteData(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B23;
        if (x22 == 0) goto B32;
        goto B12;

    B11:
        // cmp w23, w8
        if (ArmCondition.GE) goto B24;

    B12:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B11;
        if (x8 == 0) goto B31;
        // cmp x8, x24
        goto B11;

    B15:
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B17:
        if (w8 == 0) goto B29;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        TailCall(CP.LogUtility.LogError);

    B23:

    B24:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        // cmp x24, x8
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PushUndoableActionAndDoAction(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.HideNoteChangeSubWindowEvent>(/* … */);
        if (x20 == 0) goto B31;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        return;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B31:
        UnresolvedCall();

    B32:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
    }

    private void ChangeNoteLineType(ChangeNoteLineTypeEvent obj)
    {
        // Generated implementations: 3, 736 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B25;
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

    B25:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.<>c__DisplayClass133_0>(/* … */);
        if (x19 == 0) goto B23;
        UnresolvedCall();
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x9 == 0) goto B10;
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PushUndoableActionAndDoAction(/* … */);
        return;

    B10:
        if (x8 == 0) goto B23;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B13:
        if (w8 == 0) goto B21;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CP.LogUtility.LogError(/* … */);
        return;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B23:
        UnresolvedCall();
    }

    private void ChangeNoteSkip(ChangeNoteSkipEvent obj)
    {
        // Generated implementations: 3, 416 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B25;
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

    B25:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.<>c__DisplayClass142_0>(/* … */);
        if (x19 == 0) goto B23;
        UnresolvedCall();
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x9 == 0) goto B10;
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PushUndoableActionAndDoAction(/* … */);
        return;

    B10:
        if (x8 == 0) goto B23;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B13:
        if (w8 == 0) goto B21;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CP.LogUtility.LogError(/* … */);
        return;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B23:
        UnresolvedCall();
    }

    private static void ChangeNoteType(ChangeNoteTypeEvent obj, MusicScoreNoteBase targetNote)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.<>c__DisplayClass130_0>(/* … */);
        if (x19 == 0) goto B8;
        UnresolvedCall();
        if (x20 == 0) goto B8;
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PushUndoableActionAndDoAction);

    B8:
        UnresolvedCall();
    }

    private void ChangeNoteType(ChangeNoteTypeEvent obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B30;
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

    B30:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.<>c__DisplayClass128_0>(/* … */);
        if (x22 == 0) goto B28;
        UnresolvedCall();
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B11;
        // cmn w8, #1
        if (ArmCondition.NE) goto B8;
        // cmn w8, #1
        if (ArmCondition.EQ) goto B25;

    B8:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetNoteIdCacheOrRebuild(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindConnectedNotes(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ChangeNotesType(/* … */);
        goto B20;

    B11:
        if (x8 == 0) goto B28;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B14:
        if (w8 == 0) goto B23;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        CP.LogUtility.LogError(/* … */);

    B20:
        return;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ChangeNoteType(/* … */);
        goto B20;

    B28:
        UnresolvedCall();
    }

    private void ChangeNotesType(ChangeNoteTypeEvent obj, List<MusicScoreNoteBase> noteList)
    {
        // Generated implementations: 4, 1528 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B26;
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

    B26:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.<>c__DisplayClass129_0>(/* … */);
        if (x20 == 0) goto B22;
        UnresolvedCall();
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B22;
        if (x21 == 0) goto B22;
        if (x8 == 0) goto B22;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B22;

    B8:
        // cmp w22, w8
        if (ArmCondition.GE) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B22;
        if (x23 == 0) goto B22;
        UnresolvedCall();
        if (x0 != 0) goto B8;
        goto B22;

    B13:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x0 == 0) goto B22;
        goto B17;

    B15:

    B16:
        if (x0 == 0) goto B22;

    B17:
        // cmp w20, w8
        if (ArmCondition.GE) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B22;
        // cmp x8, x23
        if (ArmCondition.GE) goto B16;
        if (x0 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 != 0) goto B15;

    B22:
        UnresolvedCall();

    B23:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        // cmp x23, x8
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PushUndoableActionAndDoAction(/* … */);
        return;
    }

    private UniTask<bool> CheckBaseCustomScoreChangeAsync(string baseMusicScoreId)
    {
        // Async MoveNext: 2020 bytes, 92 blocks, 30 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.IsNotesInsufficientlyChangedFromBaseAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreDataFactory.CreateMusicScoreMakerDataAsync x1
        // Async call: Sekai.Service.CustomMusicScorePublishedSearchByIdService..ctor x1
        // Async call: Sekai.Service.CustomMusicScorePublishedSearchByIdService.ExecuteAsync x1
        // Async call: System.String.Concat x1
        // Async call: System.String.IsNullOrEmpty x1
        // Async call: System.Threading.CancellationToken.get_None x2
        // Generated implementations: 2, 2112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private int ClampDeltaLaneForSelectedNotes(int deltaLane, SelectedTargetOperation.NoteTapPosition noteTapPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B66;
        if (x8 == 0) goto B66;
        if (x0 == 0) goto B66;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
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
        if (x8 == 0) goto B61;
        if (x0 == 0) goto B62;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.FindNote(/* … */);
        if (x0 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        System.Math.Min(/* … */);
        System.Math.Max(/* … */);
        System.Math.Min(/* … */);
        goto B6;

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B21:
        if (x8 == 0) goto B66;
        if (x8 == 0) goto B66;
        if (x0 == 0) goto B66;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B25:

    B26:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        if ((w9 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B31;
        goto B32;

    B30:
        if ((w9 & (1UL << 0)) != 0) goto B32;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B63;
        if (x0 == 0) goto B64;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.FindNote(/* … */);
        if (x0 == 0) goto B26;
        if ((w8 & (1UL << 0)) != 0) goto B26;
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        System.Math.Min(/* … */);
        System.Math.Max(/* … */);
        System.Math.Min(/* … */);
        goto B25;

    B39:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B40:
        // cmp w27, w8
        if (ArmCondition.NE) goto B42;

    B41:
        return Result();

    B42:
        // cmp w8, #2
        if (ArmCondition.LO) goto B49;
        if (ArmCondition.EQ) goto B55;
        // cmp w8, #3
        if (ArmCondition.NE) goto B41;
        if (w8 == 0) goto B56;
        // cmp w9, w8
        if (ArmCondition.GT) goto B57;

    B47:
        // cmp w23, w8
        if (ArmCondition.EQ) goto B41;
        goto B60;

    B49:
        // cmp w8, #0
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        // cmp w9, w8
        if (ArmCondition.LE) goto B41;
        if (w9 != 0) goto B54;
        UnresolvedCall();

    B54:
        goto B41;

    B55:
        // cmp w8, #0
        // cmp w8, w23
        // cmp w23, w10
        goto B41;

    B56:
        UnresolvedCall();
        // cmp w9, w8
        if (ArmCondition.LE) goto B47;

    B57:
        if (w9 != 0) goto B59;
        UnresolvedCall();

    B59:
        // cmp w23, w8
        if (ArmCondition.EQ) goto B41;

    B60:
        // cmp w19, w8
        goto B41;

    B61:
        UnresolvedCall();
        goto B65;

    B62:
        UnresolvedCall();
        goto B65;

    B63:
        UnresolvedCall();
        goto B65;

    B64:
        UnresolvedCall();

    B65:

    B66:
        UnresolvedCall();
        goto B82;
        goto B86;
        goto B82;
        goto B82;
        goto B82;
        goto B86;
        goto B86;
        goto B86;
        goto B82;
        goto B82;
        goto B82;
        goto B86;
        goto B86;
        goto B86;
        goto B82;
        goto B86;

    B82:
        // cmp w1, #1
        if (ArmCondition.NE) goto B85;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B40;
        UnresolvedCall();

    B85:
        UnresolvedCall();
        goto B90;

    B86:
        // cmp w1, #1
        if (ArmCondition.NE) goto B89;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B21;
        UnresolvedCall();

    B89:
        UnresolvedCall();

    B90:
        UnresolvedCall();
        UnresolvedCall();
    }

    private long ClampDeltaTicksForSelectedNotes(long deltaTicks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B20;
        if (x8 == 0) goto B21;
        if (x21 == 0) goto B19;
        if (x0 == 0) goto B21;
        goto B8;

    B7:
        if (x0 == 0) goto B21;

    B8:
        // cmp w22, w8
        if (ArmCondition.GE) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.FindNote(/* … */);
        if (x0 == 0) goto B7;
        // cmp x8, x23
        // cmp x8, x24
        goto B7;

    B11:
        if (x0 == 0) goto B21;
        goto B14;

    B13:
        if (x0 == 0) goto B21;

    B14:
        // cmp w22, w8
        if (ArmCondition.GE) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.FindNote(/* … */);
        if (x0 == 0) goto B13;
        // cmp x8, x23
        // cmp x8, x24
        goto B13;

    B17:
        // cmp x23, x8
        if (ArmCondition.EQ) goto B20;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMaxFocusableTicks(/* … */);
        // cmp x9, x19
        // cmp x8, x19
        goto B20;

    B19:

    B20:
        return Result();

    B21:
        UnresolvedCall();
    }

    private long ClampFocusTicks(long value)
    {
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMaxFocusableTicks(/* … */);
        // cmp x19, x0
        return Result();
    }

    private long ClampTicksToValidRange(long value)
    {
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMaxFocusableTicks(/* … */);
        // cmp x19, x0
        return Result();
    }

    private void ClearInputStartTicks()
    {
        if (x8 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    private void ClearNotesAndSpeedEvents(ClearNotesAndSpeedEventsEvent e)
    {
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B3;
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ResetMusicScoreToCleanState);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    private void ClearSelectedList()
    {
        // Generated implementations: 2, 1120 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.<>c__DisplayClass137_0>(/* … */);
        if (x19 == 0) goto B14;
        UnresolvedCall();
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (w9 != 0) goto B9;
        if (w8 == 0) goto B13;

    B9:
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PushUndoableActionAndDoAction);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void ClearTemporaryAreaSelection()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearSelectedTemporaryNotes(/* … */);

    B8:
        if (x0 == 0) goto B11;
        MusicScoreMaker.Ingame.Views.MusicScoreMakerView.SetActiveSelectArea(/* … */);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private bool CollectBeyondRangeData(MusicScoreMakerData data, int excludeEventId, long newMaxTicks, out List<MusicScoreNoteBase> removeNoteList, out HashSet<long> removeTicks, out List<MusicScoreEventData> removeEventList)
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

    B2:
        if (x23 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x26 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;
        if (x27 == 0) goto B11;
        goto B8;

    B7:
        // cmp w28, w8
        if (ArmCondition.GE) goto B16;

    B8:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x1 == 0) goto B7;
        // cmp x8, x24
        if (ArmCondition.LE) goto B7;
        UnresolvedCall();
        goto B7;

    B11:
        goto B13;

    B12:
        // cmp w28, w8
        if (ArmCondition.GE) goto B16;

    B13:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B12;
        // cmp x8, x24
        if (ArmCondition.LE) goto B12;
        goto B24;

    B16:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.BuildRemoveNoteListFromSelectedNotes(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B25;
        if (w8 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B20:
        // cmp w24, w8
        if (ArmCondition.GE) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp x19, x26
        // cmp x19, x25
        if (x0 != 0) goto B20;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        goto B37;

    B26:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp x26, x25
        if (ArmCondition.GT) goto B36;
        if (x21 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.LT) goto B36;
        goto B31;

    B30:
        // cmp w22, w8
        if (ArmCondition.GE) goto B36;

    B31:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x1 == 0) goto B30;
        // cmp w8, w20
        if (ArmCondition.EQ) goto B30;
        // cmp x8, x26
        // ccmp x8, x25, #0, ge
        if (ArmCondition.GT) goto B30;
        if (x0 == 0) goto B24;
        UnresolvedCall();
        goto B30;

    B36:

    B37:
        return Result();
    }

    private void CollectSnapshotsForChangeNoteData(List<int> selectedNoteIdList, ChangeNoteDataEvent obj, Dictionary<int, MusicScoreNoteBase> noteIdCache, List<MusicScoreMakerPresenter.NoteDataSnapshot> snapshots, HashSet<int> addedNoteIdSet, List<MusicScoreNoteBase> connectedNotesBuffer, List<MusicScoreMakerPresenter.ConnectedNoteTypeChangeInfo> connectedNotesForTypeChange, List<MusicScoreMakerPresenter.ConnectedNoteGuideConversionInfo> connectedNotesForGuideConversion, List<MusicScoreNoteBase> connectedNotesToDeleteForGuideConversion)
    {
        // Generated implementations: 1, 232 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B56;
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

    B56:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.<>c__DisplayClass152_0>(/* … */);
        if (x25 == 0) goto B53;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B53;
        // cmp w8, #1
        if (x24 == 0) goto B36;
        if (ArmCondition.LT) goto B48;
        goto B9;

    B57:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.<>c__DisplayClass152_0.<CollectSnapshotsForChangeNoteData>g__AddSnapshot|0(/* … */);

    B8:
        // cmp w26, w8
        if (ArmCondition.GE) goto B48;

    B9:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B53;
        if (x0 == 0) goto B53;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.FindNote(/* … */);
        if (x0 == 0) goto B40;
        if (w8 == 0) goto B15;
        // cmp w9, #2
        // ccmp w8, #1, #0, hs
        if (ArmCondition.LS) goto B16;
        goto B17;

    B15:
        UnresolvedCall();
        // cmp w9, #2
        // ccmp w8, #1, #0, hs
        if (ArmCondition.HI) goto B17;

    B16:
        // cmp w8, #0xa
        if (ArmCondition.NE) goto B28;

    B17:
        // cmn w8, #1
        if (ArmCondition.EQ) goto B22;
        // cmp w9, w8
        if (ArmCondition.EQ) goto B24;
        // cmp w8, #1
        if (ArmCondition.NE) goto B31;
        // cmn w8, #1
        if (ArmCondition.EQ) goto B57;
        goto B31;

    B22:
        // cmn w8, #1
        if (ArmCondition.EQ) goto B24;
        // cmp w8, w9
        if (ArmCondition.NE) goto B31;

    B24:
        // cmp w8, #0xb
        if (ArmCondition.EQ) goto B34;
        // cmp w8, #0xa
        if (ArmCondition.NE) goto B57;
        // cmp w8, #0xa
        if (ArmCondition.EQ) goto B57;
        goto B8;

    B28:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.CollectSnapshotsForGuideConversion(/* … */);
        goto B8;

    B31:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.CollectSnapshotsForTypeChange(/* … */);
        goto B8;

    B34:
        // cmp w8, #0xb
        if (ArmCondition.EQ) goto B57;
        goto B8;

    B36:
        if (ArmCondition.LT) goto B48;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B53;
        if (x0 == 0) goto B53;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.FindNote(/* … */);
        if (x0 != 0) goto B53;

    B40:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B49;
        if ((w8 & (1UL << 0)) == 0) goto B50;

    B42:
        if (w8 == 0) goto B51;

    B43:
        if ((w8 & (1UL << 0)) != 0) goto B45;

    B44:
        UnresolvedCall();

    B45:
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        CP.LogUtility.LogError(/* … */);

    B48:
        return;

    B49:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B42;

    B50:
        UnresolvedCall();
        if (w8 != 0) goto B43;

    B51:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B44;
        goto B45;

    B53:
        UnresolvedCall();
    }

    private static void CollectSnapshotsForGuideConversion(MusicScoreNoteBase targetNote, int noteId, Dictionary<int, MusicScoreNoteBase> noteIdCache, Action<MusicScoreNoteBase> addSnapshot, List<MusicScoreNoteBase> connectedNotesBuffer, List<MusicScoreMakerPresenter.ConnectedNoteGuideConversionInfo> connectedNotesForGuideConversion, List<MusicScoreNoteBase> connectedNotesToDeleteForGuideConversion, NoteCategory afterCategory)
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
        if (x26 == 0) goto B49;
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindStartNote(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindEndNote(/* … */);
        if (x21 == 0) goto B16;
        if (x0 == 0) goto B16;
        if (x27 == 0) goto B49;
        CallIndirect(x8);
        CallIndirect(x8);
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindConnectedNotes(/* … */);
        if (x19 == 0) goto B49;
        // cmn w9, #2
        if (ArmCondition.HS) goto B25;
        // cmp w8, #1
        if (x20 == 0) goto B42;
        if (ArmCondition.LT) goto B24;
        goto B12;

    B11:
        // cmp w23, w8
        if (ArmCondition.GE) goto B24;

    B12:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B49;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B11;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        goto B11;

    B16:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B38;
        if ((w8 & (1UL << 0)) == 0) goto B39;

    B18:
        if (w8 == 0) goto B40;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        CP.LogUtility.LogError(/* … */);

    B24:
        return;

    B25:
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;
        goto B29;

    B27:
        UnresolvedCall();

    B28:
        // cmp w24, w8
        if (ArmCondition.GE) goto B24;

    B29:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x25 == 0) goto B49;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B28;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B28;
        // cmp w8, #1
        if (ArmCondition.NE) goto B36;
        if (x23 == 0) goto B49;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        goto B27;

    B36:
        UnresolvedCall();
        if (x20 == 0) goto B49;
        goto B27;

    B38:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B39:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B40:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B42:
        if (ArmCondition.LT) goto B24;
        goto B45;

    B44:
        // cmp w20, w8
        if (ArmCondition.GE) goto B24;

    B45:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B49;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B44;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B44;
        UnresolvedCall();

    B49:
        UnresolvedCall();
    }

    private static void CollectSnapshotsForTypeChange(MusicScoreNoteBase targetNote, Action<MusicScoreNoteBase> addSnapshot, Dictionary<int, MusicScoreNoteBase> noteIdCache, List<MusicScoreNoteBase> connectedNotesBuffer, List<MusicScoreMakerPresenter.ConnectedNoteTypeChangeInfo> connectedNotesForTypeChange)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x23 == 0) goto B18;
        CallIndirect(x8);
        if (x20 == 0) goto B18;
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindConnectedNotes(/* … */);
        if (x19 == 0) goto B18;
        // cmp w8, #1
        if (x21 == 0) goto B12;
        if (ArmCondition.LT) goto B17;
        goto B9;

    B8:
        // cmp w22, w8
        if (ArmCondition.GE) goto B17;

    B9:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B18;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        goto B8;

    B12:
        if (ArmCondition.LT) goto B17;

    B14:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B18;
        // cmp w8, w9
        if (ArmCondition.NE) goto B19;
        // cmp w21, w8
        if (ArmCondition.LT) goto B14;

    B17:
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
    }

    private long ComputeMaxTicksForEventList(List<MusicScoreEventData> eventList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        if (x19 == 0) goto B9;
        if (x8 == 0) goto B9;
        // cmp w8, #0
        if (ArmCondition.LE) goto B10;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TailCall(Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTicksFromTime);

    B9:
        return Result();

    B10:
        TailCall(Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.get_MusicScoreTicksMax);

    B11:
        UnresolvedCall();
    }

    private MusicScoreMakerData ConvertToMusicScoreMakerMusicScoreData(MusicScore musicScore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Models.MusicScoreMakerData>(/* … */);
        return Result();
    }

    private List<T> CopyList<T>(List<T> source)
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        if (x22 == 0) goto B15;
        goto B9;

    B8:
        UnresolvedCall();
        // cmp w23, w8
        if (ArmCondition.GE) goto B11;

    B9:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w9 & (1UL << 31)) != 0) goto B8;
        goto B8;

    B11:
        // cmp x9, x8
        if (ArmCondition.NE) goto B14;
        return Result();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();

    B15:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
    }

    private void CopySelectedNotesAndEvents(CopySelectedNotesAndEventsEvent evt)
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

    B2:
        if (x8 == 0) goto B37;
        if ((w9 & (1UL << 0)) != 0) goto B62;
        if (x8 == 0) goto B37;
        if (x20 == 0) goto B37;
        UnresolvedCall();
        if (w0 == 0) goto B9;
        // cmp w2, #1
        if (ArmCondition.LT) goto B10;
        System.Array.Clear(/* … */);
        goto B10;

    B9:

    B10:
        if (x8 == 0) goto B37;
        if (x8 == 0) goto B37;
        if (x20 == 0) goto B37;
        UnresolvedCall();
        if (w0 == 0) goto B16;
        // cmp w2, #1
        if (ArmCondition.LT) goto B17;
        System.Array.Clear(/* … */);
        goto B17;

    B16:

    B17:
        if (x8 == 0) goto B37;
        if (x9 == 0) goto B37;
        if (x20 == 0) goto B37;
        // cmp w9, #1
        if (ArmCondition.LT) goto B38;
        goto B24;

    B22:
        UnresolvedCall();

    B23:
        // cmp x8, #0
        // cmp w21, w10
        if (ArmCondition.GE) goto B39;

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B37;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B37;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.FindNote(/* … */);
        if (x0 == 0) goto B23;
        // cmn w8, #1
        if (ArmCondition.EQ) goto B31;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        // cmn w8, #1
        if (ArmCondition.NE) goto B33;
        // tst w0, w23
        if (ArmCondition.NE) goto B34;
        goto B23;

    B31:
        // cmn w8, #1
        if (ArmCondition.EQ) goto B34;

    B33:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        // tst w0, w23
        if (ArmCondition.EQ) goto B23;

    B34:
        if (x8 == 0) goto B37;
        if (x8 == 0) goto B37;
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.Clone(/* … */);
        if (x23 != 0) goto B22;

    B37:
        UnresolvedCall();

    B38:

    B39:
        if (w9 != 0) goto B37;
        if (x0 == 0) goto B37;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetEventIdCacheOrRebuild(/* … */);
        if (x20 == 0) goto B37;
        // cmp w8, #1
        if (x0 == 0) goto B52;
        if (ArmCondition.LT) goto B53;
        goto B46;

    B45:
        // cmp w22, w8
        if (ArmCondition.GE) goto B53;

    B46:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B45;
        if (x8 == 0) goto B37;
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        MusicScoreMaker.Ingame.Models.MusicScoreEventData.Clone(/* … */);
        if (x23 == 0) goto B37;
        UnresolvedCall();
        goto B45;

    B52:
        if (ArmCondition.GE) goto B63;

    B53:
        if (x8 == 0) goto B37;
        if (x8 == 0) goto B37;
        if (x19 == 0) goto B37;
        // cmp w9, #0
        if (ArmCondition.GT) goto B59;
        if (x20 == 0) goto B37;
        // cmp w8, #1
        if (ArmCondition.LT) goto B62;

    B59:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Models.ClipboardCacheData>(/* … */);
        _ = MusicScoreMaker.Ingame.Utilities.ClipboardCacheManager.Instance;
        if (x0 == 0) goto B37;
        MusicScoreMaker.Ingame.Utilities.ClipboardCacheManager.AddCache(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateClipboardButtonEvent>(/* … */);
        if (x20 == 0) goto B37;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerRuleSlideTutorialUtility.TryShowTutorialSlideIfFirstTime(/* … */);

    B62:
        return;

    B63:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
    }

    private int CountInvalidPlacementsAtTicks(List<InvalidPlacementInfo> invalidPlacements, long ticks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B5:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B10;
        // cmp x8, x19
        // cmp w22, w8
        if (ArmCondition.LT) goto B5;
        goto B9;

    B8:

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public static UniTask<MusicScoreMakerPresenter> Create(MusicScoreMakerModel model, MusicScoreMakerView MusicScoreMakerView, CancellationToken token, Action<Action, Action> finishTransitionCallback)
    {
        // Async MoveNext: 332 bytes, 8 blocks, 3 conditional branches.
        // Async call: Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter..ctor x1
        // Generated implementations: 2, 424 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static Action CreateDoActionForChangeNoteData(ChangeNoteDataEvent obj, List<MusicScoreMakerPresenter.NoteDataSnapshot> snapshots, List<MusicScoreMakerPresenter.ConnectedNoteTypeChangeInfo> connectedNotesForTypeChange, List<MusicScoreMakerPresenter.ConnectedNoteGuideConversionInfo> connectedNotesForGuideConversion, List<MusicScoreNoteBase> connectedNotesToDeleteForGuideConversion, Dictionary<int, MusicScoreNoteBase> noteIdCache, List<MusicScoreNoteBase> connectedNotesBuffer)
    {
        // Generated implementations: 2, 2324 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.<>c__DisplayClass156_0>(/* … */);
        if (x23 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public UniTask CreateMusicScore(int musicId, string musicDifficulty, int vocalId, CancellationToken token)
    {
        // Async MoveNext: 1864 bytes, 119 blocks, 45 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.MasterDataManager.GetMasterMusicAll x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.ClearUndoRedoStack x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.UpdateAutoSavedDataHash x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.UpdateSavedDataHash x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.set_MusicId x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.LoadMusicScoreMakerData x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.UpdateBackground2DJacketAsync x1
        // Async call: System.String.Format x1
        // Async call: System.String.op_Equality x2
        // Async call: UnityEngine.Resources.Load<object> x1
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask CreateMusicScore(int musicId, string musicDifficulty, int vocalId, MusicScoreMakerData musicScore, long focusTicks, CancellationToken token)
    {
        // Async MoveNext: 1924 bytes, 131 blocks, 49 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: Sekai.MasterDataManager.GetMasterMusicAll x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object> x3
        // Async call: Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicPlayTimePreviewEvent..ctor x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent..ctor x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Events.UpdateTimelineSliderValueWithoutNotifyEvent..ctor x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData.InitializeIdCount x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.SetFullComboDataHash x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.UpdateAutoSavedDataHash x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.UpdateSavedDataHash x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.set_MusicId x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ClampTicksToValidRange x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.UpdateBackground2DJacketAsync x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.UpdateMusicTimeTextEventFromFocusTicks x1
        // Async call: UnityEngine.Resources.Load<object> x1
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private MusicScoreNoteBase CreateMusicScoreNoteBase(long ticks, int noteId, int laneStart, int laneEnd, MusicScoreNoteBase.NoteBaseType noteBaseType, int previousConnectionId = -1, int nextConnectionId = -1)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private MusicScoreNoteBase CreateMusicScoreNoteBaseWithCategory(long ticks, int noteId, int laneStart, int laneEnd, NoteCategory category, MusicScoreNoteBase.NoteBaseType noteBaseType, int previousConnectionId = -1, int nextConnectionId = -1)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private LiveEventData CreateTestPlayLiveEventData(int deckId, bool isAutoPlay)
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (x8 == 0) goto B12;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B3:
        if (w8 == 0) goto B14;

    B4:
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (x8 == 0) goto B16;

    B6:
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B7:
        if (w8 == 0) goto B18;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<LiveEventData>(/* … */);
        return Result();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B14:
        UnresolvedCall();
        goto B4;

    B15:
        UnresolvedCall();
        if (x8 != 0) goto B6;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B18:
        UnresolvedCall();
        goto B8;
    }

    private static Action CreateUndoActionForChangeNoteData(List<MusicScoreMakerPresenter.NoteDataSnapshot> snapshots, List<MusicScoreMakerPresenter.ConnectedNoteTypeChangeInfo> connectedNotesForTypeChange, List<MusicScoreMakerPresenter.ConnectedNoteGuideConversionInfo> connectedNotesForGuideConversion, List<MusicScoreNoteBase> connectedNotesToDeleteForGuideConversion)
    {
        // Generated implementations: 3, 2468 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.<>c__DisplayClass155_0>(/* … */);
        if (x22 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private void DeleteMusicScore(DeleteMusicScoreEvent e)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B12;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        MusicScoreMaker.Common.MusicScoreMakerRepository.Delete(/* … */);
        return;
        // cmp w1, #1
        if (ArmCondition.NE) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B13;
        UnresolvedCall();
        if (x19 == 0) goto B12;
        CallIndirect(x9);
        UnresolvedCall();
        System.String.Concat(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(CP.LogUtility.LogError);

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void DisableEventSettingModeInternal()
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
        if (x8 == 0) goto B33;
        // cmp w9, #1
        if (ArmCondition.NE) goto B7;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B7:
        goto B14;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        // cmp w20, #3
        if (x8 == 0) goto B33;

    B14:
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        MusicScoreMaker.Ingame.Views.MusicPlayTimeView.SetFocusTickActive(/* … */);
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        MusicScoreMaker.Ingame.Views.MusicPlayTimeView.HideEventSettingModeObject(/* … */);
        if (x0 == 0) goto B33;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.DisableEventSettingMode(/* … */);
        if (x8 == 0) goto B33;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateButtonSelectionStateEvent>(/* … */);
        if (x21 == 0) goto B33;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B26;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent>(/* … */);
        if (x21 == 0) goto B33;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);

    B26:
        if ((w24 & (1UL << 0)) != 0) goto B32;
        if (x8 == 0) goto B33;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent>(/* … */);
        if (x21 == 0) goto B33;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicScoreSelectAreaEvent>(/* … */);
        if (x21 == 0) goto B33;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.OnMusicScorePreviewDragEvent>(/* … */);
        if (x21 == 0) goto B33;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.PublishZoomScaleChanged(/* … */);

    B32:
        return;

    B33:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        CP.StatsView.ResetPosition(/* … */);
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        CP.StatsView.ResetPosition(/* … */);
        if (x0 == 0) goto B10;

    B6:
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.Dispose(/* … */);
        if (x0 == 0) goto B10;
        MusicScoreMaker.Ingame.Views.MusicScoreMakerView.Dispose(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.DisposeEventDataEventDispatcher(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.DisposeNoteEventDispatcher(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.DisposeOperationEventDispatcher(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.DisposePlaybackEventDispatcher(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.DisposePreviewEventDispatcher(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.DisposeTimelineEventDispatcher(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.DisposeToolEventDispatcher(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.DisposeBackKeyEventDispatcher(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.ClearSavedUndoRedoStackIfNotTestPlay(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Dispose);

    B10:
        UnresolvedCall();
    }

    private void DisposeBackKeyEventDispatcher()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.ScreenManager.RemoveSceneBackKeyHandler);

    B7:
        UnresolvedCall();
    }

    private void DisposeEventDataEventDispatcher()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object, __Il2CppFullySharedGenericType>);

    B14:
        UnresolvedCall();
    }

    private void DisposeEventDispatcher()
    {
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.DisposeEventDataEventDispatcher(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.DisposeNoteEventDispatcher(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.DisposeOperationEventDispatcher(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.DisposePlaybackEventDispatcher(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.DisposePreviewEventDispatcher(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.DisposeTimelineEventDispatcher(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.DisposeToolEventDispatcher(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.DisposeBackKeyEventDispatcher);
    }

    private void DisposeNoteEventDispatcher()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object, __Il2CppFullySharedGenericType>);

    B20:
        UnresolvedCall();
    }

    private void DisposeOperationEventDispatcher()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x21 == 0) goto B5;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B5;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>);

    B5:
        UnresolvedCall();
    }

    private void DisposePlaybackEventDispatcher()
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

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);

    B6:
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B11;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B11;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B11;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B11;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object, __Il2CppFullySharedGenericType>);

    B11:
        UnresolvedCall();
    }

    private void DisposePreviewEventDispatcher()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B17;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B17;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B17;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B17;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B17;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B17;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B17;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B17;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B17;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B17;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B17;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B17;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B17;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B17;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>);

    B17:
        UnresolvedCall();
    }

    private void DisposeTapSe()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear);

    B4:
        return;
    }

    private void DisposeTimelineEventDispatcher()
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
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>);

    B25:
        UnresolvedCall();
    }

    private void DisposeToolEventDispatcher()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        TailCall(Unresolved);

    B40:
        UnresolvedCall();
    }

    private void DragScroll()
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
        if (x8 == 0) goto B29;
        if ((w8 & (1UL << 0)) != 0) goto B28;
        if (w8 == 0) goto B7;
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.EnableSwipeScroll;
        if (w0 != 0) goto B8;
        goto B28;

    B7:
        UnresolvedCall();
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.EnableSwipeScroll;
        if (w0 == 0) goto B28;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewStartTicks(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewEndTicks(/* … */);
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        _ = MusicScoreMaker.Ingame.Views.MusicScoreMakerView.RectTransform;
        if (x0 == 0) goto B29;
        _ = UnityEngine.RectTransform.rect;
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.LT) goto B15;

    B15:
        // fcmp s0, s1
        if (ArmCondition.LT) goto B28;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x0 == 0) goto B29;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        // fcmp s0, s1
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMaxFocusableTicks(/* … */);
        if (x23 == 0) goto B29;
        // cmp x8, x0
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent>(/* … */);
        if (x21 == 0) goto B29;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateTimelineSliderValueWithoutNotifyEvent>(/* … */);
        if (x21 == 0) goto B29;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        if (x8 == 0) goto B29;
        if ((w8 & (1UL << 0)) != 0) goto B28;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicPlayTimePreviewEvent>(/* … */);
        if (x8 == 0) goto B29;
        if (x21 == 0) goto B29;
        if (x20 == 0) goto B29;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.UpdateMusicTimeTextEventFromFocusTicks(/* … */);

    B28:
        return;

    B29:
        UnresolvedCall();
    }

    private void EditMusicScoreEventData(int id)
    {
        // Generated implementations: 2, 116 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B74;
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

    B74:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.<>c__DisplayClass52_0>(/* … */);
        if (x19 == 0) goto B73;
        UnresolvedCall();
        if (x8 == 0) goto B73;
        if (x8 == 0) goto B73;
        if (x20 == 0) goto B10;
        if (w8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B8:
        // cmp w8, #1
        if (ArmCondition.GE) goto B21;
        goto B32;

    B10:
        if (x8 == 0) goto B65;
        if ((w8 & (1UL << 0)) == 0) goto B66;

    B12:
        if (w8 == 0) goto B67;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        // cmp x9, x8
        if (ArmCondition.NE) goto B64;
        TailCall(CP.LogUtility.LogError);

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B20:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B32;

    B21:
        goto B23;

    B22:
        // cmp w22, w8
        if (ArmCondition.GE) goto B32;

    B23:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x1 == 0) goto B22;
        // cmp w8, w21
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        if (x8 == 0) goto B33;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B73;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B73;
        if (w9 == 0) goto B42;
        goto B45;

    B32:
        UnresolvedCall();
        if (x8 != 0) goto B26;

    B33:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B69;
        if ((w8 & (1UL << 0)) == 0) goto B70;

    B35:
        if (w8 == 0) goto B71;

    B36:
        if ((w8 & (1UL << 0)) != 0) goto B38;

    B37:
        UnresolvedCall();

    B38:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        CP.LogUtility.LogError(/* … */);
        // cmp x9, x8
        if (ArmCondition.EQ) goto B61;
        goto B64;

    B42:
        if (w9 != 0) goto B44;
        UnresolvedCall();

    B44:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetBpmFromChangeValue(/* … */);
        if (x8 == 0) goto B73;

    B45:
        // cmp w9, #1
        if (ArmCondition.NE) goto B51;
        if (w9 != 0) goto B48;
        UnresolvedCall();

    B48:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetHighSpeedFromChangeValue(/* … */);
        if (x8 == 0) goto B73;
        // cmp w9, #3
        if (ArmCondition.EQ) goto B52;

    B50:
        goto B56;

    B51:
        // cmp w9, #3
        if (ArmCondition.NE) goto B50;

    B52:
        if (w9 != 0) goto B54;
        UnresolvedCall();

    B54:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTimeSignatureFromChangeValue(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x8 == 0) goto B73;

    B56:
        if (x0 == 0) goto B73;
        AddMusicScoreEventDataDialog.Setup(/* … */);
        if (x8 == 0) goto B73;
        if (x8 == 0) goto B62;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B73;
        AddMusicScoreEventDataDialog.ShowDeleteButton(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B64;

    B61:
        return;

    B62:
        if (x20 == 0) goto B73;
        AddMusicScoreEventDataDialog.HideDeleteButton(/* … */);
        // cmp x9, x8
        if (ArmCondition.EQ) goto B61;

    B64:
        UnresolvedCall();

    B65:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B66:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B67:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B69:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B35;

    B70:
        UnresolvedCall();
        if (w8 != 0) goto B36;

    B71:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B37;
        goto B38;

    B73:
        UnresolvedCall();
    }

    private void EnterBPMEventSettingMode(EnterBPMEventSettingModeEvent obj)
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.EnterEventSettingMode);
    }

    private void EnterEventSettingMode(MusicScoreEventType eventType)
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

    B2:
        if (x8 == 0) goto B69;
        if ((w9 & (1UL << 0)) != 0) goto B15;
        // cmp w9, #1
        if (ArmCondition.NE) goto B17;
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
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        // cmp w21, w19
        if (ArmCondition.NE) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B16;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.DisableEventSettingModeInternal(/* … */);

    B15:
        return;

    B16:
        if (x8 == 0) goto B69;

    B17:
        if ((w9 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B20:
        if ((w9 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        // cmp w24, w19
        if (ArmCondition.NE) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B28;
        if (x21 == 0) goto B69;
        goto B30;

    B28:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x21 == 0) goto B69;

    B30:
        if (x8 == 0) goto B69;
        // cmp w9, #1
        if (ArmCondition.NE) goto B47;
        if ((w9 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B36;
        goto B37;

    B35:
        if ((w9 & (1UL << 0)) != 0) goto B37;

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        // cmp w21, #3
        if (ArmCondition.NE) goto B46;
        if ((w9 & (1UL << 0)) == 0) goto B46;
        if (x8 == 0) goto B69;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent>(/* … */);
        if (x22 == 0) goto B69;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicScoreSelectAreaEvent>(/* … */);
        if (x22 == 0) goto B69;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.OnMusicScorePreviewDragEvent>(/* … */);
        if (x22 == 0) goto B69;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.PublishZoomScaleChanged(/* … */);

    B46:
        if (x8 == 0) goto B69;

    B47:
        if (x0 == 0) goto B69;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearSelectedNotes(/* … */);
        if (x8 == 0) goto B69;
        if (x0 == 0) goto B69;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearSelectedEvents(/* … */);
        if (x8 == 0) goto B69;
        if (x0 == 0) goto B69;
        MusicScoreMaker.Ingame.Views.MusicPlayTimeView.SetFocusTickActive(/* … */);
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetFocusTicks(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateSnapQuantizedTicks(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.SetFocusTicks(/* … */);
        // cmp w19, #3
        if (ArmCondition.NE) goto B60;
        if (x8 == 0) goto B69;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent>(/* … */);
        if (x22 == 0) goto B69;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicScoreSelectAreaEvent>(/* … */);
        if (x22 == 0) goto B69;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.OnMusicScorePreviewDragEvent>(/* … */);
        if (x22 == 0) goto B69;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.PublishZoomScaleChanged(/* … */);

    B60:
        if (x8 == 0) goto B69;
        if (x0 == 0) goto B69;
        MusicScoreMaker.Ingame.Views.MusicPlayTimeView.ShowEventSettingModeObject(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent>(/* … */);
        if (x22 == 0) goto B69;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        if (x0 == 0) goto B69;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.EnableEventSettingMode(/* … */);
        // cmp w19, #3
        if (ArmCondition.EQ) goto B66;
        if (w19 != 0) goto B67;

    B66:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerRuleSlideTutorialUtility.TryShowTutorialSlideIfFirstTime(/* … */);

    B67:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateButtonSelectionStateEvent>(/* … */);
        if (x20 == 0) goto B69;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        return;

    B69:
        UnresolvedCall();
    }

    private void EnterHighSpeedEventSettingMode(EnterHighSpeedEventSettingModeEvent obj)
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.EnterEventSettingMode);
    }

    private void EnterTimeSignatureEventSettingMode(EnterTimeSignatureEventSettingModeEvent obj)
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.EnterEventSettingMode);
    }

    public void ExecuteAutoSaveMusicScore()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.HasChangesFromLastAutoSave(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.AutoSaveMusicScoreEvent>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        MusicScoreMaker.Common.MusicScoreMakerRepository.GenerateAutoSaveFileName(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.SaveMusicScore(/* … */);
        if (x0 == 0) goto B23;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.UpdateAutoSavedDataHash(/* … */);
        goto B22;

    B10:
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);

    B22:
        return;

    B23:
        UnresolvedCall();
        goto B32;
        goto B26;
        goto B26;

    B26:
        // cmp w1, #1
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        TailCall(CP.LogUtility.LogError);

    B31:
        UnresolvedCall();
        UnresolvedCall();

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ExecuteBpmChangeWithNotesRemoval(MusicScoreEventData musicScoreEventData, MusicScoreMakerData data, List<MusicScoreNoteBase> removeNoteList, List<MusicScoreEventData> removeEventList, HashSet<long> removeTicks)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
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

    B10:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.<>c__DisplayClass35_0>(/* … */);
        if (x26 == 0) goto B9;
        UnresolvedCall();
        if (x22 == 0) goto B9;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.RemoveNotesAndEventsForBpmOperation(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.RefreshMusicScoreEvent>(/* … */);
        if (x21 == 0) goto B9;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B9;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.RemoveEventsWhere(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.AddEvent(/* … */);
        if (x8 == 0) goto B9;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.PublishEditedTicksAndRecheck(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent>(/* … */);
        if (x20 == 0) goto B9;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B9:
        UnresolvedCall();
    }

    private void ExecuteBpmRemovalWithNotesRemoval(MusicScoreEventData musicScoreEventData, MusicScoreMakerData data, List<MusicScoreNoteBase> removeNoteList, List<MusicScoreEventData> removeEventList, HashSet<long> removeTicks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x23 == 0) goto B8;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.RemoveNotesAndEventsForBpmOperation(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.RefreshMusicScoreEvent>(/* … */);
        if (x22 == 0) goto B8;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        if (x20 == 0) goto B8;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.RemoveEvent(/* … */);
        if (x19 == 0) goto B8;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.PublishEditedTicksAndRecheck(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent>(/* … */);
        if (x20 == 0) goto B8;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B8:
        UnresolvedCall();
    }

    private UniTask ExecutePublishAsync(MusicScorePreviewPlayData previewPlayData)
    {
        // Async MoveNext: 1060 bytes, 57 blocks, 20 conditional branches.
        // Async call: Sekai.MusicScoreMaker.Common.MusicScoreDifficultyEstimator.Estimate x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.RequestTransitionToOutGame x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Publish.MusicScoreMakerPublishExecutor..ctor x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Publish.MusicScoreMakerPublishExecutor.ExecuteAsync x1
        // Async call: System.Threading.CancellationToken.get_None x1
        // Generated implementations: 2, 1072 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ExecuteQuickSaveDraftAsync(bool isExitOnSave)
    {
        // Async MoveNext: 4292 bytes, 285 blocks, 129 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.ApiData.UserCustomMusicScoreDraftUpdateRequest..ctor x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.UpdateSavedDataHash x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.OpenSaveDraftScreen x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.RequestTransitionToOutGame x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreMakerUtility.CreateCompressedMusicScoreData x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreMakerUtility.ShowSaveDraftCompletedAsync x1
        // Async call: Sekai.ScreenManager.ReleaseNetworkIndicatorScreen x1
        // Async call: Sekai.ScreenManager.ShowNetworkIndicatorScreen x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x3
        // Async call: Sekai.Service.MusicScoreSaveDraftServiceBase<__Il2CppFullySharedGenericType>.ExecuteAsync x1
        // Async call: Sekai.Service.MusicScoreSaveDraftServiceBase<__Il2CppFullySharedGenericType>.get_IsError x1
        // Async call: Sekai.Service.MusicScoreSaveDraftUpdateService..ctor x1
        // Async call: Sekai.WordingManager.Get x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.Concat x1
        // Async call: System.Threading.CancellationToken.get_None x1
        // Generated implementations: 3, 4340 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ExitToOutGame()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.RequestTransitionToOutGame);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.RequestTransitionToOutGame);
    }

    private long FindClosestTicks(long currentFocus)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B16;
        goto B8;

    B7:
        if (x0 == 0) goto B16;

    B8:
        // cmp w22, w8
        if (ArmCondition.GE) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B12;
        // cmp x26, x25
        if (ArmCondition.GE) goto B7;
        goto B13;

    B12:
        UnresolvedCall();
        // cmp x26, x25
        if (ArmCondition.GE) goto B7;

    B13:
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B7;

    B15:
        return Result();

    B16:
        UnresolvedCall();
    }

    private static MusicScoreEventData FindEventById(List<MusicScoreEventData> list, int id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;
        goto B6;

    B5:
        // cmp w21, w8
        if (ArmCondition.GE) goto B9;

    B6:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, w19
        if (ArmCondition.NE) goto B5;
        return Result();

    B9:
        return Result();
    }

    private static MusicScoreEventData FindExistingEventAtTicks(List<MusicScoreEventData> list, long ticks, MusicScoreEventType eventType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;
        goto B6;

    B5:
        // cmp w22, w8
        if (ArmCondition.GE) goto B10;

    B6:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B5;
        // cmp x8, x20
        if (ArmCondition.NE) goto B5;
        // cmp w8, w19
        if (ArmCondition.NE) goto B5;
        return Result();

    B10:
        return Result();
    }

    private InvalidPlacementInfo FindInvalidPlacementAtTicks(long ticks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        if (x21 == 0) goto B11;
        if (x0 == 0) goto B12;

    B6:
        // cmp w20, w8
        if (ArmCondition.GE) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B10;
        // cmp x8, x19
        if (ArmCondition.EQ) goto B13;
        if (x0 != 0) goto B6;

    B10:
        UnresolvedCall();

    B11:

    B12:
        return Result();

    B13:
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();
    }

    private InvalidPlacementInfo FindInvalidPlacementAtTicksWithSubIndex(List<InvalidPlacementInfo> invalidPlacements, long ticks, int subIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        goto B7;

    B5:

    B6:
        // cmp w22, w8
        if (ArmCondition.GE) goto B11;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B12;
        // cmp x8, x21
        if (ArmCondition.NE) goto B6;
        // cmp w24, w20
        if (ArmCondition.NE) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    private long FindJumpTargetTicks(List<InvalidPlacementInfo> invalidPlacements, long currentFocus)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B23;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x21 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B23;
        if (x23 == 0) goto B23;
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.LT) goto B10;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.SortAndUniqueInPlace(/* … */);
        if (x8 == 0) goto B23;
        if (w8 == 0) goto B22;
        if ((x8 & (1UL << 63)) != 0) goto B20;
        // cmp x8, x19
        if (ArmCondition.NE) goto B20;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.FindNextTicks(/* … */);
        goto B21;

    B20:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.FindClosestTicks(/* … */);

    B21:

    B22:
        return Result();

    B23:
        UnresolvedCall();
    }

    private long FindNextTicks(long currentFocus)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;

    B4:
        // cmp w21, w8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp x8, x20
        if (ArmCondition.GT) goto B9;
        if (x0 != 0) goto B4;

    B7:
        UnresolvedCall();

    B8:
        goto B11;

    B9:
        if (x0 == 0) goto B7;

    B11:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();
    }

    private static MusicScoreNoteBase.NoteBaseType FindNoteBaseType(NoteCategory category)
    {
        // cmp w0, #0xf
        if (ArmCondition.HI) goto B2;
        return Result();

    B2:
        return Result();
    }

    private void FindNotesAtScreenPosition(Vector2 screenPosition, List<int> result)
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
        if (x19 == 0) goto B36;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x0 == 0) goto B36;
        _ = MusicScoreMaker.Ingame.Views.MusicScoreMakerView.NoteDict;
        if (x0 == 0) goto B36;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B10:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        if ((w9 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B14:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B19:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (x20 == 0) goto B35;
        _ = MusicScoreMaker.Ingame.Views.NotePreview.IsUsing;
        if ((w0 & (1UL << 0)) == 0) goto B10;
        MusicScoreMaker.Ingame.Views.NotePreview.ContainsScreenPoint(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        if ((w9 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B31;
        goto B32;

    B30:
        if ((w9 & (1UL << 0)) != 0) goto B32;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B10;

    B33:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B34:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        return;

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;

    B44:
        // cmp w1, #1
        if (ArmCondition.NE) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B34;
        UnresolvedCall();

    B47:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void FindOverlappingNotesByTicks(MusicScoreNoteBase targetNote, List<int> result)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B20;
        UnresolvedCall();
        if (w0 == 0) goto B8;
        // cmp w2, #1
        if (ArmCondition.LT) goto B6;
        System.Array.Clear(/* … */);

    B6:
        if (x20 != 0) goto B9;

    B7:
        return;

    B8:
        if (x20 == 0) goto B7;

    B9:
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x21 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;
        goto B16;

    B14:
        UnresolvedCall();

    B15:
        // cmp w22, w8
        if (ArmCondition.GE) goto B19;

    B16:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B20;
        // cmp x9, x20
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.LE) goto B15;

    B19:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        return;

    B20:
        UnresolvedCall();
    }

    private List<MusicScoreNoteBase> FindRemoveNoteList(int noteId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.FindNote(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.FindRemoveNoteListForSingleNote);

    B6:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B18:
        UnresolvedCall();
    }

    private List<MusicScoreNoteBase> FindRemoveNoteListForSingleNote(MusicScoreNoteBase targetNote)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        // cmn w9, #1
        // cmn w10, #1
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w23, w24
        if (ArmCondition.EQ) goto B7;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetNoteIdCacheOrRebuild(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindConnectedNotes(/* … */);
        return Result();

    B7:
        if (x20 == 0) goto B9;
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    private List<MusicScoreNoteBase> FindSelectedLongNoteList(List<MusicScoreNoteBase> selectedNoteList, HashSet<int> allSelectedIds, bool isOnlyStartNote = false)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetNoteIdCacheOrRebuild(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B38;
        // cmp w8, #1
        if (x24 == 0) goto B30;
        if (ArmCondition.LT) goto B35;
        goto B11;

    B8:
        if (x22 == 0) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);

    B10:
        // cmp w25, w8
        if (ArmCondition.GE) goto B35;

    B11:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x26 == 0) goto B38;
        _ = MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.IsConnectedFirst;
        if (w0 == 0) goto B10;
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindConnectedNotes(/* … */);
        // cmp w8, #1
        if (x21 == 0) goto B20;
        if (ArmCondition.LT) goto B21;

    B16:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B38;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        // cmp w27, w8
        if (ArmCondition.LT) goto B16;
        goto B21;

    B20:
        if (ArmCondition.GE) goto B37;

    B21:
        if (x27 == 0) goto B38;
        UnresolvedCall();
        if (w0 == 0) goto B25;
        // cmp w2, #1
        if (ArmCondition.LT) goto B26;
        System.Array.Clear(/* … */);
        goto B26;

    B25:

    B26:
        if (x0 == 0) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (w8 == 0) goto B8;
        if (x22 == 0) goto B38;
        UnresolvedCall();
        goto B10;

    B30:
        if (ArmCondition.LT) goto B35;

    B32:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B38;
        _ = MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.IsConnectedFirst;
        if (w0 != 0) goto B36;
        // cmp w20, w8
        if (ArmCondition.LT) goto B32;

    B35:
        return Result();

    B36:
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindConnectedNotes(/* … */);
        UnresolvedCall();

    B37:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);

    B38:
        UnresolvedCall();
    }

    private static List<MusicScoreNoteBase> FindSelectedNoteList(List<MusicScoreNoteBase> selectedNoteList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B16;
        // cmp w8, #1
        if (x20 == 0) goto B10;
        if (ArmCondition.LT) goto B15;
        goto B7;

    B6:
        // cmp w21, w8
        if (ArmCondition.GE) goto B15;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B16;
        _ = MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.IsSingle;
        if (w0 == 0) goto B6;
        UnresolvedCall();
        goto B6;

    B10:
        if (ArmCondition.LT) goto B15;

    B12:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B16;
        _ = MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.IsSingle;
        if ((w0 & (1UL << 0)) != 0) goto B16;
        // cmp w21, w8
        if (ArmCondition.LT) goto B12;

    B15:
        return Result();

    B16:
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

    private void FlipSelectedNotesHorizontally(FlipSelectedNotesHorizontallyEvent obj)
    {
        // Generated implementations: 1, 2072 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B82;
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

    B82:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.<>c__DisplayClass143_0>(/* … */);
        if (x21 == 0) goto B51;
        UnresolvedCall();
        if (x8 == 0) goto B51;
        if (x0 == 0) goto B51;
        _ = MusicScoreMaker.Ingame.Models.MusicScoreMakerData.SelectedNoteTargetIdSet;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B51;
        if (x8 == 0) goto B51;
        if (x0 == 0) goto B51;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x22 == 0) goto B29;
        if (x20 == 0) goto B27;

    B11:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if ((w9 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B15:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B64;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        UnresolvedCall();
        goto B11;

    B20:
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B64;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B56;

    B27:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B20;
        goto B30;

    B29:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B58;

    B30:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B57;
        if (x20 == 0) goto B51;
        if (w8 == 0) goto B41;
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.FindSelectedNoteList(/* … */);
        UnresolvedCall();
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.FindSelectedLongNoteList(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B50;

    B37:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B51;
        // cmp x8, x22
        // cmp w21, w8
        if (ArmCondition.LT) goto B37;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B51;

    B40:
        // cmp x22, x8
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PushUndoableActionAndDoAction(/* … */);
        goto B49;

    B41:
        if (x8 == 0) goto B52;
        if ((w8 & (1UL << 0)) == 0) goto B53;

    B43:
        if (w8 == 0) goto B54;

    B44:
        if ((w8 & (1UL << 0)) != 0) goto B46;

    B45:
        UnresolvedCall();

    B46:
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        CP.LogUtility.LogError(/* … */);

    B49:
        return;

    B50:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B40;

    B51:
        UnresolvedCall();

    B52:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B43;

    B53:
        UnresolvedCall();
        if (w8 != 0) goto B44;

    B54:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B45;
        goto B46;

    B56:
        UnresolvedCall();
        goto B66;

    B57:
        UnresolvedCall();

    B58:
        if ((w9 & (1UL << 0)) != 0) goto B60;
        UnresolvedCall();
        goto B61;

    B60:

    B61:
        if ((w9 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();

    B63:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B65;

    B64:
        UnresolvedCall();
        goto B66;

    B65:
        UnresolvedCall();

    B66:
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;

    B77:
        // cmp w1, #1
        if (ArmCondition.NE) goto B80;
        UnresolvedCall();
        UnresolvedCall();
        goto B30;

    B80:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void FlipSelectedNotesVertically(FlipSelectedNotesVerticallyEvent obj)
    {
        // Generated implementations: 1, 3740 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B103;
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

    B103:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.<>c__DisplayClass146_0>(/* … */);
        if (x20 == 0) goto B64;
        UnresolvedCall();
        if (x8 == 0) goto B64;
        if (x0 == 0) goto B64;
        _ = MusicScoreMaker.Ingame.Models.MusicScoreMakerData.SelectedNoteTargetIdSet;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B64;
        if (x8 == 0) goto B64;
        if (x0 == 0) goto B64;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x22 == 0) goto B29;
        if (x19 == 0) goto B27;

    B11:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if ((w9 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B15:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B78;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        UnresolvedCall();
        goto B11;

    B20:
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B78;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B70;

    B27:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B20;
        goto B30;

    B29:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B72;

    B30:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B71;
        if (x19 == 0) goto B64;
        if (w8 == 0) goto B54;
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.FindSelectedNoteList(/* … */);
        UnresolvedCall();
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.FindSelectedLongNoteList(/* … */);
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B36:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B47;
        if ((w9 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B41;
        goto B42;

    B40:
        if ((w9 & (1UL << 0)) != 0) goto B42;

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B69;
        // cmp x8, x9
        if (ArmCondition.GE) goto B45;

    B45:
        // cmp x8, x9
        if (ArmCondition.LE) goto B36;
        goto B36;

    B47:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B48:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B63;

    B50:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B64;
        // cmp x8, x22
        // cmp w20, w8
        if (ArmCondition.LT) goto B50;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B64;

    B53:
        // cmp x22, x8
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PushUndoableActionAndDoAction(/* … */);
        goto B62;

    B54:
        if (x8 == 0) goto B65;
        if ((w8 & (1UL << 0)) == 0) goto B66;

    B56:
        if (w8 == 0) goto B67;

    B57:
        if ((w8 & (1UL << 0)) != 0) goto B59;

    B58:
        UnresolvedCall();

    B59:
        if (w8 != 0) goto B61;
        UnresolvedCall();

    B61:
        CP.LogUtility.LogError(/* … */);

    B62:
        return;

    B63:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B53;

    B64:
        UnresolvedCall();

    B65:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B56;

    B66:
        UnresolvedCall();
        if (w8 != 0) goto B57;

    B67:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B58;
        goto B59;

    B69:
        UnresolvedCall();
        goto B80;

    B70:
        UnresolvedCall();
        goto B80;

    B71:
        UnresolvedCall();

    B72:
        if ((w9 & (1UL << 0)) != 0) goto B74;
        UnresolvedCall();
        goto B75;

    B74:

    B75:
        if ((w9 & (1UL << 0)) != 0) goto B77;
        UnresolvedCall();

    B77:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B79;

    B78:
        UnresolvedCall();
        goto B80;

    B79:
        UnresolvedCall();

    B80:
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B97;
        goto B93;
        goto B97;

    B93:
        // cmp w1, #1
        if (ArmCondition.NE) goto B96;
        UnresolvedCall();
        UnresolvedCall();
        goto B30;

    B96:
        UnresolvedCall();
        goto B101;

    B97:
        // cmp w1, #1
        if (ArmCondition.NE) goto B100;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B48;
        UnresolvedCall();

    B100:
        UnresolvedCall();

    B101:
        UnresolvedCall();
        UnresolvedCall();
    }

    private Action GenerateAddNoteListEventAction(PointerEventData pointerEventData, int noteId, NoteCategory noteCategory, NoteLineType noteLineType, bool isSkip)
    {
        // Generated implementations: 1, 212 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.<>c__DisplayClass237_0>(/* … */);
        if (x19 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = MusicScoreMaker.Ingame.Views.MusicScoreMakerView.NotesViewRectTransform;
        if (x20 == 0) goto B15;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcLocalPoint(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewStartTicks(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewEndTicks(/* … */);
        if (x21 == 0) goto B15;
        _ = UnityEngine.RectTransform.rect;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcTapPositionToTicks(/* … */);
        _ = UnityEngine.RectTransform.rect;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcTapPositionToLane(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B11;
        if (w9 == 0) goto B12;
        // cmp w0, w8
        if (ArmCondition.LE) goto B13;

    B11:
        goto B14;

    B12:
        UnresolvedCall();
        // cmp w0, w8
        if (ArmCondition.GT) goto B11;

    B13:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    private MusicScoreNoteBase[] GenerateNote(float lane, long ticks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B116;
        if (x0 == 0) goto B116;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetNewId(/* … */);
        if (x8 == 0) goto B116;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        // fcmp s8, s0
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetLaneRangeFromCenterLane(/* … */);
        if (x8 == 0) goto B116;
        // cmp w8, #4
        if (ArmCondition.LE) goto B25;
        // cmp w8, #6
        if (ArmCondition.LE) goto B46;
        // cmp w8, #7
        if (ArmCondition.EQ) goto B72;
        // cmp w8, #8
        if (ArmCondition.EQ) goto B84;
        // cmp w8, #9
        if (ArmCondition.NE) goto B119;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMaxFocusableTicks(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMaxFocusableTicks(/* … */);
        // cmp x19, x0
        // cmp x9, x23
        // cmp x25, x8
        if (ArmCondition.LT) goto B16;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMaxFocusableTicks(/* … */);
        if ((x0 & (1UL << 63)) != 0) goto B16;
        // cmp x8, x0

    B16:
        if (x8 == 0) goto B116;
        if (x0 == 0) goto B116;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetNewId(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x8 == 0) goto B116;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMaxFocusableTicks(/* … */);
        // cmp x19, x0
        // cmp x26, x25
        if (ArmCondition.LE) goto B103;
        if ((w8 & (1UL << 0)) == 0) goto B104;

    B23:
        if (x8 != 0) goto B105;
        goto B116;

    B25:
        // cmp w8, #2
        if (ArmCondition.GT) goto B40;
        if (w8 == 0) goto B60;
        // cmp w8, #1
        if (ArmCondition.NE) goto B119;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMaxFocusableTicks(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMaxFocusableTicks(/* … */);
        // cmp x19, x0
        // cmp x9, x23
        // cmp x25, x8
        if (ArmCondition.LT) goto B31;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMaxFocusableTicks(/* … */);
        if ((x0 & (1UL << 63)) != 0) goto B31;
        // cmp x8, x0

    B31:
        if (x8 == 0) goto B116;
        if (x0 == 0) goto B116;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetNewId(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        if (x8 == 0) goto B116;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMaxFocusableTicks(/* … */);
        // cmp x19, x0
        // cmp x26, x25
        if (ArmCondition.LE) goto B93;
        if ((w8 & (1UL << 0)) == 0) goto B94;

    B38:
        if (x8 != 0) goto B95;
        goto B116;

    B40:
        // cmp w8, #3
        if (ArmCondition.EQ) goto B64;
        // cmp w8, #4
        if (ArmCondition.NE) goto B119;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();

    B44:
        if (x8 == 0) goto B116;
        UnresolvedCall();
        goto B88;

    B46:
        // cmp w8, #5
        if (ArmCondition.EQ) goto B68;
        // cmp w8, #6
        if (ArmCondition.NE) goto B119;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMaxFocusableTicks(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMaxFocusableTicks(/* … */);
        // cmp x19, x0
        // cmp x9, x23
        // cmp x25, x8
        if (ArmCondition.LT) goto B51;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMaxFocusableTicks(/* … */);
        if ((x0 & (1UL << 63)) != 0) goto B51;
        // cmp x8, x0

    B51:
        if (x8 == 0) goto B116;
        if (x0 == 0) goto B116;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetNewId(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();

    B55:
        if (x8 == 0) goto B116;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMaxFocusableTicks(/* … */);
        // cmp x19, x0
        // cmp x26, x25
        if (ArmCondition.LE) goto B99;
        if ((w8 & (1UL << 0)) == 0) goto B100;

    B58:
        if (x8 != 0) goto B101;
        goto B116;

    B60:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();

    B62:
        if (x8 == 0) goto B116;
        UnresolvedCall();
        goto B88;

    B64:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B66;
        UnresolvedCall();

    B66:
        if (x8 == 0) goto B116;
        UnresolvedCall();
        goto B88;

    B68:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B70;
        UnresolvedCall();

    B70:
        if (x8 == 0) goto B116;
        UnresolvedCall();
        goto B88;

    B72:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMaxFocusableTicks(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMaxFocusableTicks(/* … */);
        // cmp x19, x0
        // cmp x9, x23
        // cmp x25, x8
        if (ArmCondition.LT) goto B75;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMaxFocusableTicks(/* … */);
        if ((x0 & (1UL << 63)) != 0) goto B75;
        // cmp x8, x0

    B75:
        if (x8 == 0) goto B116;
        if (x0 == 0) goto B116;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetNewId(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B79;
        UnresolvedCall();

    B79:
        if (x8 == 0) goto B116;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMaxFocusableTicks(/* … */);
        // cmp x19, x0
        // cmp x26, x25
        if (ArmCondition.LE) goto B96;
        if ((w8 & (1UL << 0)) == 0) goto B97;

    B82:
        if (x8 != 0) goto B98;
        goto B116;

    B84:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B86;
        UnresolvedCall();

    B86:
        if (x8 == 0) goto B116;
        UnresolvedCall();

    B88:
        CallConstructor<MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>(/* … */);
        if (x23 == 0) goto B116;
        if (x22 == 0) goto B91;
        UnresolvedCall();
        if (x0 == 0) goto B118;

    B91:
        if (w8 == 0) goto B117;
        goto B115;

    B93:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMaxFocusableTicks(/* … */);
        // cmp x19, x0
        if ((w8 & (1UL << 0)) != 0) goto B38;

    B94:
        UnresolvedCall();
        if (x8 == 0) goto B116;

    B95:
        UnresolvedCall();
        goto B106;

    B96:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMaxFocusableTicks(/* … */);
        // cmp x19, x0
        if ((w8 & (1UL << 0)) != 0) goto B82;

    B97:
        UnresolvedCall();
        if (x8 == 0) goto B116;

    B98:
        UnresolvedCall();
        goto B102;

    B99:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMaxFocusableTicks(/* … */);
        // cmp x19, x0
        if ((w8 & (1UL << 0)) != 0) goto B58;

    B100:
        UnresolvedCall();
        if (x8 == 0) goto B116;

    B101:
        UnresolvedCall();

    B102:
        goto B107;

    B103:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMaxFocusableTicks(/* … */);
        // cmp x19, x0
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B104:
        UnresolvedCall();
        if (x8 == 0) goto B116;

    B105:
        UnresolvedCall();

    B106:

    B107:
        CallConstructor<MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B116;
        if (x24 == 0) goto B110;
        UnresolvedCall();
        if (x0 == 0) goto B118;

    B110:
        if (w8 == 0) goto B117;
        UnresolvedCall();
        if (x22 == 0) goto B113;
        UnresolvedCall();
        if (x0 == 0) goto B118;

    B113:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B117;

    B115:
        UnresolvedCall();
        return Result();

    B116:
        UnresolvedCall();

    B117:
        UnresolvedCall();

    B118:
        UnresolvedCall();
        UnresolvedCall();

    B119:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private Action GenerateSelectCategoryAndAddNoteEventAction(PointerEventData pointerEventData, MusicScoreMakerUtility.ToolType noteCategory)
    {
        // Generated implementations: 1, 196 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.<>c__DisplayClass224_0>(/* … */);
        if (x19 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = MusicScoreMaker.Ingame.Views.MusicScoreMakerView.NotesViewRectTransform;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcPressTicksAndLane(/* … */);
        if ((w1 & (1UL << 31)) != 0) goto B9;
        if (w8 == 0) goto B10;
        // cmp w8, w1
        if (ArmCondition.GE) goto B11;

    B9:
        return Result();

    B10:
        UnresolvedCall();
        // cmp w8, w1
        if (ArmCondition.LT) goto B9;

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        return Result();

    B12:
        UnresolvedCall();
    }

    private static Nullable<decimal> GetBpmFromChangeValue(object changeValue)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        // cmp x8, x1
        if (ArmCondition.EQ) goto B7;
        // cmp x8, x1
        if (ArmCondition.EQ) goto B11;

    B5:
        // cmp x9, x8
        if (ArmCondition.NE) goto B16;

    B6:
        return Result();

    B7:
        // cmp x8, x9
        if (ArmCondition.NE) goto B17;
        UnresolvedCall();
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        System.Decimal.op_Explicit(/* … */);
        goto B15;

    B11:
        // cmp x8, x9
        if (ArmCondition.NE) goto B17;
        UnresolvedCall();
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        System.Decimal.op_Explicit(/* … */);

    B15:
        System.Decimal.Round(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

    private float GetCurrentMusicScoreScale(GetCurrentMusicScoreScaleEvent arg)
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    private long GetCurrentMusicScoreStartTicks(GetCurrentMusicScoreStartTicksEvent arg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetShowTicksRange(/* … */);
        if (w8 == 0) goto B12;
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ShowFocusTicksRate;
        if (w8 == 0) goto B13;

    B6:
        UnresolvedCall();
        // fcmp d8, #0.0
        if (ArmCondition.GE) goto B9;
        // fcmp d0, d1
        if (ArmCondition.NE) goto B14;
        goto B11;

    B9:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B15;

    B11:
        // tst x8, #1
        goto B16;

    B12:
        UnresolvedCall();
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ShowFocusTicksRate;
        if (w8 != 0) goto B6;

    B13:
        UnresolvedCall();
        goto B6;

    B14:
        goto B16;

    B15:

    B16:
        if (x8 == 0) goto B18;
        // fcmp d0, d1
        return Result();

    B18:
        UnresolvedCall();
    }

    private object GetEventChangeValue(MusicScoreEventType eventType, AddMusicScoreEventDataDialog dialog)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #3
        if (ArmCondition.EQ) goto B27;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B23;
        if (w20 != 0) goto B35;
        if (x19 == 0) goto B33;
        _ = AddMusicScoreEventDataDialog.InputFieldText;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = System.Globalization.CultureInfo.InvariantCulture;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        System.Decimal.TryParse(/* … */);
        if (w0 == 0) goto B14;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        System.Decimal.op_LessThan(/* … */);
        if (w0 == 0) goto B17;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:

    B17:
        CallConstructor<System.Decimal>(/* … */);
        if (w8 == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B19:
        if (w8 == 0) goto B32;

    B20:
        System.Decimal.Min(/* … */);
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        System.Decimal.Round(/* … */);
        System.Decimal.op_Explicit(/* … */);
        goto B25;

    B23:
        if (x19 == 0) goto B33;
        _ = AddMusicScoreEventDataDialog.InputFieldText;
        System.Single.TryParse(/* … */);

    B25:
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B34;
        return Result();

    B27:
        if (x19 == 0) goto B33;
        _ = AddMusicScoreEventDataDialog.InputFieldText;
        _ = AddMusicScoreEventDataDialog.DropdownText;
        // cmp x9, x8
        if (ArmCondition.NE) goto B34;
        TailCall(System.String.Concat);

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B32:
        UnresolvedCall();
        goto B20;

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private long GetFocusTicks(GetFocusTicksEvent arg)
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    private long GetFocusTicksForTestPlay()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.SetStartMusicTimeMsEnabled;
        if (w8 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.SetStartMusicTimeMsEnabled;
        if (w8 == 0) goto B3;

    B6:
        if (x8 == 0) goto B8;
        return Result();

    B8:
        UnresolvedCall();
    }

    private static Nullable<float> GetHighSpeedFromChangeValue(object changeValue)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        // cmp x8, x1
        if (ArmCondition.EQ) goto B6;
        // cmp x8, x1
        if (ArmCondition.EQ) goto B8;

    B5:
        return Result();

    B6:
        // cmp x8, x9
        if (ArmCondition.NE) goto B11;
        UnresolvedCall();
        goto B10;

    B8:
        // cmp x8, x9
        if (ArmCondition.NE) goto B11;
        UnresolvedCall();

    B10:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        return Result();

    B11:
        UnresolvedCall();
    }

    private bool GetIsEventSettingMode(GetIsEventSettingModeEvent obj)
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    private bool GetIsNoteDataSelected(GetIsNoteDataSelectedEvent obj)
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    private static ValueTuple<int, int> GetLaneRangeFromCenterLane(int centerLane, int width = 2)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B7;
        // cmp w23, w8
        if (ArmCondition.LE) goto B8;

    B4:
        if (w9 != 0) goto B6;
        UnresolvedCall();

    B6:
        goto B9;

    B7:
        UnresolvedCall();
        // cmp w23, w8
        if (ArmCondition.GT) goto B4;

    B8:

    B9:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

    private static void GetLongGuideConvertedCategories(NoteCategory afterStartNoteCategory, out NoteCategory afterEndNoteCategory, out NoteCategory connectedNoteCategory)
    {
        // cmp w8, #8
        if (ArmCondition.HI) goto B4;
        if ((w10 & (1UL << 0)) == 0) goto B3;

    B3:
        return;

    B4:
        return;
    }

    private long GetMaxFocusableTicks()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B26;
        if (x8 == 0) goto B10;
        // cmp w9, #0
        if (ArmCondition.LE) goto B11;
        if (x20 == 0) goto B10;
        if (w8 == 0) goto B12;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.CalculateBpmAndTimeSignatureEventHash(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B8:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B14;
        goto B21;

    B10:
        return Result();

    B11:
        TailCall(Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.get_MusicScoreTicksMax);

    B12:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.CalculateBpmAndTimeSignatureEventHash(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B13:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;

    B14:
        // cmp w8, w21
        if (ArmCondition.NE) goto B21;
        if (x8 == 0) goto B26;
        // cmp w9, w10
        if (ArmCondition.NE) goto B21;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        // fcmp s0, s1
        if (ArmCondition.PL) goto B21;
        return Result();

    B21:
        if (x8 == 0) goto B26;
        // fcmp s0, #0.0
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTicksFromTime(/* … */);
        if (x8 == 0) goto B26;
        return Result();

    B26:
        UnresolvedCall();
    }

    private long GetMinTicksFromSelectedNotes()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B18;
        if (x19 == 0) goto B17;
        if (x0 == 0) goto B18;
        goto B7;

    B6:
        if (x0 == 0) goto B18;

    B7:
        // cmp w20, w8
        if (ArmCondition.GE) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.FindNote(/* … */);
        if (x0 == 0) goto B6;
        // cmp x8, x21
        goto B6;

    B10:
        if (x0 == 0) goto B18;
        goto B13;

    B12:
        if (x0 == 0) goto B18;

    B13:
        // cmp w20, w8
        if (ArmCondition.GE) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.FindNote(/* … */);
        if (x0 == 0) goto B12;
        // cmp x8, x21
        goto B12;

    B16:
        // cmp x21, x8
        return Result();

    B17:
        return Result();

    B18:
        UnresolvedCall();
    }

    private MusicScoreMakerData GetMusicScoreMakerData(GetMusicScoreMakerDataEvent dataEvent)
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    private long GetMusicScoreTicksMax(GetMusicScoreTicksMaxEvent arg)
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMaxFocusableTicks);
    }

    private static MusicScoreNoteBase.NoteBaseType GetNoteBaseTypeForSingleCategoryChange(MusicScoreNoteBase note, NoteCategory afterCategory)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        // cmn w8, #1
        if (ArmCondition.EQ) goto B8;
        // cmn w8, #1
        if (ArmCondition.NE) goto B8;
        // cmp w8, #0xa
        if (ArmCondition.HS) goto B8;
        if ((w9 & (1UL << 0)) == 0) goto B8;
        return Result();

    B8:
        if (w8 == 0) goto B11;
        // cmp w19, #0x10
        if (ArmCondition.HS) goto B12;

    B10:
        return Result();

    B11:
        UnresolvedCall();
        // cmp w19, #0x10
        if (ArmCondition.LO) goto B10;

    B12:
        return Result();
    }

    private int GetQuantizeDivision(GetQuantizeDivisionEvent arg)
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    private float GetQuantizeStrength(GetQuantizeStrengthEvent arg)
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    private long GetQuantizeTicks(GetQuantizeTicksEvent arg)
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    private static long GetQuantizeTicks()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.GetQuantizeDivisionEvent>(/* … */);
        if (x20 == 0) goto B4;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        return Result();

    B4:
        UnresolvedCall();
    }

    private QuantizeSettings.QuantizeType GetQuantizeType(GetQuantizeTypeEvent arg)
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    private MusicCategory GetSavedTestPlayMusicCategory()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.TryGetTestPlayLiveModeType(/* … */);
        if (w0 == 0) goto B15;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.TryGetTestPlayLiveModeType(/* … */);
        if (w0 == 0) goto B15;

    B6:
        if (w8 == 0) goto B9;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ConvertLiveModeTypeToMusicCategory(/* … */);
        // cmp w0, #3
        if (ArmCondition.NE) goto B10;

    B8:
        return Result();

    B9:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ConvertLiveModeTypeToMusicCategory(/* … */);
        // cmp w0, #3
        if (ArmCondition.EQ) goto B8;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        _ = MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.MusicId;
        if (x21 == 0) goto B16;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B15;
        if (x0 == 0) goto B16;
        _ = MasterMusic.Categories;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w0, #0
        return Result();

    B15:
        return Result();

    B16:
        UnresolvedCall();
    }

    private float GetScoreLengthSec()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    private Nullable<MusicScoreEventType> GetSelectedEventSettingModeType(GetSelectedEventSettingModeTypeEvent obj)
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    private bool GetSelectedIsSkip(GetSelectedIsSkipEvent obj)
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    private float GetSelectedMusicScoreBarIndex(GetSelectedMusicScoreBarIndexEvent arg)
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    private NoteCategory GetSelectedNoteCategory(GetSelectedNoteCategoryEvent obj)
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    private NoteDirection GetSelectedNoteDirection(GetSelectedNoteDirectionEvent obj)
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    private NoteLineType GetSelectedNoteLineType(GetSelectedNoteLineTypeEvent obj)
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    private NoteType GetSelectedNoteType(GetSelectedNoteTypeEvent obj)
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    private MusicScoreMakerUtility.ToolType GetSelectedToolType(GetSelectedToolTypeEvent obj)
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    private EventBase[] GetSkillFeverEventsForPreviewDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B21;
        _ = MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.MusicId;
        // cmp w0, #0
        if (ArmCondition.LE) goto B11;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (w9 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetLiveMusicScoreName(/* … */);
        Live.MusicScoreFactory.GetInfoSusText(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B11;
        UnresolvedCall();
        CallConstructor<SUS.Converter>(/* … */);
        if (x20 == 0) goto B21;
        SUS.Converter.Convert(/* … */);
        if (x0 == 0) goto B11;
        if (x0 == 0) goto B11;
        return Result();

    B11:
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B13:
        if (w8 == 0) goto B19;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        return Result();

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B21:
        UnresolvedCall();
    }

    private long GetTimelineFocusDiff(GetTimelineFocusDiffEvent arg)
    {
        if (x8 == 0) goto B4;
        // cmp x9, x10
        if (ArmCondition.NE) goto B3;
        return Result();

    B3:
        return Result();

    B4:
        UnresolvedCall();
    }

    private void HandleBackKey()
    {
        if (x0 == 0) goto B11;
        MusicScoreMaker.Ingame.Views.MusicScoreMakerView.TryExecuteBackKeyProcessOnOpenedSubWindow(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B3;
        return;

    B3:
        if (x0 == 0) goto B11;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.HasUnsavedChanges(/* … */);
        if (w0 == 0) goto B6;
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.OpenSaveConfirmationDialog);

    B6:
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B8:
        TailCall(Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.RequestTransitionToOutGame);

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B10:
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.RequestTransitionToOutGame);

    B11:
        UnresolvedCall();
    }

    private bool HasBlockingInvalidPlacementsForTestPlay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B10;
        if (x19 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B12;
        // cmp w8, #8
        // ccmp w8, #0, #4, ls
        if (ArmCondition.EQ) goto B11;
        // cmp w20, w8
        if (ArmCondition.LT) goto B7;

    B10:
        return Result();

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    private bool HasInvalidPlacements()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        // cmp w8, #0
        if (ArmCondition.LE) goto B7;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private bool HasNonSkippedInvalidPlacements()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        // cmp w8, #0
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    private bool HasNotesAfterFocusTicks(long focusTicks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B10;
        if (x20 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B12;
        // cmp x8, x19
        if (ArmCondition.GE) goto B11;
        // cmp w21, w8
        if (ArmCondition.LT) goto B7;

    B10:

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    private bool HasNotesCheck(long focusTicks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.HasNotesAfterFocusTicks(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        ScreenManager.Show1ButtonDialog<object>(/* … */);

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private void InvalidateMaxFocusableTicksCache()
    {
        return;
    }

    private bool IsAreaSelectMode(IsAreaSelectModeEvent obj)
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    private bool IsCriticalFilterEnabled(IsCriticalFilterEnabledEvent obj)
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    private bool IsEditRestricted(IsEditRestrictedEvent e)
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    private static bool IsGuideChainConversion(NoteCategory beforeCategory, NoteCategory afterCategory)
    {
        // cmp w9, #2
        // ccmp w8, #2, #0, hs
        return Result();
    }

    private bool IsMusicPlaying(IsMusicPlayingEvent evt)
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    private bool IsPressPositionOutsideNotesViewHorizontal()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        _ = MusicScoreMaker.Ingame.Views.MusicScoreMakerView.NotesViewRectTransform;
        if (x20 == 0) goto B8;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcLocalPoint(/* … */);
        if (x19 == 0) goto B8;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s8, s0
        // fcmp s8, s0
        return Result();

    B8:
        UnresolvedCall();
    }

    private bool IsRemoveMode(IsRemoveModeEvent obj)
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    private void JumpToInvalidPlacement(List<InvalidPlacementInfo> invalidPlacements, long targetTicks)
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
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.FindInvalidPlacementAtTicks(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        if (x22 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B20;
        // cmp x8, x20
        // cmp w23, w8
        if (ArmCondition.LT) goto B7;
        goto B11;

    B10:

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.SetFocusTicks(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent>(/* … */);
        if (x21 == 0) goto B20;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateTimelineSliderValueWithoutNotifyEvent>(/* … */);
        if (x21 == 0) goto B20;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        if (x19 == 0) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.ShowInvalidPlacementMessageEvent>(/* … */);
        if (x21 == 0) goto B20;
        UnresolvedCall();
        if (x20 == 0) goto B20;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    private void LoadMusicScore(LoadMusicScoreEvent e)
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
        if (x22 == 0) goto B78;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        MusicScoreMaker.Common.MusicScoreMakerRepository.LoadFromStorage(/* … */);
        if (x0 == 0) goto B11;
        if (x21 == 0) goto B11;
        if (x0 == 0) goto B39;
        UnresolvedCall();
        if (x8 == 0) goto B40;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.MigrateToCurrentVersion(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B23;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearNotesAndSpeedEvents(/* … */);
        goto B25;

    B11:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        CP.LogUtility.LogError(/* … */);
        goto B38;

    B23:
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearSpeedChangeEvents(/* … */);

    B25:
        if (x0 == 0) goto B41;
        UnresolvedCall();
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B43;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.InitializeIdCount(/* … */);
        if (x8 == 0) goto B44;
        if (x0 == 0) goto B45;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.UpdateConnectionNotes(/* … */);
        if (x0 == 0) goto B46;
        UnresolvedCall();
        if (x0 == 0) goto B47;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.UpdateSavedDataHash(/* … */);
        if (x0 == 0) goto B48;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.SetFullComboDataHash(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.RefreshMusicScoreEvent>(/* … */);
        if (x19 == 0) goto B49;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B50;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.ClearUndoRedoStack(/* … */);
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        WordingManager.Get(/* … */);
        DialogUtility.ShowCommonSubWindowDialog(/* … */);

    B38:
        return;

    B39:
        UnresolvedCall();
        goto B80;

    B40:
        UnresolvedCall();
        goto B80;

    B41:
        UnresolvedCall();
        goto B80;

    B42:
        UnresolvedCall();
        goto B80;

    B43:
        UnresolvedCall();
        goto B80;

    B44:
        UnresolvedCall();
        goto B80;

    B45:
        UnresolvedCall();
        goto B80;

    B46:
        UnresolvedCall();
        goto B80;

    B47:
        UnresolvedCall();
        goto B80;

    B48:
        UnresolvedCall();
        goto B80;

    B49:
        UnresolvedCall();
        goto B80;

    B50:
        UnresolvedCall();
        goto B80;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;

    B71:
        // cmp w1, #1
        if (ArmCondition.NE) goto B81;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B79;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B78;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B78;
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Concat(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B77;
        UnresolvedCall();

    B77:
        TailCall(CP.LogUtility.LogError);

    B78:
        UnresolvedCall();

    B79:
        UnresolvedCall();
        UnresolvedCall();

    B80:
        UnresolvedCall();

    B81:
        UnresolvedCall();
        UnresolvedCall();
    }

    private MusicScoreMakerData LoadMusicScoreMakerData(int musicId, string loadDifficulty, bool clearNotes)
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

    B2:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        Live.MusicScoreFactory.CreateDifficultyOnly(/* … */);
        if (x0 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Models.MusicScoreMakerData>(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        Live.MusicScoreFactory.CreateDifficultyOnly(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (w9 != 0) goto B11;
        goto B10;

    B8:
        goto B27;

    B9:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (w9 != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        AssetBundleNames.GetLiveMusicScoreName(/* … */);
        Live.MusicScoreFactory.GetInfoSusText(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B14:
        if (w8 == 0) goto B30;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        CP.LogUtility.LogError(/* … */);
        goto B22;

    B20:
        UnresolvedCall();
        CallConstructor<SUS.Converter>(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x21 == 0) goto B32;
        SUS.Converter.Convert(/* … */);

    B22:
        if (x20 == 0) goto B32;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.DiscardDifficultyScoreInfo(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ApplyInfoOverlay(/* … */);
        if ((w19 & (1UL << 0)) == 0) goto B25;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearSpeedChangeEvents(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearNotes(/* … */);
        goto B26;

    B25:
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.RemoveOverlappingTraceGuideSingleNotes(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearSpeedChangeEvents(/* … */);

    B26:

    B27:
        return Result();

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B32:
        UnresolvedCall();
    }

    private ValueTuple<string, DateTime>[] LoadMusicScoreNames(LoadMusicScoreNamesEvent e)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.MusicScoreMaker.Common.MusicScoreMakerRepository.GetFileInfos);

    B3:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.Common.MusicScoreMakerRepository.GetFileInfos);
    }

    private void LogBpmOperation(string operation, MusicScoreEventData eventData, int removeCount = -1)
    {
        return;
    }

    private void MoveSliderValueByQuantizeUnit(bool isAdd)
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
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetFocusTicks(/* … */);
        if (w8 == 0) goto B10;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetQuantizeTicks(/* … */);
        if (w8 == 0) goto B11;

    B6:
        // fcmp d0, d1
        // cmp w20, #0
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.SetFocusTicks(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateTimelineSliderValueWithoutNotifyEvent>(/* … */);
        if (x21 == 0) goto B12;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.UpdateMusicTimeTextEventFromFocusTicks);

    B10:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetQuantizeTicks(/* … */);
        if (w8 != 0) goto B6;

    B11:
        UnresolvedCall();
        goto B6;

    B12:
        UnresolvedCall();
    }

    private UniTask MusicReady(int musicId, int vocalId)
    {
        // Async MoveNext: 3504 bytes, 216 blocks, 66 conditional branches.
        // Async call: CP.CRI.CriCore<object>.GetCueInfos x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x10
        // Async call: CriWare.CriAtomExPlayback.get_status x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x2
        // Async call: Sekai.AssetBundleNames.GetLiveMusicName x1
        // Async call: Sekai.AssetManager.DownloadAssetBundleAsync x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x2
        // Async call: Sekai.LiveSettingData.LoadFromStorage x1
        // Async call: Sekai.MasterDataManager.GetMasterMusicAll x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object> x4
        // Async call: Sekai.MusicScoreMaker.Ingame.Events.RefreshMusicScoreEvent..ctor x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicPlayTimePreviewEvent..ctor x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent..ctor x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Events.UpdateTimelineSliderValueWithoutNotifyEvent..ctor x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.UpdateComboCountMinimum x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.PauseMusic x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.SetFocusTicks x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.UpdateMusicTimeTextEventFromFocusTicks x1
        // Async call: Sekai.SoundManager.GetPlayback x1
        // Async call: Sekai.SoundManager.LoadSoundBundle x1
        // Async call: Sekai.SoundManager.PrepareIngameBGM x1
        // Async call: System.Exception..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>.get_Value x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.Concat x1
        // Async call: System.Threading.CancellationTokenSource.get_IsCancellationRequested x2
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 4, 3596 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnBackKeyPressed(BackKeyPressedEvent e)
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.HandleBackKey);
    }

    private void OnCancelDialog(CommonMultiButtonDialog dialog)
    {
        if (x1 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    private void OnClickEventSettingTicks(OnClickEventSettingTicksEvent obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        if (x8 == 0) goto B13;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        MusicScoreMaker.Ingame.Views.MusicPlayTimeView.GetEventSettingModeSnappedTicks(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.ShowAddMusicScoreEventDataDialogEvent>(/* … */);
        if (x22 == 0) goto B13;
        if (x20 == 0) goto B13;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void OnClickMusicScoreEventData(OnClickMusicScoreEventDataEvent obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B26;
        if ((w9 & (1UL << 0)) == 0) goto B5;

    B4:
        return;

    B5:
        if (x20 == 0) goto B26;
        // cmp w9, #1
        if (ArmCondition.NE) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B26;

    B9:
        if (x8 == 0) goto B4;
        if (x21 == 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.LT) goto B4;
        goto B14;

    B13:
        // cmp w22, w8
        if (ArmCondition.GE) goto B4;

    B14:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B13;
        // cmp w9, w20
        if (ArmCondition.NE) goto B13;
        if (x9 == 0) goto B26;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x8 == 0) goto B26;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        // cmp w21, w8
        if (ArmCondition.NE) goto B4;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.EditMusicScoreEventData(/* … */);
        return;

    B23:
        // cmp w8, #0x11
        if (ArmCondition.NE) goto B25;
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.RemoveMusicScoreEventData);

    B25:
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.EditMusicScoreEventData);

    B26:
        UnresolvedCall();
    }

    private void OnDiscardAndExit(CommonMultiButtonDialog dialog)
    {
        if (x1 == 0) goto B6;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B3:
        TailCall(Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.RequestTransitionToOutGame);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B5:
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.RequestTransitionToOutGame);

    B6:
        UnresolvedCall();
    }

    private bool OnEditGuardForFullCombo(Action proceedAction)
    {
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.<>c__DisplayClass317_0>(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B15;
        if ((w9 & (1UL << 0)) == 0) goto B7;

    B6:
        return Result();

    B7:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        return Result();

    B9:
        if (x0 == 0) goto B15;
        _ = MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.IsFullComboCleared;
        if (w0 == 0) goto B6;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B15;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return Result();

    B15:
        UnresolvedCall();
    }

    private void OnEnableInvalidPlacementCheckChanged(EnableInvalidPlacementCheckChangedEvent evt)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B7;
        if (x19 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.RecalculateInvalidPlacements(/* … */);
        goto B9;

    B7:
        return;

    B8:
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearAllInvalidPlacements(/* … */);

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent>(/* … */);
        if (x20 == 0) goto B11;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B11:
        UnresolvedCall();
    }

    private void OnEventPreviewDrag(OnEventPreviewDragEvent obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x20 == 0) goto B18;
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.AddSelectedTemporaryEvent(/* … */);

    B10:
        if (x0 == 0) goto B18;
        _ = MusicScoreMaker.Ingame.Views.MusicScoreMakerView.EventsViewRectTransform;
        if (x21 == 0) goto B18;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcLocalPoint(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcLocalPoint(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CreateEventPreviewDragEvent(/* … */);
        if (x8 == 0) goto B18;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CreateSelectedOperation(/* … */);
        if (x19 == 0) goto B18;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent>(/* … */);
        if (x20 == 0) goto B18;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    private void OnEventPreviewPointerUp(OnEventPreviewPointerUpEvent obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = MusicScoreMaker.Ingame.Views.MusicScoreMakerView.EventsViewRectTransform;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        if (x21 == 0) goto B18;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcLocalPoint(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcLocalPoint(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CreateEventPreviewDragEvent(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CreateSelectedOperation(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.RegisterAndExecuteOperationAction(/* … */);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        if (x9 == 0) goto B18;
        // cmp w9, #1
        if (ArmCondition.LT) goto B14;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearSelectedTemporaryEvents(/* … */);
        if (x8 == 0) goto B18;

    B14:
        if (x0 == 0) goto B18;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent>(/* … */);
        if (x20 == 0) goto B18;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    private void OnExecuteBackKeyProcess()
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.HandleBackKey);
    }

    private void OnExpandInputDrag(OnExpandInputDragEvent obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B35;
        if ((w8 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        if (x20 == 0) goto B35;
        if (x21 == 0) goto B35;
        if (x0 == 0) goto B35;
        _ = MusicScoreMaker.Ingame.Views.MusicScoreMakerView.NotesViewRectTransform;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewStartTicks(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewEndTicks(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CreateNotePreviewDragEventWithTicks(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ClampDeltaLaneForSelectedNotes(/* … */);
        // cmp w8, #3
        if (ArmCondition.EQ) goto B17;
        // cmp w8, #2
        if (ArmCondition.NE) goto B22;
        // cmp w22, w23
        if (ArmCondition.EQ) goto B22;
        if (w22 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        // cmp w22, w23
        SoundManager.PlaySEOneShot(/* … */);

    B16:
        goto B22;

    B17:
        // cmp w22, w23
        if (ArmCondition.EQ) goto B22;
        if (w22 == 0) goto B21;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        // cmp w22, w23
        SoundManager.PlaySEOneShot(/* … */);

    B21:

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CreateSelectedOperation(/* … */);
        // cmp w8, #3
        if (ArmCondition.EQ) goto B29;
        // cmp w8, #2
        if (ArmCondition.NE) goto B33;
        if (x8 == 0) goto B35;
        if (x8 == 0) goto B35;
        goto B32;

    B29:
        if (x8 == 0) goto B35;
        if (x8 == 0) goto B35;

    B32:
        UnresolvedCall();

    B33:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.UpdateSelectedTargetOperationFromExpandOperations(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent>(/* … */);
        if (x20 == 0) goto B35;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B35:
        UnresolvedCall();
    }

    private void OnExpandInputPointerUp(OnExpandInputPointerUpEvent obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B29;
        if ((w9 & (1UL << 0)) != 0) goto B6;
        if (x20 == 0) goto B29;
        if ((w9 & (1UL << 0)) == 0) goto B7;

    B6:
        return;

    B7:
        if ((w9 & (1UL << 0)) == 0) goto B17;
        if (x21 == 0) goto B29;
        if (x0 == 0) goto B29;
        _ = MusicScoreMaker.Ingame.Views.MusicScoreMakerView.NotesViewRectTransform;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewStartTicks(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewEndTicks(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CreateNotePreviewDragEventWithTicks(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ClampDeltaLaneForSelectedNotes(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CreateSelectedOperation(/* … */);
        // cmp w8, #3
        if (ArmCondition.EQ) goto B25;
        // cmp w8, #2
        if (ArmCondition.NE) goto B28;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        UnresolvedCall();
        goto B28;

    B17:
        // cmp w9, #3
        if (ArmCondition.EQ) goto B21;
        // cmp w9, #2
        if (ArmCondition.NE) goto B24;
        if (x8 == 0) goto B29;
        goto B23;

    B21:
        if (x8 == 0) goto B29;

    B23:
        UnresolvedCall();

    B24:
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.UpdateSelectedTargetOperationFromExpandOperations);

    B25:
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        UnresolvedCall();

    B28:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.UpdateSelectedTargetOperationFromExpandOperations(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.RegisterAndExecuteOperationAction);

    B29:
        UnresolvedCall();
    }

    private void OnInvalidateMaxTicksCache(InvalidateMaxFocusableTicksCacheEvent arg)
    {
        return;
    }

    private void OnJumpToNextInvalidPlacement(JumpToNextInvalidPlacementEvent evt)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.EnableInvalidPlacementCheck;
        if (w0 != 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.EnableInvalidPlacementCheck;
        if (w0 == 0) goto B3;

    B6:
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B3;
        if (x20 == 0) goto B14;
        if (w8 == 0) goto B14;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetFocusTicks(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.TryShowNextErrorAtSameTicks(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.FindJumpTargetTicks(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.JumpToInvalidPlacement);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void OnLoadWithoutSave(CommonMultiButtonDialog dialog)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        CallIndirect(x9);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B7:
        UnresolvedCall();
    }

    private void OnMusicScorePreviewClick(OnMusicScorePreviewClickEvent obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B5;
        if ((w9 & (1UL << 0)) == 0) goto B6;

    B5:
        return;

    B6:
        if (x9 == 0) goto B15;
        if (x10 == 0) goto B15;
        // cmp w10, #0
        if (ArmCondition.GT) goto B11;
        if (x9 == 0) goto B15;
        // cmp w9, #1
        if (ArmCondition.LT) goto B12;

    B11:
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ClearSelectedList);

    B12:
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ClearSelectedList(/* … */);

    B14:
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.SelectedToolTypeAction);

    B15:
        UnresolvedCall();
    }

    private void OnMusicScorePreviewDrag(OnMusicScorePreviewDragEvent obj)
    {
        if (x1 == 0) goto B26;
        if (x1 == 0) goto B6;
        UnresolvedCall();
        if (x8 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if (x8 != 0) goto B23;
        goto B24;

    B6:
        if (x8 == 0) goto B24;
        if (x9 == 0) goto B26;
        // cmp w10, #1
        if (ArmCondition.EQ) goto B23;
        // cmp w10, #1
        if (ArmCondition.NE) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B23;
        if (w9 != 0) goto B21;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s0, s1
        // fcmp s0, s1
        // cmp w8, #0
        if (w8 == 0) goto B15;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ClearTemporaryAreaSelection(/* … */);
        goto B20;

    B15:
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearSelectedNotes(/* … */);
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearSelectedEvents(/* … */);

    B20:

    B21:
        // cmp w9, #2
        if (ArmCondition.EQ) goto B25;
        // cmp w9, #1
        if (ArmCondition.NE) goto B24;

    B23:
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.DragScroll);

    B24:
        return;

    B25:
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.SelectedTemporaryInArea);

    B26:
        UnresolvedCall();
    }

    private void OnMusicScorePreviewPointerDown(OnMusicScorePreviewPointerDownEvent obj)
    {
        if (x8 == 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ClearTemporaryAreaSelection(/* … */);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    private void OnMusicScorePreviewPointerUp(OnMusicScorePreviewPointerUpEvent obj)
    {
        if (x8 == 0) goto B44;
        // cmp w9, #1
        if (ArmCondition.NE) goto B8;
        if (x1 == 0) goto B44;
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B22;
        if (w8 == 0) goto B23;

    B6:
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.EnableSwipeScroll;
        if (w0 == 0) goto B21;
        goto B24;

    B8:
        if (x1 == 0) goto B44;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B18;
        // cmp w9, #1
        if (ArmCondition.NE) goto B18;
        // cmp w9, #1
        if (ArmCondition.NE) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B14;
        if ((w9 & (1UL << 0)) == 0) goto B38;

    B14:
        if ((w8 & (1UL << 0)) == 0) goto B30;
        if (w8 == 0) goto B31;

    B16:
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.EnableSwipeScroll;
        if (w0 == 0) goto B19;
        goto B32;

    B18:

    B19:
        UnresolvedCall();
        return;

    B20:

    B21:
        UnresolvedCall();
        return;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B23:
        UnresolvedCall();
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.EnableSwipeScroll;
        if (w0 == 0) goto B21;

    B24:
        if (x8 == 0) goto B21;
        // cmp w8, w9
        if (ArmCondition.GT) goto B21;
        // fcmp s0, s1
        if (ArmCondition.GT) goto B29;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B29;

    B29:
        goto B21;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B31:
        UnresolvedCall();
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.EnableSwipeScroll;
        if (w0 == 0) goto B19;

    B32:
        if (x8 == 0) goto B19;
        // cmp w8, w9
        if (ArmCondition.GT) goto B19;
        // fcmp s0, s1
        if (ArmCondition.GT) goto B37;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B37;

    B37:
        goto B19;

    B38:
        // cmp w9, #1
        if (ArmCondition.EQ) goto B42;
        // cmp w9, #2
        if (ArmCondition.NE) goto B19;
        // cmp w8, #1
        if (ArmCondition.NE) goto B43;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.RemoveNotesInSelectedArea(/* … */);
        goto B19;

    B42:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.TryStartScrollInertiaFromLastDrag(/* … */);
        goto B19;

    B43:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ApplyAreaSelection(/* … */);
        goto B19;

    B44:
        UnresolvedCall();
    }

    private void OnMusicSelector(OnMusicSelectorEvent obj)
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.OpenMusicSelectorDialog);
    }

    private void OnNotePreviewClick(OnNotePreviewClickEvent obj)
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

    B2:
        if (x8 == 0) goto B61;
        if ((w9 & (1UL << 0)) != 0) goto B59;
        if ((w9 & (1UL << 0)) != 0) goto B59;
        // cmp w9, #1
        if (ArmCondition.NE) goto B8;
        if (x20 == 0) goto B61;
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.RemoveNote);

    B8:
        if (x8 == 0) goto B61;
        if (x20 == 0) goto B61;
        if (x0 == 0) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B14;
        if (x8 == 0) goto B27;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.FindNotesAtScreenPosition(/* … */);
        goto B30;

    B14:
        if (x8 == 0) goto B61;
        if (x0 == 0) goto B61;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearSelectedNotes(/* … */);
        if (x8 == 0) goto B61;
        if (x0 == 0) goto B61;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearSelectedEvents(/* … */);
        if (x8 == 0) goto B61;
        if (x0 == 0) goto B61;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.AddSelectedNote(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x19 == 0) goto B61;
        UnresolvedCall();
        if (w0 == 0) goto B26;
        // cmp w2, #1
        if (ArmCondition.LT) goto B55;
        System.Array.Clear(/* … */);
        goto B55;

    B26:
        goto B55;

    B27:
        if (x8 == 0) goto B61;
        if (x0 == 0) goto B61;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.FindNote(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.FindOverlappingNotesByTicks(/* … */);

    B30:
        if (x1 == 0) goto B61;
        // cmp w8, #2
        if (ArmCondition.GE) goto B40;
        if (x8 == 0) goto B61;
        if (x0 == 0) goto B61;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.RemoveSelectedNote(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        if (x19 == 0) goto B61;
        UnresolvedCall();
        if (w0 == 0) goto B60;
        // cmp w2, #1
        if (ArmCondition.LT) goto B57;
        System.Array.Clear(/* … */);
        goto B57;

    B40:
        if (w9 != 0) goto B42;
        UnresolvedCall();

    B42:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.AreListsEqual(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B47;
        if (x0 == 0) goto B61;
        UnresolvedCall();
        if (x0 == 0) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x0 == 0) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.IndexOf(/* … */);

    B47:
        if (x0 == 0) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B61;
        if (x0 == 0) goto B61;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearSelectedNotes(/* … */);
        if (x8 == 0) goto B61;
        if (x0 == 0) goto B61;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearSelectedEvents(/* … */);
        if (x8 == 0) goto B61;
        if (x0 == 0) goto B61;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.AddSelectedNote(/* … */);

    B55:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B61;
        SoundManager.PlaySEOneShot(/* … */);

    B57:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent>(/* … */);
        if (x20 == 0) goto B61;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);

    B59:
        return;

    B60:
        goto B57;

    B61:
        UnresolvedCall();
    }

    private void OnNotePreviewDrag(OnNotePreviewDragEvent obj)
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
        if (x8 == 0) goto B48;
        if ((w9 & (1UL << 0)) != 0) goto B47;
        if ((w9 & (1UL << 0)) != 0) goto B47;
        if (x9 == 0) goto B48;
        if (x10 == 0) goto B48;
        if (w10 != 0) goto B18;
        if (x19 == 0) goto B48;
        if (x0 == 0) goto B48;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        if (x8 == 0) goto B48;
        if (x0 == 0) goto B48;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearSelectedNotes(/* … */);
        if (x8 == 0) goto B48;
        if (x0 == 0) goto B48;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearSelectedEvents(/* … */);

    B16:
        if (x8 == 0) goto B48;

    B18:
        if (x8 == 0) goto B48;
        if (x19 == 0) goto B48;
        if (x0 == 0) goto B48;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;
        if (x8 == 0) goto B48;
        if (x0 == 0) goto B48;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.AddSelectedTemporaryNote(/* … */);

    B25:
        if (x21 == 0) goto B48;
        if (x0 == 0) goto B48;
        _ = MusicScoreMaker.Ingame.Views.MusicScoreMakerView.NotesViewRectTransform;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewStartTicks(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewEndTicks(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CreateNotePreviewDragEventWithTicks(/* … */);
        // cmp w2, #1
        if (ArmCondition.NE) goto B32;
        if (x8 == 0) goto B48;

    B32:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ClampDeltaLaneForSelectedNotes(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ClampDeltaTicksForSelectedNotes(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMinTicksFromSelectedNotes(/* … */);
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateSnapQuantizedTicks(/* … */);
        // cmp x0, x8
        if (ArmCondition.NE) goto B36;
        // cmp w21, w8
        if (ArmCondition.EQ) goto B41;

    B36:
        // cmp x0, x23
        if (ArmCondition.NE) goto B38;
        if (w21 == 0) goto B40;

    B38:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        SoundManager.PlaySEOneShot(/* … */);

    B40:

    B41:
        if (x8 == 0) goto B48;
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CreateSelectedOperation(/* … */);
        if (x20 == 0) goto B48;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent>(/* … */);
        if (x20 == 0) goto B48;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);

    B47:
        return;

    B48:
        UnresolvedCall();
    }

    private void OnNotePreviewPointerUp(OnNotePreviewPointerUpEvent obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B32;
        if ((w9 & (1UL << 0)) != 0) goto B25;
        if ((w9 & (1UL << 0)) != 0) goto B25;
        if (x20 == 0) goto B32;
        if ((w9 & (1UL << 0)) != 0) goto B25;
        if ((w9 & (1UL << 0)) == 0) goto B26;
        if (x21 == 0) goto B32;
        if (x0 == 0) goto B32;
        _ = MusicScoreMaker.Ingame.Views.MusicScoreMakerView.NotesViewRectTransform;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewStartTicks(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewEndTicks(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CreateNotePreviewDragEventWithTicks(/* … */);
        // cmp w2, #1
        if (ArmCondition.NE) goto B15;
        if (x8 == 0) goto B32;

    B15:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ClampDeltaLaneForSelectedNotes(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ClampDeltaTicksForSelectedNotes(/* … */);
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CreateSelectedOperation(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.RegisterAndExecuteOperationAction(/* … */);
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B32;
        if (x9 == 0) goto B32;
        // cmp w9, #1
        if (ArmCondition.LT) goto B22;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearSelectedTemporaryNotes(/* … */);
        if (x8 == 0) goto B32;

    B22:
        if (x0 == 0) goto B32;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent>(/* … */);
        if (x21 == 0) goto B32;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);

    B25:
        return;

    B26:
        if (x0 == 0) goto B32;
        if (x9 == 0) goto B32;
        // cmp w9, #1
        if (ArmCondition.LT) goto B30;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearSelectedTemporaryNotes(/* … */);
        if (x8 == 0) goto B32;

    B30:
        if (x0 == 0) goto B32;
        TailCall(Unresolved);

    B32:
        UnresolvedCall();
    }

    private void OnPauseMusic(PauseMusicEvent evt)
    {
        if (x8 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.PauseMusic);

    B2:
        UnresolvedCall();
    }

    private void OnPlayMusic(PlayMusicEvent evt)
    {
        if (x8 == 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private void OnPreviewStartDecide(MusicScorePreviewPlayData previewPlayData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B6:
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        TailCall(CP.LogUtility.LogError);

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;
    }

    private void OnRecheckJudgmentNoteGap(RecheckJudgmentNoteGapEvent evt)
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.RecheckJudgmentNoteGapIfEditedInGapRange);
    }

    private void OnSaveAndExit(CommonMultiButtonDialog dialog)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.QuickSaveMusicScoreEvent>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B5:
        UnresolvedCall();
    }

    private void OnSaveBeforeLoad(CommonMultiButtonDialog dialog)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.QuickSaveMusicScoreEvent>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B5:
        UnresolvedCall();
    }

    private void OnSetFocusTicksForAreaSelect(SetFocusTicksEvent obj)
    {
        if (x8 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if (x8 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B5;

    B5:
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ClearTemporaryAreaSelection);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void OnShowRightSubWindow(ShowRightSubWindowEvent e)
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.StopMusicIfPlaying);
    }

    private void OnTestPlay(OnTestPlayEvent evt)
    {
        // Generated implementations: 1, 52 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B22;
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

    B22:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.<>c__DisplayClass310_0>(/* … */);
        if (x21 == 0) goto B20;
        UnresolvedCall();
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.RecalculateInvalidPlacementsForTestPlay(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.HasBlockingInvalidPlacementsForTestPlay(/* … */);
        if (w0 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent>(/* … */);
        if (x20 == 0) goto B20;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.JumpToNextInvalidPlacementEvent>(/* … */);
        if (x20 == 0) goto B20;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.Get(/* … */);
        TailCall(Sekai.DialogUtility.ShowCommonSubWindowDialog);

    B9:
        if (x20 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B20;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B20;
        _ = MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.MusicId;
        if (x19 == 0) goto B20;
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerTestPlayDialog.Setup);

    B20:
        UnresolvedCall();
    }

    private void OnToolIconClick(OnToolIconClickEvent obj)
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
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerInputUtility.IsMultipleInputActive(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;

    B3:
        return;

    B4:
        if (x20 == 0) goto B34;
        // cmp w8, #0x12
        if (ArmCondition.GT) goto B11;
        // cmp w8, #0xf
        if (ArmCondition.GT) goto B16;
        if (w8 == 0) goto B3;
        // cmp w8, #0xf
        if (ArmCondition.NE) goto B32;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UndoEvent>(/* … */);
        if (x20 == 0) goto B34;
        goto B31;

    B11:
        // cmp w8, #0x14
        if (ArmCondition.GT) goto B20;
        // cmp w8, #0x13
        if (ArmCondition.EQ) goto B24;
        // cmp w8, #0x14
        if (ArmCondition.NE) goto B32;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.OnTestPlayEvent>(/* … */);
        if (x20 == 0) goto B34;
        goto B31;

    B16:
        // cmp w8, #0x10
        if (ArmCondition.EQ) goto B27;
        // cmp w8, #0x11
        if (ArmCondition.NE) goto B32;
        if (x8 == 0) goto B34;
        return;

    B20:
        // cmp w8, #0x15
        if (ArmCondition.EQ) goto B29;
        // cmp w8, #0x16
        if (ArmCondition.NE) goto B32;
        if (x8 == 0) goto B34;
        return;

    B24:
        if (x8 == 0) goto B34;
        if ((w9 & (1UL << 0)) != 0) goto B3;
        return;

    B27:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.RedoEvent>(/* … */);
        if (x20 == 0) goto B34;
        goto B31;

    B29:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.OnMusicSelectorEvent>(/* … */);
        if (x20 == 0) goto B34;

    B31:
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B32:
        if (x9 == 0) goto B34;
        return;

    B34:
        UnresolvedCall();
    }

    private void OpenLoadScreen(OpenLoadScreenEvent e)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.HasUnsavedChanges(/* … */);
        if (w0 == 0) goto B5;
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.OpenLoadScreenSaveConfirmationDialog);

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B9:
        UnresolvedCall();
    }

    private void OpenLoadScreenSaveConfirmationDialog()
    {
        // Generated implementations: 3, 104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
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

    B11:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.<>c__DisplayClass327_0>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.ShowMultiButtonDialog<object>(/* … */);
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    private void OpenMusicScoreSaveDataManagerDialog(OpenMusicScoreSaveDataManagerDialogEvent obj)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreSaveDataManagerDialog.Setup);

    B9:
        UnresolvedCall();
    }

    private void OpenMusicSelectorDialog()
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.<>c__DisplayClass94_0>(/* … */);
        if (x21 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B10;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B10;
        _ = MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.MusicId;
        if (x8 == 0) goto B10;
        if (x20 == 0) goto B10;
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerMusicSelectorDialog.Setup);

    B10:
        UnresolvedCall();
    }

    private void OpenSaveConfirmationDialog()
    {
        // Generated implementations: 3, 108 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.<>c__DisplayClass5_0>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x21 == 0) goto B8;
        ScreenManager.ShowMultiButtonDialog<object>(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    private void OpenSaveDraftScreen(bool isExitOnSave)
    {
        // Generated implementations: 3, 120 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        _ = UnityEngine.Application.internetReachability;
        if (w0 == 0) goto B10;

    B3:
        if (x8 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.SaveDraft.ScreenLayerMusicScoreMakerSaveDraft.BootArg>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B8:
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
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        _ = UnityEngine.Application.internetReachability;
        if (w0 != 0) goto B3;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private void OpenToolOptionDialog(OpenToolOptionDialogEvent e)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.StopMusicIfPlaying(/* … */);
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.StopMusicIfPlaying(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.OptionDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private void PasteFromClipboardCache(PasteFromClipboardCacheEvent evt)
    {
        // Generated implementations: 2, 2424 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B198;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B198:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.<>c__DisplayClass244_0>(/* … */);
        if (x27 == 0) goto B125;
        UnresolvedCall();
        if (x8 == 0) goto B125;
        if ((w8 & (1UL << 0)) != 0) goto B184;
        _ = MusicScoreMaker.Ingame.Utilities.ClipboardCacheManager.Instance;
        if (x23 == 0) goto B125;
        if (x0 == 0) goto B125;
        MusicScoreMaker.Ingame.Utilities.ClipboardCacheManager.GetCache(/* … */);
        if (x0 == 0) goto B17;
        if (x8 == 0) goto B125;
        UnresolvedCall();
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.FindMinTick(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.FindMaxTick(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMaxFocusableTicks(/* … */);
        // cmp x8, x22
        if (ArmCondition.GE) goto B13;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMaxFocusableTicks(/* … */);
        // cmp x21, x0

    B13:
        if (x22 == 0) goto B125;
        UnresolvedCall();
        if (w0 == 0) goto B25;
        // cmp w2, #1
        if (ArmCondition.LT) goto B26;
        System.Array.Clear(/* … */);
        goto B26;

    B17:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B185;
        if ((w8 & (1UL << 0)) == 0) goto B186;

    B19:
        if (w8 == 0) goto B187;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        TailCall(CP.LogUtility.LogError);

    B25:

    B26:
        if (x24 == 0) goto B125;
        // cmp w8, #1
        if (ArmCondition.LT) goto B34;

    B29:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B125;
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.Clone(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B125;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMaxFocusableTicks(/* … */);
        if (x25 == 0) goto B125;
        // cmp x8, x0
        if (x0 == 0) goto B125;
        UnresolvedCall();
        // cmp w20, w8
        if (ArmCondition.LT) goto B29;

    B34:
        if (x0 == 0) goto B125;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B125;

    B37:
        // cmp w20, w8
        if (ArmCondition.GE) goto B45;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B125;
        if (x0 == 0) goto B125;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetNewId(/* … */);
        if (x0 == 0) goto B125;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B125;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B125;
        if (x0 != 0) goto B37;
        goto B125;

    B45:
        // cmp w8, #1
        if (ArmCondition.NE) goto B64;
        goto B50;

    B47:

    B48:

    B49:
        if (x0 == 0) goto B125;

    B50:
        // cmp w23, w8
        if (ArmCondition.GE) goto B64;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B56;
        if ((w8 & (1UL << 0)) == 0) goto B57;

    B53:
        if (w8 == 0) goto B58;

    B54:
        if (x26 != 0) goto B59;
        goto B125;

    B56:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B53;

    B57:
        UnresolvedCall();
        if (w8 != 0) goto B54;

    B58:
        UnresolvedCall();
        if (x26 == 0) goto B125;

    B59:
        if (x0 == 0) goto B125;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B125;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B47;
        // cmp w9, #2
        if (ArmCondition.NE) goto B49;
        goto B48;

    B64:
        goto B68;

    B65:

    B66:

    B67:
        if (x0 == 0) goto B125;

    B68:
        // cmp w23, w8
        if (ArmCondition.GE) goto B82;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B125;
        // cmn w8, #1
        if (ArmCondition.EQ) goto B77;
        if (x0 == 0) goto B125;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B75;
        if (x0 == 0) goto B125;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B76;

    B75:

    B76:

    B77:
        // cmn w8, #1
        if (ArmCondition.EQ) goto B67;
        if (x0 == 0) goto B125;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B65;
        if (x0 == 0) goto B125;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B66;

    B82:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B125;
        if (x24 == 0) goto B108;
        goto B86;

    B85:
        if (x0 == 0) goto B125;

    B86:
        // cmp w25, w8
        if (ArmCondition.GE) goto B109;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x27 == 0) goto B125;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B85;
        _ = MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.IsConnectedFirst;
        if (w0 == 0) goto B85;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B125;
        if (x28 == 0) goto B98;

    B93:
        // cmp w20, w8
        if (ArmCondition.GE) goto B99;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B125;
        if (x0 == 0) goto B125;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 != 0) goto B93;
        goto B125;

    B98:
        // cmp w8, #1
        if (ArmCondition.GE) goto B193;

    B99:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindConnectedNotes(/* … */);
        if (x20 == 0) goto B125;
        // cmp w8, #1
        if (x26 == 0) goto B191;
        if (ArmCondition.LT) goto B105;

    B103:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B125;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w27, w8
        if (ArmCondition.LT) goto B103;

    B105:
        // cmp w8, #1
        if (ArmCondition.LE) goto B85;
        if (x0 == 0) goto B125;
        UnresolvedCall();
        goto B85;

    B108:
        // cmp w8, #1
        if (ArmCondition.GE) goto B196;

    B109:
        if (x0 == 0) goto B125;
        // cmp w8, #1
        if (ArmCondition.LT) goto B126;
        goto B113;

    B112:
        // cmp w24, w8
        if (ArmCondition.GE) goto B126;

    B113:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B115;
        UnresolvedCall();

    B115:
        UnresolvedCall();
        if (x25 == 0) goto B125;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        // cmp w8, #2
        if (ArmCondition.LT) goto B112;
        goto B120;

    B118:
        // cmp x8, x0

    B119:
        // cmp w20, w8
        if (ArmCondition.GE) goto B112;

    B120:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B125;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B125;
        // cmp x21, x8
        if (ArmCondition.GT) goto B119;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B125;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMaxFocusableTicks(/* … */);
        if (x21 != 0) goto B118;

    B125:
        UnresolvedCall();

    B126:
        if (x20 == 0) goto B125;
        UnresolvedCall();
        if (w0 == 0) goto B130;
        // cmp w2, #1
        if (ArmCondition.LT) goto B131;
        System.Array.Clear(/* … */);
        goto B131;

    B130:

    B131:
        if (x27 == 0) goto B125;
        // cmp w8, #1
        if (ArmCondition.LT) goto B140;

    B134:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B125;
        MusicScoreMaker.Ingame.Models.MusicScoreEventData.Clone(/* … */);
        if (x0 == 0) goto B125;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetNewId(/* … */);
        if (x23 == 0) goto B125;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B125;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMaxFocusableTicks(/* … */);
        // cmp x25, x0
        if (x0 == 0) goto B125;
        UnresolvedCall();
        // cmp w20, w8
        if (ArmCondition.LT) goto B134;

    B140:
        if (x8 == 0) goto B125;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B125;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B125;

    B144:
        // cmp x23, x8
        if (ArmCondition.GE) goto B155;
        if (x0 == 0) goto B125;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x27 == 0) goto B125;
        if (x20 == 0) goto B149;
        UnresolvedCall();
        if (x0 == 0) goto B190;

    B149:
        // cmp x23, x8
        if (ArmCondition.HS) goto B189;
        UnresolvedCall();
        if (x20 == 0) goto B125;
        if (x8 == 0) goto B125;
        // cmp x23, x9
        if (ArmCondition.HS) goto B189;
        if (x8 != 0) goto B144;
        goto B125;

    B155:
        if (x8 == 0) goto B125;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B125;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B125;

    B159:
        // cmp x23, x8
        if (ArmCondition.GE) goto B170;
        if (x0 == 0) goto B125;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x26 == 0) goto B125;
        if (x20 == 0) goto B164;
        UnresolvedCall();
        if (x0 == 0) goto B190;

    B164:
        // cmp x23, x8
        if (ArmCondition.HS) goto B189;
        UnresolvedCall();
        if (x20 == 0) goto B125;
        if (x8 == 0) goto B125;
        // cmp x23, x9
        if (ArmCondition.HS) goto B189;
        if (x8 != 0) goto B159;
        goto B125;

    B170:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x9 == 0) goto B125;
        // cmp w8, #1
        if (ArmCondition.LT) goto B177;

    B173:
        if (x10 == 0) goto B125;
        // cmp x10, x20
        if (ArmCondition.NE) goto B173;
        if (x9 != 0) goto B178;
        goto B125;

    B177:
        if (x9 == 0) goto B125;

    B178:
        // cmp w8, #1
        if (ArmCondition.LT) goto B182;

    B180:
        if (x10 == 0) goto B125;
        // cmp x10, x20
        if (ArmCondition.NE) goto B180;

    B182:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B125;
        // cmp x20, x8
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PushUndoableActionAndDoAction(/* … */);

    B184:
        return;

    B185:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B186:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B187:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B189:
        UnresolvedCall();

    B190:
        UnresolvedCall();
        UnresolvedCall();

    B191:
        if (ArmCondition.LT) goto B125;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();

    B193:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B125;
        if (x0 == 0) goto B125;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();

    B196:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
    }

    private void PauseMusic()
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.StopLongNoteSe(/* … */);
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.HideMusicPlayTimePreviewEvent>(/* … */);
        if (x21 == 0) goto B10;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        if (x8 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        _ = SoundManager.IsAudioSyncedUnityTimerEnabled;
        if (w0 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        TailCall(Sekai.SoundManager.StopIngame);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private UniTask PlayMusic()
    {
        // Async MoveNext: 2164 bytes, 142 blocks, 47 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: CriWare.CriAtomExPlayback.get_status x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x2
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object> x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Events.PauseMusicEvent..ctor x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.PauseMusic x2
        // Async call: Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.UpdatePlayingMusicCurrentMusicScoreStartTicks x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.WaitForValidPlaybackTime x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ConvertMusicScoreInfo x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTimeFromTicks x1
        // Async call: Sekai.SoundManager.GetPlayback x1
        // Async call: Sekai.SoundManager.PrepareIngameBGM x1
        // Async call: Sekai.SoundManager.ResumePreparedPlaybackIngame x1
        // Async call: System.Threading.CancellationTokenSource.get_IsCancellationRequested x3
        // Generated implementations: 2, 2176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void PlayNotePlacementFailSe()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B4:
        UnresolvedCall();
    }

    private void PlaySe(NoteCategory category, NoteType type, bool isLongFirst, bool isLongEnd, Nullable<NoteType> longEndStopType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsNoteCategoryWithoutSe(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B25;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsNoteCategoryWithoutSe(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;

    B6:
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        SoundManager.PlayIngameSEOneShot(/* … */);

    B10:
        if (w23 == 0) goto B16;
        // cmp w20, #1
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        SoundManager.PlayIngameSE(/* … */);
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B16:
        if (w22 == 0) goto B25;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();

    B24:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.StopLongNoteSe(/* … */);

    B25:
        return;

    B26:
        if ((w9 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B28:
        UnresolvedCall();
    }

    private UniTask PlayTestLive(MusicScoreMakerTestPlayDialog dialog, bool isFromFullComboCheck = false)
    {
        // Async MoveNext: 2988 bytes, 194 blocks, 68 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.LiveTransitioner.SafeForceFinish x1
        // Async call: Sekai.MasterDataManager.GetMasterMusicAll x1
        // Async call: Sekai.MasterMusicAllModel..ctor x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.SaveUndoRedoStack x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.get_MusicId x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ExecuteAutoSaveMusicScore x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetFocusTicksForTestPlay x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetSavedTestPlayMusicCategory x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.HasNotesCheck x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.SetFreeLiveBootData x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.SetScreenLayerMusicScoreMakerBootArg x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.get_AutoPlayEnabled x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.get_SetStartMusicTimeMsEnabled x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.set_SetStartMusicTimeMsEnabled x3
        // Async call: Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerTestPlayDialog.GetSelectedMusicCategory x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerView.DeactivatePreviewForTransition x1
        // Async call: Sekai.MusicUtility.GetCurrentVocalId x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x2
        // Async call: Sekai.ScreenManager.PushUIScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x3
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.Format x1
        // Async call: System.String.ToLower x1
        // Async call: System.String.op_Equality x1
        // Async call: UnityEngine.Object.op_Inequality x2
        // Generated implementations: 4, 3064 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void PlayToolTypeToNoteSe()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B4:
        UnresolvedCall();
    }

    private void PublishEditedTicksAndRecheck(long ticks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTicks(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.RecheckJudgmentNoteGapEvent>(/* … */);
        if (x20 == 0) goto B7;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private void PublishZoomScaleChanged()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.ZoomTimelineScaleChangedEvent>(/* … */);
        if (x8 == 0) goto B6;
        if (x21 == 0) goto B6;
        if (x20 == 0) goto B6;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B6:
        UnresolvedCall();
    }

    private void QuickSaveMusicScore(QuickSaveMusicScoreEvent e)
    {
        if (x8 == 0) goto B9;
        // cmp w9, #1
        if (ArmCondition.LT) goto B7;
        if (x8 == 0) goto B7;
        if (x1 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B7:
        if (x1 == 0) goto B9;
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.OpenSaveDraftScreen);

    B9:
        UnresolvedCall();
    }

    private void RecalculateInvalidPlacementsForTestPlay()
    {
        if (x8 == 0) goto B5;
        if (x19 == 0) goto B4;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.RecalculateInvalidPlacements(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.RecalculateNoteDensityPlacements(/* … */);
        if (x8 == 0) goto B5;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.RecalculateComboCountValidation(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.RecalculateInvalidTimeSignaturePlacements(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.RecalculateLongNoteMeshOverflowPlacements(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.RecalculateGuideMeshOverflowPlacements(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData.RecalculateTapNotesMinimumValidation);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    private void RecheckJudgmentNoteGapIfEditedInGapRange()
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
        if (x8 == 0) goto B86;
        if (x20 == 0) goto B83;
        if (w8 == 0) goto B7;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetRecentlyEditedTicksSnapshot(/* … */);
        if (x0 != 0) goto B8;
        goto B83;

    B7:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetRecentlyEditedTicksSnapshot(/* … */);
        if (x0 == 0) goto B83;

    B8:
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B83;
        if (x0 == 0) goto B83;
        goto B14;

    B11:
        // cmp w8, #3
        if (ArmCondition.NE) goto B23;

    B12:

    B13:
        if (x0 == 0) goto B86;

    B14:
        // cmp w22, w8
        if (ArmCondition.GE) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B86;
        // cmp w8, #3
        if (ArmCondition.GT) goto B19;
        // cmp w9, #2
        if (ArmCondition.HS) goto B11;
        goto B13;

    B19:
        // cmp w8, #4
        if (ArmCondition.EQ) goto B12;
        // cmp w8, #6
        if (ArmCondition.EQ) goto B24;
        // cmp w8, #7
        if (ArmCondition.NE) goto B23;
        goto B13;

    B23:
        // cmp w8, #8
        goto B13;

    B24:
        goto B13;

    B25:
        if ((w28 & (1UL << 0)) == 0) goto B31;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B33;

    B31:
        goto B69;

    B32:

    B33:
        CallIndirect(x8);
        if (x0 == 0) goto B89;
        goto B36;

    B35:
        if (x21 == 0) goto B89;

    B36:
        if (x9 == 0) goto B40;

    B38:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B38;

    B40:
        UnresolvedCall();
        goto B42;

    B41:

    B42:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B84;
        if (x21 == 0) goto B90;
        if (x9 == 0) goto B48;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B49;
        if (ArmCondition.NE) goto B46;

    B48:
        UnresolvedCall();
        goto B50;

    B49:

    B50:
        CallIndirect(x8);
        if (x0 == 0) goto B87;
        goto B53;

    B52:
        if (x0 == 0) goto B87;

    B53:
        // cmp w22, w8
        if (ArmCondition.GE) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B88;
        // cmp w9, #2
        if (ArmCondition.HS) goto B52;
        // cmp x21, x9
        if (ArmCondition.LT) goto B52;
        // cmp x21, x8
        if (ArmCondition.GT) goto B52;
        if (x22 == 0) goto B66;

    B59:
        if (x9 == 0) goto B63;

    B61:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B64;
        if (ArmCondition.NE) goto B61;

    B63:
        UnresolvedCall();
        goto B65;

    B64:

    B65:
        CallIndirect(x8);

    B66:
        if (x21 != 0) goto B92;
        // cmp w28, #5
        if (ArmCondition.EQ) goto B69;
        if (w28 != 0) goto B83;

    B69:
        if ((w8 & (1UL << 0)) == 0) goto B83;
        if (x8 == 0) goto B86;
        if (w27 != 0) goto B76;
        if ((w26 & (1UL << 0)) != 0) goto B77;

    B73:
        if ((w25 & (1UL << 0)) != 0) goto B78;

    B74:
        if ((w24 & (1UL << 0)) != 0) goto B79;
        goto B81;

    B76:
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.RecalculateJudgmentNoteGapPlacements(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.RecalculateNoteDensityPlacements(/* … */);
        if ((w26 & (1UL << 0)) == 0) goto B73;

    B77:
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.RecalculateLongNoteMeshOverflowPlacements(/* … */);
        if ((w25 & (1UL << 0)) == 0) goto B74;

    B78:
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.RecalculateGuideMeshOverflowPlacements(/* … */);
        if ((w24 & (1UL << 0)) == 0) goto B81;

    B79:
        if (x8 == 0) goto B86;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.RecalculateComboCountValidation(/* … */);

    B81:
        if ((w23 & (1UL << 0)) == 0) goto B83;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.RecalculateTapNotesMinimumValidation(/* … */);

    B83:
        return;

    B84:
        if (x22 != 0) goto B59;
        goto B66;

    B86:
        UnresolvedCall();

    B87:
        UnresolvedCall();
        goto B91;

    B88:
        UnresolvedCall();
        goto B91;

    B89:
        UnresolvedCall();
        goto B91;

    B90:
        UnresolvedCall();

    B91:

    B92:
        UnresolvedCall();
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;

    B98:
        // cmp w1, #1
        if (ArmCondition.NE) goto B102;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B59;
        goto B66;

    B102:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void Redo(RedoEvent evt)
    {
        // Generated implementations: 1, 84 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (x22 == 0) goto B12;
        if (w8 == 0) goto B7;
        if (x19 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x19 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B11:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Redo(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void RegisterAndExecuteOperationAction(SelectedTargetOperation operation)
    {
        // Generated implementations: 2, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B44;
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

    B44:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.<>c__DisplayClass171_0>(/* … */);
        if (x22 == 0) goto B34;
        UnresolvedCall();
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.CalcBeforeAfterNotesData(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B34;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.CalcBeforeAfterEventData(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        if (w0 != 0) goto B9;
        if (x0 == 0) goto B34;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        if (w0 == 0) goto B16;

    B9:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PushUndoableActionAndDoAction(/* … */);
        // cmp w8, #2
        if (ArmCondition.NE) goto B33;
        if (x0 == 0) goto B34;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        if ((w9 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B16:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ShouldCleanupAndCleanupSelectionState(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent>(/* … */);
        if (x20 == 0) goto B34;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B18:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B29;
        goto B30;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B30;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B35;

    B32:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B33:
        return;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        goto B39;
        goto B39;
        goto B39;
        goto B39;

    B39:
        // cmp w1, #1
        if (ArmCondition.NE) goto B42;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B33;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void RemoveMusicScoreEventData(RemoveMusicScoreEventDataEvent obj)
    {
        if (x1 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.RemoveMusicScoreEventData);

    B2:
        UnresolvedCall();
    }

    private void RemoveMusicScoreEventData(int id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B48;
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

    B48:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.<>c__DisplayClass57_0>(/* … */);
        if (x8 == 0) goto B47;
        if (x21 == 0) goto B47;
        UnresolvedCall();
        if (x8 == 0) goto B47;
        if (x23 == 0) goto B10;
        if (w8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B8:
        // cmp w8, #1
        if (ArmCondition.GE) goto B20;
        goto B29;

    B10:
        if (x8 == 0) goto B39;
        if ((w8 & (1UL << 0)) == 0) goto B40;

    B12:
        if (w8 == 0) goto B41;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        TailCall(CP.LogUtility.LogError);

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B19:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B29;

    B20:
        goto B22;

    B21:
        // cmp w24, w8
        if (ArmCondition.GE) goto B29;

    B22:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x1 == 0) goto B21;
        // cmp w8, w20
        if (ArmCondition.NE) goto B21;
        UnresolvedCall();
        if (x1 == 0) goto B30;

    B25:
        // cmp w8, #3
        // ccmp w8, #0, #4, ne
        if (ArmCondition.NE) goto B27;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.TryRemoveBpmEventWithNotesBeyondRangeConfirmation(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B38;

    B27:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B47;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PushUndoableActionAndDoAction(/* … */);
        goto B38;

    B29:
        UnresolvedCall();
        if (x1 != 0) goto B25;

    B30:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B43;
        if ((w8 & (1UL << 0)) == 0) goto B44;

    B32:
        if (w8 == 0) goto B45;

    B33:
        if ((w8 & (1UL << 0)) != 0) goto B35;

    B34:
        UnresolvedCall();

    B35:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        CP.LogUtility.LogError(/* … */);

    B38:
        return;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B40:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B43:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B44:
        UnresolvedCall();
        if (w8 != 0) goto B33;

    B45:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B34;
        goto B35;

    B47:
        UnresolvedCall();
    }

    private void RemoveNote(OnNotePreviewClickEvent obj)
    {
        if (x1 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.RemoveNote);

    B2:
        UnresolvedCall();
    }

    private void RemoveNote(RemoveNoteEvent obj)
    {
        if (x1 == 0) goto B4;
        // cmp w1, #1
        if (ArmCondition.LT) goto B3;
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.RemoveNote);

    B3:
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.RemoveSelectedAndTemporaryNotesAndEventList);

    B4:
        UnresolvedCall();
    }

    private void RemoveNote(int noteId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B47;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B47:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.<>c__DisplayClass122_0>(/* … */);
        if (x20 == 0) goto B45;
        UnresolvedCall();
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.FindRemoveNoteList(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B9;
        if (w8 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B45;
        SoundManager.PlaySEOneShot(/* … */);
        if (w8 == 0) goto B20;
        if (x22 != 0) goto B24;
        goto B21;

    B9:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B11:
        if (w8 == 0) goto B19;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.LogUtility.LogError(/* … */);
        goto B44;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B19:
        UnresolvedCall();
        goto B12;

    B20:
        UnresolvedCall();
        if (x22 != 0) goto B24;

    B21:
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B24:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B27;
        if (x23 != 0) goto B31;
        goto B28;

    B27:
        UnresolvedCall();
        if (x23 != 0) goto B31;

    B28:
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B31:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B45;
        if (x8 == 0) goto B45;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x0 == 0) goto B45;
        goto B36;

    B35:
        if (x0 == 0) goto B45;

    B36:
        // cmp w20, w8
        if (ArmCondition.GE) goto B42;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B45;
        // cmp x8, x24
        if (ArmCondition.GE) goto B35;
        if (x0 == 0) goto B45;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B45;
        goto B35;

    B42:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B45;
        // cmp x24, x8
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PushUndoableActionAndDoAction(/* … */);

    B44:
        return;

    B45:
        UnresolvedCall();
    }

    private void RemoveNoteList(List<MusicScoreNoteBase> removeNoteList)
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

    B2:
        if (x8 == 0) goto B70;
        if (x0 == 0) goto B70;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetNoteIdCacheOrRebuild(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B70;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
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
        if (x23 == 0) goto B58;
        _ = MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.IsSingle;
        if ((w0 & (1UL << 0)) != 0) goto B6;
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindStartNote(/* … */);
        if (x1 == 0) goto B6;
        if (x21 == 0) goto B67;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B6;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B36;
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B59;
        // cmn w1, #1
        if (ArmCondition.EQ) goto B31;
        if (x8 == 0) goto B61;
        if (x0 == 0) goto B63;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.FindNote(/* … */);
        if (x0 == 0) goto B31;

    B31:
        // cmn w1, #1
        if (ArmCondition.EQ) goto B19;
        if (x8 == 0) goto B62;
        if (x0 == 0) goto B60;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.FindNote(/* … */);
        if (x0 == 0) goto B19;
        goto B19;

    B36:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B37:
        if (x8 == 0) goto B70;
        if (x0 == 0) goto B70;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.RemoveNoteRange(/* … */);
        if (x21 == 0) goto B70;
        // cmp w8, #0
        if (ArmCondition.LE) goto B57;
        if (x8 == 0) goto B70;
        if (x0 == 0) goto B70;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetNoteIdCacheOrRebuild(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B44:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B56;
        if ((w9 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B49;
        goto B50;

    B48:
        if ((w9 & (1UL << 0)) != 0) goto B50;

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B65;
        if (x8 == 0) goto B66;
        if (x0 == 0) goto B64;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B44;
        if (x21 == 0) goto B68;
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.UpdateConnectedNotes(/* … */);
        goto B44;

    B56:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B57:
        return;

    B58:
        UnresolvedCall();
        goto B69;

    B59:
        UnresolvedCall();
        goto B69;

    B60:
        UnresolvedCall();
        goto B69;

    B61:
        UnresolvedCall();
        goto B69;

    B62:
        UnresolvedCall();
        goto B69;

    B63:
        UnresolvedCall();
        goto B69;

    B64:
        UnresolvedCall();
        goto B69;

    B65:
        UnresolvedCall();
        goto B69;

    B66:
        UnresolvedCall();
        goto B69;

    B67:
        UnresolvedCall();
        goto B69;

    B68:
        UnresolvedCall();

    B69:

    B70:
        UnresolvedCall();
        goto B91;
        goto B91;
        goto B99;
        goto B99;
        goto B99;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B91;
        goto B95;
        goto B99;
        goto B99;
        goto B95;
        goto B99;

    B91:
        // cmp w1, #1
        if (ArmCondition.NE) goto B94;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B57;
        UnresolvedCall();

    B94:
        UnresolvedCall();
        goto B103;

    B95:
        // cmp w1, #1
        if (ArmCondition.NE) goto B98;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B37;
        goto B101;

    B98:
        UnresolvedCall();
        goto B103;

    B99:
        // cmp w1, #1
        if (ArmCondition.NE) goto B102;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B18;

    B101:
        UnresolvedCall();

    B102:
        UnresolvedCall();

    B103:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void RemoveNotesAndEventsForBpmOperation(MusicScoreMakerData data, List<MusicScoreNoteBase> removeNoteList, List<MusicScoreEventData> removeEventList, HashSet<long> removeTicks)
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

    B2:
        if (x23 == 0) goto B46;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;
        if (x24 == 0) goto B6;
        goto B37;

    B6:
        if (x8 == 0) goto B46;
        if (x8 == 0) goto B46;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B46;
        if (x26 == 0) goto B46;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 != 0) goto B44;
        // cmp w25, w8
        if (ArmCondition.LT) goto B6;

    B12:
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B46;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.RemoveSelectedNoteRange(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.RemoveNoteList(/* … */);
        if (x20 == 0) goto B46;
        // cmp w24, #1
        if (ArmCondition.LT) goto B27;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;
        if (x23 == 0) goto B47;

    B19:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B46;
        UnresolvedCall();
        // cmp w24, w8
        if (ArmCondition.LT) goto B19;

    B21:
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B46;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.RemoveSelectedEventRange(/* … */);
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B46;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.RemoveSelectedTemporaryEventRange(/* … */);
        if (x0 == 0) goto B46;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.RemoveEventRange(/* … */);

    B27:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.EnableInvalidPlacementCheck;
        if (w0 == 0) goto B33;
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTicks(/* … */);

    B33:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.InvalidateMaxFocusableTicksCacheEvent>(/* … */);
        if (x20 == 0) goto B46;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        return;

    B35:
        UnresolvedCall();

    B36:
        // cmp w25, w8
        if (ArmCondition.GE) goto B12;

    B37:
        if (x8 == 0) goto B46;
        if (x8 == 0) goto B46;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B46;
        if (x26 == 0) goto B46;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 != 0) goto B35;
        goto B46;

    B44:

    B45:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);

    B46:
        UnresolvedCall();

    B47:
        goto B45;
    }

    private void RemoveNotesInSelectedArea(OnMusicScorePreviewPointerUpEvent onMusicScorePreviewPointerUpEvent)
    {
        if (x8 == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B3;
        return;

    B3:
        if (x0 == 0) goto B5;
        MusicScoreMaker.Ingame.Views.MusicScoreMakerView.SetActiveSelectArea(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.RemoveSelectedAndTemporaryNotesAndEventList);

    B5:
        UnresolvedCall();
    }

    private void RemoveSelectedAndTemporaryNotesAndEventList(int deleteNoteId = -1)
    {
        // Generated implementations: 2, 2912 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B144;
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

    B144:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.<>c__DisplayClass241_0>(/* … */);
        if (x20 == 0) goto B89;
        UnresolvedCall();
        if (x8 == 0) goto B89;
        if ((w9 & (1UL << 0)) != 0) goto B92;
        if (x0 == 0) goto B89;
        _ = MusicScoreMaker.Ingame.Models.MusicScoreMakerData.SelectedNoteTargetIdSet;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        // cmn w21, #1
        if (ArmCondition.EQ) goto B9;
        if (x22 == 0) goto B89;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B9:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B89;
        if (x8 == 0) goto B89;
        if (x0 == 0) goto B89;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x22 == 0) goto B24;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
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
        if (x23 == 0) goto B108;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if (x21 == 0) goto B96;
        UnresolvedCall();
        goto B14;

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B97;

    B25:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B26:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.BuildRemoveNoteListFromSelectedNotes(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B89;
        if (x0 == 0) goto B89;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetEventIdCacheOrRebuild(/* … */);
        if (x8 == 0) goto B89;
        if (x0 == 0) goto B89;
        _ = MusicScoreMaker.Ingame.Models.MusicScoreMakerData.SelectedEventTargetIdSet;
        if (x0 == 0) goto B89;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B89;
        if (x0 == 0) goto B89;
        _ = MusicScoreMaker.Ingame.Models.MusicScoreMakerData.SelectedEventTargetIdSet;
        if (x0 == 0) goto B89;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x21 == 0) goto B47;

    B36:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B45;
        if ((w9 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B41;
        goto B42;

    B40:
        if ((w9 & (1UL << 0)) != 0) goto B42;

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B36;
        if (x0 == 0) goto B95;
        UnresolvedCall();
        goto B36;

    B45:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B49;
        goto B136;

    B47:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B99;
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B136;

    B49:
        // cmp w22, #9
        if (ArmCondition.EQ) goto B51;
        if (w22 != 0) goto B92;

    B51:
        if (x8 == 0) goto B89;
        if (x8 == 0) goto B89;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B89;
        if (x8 == 0) goto B89;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B89;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B57:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B66;
        if ((w9 & (1UL << 0)) != 0) goto B61;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B62;
        goto B63;

    B61:
        if ((w9 & (1UL << 0)) != 0) goto B63;

    B62:
        UnresolvedCall();

    B63:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B93;
        if (x0 == 0) goto B94;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B57;

    B66:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B67:
        if (x8 == 0) goto B89;
        if (x8 == 0) goto B89;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B89;
        if (x8 == 0) goto B89;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x0 == 0) goto B89;
        goto B74;

    B73:
        if (x0 == 0) goto B89;

    B74:
        // cmp w20, w8
        if (ArmCondition.GE) goto B80;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B89;
        // cmp x8, x24
        if (ArmCondition.GE) goto B73;
        if (x0 == 0) goto B89;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B89;
        goto B73;

    B80:
        if (x0 == 0) goto B89;
        goto B84;

    B82:

    B83:
        if (x0 == 0) goto B89;

    B84:
        // cmp w20, w8
        if (ArmCondition.GE) goto B90;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B89;
        // cmp x8, x24
        if (ArmCondition.GE) goto B83;
        if (x0 == 0) goto B89;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 != 0) goto B82;

    B89:
        UnresolvedCall();

    B90:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B89;
        // cmp x24, x8
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PushUndoableActionAndDoAction(/* … */);

    B92:
        return;

    B93:
        UnresolvedCall();
        goto B110;

    B94:
        UnresolvedCall();
        goto B110;

    B95:
        UnresolvedCall();
        goto B110;

    B96:
        UnresolvedCall();
        goto B110;

    B97:
        if ((w9 & (1UL << 0)) != 0) goto B104;
        UnresolvedCall();
        goto B105;

    B99:
        if ((w8 & (1UL << 0)) != 0) goto B101;
        UnresolvedCall();

    B101:
        if ((w8 & (1UL << 0)) != 0) goto B103;
        UnresolvedCall();

    B103:
        UnresolvedCall();
        UnresolvedCall();
        goto B110;

    B104:

    B105:
        if ((w9 & (1UL << 0)) != 0) goto B107;
        UnresolvedCall();

    B107:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B109;

    B108:
        UnresolvedCall();
        goto B110;

    B109:
        UnresolvedCall();

    B110:
        goto B129;
        goto B134;
        goto B134;
        goto B129;
        goto B134;
        goto B129;
        goto B129;
        goto B129;
        goto B134;
        goto B134;
        goto B129;
        goto B134;
        goto B129;
        goto B129;
        goto B134;
        goto B138;
        goto B138;
        goto B138;
        goto B138;

    B129:
        // cmp w1, #1
        if (ArmCondition.NE) goto B133;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B26;
        goto B140;

    B133:
        UnresolvedCall();
        goto B142;

    B134:
        // cmp w1, #1
        if (ArmCondition.NE) goto B137;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B49;

    B136:
        UnresolvedCall();

    B137:
        UnresolvedCall();
        goto B142;

    B138:
        // cmp w1, #1
        if (ArmCondition.NE) goto B141;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B67;

    B140:
        UnresolvedCall();

    B141:
        UnresolvedCall();

    B142:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ResetCycleSelection()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        TailCall(System.Array.Clear);

    B6:

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void ResetMusicScoreToCleanState()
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
        if (x0 == 0) goto B23;
        _ = MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.MusicId;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.LoadMusicScoreMakerData(/* … */);
        if (x1 == 0) goto B10;
        if (x0 == 0) goto B23;
        UnresolvedCall();
        if (x8 == 0) goto B23;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.ClearUndoRedoStack(/* … */);
        if (x0 == 0) goto B23;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.UpdateSavedDataHash(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.RefreshMusicScoreEvent>(/* … */);
        if (x20 == 0) goto B23;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B10:
        if (x0 == 0) goto B23;
        _ = MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.MusicId;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B13:
        if (w8 == 0) goto B21;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CP.LogUtility.LogError(/* … */);
        return;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B23:
        UnresolvedCall();
    }

    private void ResetSameTicksState()
    {
        return;
    }

    private void RestoreNotesAndEventsForBpmOperation(MusicScoreMakerData data, List<MusicScoreNoteBase> removeNoteListCopy, List<MusicScoreEventData> removeEventListCopy, List<int> selectedNoteIdListCopy, List<int> selectedEventIdListCopy, List<int> selectedTemporaryEventIdListCopy, HashSet<long> removeTicks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearSelectedNotes(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.AddSelectedNoteRange(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.RestoreRemovedNoteList(/* … */);
        if (x23 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;
        if (x24 == 0) goto B25;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.AddEventRange(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearSelectedEvents(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.AddSelectedEventRange(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearSelectedTemporaryEvents(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.AddSelectedTemporaryEventRange(/* … */);

    B18:
        if (w8 == 0) goto B23;
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.EnableInvalidPlacementCheck;
        if (w0 == 0) goto B24;

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        TailCall(Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.AddEditedTicks);

    B23:
        UnresolvedCall();
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.EnableInvalidPlacementCheck;
        if (w0 != 0) goto B20;

    B24:
        return;

    B25:
        UnresolvedCall();
    }

    public void RestoreQuantizeDivision(int division)
    {
        // cmp w1, #1
        if (ArmCondition.LT) goto B3;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.SetQuantizeDivision);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    private void RestoreRemovedNoteList(List<MusicScoreNoteBase> removeNoteListCopy)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.AddNoteRange(/* … */);
        if (x20 == 0) goto B31;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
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
        if (x20 == 0) goto B25;
        // cmn w1, #1
        if (ArmCondition.EQ) goto B18;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B29;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.FindNote(/* … */);
        if (x0 == 0) goto B18;

    B18:
        // cmn w1, #1
        if (ArmCondition.EQ) goto B6;
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B26;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.FindNote(/* … */);
        if (x0 == 0) goto B6;
        goto B6;

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B24:
        return;

    B25:
        UnresolvedCall();
        goto B30;

    B26:
        UnresolvedCall();
        goto B30;

    B27:
        UnresolvedCall();
        goto B30;

    B28:
        UnresolvedCall();
        goto B30;

    B29:
        UnresolvedCall();

    B30:

    B31:
        UnresolvedCall();
        goto B39;
        goto B39;
        goto B39;
        goto B39;
        goto B39;
        goto B39;
        goto B39;
        goto B39;

    B39:
        // cmp w1, #1
        if (ArmCondition.NE) goto B42;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B24;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SaveAndPostMusicScore(SaveAndPostMusicScoreEvent e)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private UniTask SaveAndPostMusicScoreAsync()
    {
        // Async MoveNext: 3532 bytes, 255 blocks, 91 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.DialogUtility.ShowCommonSubWindowDialog x3
        // Async call: Sekai.MusicScoreMaker.Ingame.Events.JumpToNextInvalidPlacementEvent..ctor x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object> x2
        // Async call: Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent..ctor x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData.RecalculateComboCountValidation x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData.RecalculateGuideMeshOverflowPlacements x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData.RecalculateInvalidPlacements x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData.RecalculateInvalidTimeSignaturePlacements x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData.RecalculateJudgmentNoteGapPlacements x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData.RecalculateLongNoteMeshOverflowPlacements x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData.RecalculateNoteDensityPlacements x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData.RecalculateTapNotesMinimumValidation x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.IsNotesInsufficientlyChangedAsync x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.get_HasBaseScore x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.get_IsBasedOnCustomScore x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.get_IsFullComboCleared x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.CheckBaseCustomScoreChangeAsync x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetScoreLengthSec x4
        // Async call: Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.HasNonSkippedInvalidPlacements x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.ShowPreviewStartDialog x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreMakerUtility.IsPublishedMusicScoreCountLimitReached x1
        // Async call: Sekai.ScreenManager.ReleaseNetworkIndicatorScreen x1
        // Async call: Sekai.ScreenManager.Show2ButtonDialog<object> x2
        // Async call: Sekai.ScreenManager.ShowNetworkIndicatorScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x4
        // Async call: Sekai.WordingManager.Get x3
        // Async call: System.Action..ctor x2
        // Async call: System.Threading.CancellationToken.get_None x1
        // Generated implementations: 4, 3884 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SaveDraftScreenMusicScore(SaveDraftScreenMusicScoreEvent e)
    {
        if (x1 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.OpenSaveDraftScreen);

    B2:
        UnresolvedCall();
    }

    private void SaveMusicScore(SaveMusicScoreEvent e)
    {
        if (x1 == 0) goto B4;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B3;
        return;

    B3:
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.SaveMusicScore);

    B4:
        UnresolvedCall();
    }

    private void SaveMusicScore(string fileName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B51;
        if (x8 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Common.MusicScoreMakerRepository>(/* … */);
        if (x8 == 0) goto B28;
        if (x21 == 0) goto B29;
        UnresolvedCall();
        if (x8 == 0) goto B30;
        UnresolvedCall();
        if (x8 == 0) goto B31;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        MusicScoreMaker.Common.MusicScoreMakerRepository.SaveToStorage(/* … */);
        if (x20 == 0) goto B32;
        System.String.StartsWith(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        if (x0 == 0) goto B33;
        UnresolvedCall();
        if (x0 == 0) goto B34;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.UpdateSavedDataHash(/* … */);

    B15:
        return;

    B16:
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B18:
        if (w8 == 0) goto B26;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        TailCall(CP.LogUtility.LogError);

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B28:
        UnresolvedCall();
        goto B53;

    B29:
        UnresolvedCall();
        goto B53;

    B30:
        UnresolvedCall();
        goto B53;

    B31:
        UnresolvedCall();
        goto B53;

    B32:
        UnresolvedCall();
        goto B53;

    B33:
        UnresolvedCall();
        goto B53;

    B34:
        UnresolvedCall();
        goto B53;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;

    B45:
        // cmp w1, #1
        if (ArmCondition.NE) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B52;
        UnresolvedCall();
        if (x19 == 0) goto B51;
        CallIndirect(x9);
        UnresolvedCall();
        System.String.Concat(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        TailCall(CP.LogUtility.LogError);

    B51:
        UnresolvedCall();

    B52:
        UnresolvedCall();
        UnresolvedCall();

    B53:
        UnresolvedCall();

    B54:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SelectAllConnectedNotes(SelectAllConnectedNotesEvent obj)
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

    B2:
        if (x8 == 0) goto B40;
        if ((w9 & (1UL << 0)) != 0) goto B39;
        if (x8 == 0) goto B40;
        if (x20 == 0) goto B40;
        if (w8 == 0) goto B39;
        if (x21 == 0) goto B40;
        UnresolvedCall();
        if (w0 == 0) goto B11;
        // cmp w2, #1
        if (ArmCondition.LT) goto B12;
        System.Array.Clear(/* … */);
        goto B12;

    B11:

    B12:
        if (x0 == 0) goto B40;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetNoteIdCacheOrRebuild(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B33;
        if (x0 == 0) goto B41;
        goto B19;

    B18:
        // cmp w22, w8
        if (ArmCondition.GE) goto B33;

    B19:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B18;
        if (x8 == 0) goto B40;
        // cmn w9, #1
        if (ArmCondition.NE) goto B23;
        // cmn w8, #1
        if (ArmCondition.EQ) goto B18;

    B23:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B40;
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindConnectedNotes(/* … */);
        if (x23 == 0) goto B40;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;
        goto B28;

    B27:
        // cmp w24, w8
        if (ArmCondition.GE) goto B18;

    B28:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;
        if (x0 == 0) goto B40;
        UnresolvedCall();
        goto B27;

    B33:
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearSelectedNotes(/* … */);
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.AddSelectedNoteRange(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent>(/* … */);
        if (x20 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);

    B39:
        return;

    B40:
        UnresolvedCall();

    B41:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
    }

    private void SelectCategoryAndAddNote(SelectCategoryAndAddNoteEvent obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B13;
        if ((w21 & (1UL << 31)) != 0) goto B6;
        if (w8 == 0) goto B7;
        // cmp w21, w8
        if (ArmCondition.LE) goto B8;

    B6:
        return;

    B7:
        UnresolvedCall();
        // cmp w21, w8
        if (ArmCondition.GT) goto B6;

    B8:
        if (x8 == 0) goto B13;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.AddNote(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B13:
        UnresolvedCall();
    }

    private void SelectedChangeButton(SelectedChangeButtonEvent obj)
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

    B2:
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        _ = MusicScoreMaker.Ingame.Models.MusicScoreMakerData.SelectedNoteTargetIdSet;
        if (x0 == 0) goto B39;
        if (w1 == 0) goto B36;
        UnresolvedCall();
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:

    B8:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B12:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B38;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.FindNote(/* … */);
        if (x0 == 0) goto B8;
        if (x20 == 0) goto B41;
        UnresolvedCall();
        if (x0 == 0) goto B42;
        // cmp w23, w8
        if (ArmCondition.HS) goto B40;
        UnresolvedCall();
        goto B7;

    B21:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B22:
        if (w21 == 0) goto B36;
        if (x8 == 0) goto B39;
        // cmp w21, w8
        if (ArmCondition.EQ) goto B26;
        System.Array.Resize<__Il2CppFullySharedGenericType>(/* … */);

    B26:
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetNoteIdCacheOrRebuild(/* … */);
        if (w8 == 0) goto B31;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsSameNoteGroup(/* … */);
        if (w0 != 0) goto B32;
        goto B36;

    B31:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsSameNoteGroup(/* … */);
        if (w0 == 0) goto B36;

    B32:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.ShowNoteChangeSubWindowEvent>(/* … */);
        if (x20 == 0) goto B39;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.ShowNoteChangeButtonsEvent>(/* … */);
        if (x20 == 0) goto B39;
        UnresolvedCall();
        if (x19 == 0) goto B39;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);

    B36:
        return;

    B37:
        UnresolvedCall();
        goto B43;

    B38:
        UnresolvedCall();
        goto B43;

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        goto B43;

    B41:
        UnresolvedCall();
        goto B43;

    B42:
        UnresolvedCall();
        UnresolvedCall();

    B43:
        goto B50;
        goto B50;
        goto B49;
        goto B49;
        goto B49;
        goto B49;

    B49:

    B50:
        // cmp w1, #1
        if (ArmCondition.NE) goto B53;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B22;
        UnresolvedCall();

    B53:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SelectedTemporaryEventsInArea(PointerEventData pointerEventData, long startTicks, long endTicks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearSelectedTemporaryEvents(/* … */);
        if (x0 == 0) goto B36;
        _ = MusicScoreMaker.Ingame.Views.MusicScoreMakerView.NotesViewRectTransform;
        if (x0 == 0) goto B36;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x20 == 0) goto B36;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B28;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if ((w9 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B16:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B33;
        // cmp x9, x22
        // ccmp x9, x21, #0, ge
        if (ArmCondition.GT) goto B12;
        UnresolvedCall();
        goto B12;

    B21:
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
        if (x8 == 0) goto B33;
        // cmp x8, x22
        // ccmp x8, x21, #0, ge
        if (ArmCondition.LE) goto B34;

    B28:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B21;

    B29:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B30:
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.AddSelectedTemporaryEventRange(/* … */);
        return;

    B33:
        UnresolvedCall();
        goto B35;

    B34:
        UnresolvedCall();

    B35:

    B36:
        UnresolvedCall();
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;

    B42:
        // cmp w1, #1
        if (ArmCondition.NE) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B30;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SelectedTemporaryInArea()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.IsPressPositionOutsideNotesViewHorizontal(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x0 == 0) goto B12;
        MusicScoreMaker.Ingame.Views.MusicScoreMakerView.SetSelectAreaRect(/* … */);
        if (x0 == 0) goto B12;
        _ = MusicScoreMaker.Ingame.Views.MusicScoreMakerView.NotesViewRectTransform;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcAreaTicksLane(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.SelectedTemporaryNotesInArea(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent>(/* … */);
        if (x20 == 0) goto B12;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void SelectedTemporaryNotesInArea(long startTicks, long endTicks, int startLane, int endLane)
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
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearSelectedTemporaryNotes(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.AreaSelectPartialOverlap;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B10:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if ((w9 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B14:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B30;
        // cmp x9, x24
        // ccmp x9, x23, #0, ge
        if (ArmCondition.GT) goto B10;
        if (w25 == 0) goto B22;
        // cmp w9, w22
        if (ArmCondition.LT) goto B10;
        // cmp w9, w21
        if (ArmCondition.GT) goto B10;
        goto B24;

    B22:
        // cmp w9, w22
        if (ArmCondition.LT) goto B10;
        // cmp w9, w21
        if (ArmCondition.GT) goto B10;

    B24:
        if (x20 == 0) goto B32;
        UnresolvedCall();
        goto B10;

    B26:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B27:
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.AddSelectedTemporaryNoteRange(/* … */);
        return;

    B30:
        UnresolvedCall();
        goto B33;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();

    B33:
        goto B37;
        goto B37;
        goto B37;
        goto B37;

    B37:
        // cmp w1, #1
        if (ArmCondition.NE) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B27;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SelectedToolTypeAction(OnMusicScorePreviewClickEvent obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B18;
        // cmp w9, #1
        if (ArmCondition.NE) goto B18;
        if (x0 == 0) goto B20;
        if (x9 == 0) goto B20;
        // cmp w9, #0
        if (ArmCondition.GT) goto B11;
        if (x9 == 0) goto B20;
        // cmp w9, #1
        if (ArmCondition.LT) goto B15;

    B11:
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearSelectedNotes(/* … */);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearSelectedTemporaryNotes(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent>(/* … */);
        if (x20 == 0) goto B20;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B15:
        // cmp w8, #0xd
        if (ArmCondition.HI) goto B18;
        // tst w8, w9
        if (ArmCondition.EQ) goto B19;
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.AddToolTypeNote);

    B18:
        return;

    B19:
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.AddToolTypeConnectionNote);

    B20:
        UnresolvedCall();
    }

    private void SetFocusTicks(SetFocusTicksEvent obj)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x20 != 0) goto B6;
        goto B17;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        if (x20 == 0) goto B17;

    B6:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMaxFocusableTicks(/* … */);
        if (x20 == 0) goto B17;
        // cmp x8, x0
        if (x8 == 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent>(/* … */);
        if (x21 == 0) goto B17;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicScoreSelectAreaEvent>(/* … */);
        if (x21 == 0) goto B17;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.OnMusicScorePreviewDragEvent>(/* … */);
        if (x21 == 0) goto B17;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B14;
        return;

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicPlayTimePreviewEvent>(/* … */);
        if (x21 == 0) goto B17;
        if (x20 == 0) goto B17;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.UpdateMusicTimeTextEventFromFocusTicks);

    B17:
        UnresolvedCall();
    }

    private void SetFocusTicks(long value)
    {
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMaxFocusableTicks(/* … */);
        if (x20 == 0) goto B2;
        // cmp x8, x0
        return;

    B2:
        UnresolvedCall();
    }

    private void SetFreeLiveBootData(int musicId, int vocalId, int deckId, long focusTicks, MasterMusicDifficulty difficulty, MusicCategory musicCategory, bool isAutoPlay)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w23 == 0) goto B5;
        if (x8 != 0) goto B7;
        goto B22;

    B5:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B22;
        // cmp w8, #0
        if (x8 == 0) goto B22;

    B7:
        UnresolvedCall();
        CallConstructor<FreeLiveBootData>(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.CreateTestPlayLiveEventData(/* … */);
        if (x20 == 0) goto B22;
        UnresolvedCall();
        LiveSettingData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B20;
        if ((w28 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();
        CallConstructor<LiveModelData>(/* … */);
        UnresolvedCall();

    B11:
        if (x22 == 0) goto B22;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x23 == 0) goto B22;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.ToMusicScore(/* … */);
        LiveMusicData.set_MusicScore(/* … */);
        if (x8 == 0) goto B22;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        // fcmp s8, s0
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.CalcStartMusicTimeMs(/* … */);
        if (x19 == 0) goto B22;
        if (x8 == 0) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        UnresolvedCall();
        return;

    B20:
        if ((w28 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B22:
        UnresolvedCall();
    }

    private void SetInputStartTicks()
    {
        if (x8 == 0) goto B4;
        // cmp x9, x10
        if (ArmCondition.NE) goto B3;

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    private void SetQuantizeDivision(SetQuantizeDivisionEvent obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (x0 == 0) goto B6;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.SetQuantizeDivision(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent>(/* … */);
        if (x20 == 0) goto B6;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B6:
        UnresolvedCall();
    }

    private void SetQuantizeStrength(SetQuantizeStrengthEvent obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (x8 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent>(/* … */);
        if (x20 == 0) goto B6;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B6:
        UnresolvedCall();
    }

    private void SetQuantizeType(SetQuantizeTypeEvent obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (x8 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent>(/* … */);
        if (x20 == 0) goto B6;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B6:
        UnresolvedCall();
    }

    private void SetScreenLayerMusicScoreMakerBootArg(bool isFromFullComboCheck = false, bool isAllNotesIncluded = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.ScreenLayerMusicScoreMaker.BootArg>(/* … */);
        if (x8 == 0) goto B16;
        if (x19 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B16;
        _ = MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.MusicId;
        if (x8 == 0) goto B16;
        UnresolvedCall();
        if (x8 == 0) goto B16;
        UnresolvedCall();
        if (x8 == 0) goto B16;
        UnresolvedCall();
        if (x8 == 0) goto B16;
        UnresolvedCall();
        if (x8 == 0) goto B16;
        UnresolvedCall();
        if (x8 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B16;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.ComputeFullComboHash(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.MusicScoreMakerEntryPoint.MusicScoreMakerBootData>(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        TailCall(Unresolved);

    B16:
        UnresolvedCall();
    }

    private void SetSelectedMusicScoreBarIndex(SetSelectedMusicScoreBarIndexEvent obj)
    {
        if (x1 == 0) goto B3;
        if (x8 == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
    }

    private void SetSelectedNoteData(SetSelectedNoteDataEvent obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.DisableEventSettingModeInternal(/* … */);

    B5:
        if (x20 == 0) goto B22;
        if (x13 == 0) goto B22;
        // cmp w14, #1
        if (ArmCondition.NE) goto B15;
        // cmp w14, w8
        if (ArmCondition.NE) goto B15;
        // cmp w14, w9
        if (ArmCondition.NE) goto B15;
        // cmp w14, w12
        if (ArmCondition.NE) goto B15;
        // cmp w14, w10
        if (ArmCondition.NE) goto B15;
        // cmp w14, w11
        if (ArmCondition.NE) goto B16;
        if (x8 == 0) goto B22;
        goto B20;

    B15:

    B16:
        if (x13 == 0) goto B22;
        // cmp w8, #7
        if (ArmCondition.HI) goto B20;
        // tst w8, w9
        if (ArmCondition.EQ) goto B20;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerRuleSlideTutorialUtility.TryShowTutorialSlideIfFirstTime(/* … */);

    B20:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateButtonSelectionStateEvent>(/* … */);
        if (x20 == 0) goto B22;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B22:
        UnresolvedCall();
    }

    private void SetSelectedNoteDirection(SetSelectedNoteDirectionEvent obj)
    {
        // Generated implementations: 2, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.<>c__DisplayClass140_0>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        if (x8 == 0) goto B9;
        if (x19 == 0) goto B9;
        // cmp w8, w9
        if (ArmCondition.NE) goto B7;
        return;

    B7:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PushUndoableActionAndDoAction);

    B9:
        UnresolvedCall();
    }

    private void SetSelectedNoteLineType(SetSelectedNoteLineTypeEvent obj)
    {
        // Generated implementations: 2, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.<>c__DisplayClass141_0>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        if (x8 == 0) goto B9;
        if (x19 == 0) goto B9;
        // cmp w8, w9
        if (ArmCondition.NE) goto B7;
        return;

    B7:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PushUndoableActionAndDoAction);

    B9:
        UnresolvedCall();
    }

    private void SetSelectedNoteType(SetSelectedNoteTypeEvent obj)
    {
        // Generated implementations: 2, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.<>c__DisplayClass139_0>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        if (x8 == 0) goto B9;
        if (x19 == 0) goto B9;
        // cmp w8, w9
        if (ArmCondition.NE) goto B7;
        return;

    B7:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PushUndoableActionAndDoAction);

    B9:
        UnresolvedCall();
    }

    private void SetZoomTimelineScale(SetZoomTimelineScaleEvent evt)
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

    B2:
        if (x20 == 0) goto B30;
        if (w8 == 0) goto B9;
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ZoomTimelineScaleMax;
        // fcmp s8, s0
        if (ArmCondition.GT) goto B10;

    B5:
        if (w8 == 0) goto B13;

    B6:
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ZoomTimelineScaleMin;
        // fcmp s8, s0
        if (ArmCondition.MI) goto B14;

    B7:
        if (x8 != 0) goto B17;
        goto B30;

    B9:
        UnresolvedCall();
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ZoomTimelineScaleMax;
        // fcmp s8, s0
        if (ArmCondition.LE) goto B5;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ZoomTimelineScaleMax;
        if (w8 != 0) goto B6;

    B13:
        UnresolvedCall();
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ZoomTimelineScaleMin;
        // fcmp s8, s0
        if (ArmCondition.PL) goto B7;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ZoomTimelineScaleMin;
        if (x8 == 0) goto B30;

    B17:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent>(/* … */);
        if (x21 == 0) goto B30;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicScoreSelectAreaEvent>(/* … */);
        if (x21 == 0) goto B30;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.OnMusicScorePreviewDragEvent>(/* … */);
        if (x21 == 0) goto B30;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        if (x8 == 0) goto B30;
        if ((w8 & (1UL << 0)) != 0) goto B26;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicPlayTimePreviewEvent>(/* … */);
        if (x8 == 0) goto B30;
        if (x21 == 0) goto B30;
        if (x20 == 0) goto B30;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.UpdateMusicTimeTextEventFromFocusTicks(/* … */);

    B26:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.ZoomTimelineScaleChangedEvent>(/* … */);
        if (x8 == 0) goto B30;
        if (x21 == 0) goto B30;
        if (x20 == 0) goto B30;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B30:
        UnresolvedCall();
    }

    public UniTask Setup(MenuScreenType fromScreenType, CancellationToken token)
    {
        // Async MoveNext: 1624 bytes, 99 blocks, 37 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: CP.StatsView.SetPosition x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.HasSavedUndoRedoStack x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.ResetAutoSaveTimer x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.RestoreUndoRedoStack x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.get_MusicId x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.SetupEventDispatcher x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.WaitMusicReady x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerRuleSlideTutorialUtility.TryShowTutorialSlideIfFirstTime x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerView.Setup x1
        // Async call: System.Action..ctor x2
        // Generated implementations: 3, 1648 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetupBackKeyEventDispatcher()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x21 == 0) goto B8;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B8;
        ScreenManager.SetSceneExecuteBackKeyProcess(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenManager.SetSceneEnableBackKeyProcess);

    B8:
        UnresolvedCall();
    }

    private void SetupEventDataEventDispatcher()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object, __Il2CppFullySharedGenericType>);

    B14:
        UnresolvedCall();
    }

    private void SetupEventDispatcher()
    {
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.SetupEventDataEventDispatcher(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.SetupNoteEventDispatcher(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.SetupOperationEventDispatcher(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.SetupPlaybackEventDispatcher(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.SetupPreviewEventDispatcher(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.SetupTimelineEventDispatcher(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.SetupToolEventDispatcher(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.SetupBackKeyEventDispatcher);
    }

    private void SetupNoteEventDispatcher()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object, __Il2CppFullySharedGenericType>);

    B20:
        UnresolvedCall();
    }

    private void SetupOperationEventDispatcher()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x21 == 0) goto B5;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B5;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>);

    B5:
        UnresolvedCall();
    }

    private void SetupPlaybackEventDispatcher()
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

    B2:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.SetupTapSe(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object, __Il2CppFullySharedGenericType>);

    B7:
        UnresolvedCall();
    }

    private void SetupPreviewEventDispatcher()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B17;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B17;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B17;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B17;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B17;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B17;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B17;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B17;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B17;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B17;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B17;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B17;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B17;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B17;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>);

    B17:
        UnresolvedCall();
    }

    private void SetupTapSe()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        LiveSettingData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B13;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Live.LiveConfig.SetNoteSeName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleNames.GetLiveNoteSeAssetPathName(/* … */);
        if (x20 == 0) goto B13;
        SoundManager.LoadSoundBundle(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        SoundManager.ResumeIngameSe(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x20 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        UnresolvedCall();
        return;

    B13:
        UnresolvedCall();
    }

    private void SetupTimelineEventDispatcher()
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
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>);

    B25:
        UnresolvedCall();
    }

    private void SetupToolEventDispatcher()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B40;
        TailCall(Unresolved);

    B40:
        UnresolvedCall();
    }

    private bool ShouldCleanupAndCleanupSelectionState()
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
        if (x8 == 0) goto B53;
        if (x0 == 0) goto B53;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetNoteIdCacheOrRebuild(/* … */);
        if (x8 == 0) goto B53;
        if (x9 == 0) goto B53;
        if (x21 == 0) goto B53;
        // cmp w23, #1
        if (ArmCondition.LT) goto B14;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B54;
        if (x22 == 0) goto B15;
        goto B12;

    B11:
        // cmp w23, w24
        if (ArmCondition.EQ) goto B19;

    B12:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        goto B11;

    B14:
        goto B25;

    B15:

    B16:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B53;
        // cmp w23, w24
        if (ArmCondition.NE) goto B16;

    B19:
        if (x22 == 0) goto B53;
        // cmp w9, #1
        if (ArmCondition.LT) goto B24;
        if (x8 == 0) goto B53;
        if (x0 == 0) goto B53;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.RemoveSelectedNoteRange(/* … */);

    B24:
        if (x8 == 0) goto B53;

    B25:
        if (x8 == 0) goto B53;
        if (x22 == 0) goto B53;
        // cmp w23, #1
        if (ArmCondition.LT) goto B42;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B55;
        if (x21 == 0) goto B34;
        goto B32;

    B31:
        // cmp w23, w24
        if (ArmCondition.EQ) goto B36;

    B32:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        goto B31;

    B34:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B53;
        // cmp w23, w24
        if (ArmCondition.NE) goto B34;

    B36:
        if (x21 == 0) goto B53;
        // cmp w8, #1
        if (ArmCondition.LT) goto B42;
        if (x8 == 0) goto B53;
        if (x0 == 0) goto B53;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.RemoveSelectedTemporaryNoteRange(/* … */);
        if ((w25 & (1UL << 0)) != 0) goto B43;

    B41:
        goto B52;

    B42:
        if ((w25 & (1UL << 0)) == 0) goto B41;

    B43:
        if (x8 == 0) goto B53;
        if (x0 == 0) goto B53;
        if (x8 == 0) goto B53;
        if (w8 != 0) goto B50;
        if (x8 == 0) goto B53;
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent>(/* … */);
        if (x20 == 0) goto B53;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);

    B52:
        return Result();

    B53:
        UnresolvedCall();

    B54:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();

    B55:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
    }

    private bool ShouldUseMaxFocusableTicksCache(int eventHash)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        // cmp w8, w20
        if (ArmCondition.NE) goto B9;
        if (x8 == 0) goto B10;
        // cmp w9, w10
        if (ArmCondition.NE) goto B9;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        // fcmp s0, s1
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    private void ShowAddMusicScoreEventDataDialog(ShowAddMusicScoreEventDataDialogEvent obj)
    {
        // Generated implementations: 2, 344 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B94;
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
        UnresolvedCall();

    B94:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.<>c__DisplayClass30_0>(/* … */);
        if (x24 == 0) goto B92;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B92;
        if (x8 == 0) goto B92;
        if (x22 == 0) goto B11;
        if (x8 == 0) goto B92;
        if (w8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B9:
        // cmp w8, #1
        if (ArmCondition.GE) goto B22;
        goto B28;

    B11:
        if (x8 == 0) goto B64;
        if ((w8 & (1UL << 0)) == 0) goto B65;

    B13:
        if (w8 == 0) goto B66;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        // cmp x9, x8
        if (ArmCondition.NE) goto B93;
        TailCall(CP.LogUtility.LogError);

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B21:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;

    B22:
        goto B24;

    B23:
        // cmp w20, w8
        if (ArmCondition.GE) goto B28;

    B24:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x26 == 0) goto B23;
        // cmp x8, x21
        if (ArmCondition.NE) goto B23;
        // cmp w8, w25
        if (ArmCondition.NE) goto B23;
        goto B29;

    B28:

    B29:
        UnresolvedCall();
        if (x26 == 0) goto B39;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B36;
        if ((w9 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B42;
        goto B43;

    B36:
        if (x8 == 0) goto B92;
        if (x0 == 0) goto B92;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetNewId(/* … */);
        goto B44;

    B39:
        if ((w8 & (1UL << 0)) == 0) goto B31;
        goto B32;

    B41:
        if ((w9 & (1UL << 0)) != 0) goto B43;

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();

    B44:
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x25 == 0) goto B92;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B92;
        // cmp w9, #3
        if (ArmCondition.EQ) goto B59;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B55;
        if (w9 != 0) goto B63;
        if (x26 == 0) goto B75;
        if (w9 != 0) goto B54;
        UnresolvedCall();

    B54:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetBpmFromChangeValue(/* … */);
        goto B80;

    B55:
        if (x26 == 0) goto B68;
        if (w9 != 0) goto B58;
        UnresolvedCall();

    B58:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetHighSpeedFromChangeValue(/* … */);
        goto B81;

    B59:
        if (x26 == 0) goto B71;
        if (w9 != 0) goto B62;
        UnresolvedCall();

    B62:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTimeSignatureFromChangeValue(/* … */);
        goto B74;

    B63:
        goto B82;

    B64:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B65:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B66:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B68:
        if (w8 != 0) goto B70;
        UnresolvedCall();

    B70:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetHighSpeedAtTicks(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B81;

    B71:
        if (w9 != 0) goto B73;
        UnresolvedCall();

    B73:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTimeSignatureAtTicks(/* … */);

    B74:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B81;

    B75:
        if (w9 != 0) goto B77;
        UnresolvedCall();

    B77:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetBpmAtTicks(/* … */);
        if (w8 != 0) goto B79;
        UnresolvedCall();

    B79:
        System.Decimal.op_Explicit(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B80:

    B81:
        if (x8 == 0) goto B92;

    B82:
        if (x0 == 0) goto B92;
        AddMusicScoreEventDataDialog.Setup(/* … */);
        if (x26 == 0) goto B88;
        if (x8 == 0) goto B92;
        if (x8 == 0) goto B88;
        if (x0 == 0) goto B92;
        AddMusicScoreEventDataDialog.ShowDeleteButton(/* … */);
        goto B90;

    B88:
        if (x0 == 0) goto B92;
        AddMusicScoreEventDataDialog.HideDeleteButton(/* … */);

    B90:
        // cmp x9, x8
        if (ArmCondition.NE) goto B93;
        return;

    B92:
        UnresolvedCall();

    B93:
        UnresolvedCall();
    }

    private void ShowClearNotesAndSpeedEventsDialog(ShowClearNotesAndSpeedEventsDialogEvent e)
    {
        // Generated implementations: 1, 164 bytes total.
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B8;
        if (x23 == 0) goto B9;

    B6:
        if (x19 == 0) goto B12;

    B7:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B8:
        UnresolvedCall();
        if (x23 != 0) goto B6;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B7;

    B12:
        UnresolvedCall();
    }

    private void ShowClipboardCacheList(ShowClipboardCacheListEvent evt)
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
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetFocusTicks(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateSnapQuantizedTicks(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.SetFocusTicks(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.ShowNoteChangeButtonsEvent>(/* … */);
        if (x20 == 0) goto B8;
        if (x19 == 0) goto B8;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.ShowClipboardCacheSubWindowEvent>(/* … */);
        if (x20 == 0) goto B8;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B8:
        UnresolvedCall();
    }

    private void ShowNoteAndComboCountDialog(ShowNoteAndComboCountDialogEvent e)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;
    }

    private UniTaskVoid ShowNoteAndComboCountDialogAsync()
    {
        // Async MoveNext: 2768 bytes, 166 blocks, 54 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.MusicScoreMaker.Common.MusicScoreDifficultyEstimator.Estimate x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData.HasThreeOrMoreJudgmentNotesAtSameTicks x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.CalculateMinNoteChangeRateAsync x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.GetNoteChangeRateThresholdValue x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.get_HasBaseScore x2
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.get_IsBasedOnCustomScore x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.get_MusicId x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.NoteAndComboCountInfo.Calculate x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.CalculateBaseCustomScoreChangeRateAsync x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerNoteAndComboCountDialog.SetChangeRateSectionVisible x2
        // Async call: Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerNoteAndComboCountDialog.Setup x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerNoteAndComboCountDialog.SetupChangeRate x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.WordingManager.GetFormat x2
        // Async call: System.Enum.ToString x1
        // Async call: System.String.Format x1
        // Async call: System.String.ToUpper x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 2780 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public void ShowPreviewStartDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;

    B6:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetSkillFeverEventsForPreviewDialog(/* … */);
        if (x8 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B10;
        if (x20 == 0) goto B10;
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerPreviewStartDialog.Setup);

    B10:
        UnresolvedCall();
    }

    private long SnapTicksForTimeSignatureEvent(long ticks, MusicScoreMakerData data, int eventId, bool isUpdate)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B22;
        if (w23 == 0) goto B17;
        if (w8 == 0) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B6:
        if (x21 != 0) goto B10;
        goto B17;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B9:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B17;

    B10:
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        goto B13;

    B12:
        // cmp w24, w8
        if (ArmCondition.GE) goto B17;

    B13:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B12;
        // cmp w8, w22
        if (ArmCondition.NE) goto B12;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.RemoveEvent(/* … */);
        if (w8 != 0) goto B19;
        goto B18;

    B17:
        if (w8 != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.SnapToBarStartOrTimeSignature(/* … */);
        if (x23 == 0) goto B21;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.AddEvent(/* … */);

    B21:
        return Result();

    B22:
        UnresolvedCall();
    }

    private void StartActiveLongNoteSe(long currentTicks)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.PlayMusicSEEnabled;
        if (w0 != 0) goto B6;
        goto B29;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.PlayMusicSEEnabled;
        if (w0 == 0) goto B29;

    B6:
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetNoteIdCacheOrRebuild(/* … */);
        if (x8 == 0) goto B28;
        goto B12;

    B10:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B11:
        if (x8 == 0) goto B28;

    B12:
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        // cmp w22, w8
        if (ArmCondition.GE) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B28;
        // cmp x8, x19
        if (ArmCondition.GE) goto B29;
        _ = MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.IsConnectedFirst;
        if (w0 == 0) goto B11;
        if (w9 == 0) goto B21;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsNoteCategoryWithoutSe(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        goto B22;

    B21:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsNoteCategoryWithoutSe(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B22:
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindEndNote(/* … */);
        if (x0 == 0) goto B11;
        // cmp x8, x19
        if (ArmCondition.LE) goto B11;
        // cmp w8, #1
        if (w9 != 0) goto B26;
        UnresolvedCall();

    B26:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        SoundManager.PlayIngameSE(/* … */);
        if (x0 != 0) goto B10;

    B28:
        UnresolvedCall();

    B29:
        return;
    }

    private void StopLongNoteSe(Nullable<NoteType> type)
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

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B48;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B11;
        if (w8 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        SoundManager.StopSE(/* … */);
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x19 == 0) goto B48;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B11:
        return;

    B12:
        if (x20 == 0) goto B48;
        UnresolvedCall();
        if (w0 == 0) goto B16;
        // cmp w2, #1
        if (ArmCondition.LT) goto B17;
        System.Array.Clear(/* … */);
        goto B17;

    B16:

    B17:
        if (x0 == 0) goto B48;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B19:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B38;
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B29;
        goto B30;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B30;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B35;
        goto B36;

    B34:
        if ((w9 & (1UL << 0)) != 0) goto B36;

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B49;
        UnresolvedCall();
        goto B19;

    B38:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B39:
        if (x0 == 0) goto B48;
        goto B42;

    B41:
        if (x0 == 0) goto B48;

    B42:
        // cmp w20, w8
        if (ArmCondition.GE) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B48;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0
        // ccmp w8, #0, #4, ne
        if (ArmCondition.EQ) goto B41;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        SoundManager.StopSE(/* … */);
        if (x0 == 0) goto B48;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B41;

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();
        goto B53;
        goto B53;
        goto B53;
        goto B53;

    B53:
        // cmp w1, #1
        if (ArmCondition.NE) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B39;
        UnresolvedCall();

    B56:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void StopMusicIfPlaying()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.IsMusicPlayingEvent>(/* … */);
        if (x20 == 0) goto B7;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.CallMusicPlayButtonEvent>(/* … */);
        if (x20 == 0) goto B7;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void SubtractSliderValue(SubtractMusicScoreTimeSliderValue value)
    {
        if (x8 == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B3;
        return;

    B3:
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.MoveSliderValueByQuantizeUnit);

    B4:
        UnresolvedCall();
    }

    private void SwitchAreaSelectMode(SwitchAreaSelectModeEvent e)
    {
        if (x8 == 0) goto B4;
        if ((w9 & (1UL << 0)) != 0) goto B3;

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    private void SwitchCriticalFilter(SwitchCriticalFilterEvent e)
    {
        if (x8 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    private bool SwitchPlayPauseMusic(SwitchPlayPauseMusicEvent evt)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if ((w21 & (1UL << 0)) == 0) goto B6;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.PauseMusicEvent>(/* … */);
        if (x20 == 0) goto B10;
        goto B8;

    B6:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.PlayMusicEvent>(/* … */);
        if (x20 == 0) goto B10;

    B8:
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        if (x8 == 0) goto B10;
        return Result();

    B10:
        UnresolvedCall();
    }

    private void ToggleEditRestricted(ToggleEditRestrictedEvent e)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        if (x8 == 0) goto B11;
        // cmp w9, #1
        if (ArmCondition.NE) goto B9;
        if (x20 == 0) goto B7;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearSelectedNotes(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearSelectedTemporaryNotes(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearSelectedEvents(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ClearSelectedTemporaryEvents(/* … */);
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B11;
        MusicScoreMaker.Ingame.Views.MusicScoreMakerView.SetActiveSelectArea(/* … */);

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent>(/* … */);
        if (x20 == 0) goto B11;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B11:
        UnresolvedCall();
    }

    private bool TryAddNoteList(AddNoteListEvent obj)
    {
        // Generated implementations: 3, 1228 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B88;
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
        UnresolvedCall();
        UnresolvedCall();

    B88:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.<>c__DisplayClass132_0>(/* … */);
        if (x19 == 0) goto B86;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B86;
        if ((w20 & (1UL << 31)) != 0) goto B42;
        if (w8 == 0) goto B8;
        // cmp w20, w8
        if (ArmCondition.LE) goto B9;
        goto B42;

    B8:
        UnresolvedCall();
        // cmp w20, w8
        if (ArmCondition.GT) goto B42;

    B9:
        if (x8 == 0) goto B86;
        if (x8 == 0) goto B86;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B25;
        if (x8 == 0) goto B86;
        if (x0 == 0) goto B86;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetNewId(/* … */);
        if (x8 == 0) goto B86;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetMaxFocusableTicks(/* … */);
        // cmp x20, x0
        if (x8 == 0) goto B86;
        if (x0 == 0) goto B86;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetNoteIdCacheOrRebuild(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindStartNote(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindEndNote(/* … */);
        if (x26 == 0) goto B21;
        if (x0 == 0) goto B21;
        // cmp x20, x8
        if (ArmCondition.LE) goto B42;
        // cmp x20, x8
        if (ArmCondition.GE) goto B42;

    B21:
        if (x8 == 0) goto B86;
        if (w9 == 0) goto B31;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CanPlaceNoteAtTicks(/* … */);
        if (w0 != 0) goto B32;
        goto B43;

    B25:
        if (x8 == 0) goto B86;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B61;
        if ((w8 & (1UL << 0)) != 0) goto B62;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B63;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B64;
        goto B65;

    B31:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CanPlaceNoteAtTicks(/* … */);
        if (w0 == 0) goto B43;

    B32:
        if (x8 == 0) goto B86;
        // cmp w8, #1
        if (ArmCondition.NE) goto B44;
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindStartNote(/* … */);
        if (x0 == 0) goto B44;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindConnectedNotes(/* … */);
        if (x27 == 0) goto B86;
        // cmp w8, #1
        if (ArmCondition.LT) goto B44;
        goto B39;

    B38:
        // cmp w28, w8
        if (ArmCondition.GE) goto B44;

    B39:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B86;
        // cmp w9, #1
        if (ArmCondition.NE) goto B38;
        // cmp x8, x20
        if (ArmCondition.NE) goto B38;

    B42:

    B43:
        return Result();

    B44:
        if (x8 == 0) goto B86;
        if (x9 == 0) goto B86;
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CanPlaceConnectionNoteAtTicks(/* … */);
        if (w0 == 0) goto B43;
        if (x8 == 0) goto B86;
        if (x9 == 0) goto B86;
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetLaneRangeFromCenterLane(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindStartNote(/* … */);
        if (x23 == 0) goto B86;
        // cmp x0, #0
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.FindNoteBaseType(/* … */);
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.UpdateConnectedNotes(/* … */);
        // cmp w26, #0xd
        if (ArmCondition.EQ) goto B57;
        // cmp w26, #0xb
        if (ArmCondition.EQ) goto B68;
        // cmp w26, #2
        if (ArmCondition.NE) goto B74;

    B57:
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindStartNote(/* … */);
        if (x0 == 0) goto B74;
        // cmp w8, #9
        if (ArmCondition.NE) goto B74;
        if (x8 == 0) goto B86;
        goto B73;

    B61:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B62:
        if (w8 == 0) goto B29;

    B63:
        if ((w8 & (1UL << 0)) != 0) goto B65;

    B64:
        UnresolvedCall();

    B65:
        if (w8 != 0) goto B67;
        UnresolvedCall();

    B67:
        CP.LogUtility.LogError(/* … */);
        goto B43;

    B68:
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindStartNote(/* … */);
        if (x0 == 0) goto B86;
        // cmp w8, #7
        if (ArmCondition.HI) goto B74;
        // tst w8, w9
        if (ArmCondition.EQ) goto B74;
        if (x8 == 0) goto B86;

    B73:

    B74:
        if (x0 == 0) goto B86;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B86;
        // cmp w8, #1
        if (ArmCondition.LT) goto B83;

    B78:
        if (x1 == 0) goto B86;
        // cmp x8, x20
        if (ArmCondition.GT) goto B82;
        UnresolvedCall();
        // cmp w24, w8
        if (ArmCondition.LT) goto B78;
        goto B83;

    B82:
        UnresolvedCall();

    B83:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B86;
        if (x0 == 0) goto B86;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PushUndoableActionAndDoAction(/* … */);
        goto B43;

    B86:
        UnresolvedCall();
    }

    private bool TryApplyBpmChangeWithNotesBeyondRangeConfirmation(MusicScoreEventData musicScoreEventData, MusicScoreMakerData data, MusicScoreEventData oldEventData, bool isUpdate, long ticks)
    {
        // Generated implementations: 3, 468 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B28;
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

    B28:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.<>c__DisplayClass34_0>(/* … */);
        if (x20 == 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B27;
        if (x3 == 0) goto B27;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.BuildSimulatedEventList(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B27;
        // cmp x21, #0
        // ccmp x8, #0, #4, ne
        if (ArmCondition.NE) goto B10;
        goto B16;

    B10:
        // cmp w8, #0
        if (ArmCondition.LE) goto B14;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTicksFromTime(/* … */);
        goto B15;

    B14:
        _ = MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.MusicScoreTicksMax;

    B15:

    B16:
        if (x8 == 0) goto B27;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.CollectBeyondRangeData(/* … */);
        if (w0 == 0) goto B26;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.CopyList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x1 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.CopyList<__Il2CppFullySharedGenericType>(/* … */);
        goto B22;

    B21:

    B22:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.CaptureSelectionState(/* … */);
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B27;
        ScreenManager.Show2ButtonDialog<object>(/* … */);

    B26:
        return Result();

    B27:
        UnresolvedCall();
    }

    private bool TryFindRayHitLongNote(PointerEventData pointerEventData, out MusicScoreNoteBase longNote)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        MusicScoreMaker.Ingame.Views.MusicScoreMakerView.FindRayHitNoteLine(/* … */);
        // cmp w0, w8
        if (ArmCondition.EQ) goto B8;
        if (w8 == 0) goto B7;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetMusicScoreMakerData(/* … */);
        if (x0 == 0) goto B8;

    B6:
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.FindNote(/* … */);
        goto B9;

    B7:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetMusicScoreMakerData(/* … */);
        if (x0 != 0) goto B6;

    B8:

    B9:
        UnresolvedCall();
        return Result();

    B10:
        UnresolvedCall();
    }

    private bool TryGetMusicScoreEventTypeById(int id, out MusicScoreEventType eventType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B11;
        if (x21 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        goto B8;

    B7:
        // cmp w22, w8
        if (ArmCondition.GE) goto B11;

    B8:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B7;
        // cmp w9, w20
        if (ArmCondition.NE) goto B7;
        return Result();

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    private bool TryRemoveBpmEventWithNotesBeyondRangeConfirmation(MusicScoreEventData musicScoreEventData, MusicScoreMakerData data)
    {
        // Generated implementations: 3, 456 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B28;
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

    B28:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.<>c__DisplayClass37_0>(/* … */);
        if (x20 == 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B27;
        if (x9 == 0) goto B27;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.BuildSimulatedEventList(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B27;
        // cmp x22, #0
        // ccmp x8, #0, #4, ne
        if (ArmCondition.NE) goto B10;
        goto B16;

    B10:
        // cmp w8, #0
        if (ArmCondition.LE) goto B14;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTicksFromTime(/* … */);
        goto B15;

    B14:
        _ = MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.MusicScoreTicksMax;

    B15:

    B16:
        if (x8 == 0) goto B27;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.CollectBeyondRangeData(/* … */);
        if (w0 == 0) goto B26;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.CopyList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x1 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.CopyList<__Il2CppFullySharedGenericType>(/* … */);
        goto B22;

    B21:

    B22:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.CaptureSelectionState(/* … */);
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B27;
        ScreenManager.Show2ButtonDialog<object>(/* … */);

    B26:
        return Result();

    B27:
        UnresolvedCall();
    }

    private bool TryShowNextErrorAtSameTicks(List<InvalidPlacementInfo> invalidPlacements, long currentFocus)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((x8 & (1UL << 63)) != 0) goto B10;
        // cmp x8, x19
        if (ArmCondition.NE) goto B10;
        // cmp w8, #2
        if (ArmCondition.LT) goto B11;
        // cmp w3, w8
        if (ArmCondition.GE) goto B11;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.FindInvalidPlacementAtTicksWithSubIndex(/* … */);
        if (x0 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.ShowInvalidPlacementMessageEvent>(/* … */);
        if (x21 == 0) goto B12;
        UnresolvedCall();
        if (x19 == 0) goto B12;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);

    B10:
        return Result();

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    private void TryStartScrollInertiaFromLastDrag()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.EnableSwipeScroll;
        if (w0 != 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.EnableSwipeScroll;
        if (w0 == 0) goto B3;

    B6:
        if (x8 == 0) goto B3;
        // cmp w8, w9
        if (ArmCondition.GT) goto B3;
        // fcmp s0, s1
        if (ArmCondition.GT) goto B11;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B11;

    B11:
        return;
    }

    private void TryToggleAreaSelectMode()
    {
        if (x8 == 0) goto B4;
        if ((w9 & (1UL << 0)) != 0) goto B3;

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    private void Undo(UndoEvent evt)
    {
        // Generated implementations: 1, 84 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (x22 == 0) goto B12;
        if (w8 == 0) goto B7;
        if (x19 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x19 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B11:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Undo(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void UndoBpmChangeWithNotesRemoval(MusicScoreEventData musicScoreEventData, MusicScoreMakerData data, MusicScoreEventData oldEventData, bool isUpdate, List<MusicScoreNoteBase> removeNoteListCopy, List<MusicScoreEventData> removeEventListCopy, List<int> selectedNoteIdListCopy, List<int> selectedEventIdListCopy, List<int> selectedTemporaryEventIdListCopy, HashSet<long> removeTicks)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.<>c__DisplayClass36_0>(/* … */);
        if (x19 == 0) goto B12;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.InvalidateMaxFocusableTicksCacheEvent>(/* … */);
        if (x22 == 0) goto B12;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B12;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.RemoveEventsWhere(/* … */);
        if (x27 == 0) goto B8;
        if (w28 == 0) goto B8;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.AddEvent(/* … */);

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.RefreshMusicScoreEvent>(/* … */);
        if (x20 == 0) goto B12;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.RestoreNotesAndEventsForBpmOperation(/* … */);
        if (x8 == 0) goto B12;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.PublishEditedTicksAndRecheck(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.RefreshMusicScoreEvent>(/* … */);
        if (x20 == 0) goto B12;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B12:
        UnresolvedCall();
    }

    private void UndoBpmRemovalWithNotesRemoval(MusicScoreEventData musicScoreEventData, MusicScoreMakerData data, List<MusicScoreNoteBase> removeNoteListCopy, List<MusicScoreEventData> removeEventListCopy, List<int> selectedNoteIdListCopy, List<int> selectedEventIdListCopy, List<int> selectedTemporaryEventIdListCopy, HashSet<long> removeTicks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.InvalidateMaxFocusableTicksCacheEvent>(/* … */);
        if (x20 == 0) goto B8;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        if (x26 == 0) goto B8;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.AddEvent(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.RefreshMusicScoreEvent>(/* … */);
        if (x20 == 0) goto B8;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.RestoreNotesAndEventsForBpmOperation(/* … */);
        if (x19 == 0) goto B8;
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.PublishEditedTicksAndRecheck(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.RefreshMusicScoreEvent>(/* … */);
        if (x20 == 0) goto B8;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B8:
        UnresolvedCall();
    }

    private void Update()
    {
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerInputUtility.IsInputStarted(/* … */);
        if (w0 == 0) goto B4;
        if (x8 == 0) goto B9;
        // cmp x9, x10
        if (ArmCondition.NE) goto B8;
        goto B7;

    B4:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerInputUtility.IsInputEnded(/* … */);
        if (w0 == 0) goto B8;
        if (x8 == 0) goto B9;

    B7:

    B8:
        TailCall(Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.UpdateScrollInertia);

    B9:
        UnresolvedCall();
    }

    private UniTask UpdateBackground2DJacketAsync(int musicId, CancellationToken ct)
    {
        // Async MoveNext: 980 bytes, 61 blocks, 26 conditional branches.
        // Async call: Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerView.UpdateBackground2DJacketAsync x1
        // Generated implementations: 2, 992 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void UpdateBarLinePreview(UpdateBarLinePreviewEvent arg)
    {
        return;
    }

    private static void UpdateConnectedNotesForGuideConversion(List<MusicScoreMakerPresenter.ConnectedNoteGuideConversionInfo> connectedNotesForGuideConversion, NoteCategory afterCategory, NoteType afterType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B17;
        if (w8 == 0) goto B16;
        if (w8 == 0) goto B7;
        // cmp w8, #8
        if (ArmCondition.LS) goto B8;
        goto B10;

    B7:
        UnresolvedCall();
        // cmp w8, #8
        if (ArmCondition.HI) goto B10;

    B8:
        if ((w9 & (1UL << 0)) == 0) goto B10;

    B10:
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;
        goto B13;

    B12:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetNoteBaseTypeForSingleCategoryChange(/* … */);
        // cmp w22, w8
        if (ArmCondition.GE) goto B16;

    B13:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B17;
        if (w8 != 0) goto B12;
        UnresolvedCall();
        goto B12;

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    private static void UpdateConnectedNotesForTypeChange(List<MusicScoreMakerPresenter.ConnectedNoteTypeChangeInfo> connectedNotesForTypeChange, NoteType afterType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;
        goto B6;

    B5:
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.GetNoteBaseTypeForSingleCategoryChange(/* … */);
        // cmp w21, w8
        if (ArmCondition.GE) goto B9;

    B6:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B10;
        if (w8 != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void UpdateInputStartTicks()
    {
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerInputUtility.IsInputStarted(/* … */);
        if (w0 == 0) goto B4;
        if (x8 == 0) goto B9;
        // cmp x9, x10
        if (ArmCondition.NE) goto B8;
        goto B7;

    B4:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerInputUtility.IsInputEnded(/* … */);
        if (w0 == 0) goto B8;
        if (x8 == 0) goto B9;

    B7:

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void UpdateMusicScoreSe(long ticks, long beforeTicks)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.PlayMusicSEEnabled;
        // cmp x20, x19
        if (ArmCondition.NE) goto B6;
        goto B26;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.PlayMusicSEEnabled;
        // cmp x20, x19
        if (ArmCondition.EQ) goto B26;

    B6:
        if (w0 == 0) goto B26;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetNoteIdCacheOrRebuild(/* … */);
        if (x8 == 0) goto B27;
        goto B14;

    B11:
        _ = MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.IsConnectedFirst;

    B12:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.PlaySe(/* … */);

    B13:
        if (x8 == 0) goto B27;

    B14:
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        // cmp w23, w8
        if (ArmCondition.GE) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x25 == 0) goto B27;
        // cmp x8, x19
        // ccmp x8, x20, #0, ge
        if (ArmCondition.GT) goto B13;
        if (w9 == 0) goto B22;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsNoteCategoryWithoutSe(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;

    B21:
        goto B12;

    B22:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsNoteCategoryWithoutSe(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B23:
        _ = MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.IsConnectedLast;
        if (w0 == 0) goto B11;
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindStartNote(/* … */);
        if (x0 == 0) goto B11;
        goto B11;

    B26:
        return;

    B27:
        UnresolvedCall();
    }

    private bool UpdateMusicTime()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        SoundManager.GetAudioSyncedUnityTimer(/* … */);
        // cmp x0, #0
        if (ArmCondition.LE) goto B15;
        if (x8 == 0) goto B11;
        // cmp x0, x9
        if (ArmCondition.GT) goto B10;
        return Result();

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        if (x8 == 0) goto B11;
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B10;
        return Result();

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    private void UpdateMusicTimeTextEventFromFocusTicks()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if ((w9 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        if (x0 == 0) goto B8;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetTimeFromTicks(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicTimeTextEvent>(/* … */);
        if (x20 == 0) goto B8;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B8:
        UnresolvedCall();
    }

    private UniTask UpdatePlayingMusicCurrentMusicScoreStartTicks(CancellationTokenSource cancellationTokenSource)
    {
        // Async MoveNext: 2044 bytes, 134 blocks, 47 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x5
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object> x5
        // Async call: Sekai.MusicScoreMaker.Ingame.Events.PauseMusicEvent..ctor x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicPlayTimePreviewEvent..ctor x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent..ctor x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Events.UpdateMusicTimeTextEvent..ctor x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Events.UpdateTimelineSliderValueWithoutNotifyEvent..ctor x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.PauseMusic x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.SetFocusTicks x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.StartActiveLongNoteSe x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.StopLongNoteSe x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.UpdateMusicScoreSe x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.UpdateMusicTime x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTicksFromTime x1
        // Async call: System.Threading.CancellationTokenSource.get_IsCancellationRequested x2
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 2056 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void UpdateScrollInertia()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // fcmp s0, #0.0
        if (ArmCondition.NE) goto B4;
        return;

    B4:
        if (x8 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        return;

    B7:
        _ = UnityEngine.Time.deltaTime;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B14;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B14;
        // fcmp s0, s1
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        UnresolvedCall();
        // fcmp s1, s2
        return;

    B14:
        UnresolvedCall();
    }

    private void UpdateSelectedTargetOperationFromExpandOperations()
    {
        if (x8 == 0) goto B8;
        if (x9 == 0) goto B8;
        // cmp x1, #0
        // ccmp x8, #0, #4, ne
        if (ArmCondition.NE) goto B4;
        if (x1 == 0) goto B5;

    B4:
        TailCall(Unresolved);

    B5:
        if (x8 == 0) goto B7;
        TailCall(Unresolved);

    B7:
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    private UniTask<bool> WaitForValidPlaybackTime(CancellationTokenSource cancellationTokenSource)
    {
        // Async MoveNext: 1212 bytes, 77 blocks, 30 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.SoundManager.GetAudioSyncedUnityTimer x1
        // Async call: System.Threading.CancellationTokenSource.get_IsCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 1304 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B0;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B0:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask WaitMusicReady(CancellationToken token)
    {
        // Async MoveNext: 1904 bytes, 114 blocks, 43 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAny x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.get_MusicId x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.MusicReady x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 3, 1924 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ZoomInTimeline(ZoomInTimelineEvent evt)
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

    B2:
        if (x8 == 0) goto B36;
        if (w8 == 0) goto B9;
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ZoomTimelineStep;
        // fcmp s8, s0
        if (ArmCondition.PL) goto B10;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ZoomTimelineStep;
        if (x21 != 0) goto B14;
        goto B36;

    B9:
        UnresolvedCall();
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ZoomTimelineStep;
        // fcmp s8, s0
        if (ArmCondition.MI) goto B5;

    B10:
        if (x21 == 0) goto B36;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ZoomTimelineStep;

    B14:
        if (x8 == 0) goto B36;
        if (w8 == 0) goto B18;
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ZoomTimelineScaleMax;
        // fcmp s8, s0
        if (ArmCondition.GT) goto B19;
        goto B23;

    B18:
        UnresolvedCall();
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ZoomTimelineScaleMax;
        // fcmp s8, s0
        if (ArmCondition.LE) goto B23;

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ZoomTimelineScaleMax;
        if (x21 == 0) goto B36;

    B23:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent>(/* … */);
        if (x21 == 0) goto B36;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicScoreSelectAreaEvent>(/* … */);
        if (x21 == 0) goto B36;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.OnMusicScorePreviewDragEvent>(/* … */);
        if (x21 == 0) goto B36;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        if (x8 == 0) goto B36;
        if ((w8 & (1UL << 0)) != 0) goto B32;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicPlayTimePreviewEvent>(/* … */);
        if (x8 == 0) goto B36;
        if (x21 == 0) goto B36;
        if (x20 == 0) goto B36;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.UpdateMusicTimeTextEventFromFocusTicks(/* … */);

    B32:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.ZoomTimelineScaleChangedEvent>(/* … */);
        if (x8 == 0) goto B36;
        if (x21 == 0) goto B36;
        if (x20 == 0) goto B36;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B36:
        UnresolvedCall();
    }

    private void ZoomOutTimeline(ZoomOutTimelineEvent evt)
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

    B2:
        if (x21 == 0) goto B24;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ZoomTimelineStep;
        if (x8 == 0) goto B24;
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ZoomTimelineStep;
        // fcmp s8, s0
        if (ArmCondition.PL) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ZoomTimelineScaleMin;
        if (x21 == 0) goto B24;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent>(/* … */);
        if (x21 == 0) goto B24;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicScoreSelectAreaEvent>(/* … */);
        if (x21 == 0) goto B24;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.OnMusicScorePreviewDragEvent>(/* … */);
        if (x21 == 0) goto B24;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicPlayTimePreviewEvent>(/* … */);
        if (x8 == 0) goto B24;
        if (x21 == 0) goto B24;
        if (x20 == 0) goto B24;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.UpdateMusicTimeTextEventFromFocusTicks(/* … */);

    B20:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.ZoomTimelineScaleChangedEvent>(/* … */);
        if (x8 == 0) goto B24;
        if (x21 == 0) goto B24;
        if (x20 == 0) goto B24;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B24:
        UnresolvedCall();
    }

    public MusicScoreMakerModel get_Model()
    {
        return Result();
    }

    // Generated implementations without a unique parent method: 13.
}
