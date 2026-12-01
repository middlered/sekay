// Sekai.DifficultySelect
namespace Sekai;

class DifficultySelect
{
    public DifficultySelect()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ConfirmDifficulty(MusicDifficulty musicDifficulty)
    {
        if (x22 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;
        goto B4;

    B11:
        CallIndirect(x9);

    B12:
        // cmp w23, w8
        if (ArmCondition.GE) goto B9;

    B4:
        if (x21 == 0) goto B10;
        // cmp w8, w20
        if (ArmCondition.NE) goto B11;
        DifficultySelectButtonBase.SetSelected(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B12;
        if (x0 == 0) goto B10;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B12;

    B9:
        TailCall(Sekai.DifficultySelect.DisableDisallowed);

    B10:
        UnresolvedCall();
    }

    public void ConfirmDifficulty(MusicDifficulty[] musicDifficulties)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        goto B6;

    B13:
        DifficultySelectButtonBase.SetSelected(/* … */);
        // cmp w23, w8
        if (ArmCondition.GE) goto B11;

    B6:
        if (x21 == 0) goto B12;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B13;
        CallIndirect(x9);
        // cmp w23, w8
        if (ArmCondition.LT) goto B6;

    B11:
        DifficultySelect.DisableDisallowed(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    public void DisableChangeMusicScoreBalloonButton()
    {
        if (x19 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        goto B5;

    B3:
        UnityEngine.Behaviour.set_enabled(/* … */);

    B4:
        // cmp w20, w8
        if (ArmCondition.GE) goto B11;

    B5:
        if (x22 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B4;
        if (x0 != 0) goto B3;

    B10:
        UnresolvedCall();

    B11:
        return;
    }

    public void DisableDisallowed()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x8 == 0) goto B11;
        if (x21 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        goto B8;

    B7:
        // cmp w22, w8
        if (ArmCondition.GE) goto B11;

    B8:
        if (x20 == 0) goto B12;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        CallIndirect(x9);
        goto B7;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void OnClick(MusicDifficulty difficulty, bool saveDifficulty)
    {
        if (x21 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B6:
        if (x0 == 0) goto B10;
        // cmp w8, w19
        DifficultySelectButtonBase.SetSelected(/* … */);
        // cmp x22, x8
        if (ArmCondition.LT) goto B6;

    B8:
        DifficultySelect.DisableDisallowed(/* … */);
        if (x8 == 0) goto B9;
        CallIndirect(x9);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void OnClickChangeMusicScore(MusicDifficulty difficulty)
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    public void SelectDifficulty(MusicDifficulty musicDifficulty)
    {
        if (x21 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B4:
        if (x0 == 0) goto B8;
        // cmp w8, w20
        DifficultySelectButtonBase.SetSelected(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B4;

    B11:
        TailCall(Sekai.DifficultySelect.DisableDisallowed);

    B8:
        UnresolvedCall();
    }

    public void SetAllowedDifficulties(MusicDifficulty[] allowed)
    {
        TailCall(Unresolved);
    }

    public void Setup(int musicId, MusicDifficulty selectedMusicDifficulty, Dictionary<MusicDifficulty, UserCustomMusicScorePublishedResponse> selectMusicScoreDic, Dictionary<MusicDifficulty, List<UserCustomMusicScorePublishedResponse>> selectableMusicScoreListDic)
    {
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B21:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (x27 == 0) goto B15;
        // cmp w8, #1
        if (x23 == 0) goto B12;
        if (ArmCondition.LT) goto B34;
        goto B26;

    B25:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        DifficultySelectButtonBase.Setup(/* … */);
        // cmp w8, w9
        DifficultySelectButtonBase.SetSelected(/* … */);
        // cmp w22, w8
        if (ArmCondition.GE) goto B34;

    B26:
        if (x24 == 0) goto B15;
        MasterMusicAllModel.GetMasterMusicDifficulty(/* … */);
        if (x21 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);

    B29:
        if (x20 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);

    B31:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x25 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B25;
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        goto B25;

    B12:
        if (ArmCondition.GE) goto B14;

    B34:
        DifficultySelect.DisableDisallowed(/* … */);
        return;

    B14:

    B15:
        UnresolvedCall();
    }

    public void SetupEmpty(MusicDifficulty selectedMusicDifficulty, bool isSelectable = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x24 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B5:
        if (x22 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        // cmp w26, w21
        CallIndirect(x9);
        // cmp w25, w8
        if (ArmCondition.LT) goto B5;

    B7:
        TailCall(Sekai.DifficultySelect.DisableDisallowed);

    B8:
        UnresolvedCall();
    }

    public Action<MusicDifficulty> get_OnClickChangeMusicScoreAction()
    {
        return Result();
    }

    public Action<MusicDifficulty> get_OnClickDifficulty()
    {
        return Result();
    }

    public void set_OnClickChangeMusicScoreAction(Action<MusicDifficulty> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnClickDifficulty(Action<MusicDifficulty> value)
    {
        TailCall(Unresolved);
    }

}
