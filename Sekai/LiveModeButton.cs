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

    private void BuildAvailableModes(MasterMusicAll targetMusicAll, int musicVocalId, bool includesLow)
    {
        // Generated implementations: 1, 8 bytes total.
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
        if (x21 == 0) goto B61;
        UnresolvedCall();
        if (w0 == 0) goto B8;
        // cmp w2, #1
        if (ArmCondition.LT) goto B6;
        System.Array.Clear(/* … */);

    B6:
        if (w23 != 0) goto B9;
        goto B11;

    B8:
        if (w23 == 0) goto B11;

    B9:
        if (x0 == 0) goto B61;
        UnresolvedCall();

    B11:
        if (x22 == 0) goto B61;
        if (x0 == 0) goto B61;
        _ = MasterMusic.Categories;
        if (x0 == 0) goto B61;
        // cmp w8, #1
        if (ArmCondition.LT) goto B44;
        goto B18;

    B16:
        UnresolvedCall();

    B17:
        // cmp x28, x8
        if (ArmCondition.GE) goto B44;

    B18:
        // cmp w8, #4
        if (ArmCondition.EQ) goto B31;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B27;
        if (w8 != 0) goto B17;
        if (x8 == 0) goto B61;
        if (w8 == 0) goto B40;
        if (x0 == 0) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (x0 == 0) goto B61;
        goto B16;

    B27:
        if (x8 == 0) goto B61;
        if (w8 == 0) goto B35;
        MusicUtility.HasCommonMusicCategory(/* … */);
        if (w0 == 0) goto B17;
        goto B36;

    B31:
        if (x0 == 0) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (x0 == 0) goto B61;
        goto B16;

    B35:
        UnresolvedCall();
        MusicUtility.HasCommonMusicCategory(/* … */);
        if (w0 == 0) goto B17;

    B36:
        if (x0 == 0) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (x0 == 0) goto B61;
        goto B16;

    B40:
        if (x0 == 0) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (x0 == 0) goto B61;
        goto B16;

    B44:
        // cmp w23, #1
        if (ArmCondition.LT) goto B50;
        if (x0 == 0) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B50;
        if (x8 == 0) goto B61;
        if (w9 == 0) goto B57;
        MusicUtility.HasVocalSpecificMusicCategory(/* … */);
        if (w0 != 0) goto B58;

    B50:
        if (w8 != 0) goto B52;

    B51:
        UnresolvedCall();

    B52:
        if (x21 != 0) goto B56;
        if (w9 != 0) goto B55;
        UnresolvedCall();

    B55:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B56:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;

    B57:
        UnresolvedCall();
        MusicUtility.HasVocalSpecificMusicCategory(/* … */);
        if (w0 == 0) goto B50;

    B58:
        if (x0 == 0) goto B61;
        UnresolvedCall();
        if (w8 != 0) goto B52;
        goto B51;

    B61:
        UnresolvedCall();
    }

    private bool CanRestoreDisplayMode(bool shouldKeepDisplayMode, Nullable<LiveSettingData.LiveModeType> displayMode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x19 == 0) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    private bool CanSelectPriorityMode(LiveSettingData.LiveModeType priorityMode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B6;
        // cmp w20, #2
        if (ArmCondition.NE) goto B7;
        return Result();

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private bool CanSkipReSetup(MasterMusicAll nextMusicAll, int musicVocalId, LiveSettingData nextSettings, bool isCheckParameter)
    {
        if (w4 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x1 == 0) goto B9;
        // cmp w8, w9
        if (ArmCondition.NE) goto B8;
        // cmp w8, w2
        if (ArmCondition.NE) goto B8;
        if (x8 == 0) goto B8;
        if (x3 == 0) goto B9;
        // cmp w8, w9
        return Result();

    B8:
        return Result();

    B9:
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

    private Nullable<LiveSettingData.LiveModeType> GetDisplayModeOrNull()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w1 & (1UL << 31)) != 0) goto B6;
        if (x0 == 0) goto B7;
        // cmp w1, w8
        if (ArmCondition.GE) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        return Result();

    B6:
        return Result();

    B7:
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

    private void InitializeLiveMode(MasterMusicAll nextMusicAll, bool isCheckParameter, int musicVocalId = 0)
    {
        // Generated implementations: 3, 44 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B93:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        LiveSettingData.LoadFromStorage(/* … */);
        if (w23 == 0) goto B98;
        if (x8 == 0) goto B98;
        if (x22 == 0) goto B88;
        // cmp w8, w9
        if (ArmCondition.NE) goto B98;
        // cmp w8, w21
        if (ArmCondition.NE) goto B98;
        if (x8 == 0) goto B98;
        if (x0 == 0) goto B88;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B87;

    B98:
        if ((w8 & (1UL << 0)) != 0) goto B100;
        UnresolvedCall();

    B100:
        if (w23 == 0) goto B107;
        if (x8 == 0) goto B107;
        if (x22 == 0) goto B88;
        // cmp w8, w9
        if (ArmCondition.NE) goto B107;
        // cmp w8, w21
        if (ArmCondition.EQ) goto B107;
        if (x0 == 0) goto B88;
        // cmp w8, #1
        if (ArmCondition.LT) goto B107;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B108;

    B107:

    B108:
        UnresolvedCall();
        LiveSettingData.LoadFromStorage(/* … */);
        UnresolvedCall();
        LiveModeButton.BuildAvailableModes(/* … */);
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
        if ((w25 & (1UL << 0)) != 0) goto B5;
        if (x8 == 0) goto B88;

    B5:
        if (x20 == 0) goto B88;
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B117;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if (w25 == 0) goto B131;
        goto B131;

    B117:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B88;
        // cmp w8, #2
        if (ArmCondition.LO) goto B71;
        if (ArmCondition.EQ) goto B121;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B121;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B88;
        if (x0 == 0) goto B67;
        UnresolvedCall();
        if (x0 == 0) goto B90;

    B67:
        if (w8 == 0) goto B89;
        UnresolvedCall();
        if (w8 != 0) goto B120;
        UnresolvedCall();

    B120:
        CP.LogUtility.LogError(/* … */);
        goto B121;

    B71:

    B121:
        if ((w8 & (1UL << 0)) != 0) goto B72;
        UnresolvedCall();

    B72:
        if (x0 == 0) goto B88;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B126;
        // cmp w22, #2
        if (ArmCondition.NE) goto B127;
        if ((w8 & (1UL << 0)) == 0) goto B127;

    B126:
        if (w8 == 0) goto B80;
        if (x21 == 0) goto B81;

    B78:
        if (x20 != 0) goto B129;
        goto B88;

    B127:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B88;
        goto B130;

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

    B129:

    B130:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);

    B131:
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

    private void InitializeMode(MasterMusicAll musicAll, bool isMvOnly, int musicVocalId = 0, bool shouldKeepDisplayMode = false)
    {
        // Generated implementations: 3, 180 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B66;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B66:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B61;
        UnresolvedCall();
        LiveModeButton.GetDisplayModeOrNull(/* … */);
        UnresolvedCall();
        LiveSettingData.LoadFromStorage(/* … */);
        UnresolvedCall();
        if ((w24 & (1UL << 0)) == 0) goto B75;
        LiveModeButton.BuildAvailableModes(/* … */);
        if (x8 == 0) goto B61;
        if (w9 == 0) goto B81;
        if ((w9 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();
        if (x8 == 0) goto B61;

    B49:
        if (x0 == 0) goto B61;
        // cmp w8, #1
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B61;
        if (x0 == 0) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        LiveModeButton.CanRestoreDisplayMode(/* … */);
        if (w0 == 0) goto B85;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 != 0) goto B86;
        goto B61;

    B75:
        if (x20 == 0) goto B61;
        UnresolvedCall();
        if (w0 == 0) goto B78;
        // cmp w2, #1
        if (ArmCondition.LT) goto B79;
        System.Array.Clear(/* … */);
        if (x0 != 0) goto B84;
        goto B61;

    B78:

    B79:
        if (x0 != 0) goto B84;
        goto B61;

    B81:
        if (x20 == 0) goto B61;
        LiveModeButton.GetPriorityLiveModeType(/* … */);
        LiveSettingData.GetLiveModeTextKey(/* … */);
        if (x21 == 0) goto B61;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B61;

    B84:
        TailCall(UnityEngine.Behaviour.set_enabled);

    B85:
        // cmp w8, #1
        if (ArmCondition.NE) goto B88;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B61;

    B86:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if (x0 != 0) goto B59;
        goto B61;

    B88:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B61;
        LiveModeButton.GetPriorityLiveModeType(/* … */);
        if (x21 == 0) goto B61;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if (x0 == 0) goto B61;

    B59:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        LiveSettingData.GetLiveModeTextKey(/* … */);
        if (x19 == 0) goto B61;
        UI.CustomTextMesh.SetWordingText(/* … */);
        return;

    B61:
        UnresolvedCall();
    }

    private bool IsSameLiveMode(LiveSettingData nextSettings)
    {
        if (x8 == 0) goto B3;
        if (x1 == 0) goto B4;
        // cmp w8, w9
        return Result();

    B3:
        return Result();

    B4:
        UnresolvedCall();
    }

    private bool IsSameMusic(MasterMusicAll nextMusicAll)
    {
        if (x8 == 0) goto B3;
        if (x1 == 0) goto B4;
        // cmp w8, w9
        return Result();

    B3:
        return Result();

    B4:
        UnresolvedCall();
    }

    private bool IsSameVocal(int musicVocalId)
    {
        // cmp w8, w1
        return Result();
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

    public void Setup(MasterMusicAll musicAll, bool isMVOnly, int musicVocalId = 0, bool shouldKeepDisplayMode = false)
    {
        TailCall(Sekai.LiveModeButton.InitializeMode);
    }

    public void SetupLiveMode(MasterMusicAll musicAll, bool isCheckParameter = false, int musicVocalId = 0)
    {
        TailCall(Sekai.LiveModeButton.InitializeLiveMode);
    }

    private bool ShouldKeepDisplayMode(MasterMusicAll nextMusicAll, int musicVocalId, bool isCheckParameter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w22 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x21 == 0) goto B10;
        // cmp w8, w9
        if (ArmCondition.NE) goto B7;
        // cmp w8, w20
        if (ArmCondition.NE) goto B8;

    B7:
        return Result();

    B8:
        if (x8 == 0) goto B10;
        // cmp w8, #0
        return Result();

    B10:
        UnresolvedCall();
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
