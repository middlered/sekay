// Sekai.MusicScoreMaker.Ingame.Views.NoteChangeButtonView
namespace Sekai.MusicScoreMaker.Ingame.Views;

class NoteChangeButtonView
{
    public NoteChangeButtonView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void ClearAllButtons()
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
        if (x0 == 0) goto B39;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B5;

    B4:

    B5:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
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
        if (x20 == 0) goto B37;
        // cmp w8, #1
        if (ArmCondition.LT) goto B30;
        goto B20;

    B19:
        // cmp w21, w8
        if (ArmCondition.GE) goto B30;

    B20:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B23;
        if (w8 != 0) goto B25;
        goto B24;

    B23:
        if (w8 != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if (x22 == 0) goto B36;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();
        goto B19;

    B30:
        UnresolvedCall();
        if (w0 == 0) goto B4;
        // cmp w2, #1
        if (ArmCondition.LT) goto B5;
        System.Array.Clear(/* … */);
        goto B5;

    B33:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B34:
        if (x0 == 0) goto B39;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        return;

    B36:
        UnresolvedCall();
        goto B38;

    B37:
        UnresolvedCall();

    B38:

    B39:
        UnresolvedCall();
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;

    B49:
        // cmp w1, #1
        if (ArmCondition.NE) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B34;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private NoteChangeButtonView.ButtonInfo CreateButtonInfo(NoteVariation variation, NoteGroupType groupType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B34:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B34;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B36:
        return Result();

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B36;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        return Result();

    B14:
        if (x19 == 0) goto B18;
        if (x21 == 0) goto B18;
        MusicScoreMaker.Ingame.Views.SelectedNoteDataButton.SetSprite(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x20 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B18:
        UnresolvedCall();
    }

    private void Dispose()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        MusicScoreMaker.Ingame.Views.NoteChangeButtonView.DisposeEventDispatcher(/* … */);
        MusicScoreMaker.Ingame.Views.NoteChangeButtonView.ClearAllButtons(/* … */);

    B2:
        return;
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

    private void HideCurrentButtons()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B19;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B18;
        if (x0 == 0) goto B20;
        goto B8;

    B7:
        if (x0 == 0) goto B20;

    B8:
        // cmp w20, w8
        if (ArmCondition.GE) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B16;
        if (w8 != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;
        if (x24 == 0) goto B20;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B7;

    B16:
        if (w8 != 0) goto B12;
        goto B11;

    B18:

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    public void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        MusicScoreMaker.Ingame.Views.NoteChangeButtonView.PreGenerateAllButtons(/* … */);
        MusicScoreMaker.Ingame.Views.NoteChangeButtonView.SetupEventDispatcher(/* … */);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    private void OnCriticalFilterChanged(SwitchCriticalFilterEvent eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B19;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B19;
        if (x0 == 0) goto B20;
        goto B9;

    B7:
        UnityEngine.GameObject.SetActive(/* … */);

    B8:
        if (x0 == 0) goto B20;

    B9:
        // cmp w20, w8
        if (ArmCondition.GE) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B17;
        if (w8 != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;
        if (x24 == 0) goto B20;
        MusicScoreMaker.Ingame.Views.NoteChangeButtonView.ShouldShowButton(/* … */);
        if (x0 != 0) goto B7;
        goto B20;

    B17:
        if (w8 != 0) goto B13;
        goto B12;

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        MusicScoreMaker.Ingame.Views.NoteChangeButtonView.DisposeEventDispatcher(/* … */);
        MusicScoreMaker.Ingame.Views.NoteChangeButtonView.ClearAllButtons(/* … */);

    B2:
        return;
    }

    private void OnShowClipboardCacheList(ShowClipboardCacheListEvent eventData)
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.NoteChangeButtonView.HideCurrentButtons);
    }

    private void OnShowNoteChangeButtons(ShowNoteChangeButtonsEvent eventData)
    {
        if (x1 == 0) goto B2;
        MusicScoreMaker.Ingame.Views.NoteChangeButtonView.SetSelectNote(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.NoteChangeButtonView.ShowButtonsForGroupType);

    B2:
        UnresolvedCall();
    }

    private void PreGenerateAllButtons()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w9 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B27;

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
        if (w9 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B27;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;

    B10:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        if (x20 == 0) goto B28;
        // cmp w8, #1
        if (ArmCondition.LT) goto B27;

    B13:
        MusicScoreMaker.Ingame.Utilities.NoteGroupUtility.GetAvailableVariations(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B28;
        // cmp w8, #1
        if (x22 == 0) goto B21;
        if (ArmCondition.LT) goto B25;
        goto B18;

    B17:
        // cmp w24, w8
        if (ArmCondition.GE) goto B25;

    B18:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        MusicScoreMaker.Ingame.Views.NoteChangeButtonView.CreateButtonInfo(/* … */);
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B17;

    B21:
        if (ArmCondition.LT) goto B25;

    B23:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        MusicScoreMaker.Ingame.Views.NoteChangeButtonView.CreateButtonInfo(/* … */);
        if (x0 != 0) goto B28;
        // cmp w24, w8
        if (ArmCondition.LT) goto B23;

    B25:
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp x26, x8
        if (ArmCondition.LT) goto B13;

    B27:
        return;

    B28:
        UnresolvedCall();
    }

    private void SetSelectNote(MusicScoreNoteBase[] eventDataSelectedNotes)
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
        if (x0 == 0) goto B68;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B159:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B59;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B160;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B160;

    B9:
        UnresolvedCall();

    B160:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B161;

    B13:
        if ((w9 & (1UL << 0)) != 0) goto B161;

    B14:
        UnresolvedCall();

    B161:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B66;
        // cmp w8, #1
        if (x19 == 0) goto B44;
        if (ArmCondition.LT) goto B159;
        goto B163;

    B162:
        // cmp w22, w8
        if (ArmCondition.GE) goto B159;

    B163:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B25;
        if (w8 != 0) goto B27;
        goto B26;

    B25:
        if (w8 != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B162;
        if (x24 == 0) goto B63;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B162;
        // cmp w8, #1
        if (ArmCondition.LT) goto B148;
        if (x23 == 0) goto B40;
        goto B168;

    B167:
        // cmp x9, x8
        if (ArmCondition.EQ) goto B176;

    B168:
        if (x12 == 0) goto B167;
        // cmp w14, w13
        if (ArmCondition.NE) goto B167;
        // cmp w14, w13
        if (ArmCondition.NE) goto B167;
        // cmp w14, w13
        if (ArmCondition.NE) goto B167;
        // cmp w14, w13
        if (ArmCondition.NE) goto B167;
        // cmp w13, w12
        if (ArmCondition.NE) goto B167;
        goto B177;

    B40:
        if (x10 != 0) goto B62;
        if (ArmCondition.NE) goto B40;

    B148:

    B176:
        if (x23 == 0) goto B64;

    B177:
        if ((w8 & (1UL << 0)) != 0) goto B179;
        UnresolvedCall();

    B179:
        if (w8 != 0) goto B181;
        UnresolvedCall();

    B181:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B162;
        if (x0 == 0) goto B64;
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w8, w0
        if (ArmCondition.EQ) goto B162;
        if (x0 == 0) goto B64;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B162;

    B44:
        if (ArmCondition.LT) goto B159;
        goto B187;

    B186:
        // cmp w22, w8
        if (ArmCondition.GE) goto B159;

    B187:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B50;
        if (w8 != 0) goto B52;
        goto B51;

    B50:
        if (w8 != 0) goto B52;

    B51:
        UnresolvedCall();

    B52:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B186;
        if (x24 == 0) goto B63;
        if (w8 != 0) goto B56;
        UnresolvedCall();

    B56:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B186;
        if (x23 == 0) goto B65;
        if ((w8 & (1UL << 0)) != 0) goto B192;
        UnresolvedCall();

    B192:
        if (w8 != 0) goto B194;
        UnresolvedCall();

    B194:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B186;
        if (x0 == 0) goto B65;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B186;
        if (x0 == 0) goto B65;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B186;

    B59:

    B60:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B69;
        return;

    B62:
        UnresolvedCall();
        goto B67;

    B63:
        UnresolvedCall();
        goto B67;

    B64:
        UnresolvedCall();
        goto B67;

    B65:
        UnresolvedCall();
        goto B67;

    B66:
        UnresolvedCall();

    B67:

    B68:
        UnresolvedCall();

    B69:
        UnresolvedCall();
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;

    B89:
        // cmp w1, #1
        if (ArmCondition.NE) goto B91;
        UnresolvedCall();
        UnresolvedCall();
        goto B60;

    B91:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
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

    private bool ShouldShowButton(NoteVariation variation, NoteGroupType groupType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #5
        if (ArmCondition.EQ) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.IsCriticalFilterEnabledEvent>(/* … */);
        if (x21 == 0) goto B9;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;

    B5:
        if (x19 == 0) goto B9;
        // cmp w8, #1
        return Result();

    B7:
        if (x19 == 0) goto B9;
        // cmp w8, #1
        return Result();

    B9:
        UnresolvedCall();
    }

    private void ShowButtonsForGroupType(NoteGroupType groupType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, w19
        if (ArmCondition.EQ) goto B20;
        MusicScoreMaker.Ingame.Views.NoteChangeButtonView.HideCurrentButtons(/* … */);
        if (w19 == 0) goto B20;
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B20;
        if (x0 == 0) goto B21;
        goto B9;

    B8:
        if (x0 == 0) goto B21;

    B9:
        // cmp w21, w8
        if (ArmCondition.GE) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x25 == 0) goto B17;
        if (w8 != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;
        if (x25 == 0) goto B21;
        MusicScoreMaker.Ingame.Views.NoteChangeButtonView.ShouldShowButton(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B8;

    B17:
        if (w8 != 0) goto B13;
        goto B12;

    B19:

    B20:
        return;

    B21:
        UnresolvedCall();
    }

}
