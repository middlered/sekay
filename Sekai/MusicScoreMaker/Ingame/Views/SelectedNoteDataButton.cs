// Sekai.MusicScoreMaker.Ingame.Views.SelectedNoteDataButton
namespace Sekai.MusicScoreMaker.Ingame.Views;

class SelectedNoteDataButton
{
    public SelectedNoteDataButton()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.SelectedNoteDataButton.Setup);
    }

    private bool CheckSelectedStateForChange()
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
        CallConstructor<MusicScoreMaker.Ingame.Events.GetMusicScoreMakerDataEvent>(/* … */);
        if (x21 == 0) goto B15;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B16;
        if (x0 == 0) goto B15;
        if (w8 == 0) goto B17;

    B7:
        // cmp w21, w8
        if (ArmCondition.GE) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.FindNote(/* … */);
        if (x0 == 0) goto B18;
        // cmp w9, w8
        if (ArmCondition.NE) goto B18;
        // cmp w9, w8
        if (ArmCondition.NE) goto B18;
        // cmp w9, w8
        if (ArmCondition.NE) goto B18;
        // cmp w9, w8
        if (ArmCondition.NE) goto B18;
        // cmp w9, w8
        if (ArmCondition.NE) goto B18;
        if (x0 != 0) goto B7;

    B15:
        UnresolvedCall();

    B16:

    B17:
        return Result();

    B18:
        return Result();
    }

    private bool CheckSelectedStateForSetSelected()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.GetIsNoteDataSelectedEvent>(/* … */);
        if (x21 == 0) goto B16;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.GetSelectedNoteCategoryEvent>(/* … */);
        if (x21 == 0) goto B16;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.GetSelectedNoteDirectionEvent>(/* … */);
        if (x21 == 0) goto B16;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.GetSelectedNoteTypeEvent>(/* … */);
        if (x21 == 0) goto B16;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.GetSelectedNoteLineTypeEvent>(/* … */);
        if (x21 == 0) goto B16;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.GetSelectedIsSkipEvent>(/* … */);
        if (x21 == 0) goto B16;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, w23
        if (ArmCondition.NE) goto B14;
        // cmp w8, w24
        if (ArmCondition.NE) goto B14;
        // cmp w8, w25
        if (ArmCondition.NE) goto B14;
        // cmp w8, w26
        if (ArmCondition.NE) goto B14;
        // cmp w9, w8
        goto B15;

    B14:

    B15:
        return Result();

    B16:
        UnresolvedCall();
    }

    private void Dispose()
    {
        MusicScoreMaker.Ingame.Views.SelectedNoteDataButton.DisposeEventDispatcher(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllListeners);
    }

    private void DisposeEventDispatcher()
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

    private bool IsNoteDataMatch(NoteCategory category, NoteDirection direction, NoteType type, NoteLineType lineType, bool isSkip)
    {
        // cmp w8, w1
        if (ArmCondition.NE) goto B5;
        // cmp w8, w2
        if (ArmCondition.NE) goto B5;
        // cmp w8, w3
        if (ArmCondition.NE) goto B5;
        // cmp w8, w4
        if (ArmCondition.NE) goto B5;
        // cmp w8, w5
        return Result();

    B5:
        return Result();
    }

    public bool IsSameNote(MusicScoreNoteBase selectedNote)
    {
        if (x1 == 0) goto B6;
        // cmp w9, w8
        if (ArmCondition.NE) goto B6;
        // cmp w9, w8
        if (ArmCondition.NE) goto B6;
        // cmp w9, w8
        if (ArmCondition.NE) goto B6;
        // cmp w9, w8
        if (ArmCondition.NE) goto B6;
        // cmp w9, w8
        return Result();

    B6:
        return Result();
    }

    private void OnClick()
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.SelectedNoteDataButton.PublishEvent);
    }

    private void OnDestroy()
    {
        MusicScoreMaker.Ingame.Views.SelectedNoteDataButton.DisposeEventDispatcher(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllListeners);
    }

    private void OnSetSelectedNoteDataEvent(SetSelectedNoteDataEvent obj)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.SelectedNoteDataButton.UpdateSelectedState);

    B2:
        return;
    }

    private void OnUpdateButtonSelectionState(UpdateButtonSelectionStateEvent obj)
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.SelectedNoteDataButton.UpdateSelectedState);
    }

    private void PublishEvent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B7;
        if (w8 != 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.SetSelectedNoteDataEvent>(/* … */);
        if (x21 == 0) goto B11;
        if (x20 == 0) goto B11;
        goto B10;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.ChangeNoteDataEvent>(/* … */);
        if (x21 == 0) goto B11;
        if (x20 == 0) goto B11;

    B10:
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetData(SelectedNoteDataButton.ButtonType buttonType, NoteCategory noteCategory, NoteDirection noteDirection, NoteType noteTypes, NoteLineType noteLineType, bool isSkip, NoteGroupType groupType)
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.SelectedNoteDataButton.SetSprite);
    }

    public void SetSelected(bool isSelected)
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
        if (x0 == 0) goto B11;
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w0, w19
        if (ArmCondition.EQ) goto B10;
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void SetSprite()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        // cmp w11, #1
        System.String.Concat(/* … */);
        goto B7;

    B4:
        // tst w9, #1
        // cmp w8, #8
        // cmp w20, #0
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetNoteTypeIconSpriteName(/* … */);

    B7:
        if (x8 == 0) goto B23;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B11;
        if (x0 == 0) goto B23;
        AtlasImage.set_SpriteName(/* … */);

    B11:
        if (x0 == 0) goto B23;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;
        goto B22;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B22;

    B16:
        if (x20 == 0) goto B23;
        _ = UnityEngine.Transform.localScale;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ShouldFlipNoteIcon(/* … */);
        // cmp w0, #0

    B21:
        UnityEngine.Transform.set_localScale(/* … */);

    B22:
        return;

    B23:
        UnresolvedCall();
    }

    private void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        MusicScoreMaker.Ingame.Views.SelectedNoteDataButton.SetSprite(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        MusicScoreMaker.Ingame.Views.SelectedNoteDataButton.SetupEventDispatcher(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.SelectedNoteDataButton.UpdateSelectedState);
    }

    private void SetupEventDispatcher()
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

    private void UpdateSelectedState()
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
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.GetIsEventSettingModeEvent>(/* … */);
        if (x21 == 0) goto B14;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B13;

    B9:
        if (w8 == 0) goto B11;
        MusicScoreMaker.Ingame.Views.SelectedNoteDataButton.CheckSelectedStateForChange(/* … */);
        goto B12;

    B11:
        MusicScoreMaker.Ingame.Views.SelectedNoteDataButton.CheckSelectedStateForSetSelected(/* … */);

    B12:

    B13:
        MusicScoreMaker.Ingame.Views.SelectedNoteDataButton.SetSelected(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

}
