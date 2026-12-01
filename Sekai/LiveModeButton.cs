// Sekai.LiveModeButton
namespace Sekai;

class LiveModeButton
{
    public LiveModeButton()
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
        // Generated implementations: 1, 4 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B5:
        UnresolvedCall();
    }

    public LiveSettingData.LiveModeType Get()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private LiveSettingData.LiveModeType GetPriorityLiveModeType(MasterMusic masterMusic)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        _ = MasterMusic.Categories;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        _ = MasterMusic.Categories;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w0, #0

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    private void InitializeLiveMode(MasterMusicAll nextMusicAll, bool isCheckParameter)
    {
        // Generated implementations: 4, 72 bytes total.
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
        LiveSettingData.LoadFromStorage(/* … */);
        if (w21 == 0) goto B9;
        if (x9 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x20 == 0) goto B88;
        // cmp w9, w10
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B88;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B87;

    B9:
        UnresolvedCall();
        LiveSettingData.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B88;
        UnresolvedCall();
        if (w0 == 0) goto B13;
        // cmp w2, #1
        if (ArmCondition.LT) goto B14;
        System.Array.Clear(/* … */);
        goto B14;

    B13:

    B14:
        if (x0 == 0) goto B88;
        UnresolvedCall();
        if (x8 == 0) goto B88;
        if (x0 == 0) goto B88;
        _ = MasterMusic.Categories;
        if (x0 == 0) goto B88;
        // cmp w8, #1
        if (ArmCondition.LT) goto B43;
        goto B22;

    B20:
        UnresolvedCall();

    B21:
        // cmp x24, x8
        if (ArmCondition.GE) goto B43;

    B22:
        // cmp w8, #4
        if (ArmCondition.EQ) goto B35;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B31;
        if (w8 != 0) goto B21;
        if (x8 == 0) goto B88;
        if (w8 == 0) goto B39;
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        if (x0 == 0) goto B88;
        goto B20;

    B31:
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        if (x0 == 0) goto B88;
        goto B20;

    B35:
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        if (x0 == 0) goto B88;
        goto B20;

    B39:
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        if (x0 == 0) goto B88;
        goto B20;

    B43:
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        if (x23 != 0) goto B49;
        if (w9 != 0) goto B48;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B49:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();

    B51:
        if (x8 == 0) goto B88;
        if (x0 == 0) goto B88;
        // cmp w8, #1
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B88;
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B58;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 != 0) goto B84;
        goto B88;

    B58:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B88;
        if (x8 == 0) goto B88;
        // cmp w8, #2
        if (ArmCondition.LO) goto B71;
        if (ArmCondition.EQ) goto B72;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B72;
        UnresolvedCall();
        if (x8 == 0) goto B88;
        UnresolvedCall();
        if (x23 == 0) goto B88;
        if (x0 == 0) goto B67;
        UnresolvedCall();
        if (x0 == 0) goto B90;

    B67:
        if (w8 == 0) goto B89;
        UnresolvedCall();
        if (w8 != 0) goto B70;
        UnresolvedCall();

    B70:
        CP.LogUtility.LogError(/* … */);
        goto B72;

    B71:

    B72:
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B76;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 != 0) goto B84;
        goto B88;

    B76:
        if (w8 == 0) goto B80;
        if (x21 == 0) goto B81;

    B78:
        if (x20 != 0) goto B84;
        goto B88;

    B80:
        UnresolvedCall();
        if (x21 != 0) goto B78;

    B81:
        if (w9 != 0) goto B83;
        UnresolvedCall();

    B83:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B88;

    B84:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        LiveSettingData.GetLiveModeTextKey(/* … */);
        if (x19 == 0) goto B88;
        UI.CustomTextMesh.SetWordingText(/* … */);

    B87:
        return;

    B88:
        UnresolvedCall();

    B89:
        UnresolvedCall();

    B90:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void InitializeMode(MasterMusicAll musicAll, bool isMvOnly)
    {
        // Generated implementations: 3, 60 bytes total.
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
        UnresolvedCall();
        LiveSettingData.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B61;
        UnresolvedCall();
        if (w0 == 0) goto B36;
        // cmp w2, #1
        if (ArmCondition.LT) goto B6;
        System.Array.Clear(/* … */);

    B6:
        if ((w23 & (1UL << 0)) == 0) goto B37;

    B7:
        if (x24 == 0) goto B61;
        if (x0 == 0) goto B61;
        _ = MasterMusic.Categories;
        if (x0 == 0) goto B61;
        // cmp w8, #1
        if (ArmCondition.LT) goto B39;
        goto B15;

    B13:
        UnresolvedCall();

    B14:
        // cmp x24, x8
        if (ArmCondition.GE) goto B39;

    B15:
        // cmp w8, #4
        if (ArmCondition.EQ) goto B28;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B24;
        if (w8 != 0) goto B14;
        if (x8 == 0) goto B61;
        if (w8 == 0) goto B32;
        if (x0 == 0) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        if (x0 == 0) goto B61;
        goto B13;

    B24:
        if (x0 == 0) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        if (x0 == 0) goto B61;
        goto B13;

    B28:
        if (x0 == 0) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        if (x0 == 0) goto B61;
        goto B13;

    B32:
        if (x0 == 0) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        if (x0 == 0) goto B61;
        goto B13;

    B36:
        if ((w23 & (1UL << 0)) != 0) goto B7;

    B37:
        if (x0 == 0) goto B61;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B39:
        if (w8 == 0) goto B42;
        if (x24 != 0) goto B46;
        goto B43;

    B42:
        UnresolvedCall();
        if (x24 != 0) goto B46;

    B43:
        if (w9 != 0) goto B45;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B46:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();

    B48:
        if (x8 == 0) goto B61;
        if (x0 == 0) goto B61;
        // cmp w8, #1
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B61;
        if (x0 == 0) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B55;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        goto B58;

    B55:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        LiveModeButton.GetPriorityLiveModeType(/* … */);
        if (x22 == 0) goto B61;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);

    B58:
        if (x0 == 0) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        LiveSettingData.GetLiveModeTextKey(/* … */);
        if (x19 == 0) goto B61;
        UI.CustomTextMesh.SetWordingText(/* … */);
        return;

    B61:
        UnresolvedCall();
    }

    public void RefreshChangeButtonEnabled()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        // cmp w8, #1
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    public LiveSettingData.LiveModeType SaveChanges()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        // cmp w20, #4
        if (ArmCondition.EQ) goto B9;
        AutoLiveUtility.IsCreatedConsecutiveAutoLiveData(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        LiveSettingData.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B10;
        LiveSettingData.SaveToStorage(/* … */);

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public void SelectLiveMode(LiveSettingData.LiveModeType liveModeType)
    {
        // Generated implementations: 1, 16 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B10;
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        LiveSettingData.GetLiveModeTextKey(/* … */);
        if (x20 == 0) goto B10;
        UI.CustomTextMesh.SetWordingText(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void SetChangeButtonEnabled(bool enabled)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    public void Setup(MasterMusicAll musicAll, bool isMVOnly)
    {
        TailCall(Sekai.LiveModeButton.InitializeMode);
    }

    public void SetupLiveMode(MasterMusicAll musicAll, bool isCheckParameter = false)
    {
        TailCall(Sekai.LiveModeButton.InitializeLiveMode);
    }

    private void UpdateMode()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        LiveSettingData.GetLiveModeTextKey(/* … */);
        if (x20 == 0) goto B5;
        UI.CustomTextMesh.SetWordingText(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

}
