// Sekai.VirtualLiveDebugSelectDialog
namespace Sekai;

class VirtualLiveDebugSelectDialog
{
    public VirtualLiveDebugSelectDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private void MusicSelectionRefresh()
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
        if (x0 == 0) goto B49;
        _ = UnityEngine.UI.Dropdown.options;
        if (x0 == 0) goto B49;
        UnresolvedCall();
        if (w0 == 0) goto B7;
        // cmp w2, #1
        if (ArmCondition.LT) goto B8;
        System.Array.Clear(/* … */);
        goto B8;

    B7:

    B8:
        UnresolvedCall();
        CallConstructor<UnityEngine.UI.Dropdown.OptionData>(/* … */);
        UnresolvedCall();
        _ = VirtualLiveDebugSelectDialog.FilteredMasterMusicAll;
        if (x0 == 0) goto B49;
        if (x9 == 0) goto B62;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B11;

    B62:
        UnresolvedCall();
        goto B63;

    B14:

    B63:
        CallIndirect(x9);

    B16:
        if (x20 == 0) goto B44;
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        goto B23;

    B22:

    B23:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if (x20 == 0) goto B45;
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        goto B31;

    B30:

    B31:
        CallIndirect(x8);
        if (x0 == 0) goto B47;
        if (x8 == 0) goto B46;
        UnresolvedCall();
        CallConstructor<UnityEngine.UI.Dropdown.OptionData>(/* … */);
        UnresolvedCall();
        goto B16;

    B34:
        if (x20 == 0) goto B42;

    B35:
        if (x9 == 0) goto B39;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B37;

    B39:
        UnresolvedCall();
        goto B41;

    B40:

    B41:
        CallIndirect(x8);

    B42:
        if (x19 != 0) goto B50;
        return;

    B44:
        UnresolvedCall();
        goto B48;

    B45:
        UnresolvedCall();
        goto B48;

    B46:
        UnresolvedCall();
        goto B48;

    B47:
        UnresolvedCall();

    B48:

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;

    B64:
        // cmp w1, #1
        if (ArmCondition.NE) goto B66;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B35;
        goto B42;

    B66:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnClickAfterLiveShortCutButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnityEngine.UI.InputField.set_text(/* … */);
        TailCall(Sekai.VirtualLiveDebugSelectDialog.OnClickSearchButton);

    B4:
        UnresolvedCall();
    }

    private void OnClickBirthdayShortCutButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnityEngine.UI.InputField.set_text(/* … */);
        TailCall(Sekai.VirtualLiveDebugSelectDialog.OnClickSearchButton);

    B4:
        UnresolvedCall();
    }

    private void OnClickSearchButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        UnityEngine.PlayerPrefs.SetString(/* … */);
        if (x8 == 0) goto B5;
        UnityEngine.PlayerPrefs.SetString(/* … */);
        UnityEngine.PlayerPrefs.Save(/* … */);
        VirtualLiveDebugSelectDialog.MusicSelectionRefresh(/* … */);
        TailCall(Sekai.VirtualLiveDebugSelectDialog.VirtualLiveSelectionRefresh);

    B5:
        UnresolvedCall();
    }

    private void OnMusicDropDownValueChanged(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B4;
        _ = VirtualLiveDebugSelectDialog.FilteredMasterMusicAll;
        System.Linq.Enumerable.ElementAt<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        VirtualLiveDebugSelectDialog.MusicSelectionRefresh(/* … */);
        VirtualLiveDebugSelectDialog.VirtualLiveSelectionRefresh(/* … */);
        return;

    B4:
        TailCall(Unresolved);
    }

    private void OnVirtualLiveDropDownValueChanged(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = VirtualLiveDebugSelectDialog.FilteredMasterVirtualLives;
        System.Linq.Enumerable.ElementAt<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        return;
    }

    private void Refresh()
    {
        VirtualLiveDebugSelectDialog.MusicSelectionRefresh(/* … */);
        TailCall(Sekai.VirtualLiveDebugSelectDialog.VirtualLiveSelectionRefresh);
    }

    public void Setup(MasterVirtualLive[] master, MasterMusicAll[] musicAll)
    {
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

    B26:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B23;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B23;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B23;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B23;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x23 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;

    B13:
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B23;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        // cmp w24, w8
        if (ArmCondition.LT) goto B13;

    B16:
        UnityEngine.PlayerPrefs.HasKey(/* … */);
        if (w0 == 0) goto B19;
        UnityEngine.PlayerPrefs.GetString(/* … */);
        if (x20 == 0) goto B23;
        UnityEngine.UI.InputField.set_text(/* … */);

    B19:
        UnityEngine.PlayerPrefs.HasKey(/* … */);
        if (w0 == 0) goto B22;
        UnityEngine.PlayerPrefs.GetString(/* … */);
        if (x20 == 0) goto B23;
        UnityEngine.UI.InputField.set_text(/* … */);

    B22:
        VirtualLiveDebugSelectDialog.MusicSelectionRefresh(/* … */);
        TailCall(Sekai.VirtualLiveDebugSelectDialog.VirtualLiveSelectionRefresh);

    B23:
        UnresolvedCall();
    }

    private void VirtualLiveSelectionRefresh()
    {
        // Generated implementations: 1, 420 bytes total.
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
        if (x0 == 0) goto B27;
        _ = UnityEngine.UI.Dropdown.options;
        if (x0 == 0) goto B27;
        UnresolvedCall();
        if (w0 == 0) goto B7;
        // cmp w2, #1
        if (ArmCondition.LT) goto B8;
        System.Array.Clear(/* … */);
        goto B8;

    B7:

    B8:
        _ = VirtualLiveDebugSelectDialog.FilteredMasterVirtualLives;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;

    B11:
        if (x8 == 0) goto B27;
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.UI.Dropdown.OptionData>(/* … */);
        UnresolvedCall();
        // cmp w24, w8
        if (ArmCondition.LT) goto B11;

    B13:
        if (w8 == 0) goto B16;
        if (x21 != 0) goto B20;
        goto B17;

    B16:
        UnresolvedCall();
        if (x21 != 0) goto B20;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B20:
        System.Array.FindIndex<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B27;
        UnityEngine.UI.Dropdown.set_value(/* … */);
        if ((w21 & (1UL << 31)) == 0) goto B25;
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();

    B25:
        if (x0 == 0) goto B27;
        UnityEngine.UI.Dropdown.RefreshShownValue(/* … */);
        return;

    B27:
        UnresolvedCall();
    }

    private IEnumerable<MasterMusicAll> get_FilteredMasterMusicAll()
    {
        // Generated implementations: 3, 104 bytes total.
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
        if (x8 == 0) goto B20;
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B7;
        if (w8 == 0) goto B10;
        if (x20 != 0) goto B19;
        goto B11;

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B14;
        if (x20 != 0) goto B19;
        goto B15;

    B10:
        UnresolvedCall();
        if (x20 != 0) goto B19;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B18;

    B14:
        UnresolvedCall();
        if (x20 != 0) goto B19;

    B15:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B18:
        UnresolvedCall();

    B19:
        TailCall(System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>);

    B20:
        UnresolvedCall();
    }

    private IEnumerable<MasterVirtualLive> get_FilteredMasterVirtualLives()
    {
        // Generated implementations: 5, 864 bytes total.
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
        if (x8 == 0) goto B15;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);

    B5:
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);

    B7:
        if (w8 == 0) goto B10;
        if (x20 != 0) goto B14;
        goto B11;

    B10:
        UnresolvedCall();
        if (x20 != 0) goto B14;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B14:
        TailCall(System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>);

    B15:
        UnresolvedCall();
    }

    public static MasterVirtualLive get_SelectedVirtualLive()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    private static void set_SelectedVirtualLive(MasterVirtualLive value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        TailCall(Unresolved);
    }

}
