// Sekai.DifficultySelectContent
namespace Sekai;

class DifficultySelectContent
{
    public DifficultySelectContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void ApplyAllowedDifficulties()
    {
        if (x1 == 0) goto B5;
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        DifficultySelect.DisableDisallowed(/* … */);
        TailCall(Sekai.DifficultySelectContent.SetEnabledChangeModeButton);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B5:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        // cmp x23, x8
        if (ArmCondition.LT) goto B5;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void ChangeViewMode()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        MasterMusicAllModel.GetDefaultDifficulty(/* … */);

    B4:
        if (w8 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        goto B8;

    B7:

    B8:

    B9:
        DifficultySelectContent.Refresh(/* … */);
        if (x0 == 0) goto B12;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B14;

    B12:
        if (x8 == 0) goto B17;
        CallIndirect(x9);

    B14:
        if (x0 != 0) goto B16;
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B25;
        // cmp w1, #1
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        CP.LogUtility.LogException(/* … */);
        goto B9;

    B24:
        UnresolvedCall();
        UnresolvedCall();

    B25:
        goto B26;

    B26:
        goto B28;
        UnresolvedCall();

    B28:
        // cmp w1, w8
        if (ArmCondition.NE) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        goto B9;

    B31:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ConfirmDifficulty(MusicDifficulty musicDifficulty)
    {
        if (x0 == 0) goto B2;
        DifficultySelect.ConfirmDifficulty(/* … */);
        TailCall(Sekai.DifficultySelectContent.SetEnabledChangeModeButton);

    B2:
        UnresolvedCall();
    }

    public void ConfirmDifficulty(MusicDifficulty[] musicDifficulties)
    {
        if (x0 == 0) goto B2;
        DifficultySelect.ConfirmDifficulty(/* … */);
        TailCall(Sekai.DifficultySelectContent.SetEnabledChangeModeButton);

    B2:
        UnresolvedCall();
    }

    public void Refresh(MusicDifficulty defaultDifficulty)
    {
        if (x0 == 0) goto B11;
        _ = MasterMusicAllModel.Id;
        DifficultySelectContent.SetMusicData(/* … */);
        DifficultySelectContent.SetupViewMode(/* … */);
        if (x1 == 0) goto B8;

    B5:
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B9;
        DifficultySelect.DisableDisallowed(/* … */);
        TailCall(Sekai.DifficultySelectContent.SetEnabledChangeModeButton);

    B11:
        DifficultySelectContent.SetupEmpty(/* … */);
        DifficultySelectContent.SetupViewMode(/* … */);
        if (x1 != 0) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void SelectDifficulty(MusicDifficulty musicDifficulty)
    {
        if (x0 == 0) goto B2;
        DifficultySelect.SelectDifficulty(/* … */);
        TailCall(Sekai.DifficultySelectContent.SetEnabledChangeModeButton);

    B2:
        UnresolvedCall();
    }

    private void SetActiveChangeModeButton(bool isActive)
    {
        if (x20 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        UI.CustomButton.SetActive(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void SetDefaultDifficulty(MusicDifficulty defaultDifficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B6;

    B4:
        Extensions.MusicDifficultyExtensions.IsAppend(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B6:
        return;
    }

    private void SetEnabledChangeModeButton(bool changeModeEnabled)
    {
        // Generated implementations: 2, 72 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<DifficultySelectContent.<>c__DisplayClass33_0>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    private void SetMusicData(int musicId, MusicDifficulty defaultDifficulty)
    {
        if (x0 == 0) goto B7;
        DifficultySelect.Setup(/* … */);
        if (x1 == 0) goto B6;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B7;
        DifficultySelect.DisableDisallowed(/* … */);
        TailCall(Sekai.DifficultySelectContent.SetEnabledChangeModeButton);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void Setup(int musicId, MusicDifficulty defaultDifficulty, MusicDifficulty[] allowedDifficulties, Dictionary<MusicDifficulty, UserCustomMusicScorePublishedResponse> selectMusicScoreDic, Dictionary<MusicDifficulty, List<UserCustomMusicScorePublishedResponse>> selectableMusicScoreListDic)
    {
        // Generated implementations: 2, 228 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B7;
        UI.UIPartsCommonBalloon.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        TailCall(Sekai.DifficultySelectContent.Refresh);

    B7:
        UnresolvedCall();
    }

    public void SetupEmpty(MusicDifficulty musicDifficulty)
    {
        // Generated implementations: 1, 172 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        DifficultySelect.SetupEmpty(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        if (x19 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B7:
        if (x0 == 0) goto B10;
        UI.CustomButton.SetActive(/* … */);
        // cmp x20, x8
        if (ArmCondition.LT) goto B7;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void SetupShuffleView(MusicDifficulty musicDifficulty)
    {
        if (x0 == 0) goto B7;
        DifficultySelect.SetupEmpty(/* … */);
        if (x19 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B4:
        if (x0 == 0) goto B7;
        UI.CustomButton.SetActive(/* … */);
        // cmp x20, x8
        if (ArmCondition.LT) goto B4;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void SetupViewMode(MusicDifficulty musicDifficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();

    B29:
        Extensions.MusicDifficultyExtensions.IsAppend(/* … */);
        if (w0 == 0) goto B2;
        goto B8;

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B6;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B8;

    B6:
        Extensions.MusicDifficultyExtensions.IsAppend(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B8:
        if (x8 == 0) goto B26;

    B31:
        // cmp x21, x9
        if (ArmCondition.GE) goto B15;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        // cmp x21, x22
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B31;

    B26:
        UnresolvedCall();

    B15:
        if (x0 == 0) goto B34;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0
        // ccmp x8, #0, #4, ne
        if (ArmCondition.NE) goto B38;

    B34:
        if (x0 == 0) goto B39;

    B35:
        _ = MasterMusicAllModel.ExistsAppend;
        if (x0 == 0) goto B40;
        if (w8 == 0) goto B40;
        _ = MasterMusicAllModel.MusicDifficultyCount;
        // cmp w0, #1
        goto B40;

    B38:
        // cmp w8, #0
        if (x0 != 0) goto B35;

    B39:

    B40:
        if (x19 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.LT) goto B25;

    B23:
        if (x0 == 0) goto B26;
        UI.CustomButton.SetActive(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B23;

    B25:
        return;
    }

    private void SetupViewRoot()
    {
        if (x8 == 0) goto B6;

    B2:
        // cmp w20, w9
        if (ArmCondition.GE) goto B7;
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        // cmp w20, w21
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B2;

    B6:
        UnresolvedCall();

    B7:
        return;
    }

    public void set_OnClickChangeMusicScore(Action<MusicDifficulty> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnClickDifficulty(Action<MusicDifficulty> value)
    {
        TailCall(Unresolved);
    }

}
