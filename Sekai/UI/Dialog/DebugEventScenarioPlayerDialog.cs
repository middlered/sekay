// Sekai.UI.Dialog.DebugEventScenarioPlayerDialog
namespace Sekai.UI.Dialog;

class DebugEventScenarioPlayerDialog
{
    public DebugEventScenarioPlayerDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<ScenarioDebugData>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private void FilterFreeWord(string word)
    {
        // Generated implementations: 1, 44 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        if (x20 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        goto B6;

    B5:

    B6:
        UnresolvedCall();
        TailCall(Sekai.UI.Dialog.DebugEventScenarioPlayerDialog.RefreshEventDropDown);

    B7:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        // Generated implementations: 1, 152 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Common2ButtonDialog.OnClickOK(/* … */);
        UI.Dialog.DebugEventScenarioPlayerDialog.SetSelectedScenario(/* … */);
        if (x8 == 0) goto B11;
        if (w8 == 0) goto B6;
        if (x22 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x22 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B10:
        ScenarioUtility.PlayScenario(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    private void OnSelectEventStory(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B7;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterEventStoryFromEventId(/* … */);
        if (x0 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterPairStoryEpisodesByEventStoryId(/* … */);
        if (x0 == 0) goto B17;
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);

    B17:
        UI.Dialog.DebugEventScenarioPlayerDialog.RefreshEpisodesDropDown(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private void RefreshEpisodesDropDown(List<IMasterStoryEpisode> master)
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
        if (x0 == 0) goto B52;
        _ = UnityEngine.UI.Dropdown.options;
        if (x0 == 0) goto B52;
        UnresolvedCall();
        if (w0 == 0) goto B7;
        // cmp w2, #1
        if (ArmCondition.LT) goto B18;
        System.Array.Clear(/* … */);
        goto B18;

    B7:

    B18:
        if (x21 == 0) goto B52;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B48;
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B25;

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B15:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B51;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        CallIndirect(x8);
        // cmp w0, #6
        if (ArmCondition.NE) goto B38;
        if (w9 == 0) goto B37;

    B35:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B35;

    B37:
        UnresolvedCall();
        goto B44;

    B38:
        if (w9 == 0) goto B42;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B40;

    B42:
        UnresolvedCall();
        goto B46;

    B43:

    B44:
        CallIndirect(x8);
        System.String.Concat(/* … */);
        goto B47;

    B45:

    B46:
        CallIndirect(x8);

    B47:
        UnresolvedCall();
        CallConstructor<UnityEngine.UI.Dropdown.OptionData>(/* … */);
        UnresolvedCall();
        goto B20;

    B48:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        if (x0 == 0) goto B52;
        UnityEngine.UI.Dropdown.SetValueWithoutNotify(/* … */);
        if (x0 == 0) goto B52;
        UnityEngine.UI.Dropdown.RefreshShownValue(/* … */);
        return;

    B51:
        UnresolvedCall();

    B52:
        UnresolvedCall();
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;

    B59:
        // cmp w1, #1
        if (ArmCondition.NE) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();

    B62:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void RefreshEventDropDown(List<MasterEvent> master)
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
        if (x0 == 0) goto B22;
        _ = UnityEngine.UI.Dropdown.options;
        if (x0 == 0) goto B22;
        UnresolvedCall();
        if (w0 == 0) goto B7;
        // cmp w2, #1
        if (ArmCondition.LT) goto B8;
        System.Array.Clear(/* … */);
        goto B8;

    B7:

    B8:
        if (x21 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B10:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B29:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<UnityEngine.UI.Dropdown.OptionData>(/* … */);
        UnresolvedCall();
        goto B10;

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B19:
        if (x0 == 0) goto B22;
        UnityEngine.UI.Dropdown.RefreshShownValue(/* … */);
        UI.Dialog.DebugEventScenarioPlayerDialog.OnSelectEventStory(/* … */);
        return;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        goto B30;
        goto B30;
        goto B30;

    B30:
        // cmp w1, #1
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B19;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetSelectedScenario()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        if (x9 == 0) goto B15;
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B15;
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B32;
        goto B15;

    B31:
        CallIndirect(x8);
        if (x21 == 0) goto B15;

    B32:
        UnresolvedCall();
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        CallIndirect(x8);
        if (w9 != 0) goto B37;

    B19:
        UnresolvedCall();

    B37:
        AssetBundleNames.GetEventStoryVoiceBundleName(/* … */);
        if (x21 == 0) goto B15;
        UnresolvedCall();
        if (x22 == 0) goto B15;
        AssetBundleNames.GetEventStoryScenarioName(/* … */);
        if (x19 == 0) goto B15;
        UnresolvedCall();
        return;

    B39:
        CallIndirect(x8);
        if (w9 != 0) goto B37;
        goto B19;

    B15:
        UnresolvedCall();
    }

    public void Setup()
    {
        // Generated implementations: 3, 712 bytes total.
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
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterEvents(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UI.Dialog.DebugEventScenarioPlayerDialog.RefreshEventDropDown(/* … */);
        if (x8 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B10:
        UnresolvedCall();
    }

}
