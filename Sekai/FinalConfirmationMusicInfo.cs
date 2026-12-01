// Sekai.FinalConfirmationMusicInfo
namespace Sekai;

class FinalConfirmationMusicInfo
{
    public FinalConfirmationMusicInfo()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private bool CheckAttention(MasterMusicAll masterMusicAll)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        SpecialSeasonUtility.GetCurrentSpecialSeason(/* … */);
        if (x0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        SpecialSeasonUtility.GetCurrentSpecialSeason(/* … */);
        if (x0 == 0) goto B3;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        SpecialSeasonUtility.GetCurrentSpecialSeasonMusicVocal(/* … */);
        if (x0 == 0) goto B3;
        if (x19 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        SpecialSeasonUtility.IsReadAprilFoolMusic(/* … */);
        return Result();

    B14:
        UnresolvedCall();
    }

    public void CloseChangeVocalDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public int GetVocalId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.MusicUtility.GetDefaultVocalIfChanged);
    }

    private void LoadThumbnail(MasterMusicAll all, int vocalId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        MusicUtility.GetJacketVariableResourceInfo(/* … */);
        if (x0 == 0) goto B6;
        TailJumpIndirect(x7);

    B6:
        UnresolvedCall();
    }

    public void OnClickChangeVocal()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B13;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B13;
        ChangeVocalSubWindowDialog.Setup(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        goto B24;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B24;

    B10:
        if (x0 == 0) goto B13;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B24;
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        SpecialSeasonUtility.SetAsReadAprilFoolMusic(/* … */);
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.GameObject.SetActive);

    B24:
        return;

    B13:
        UnresolvedCall();
    }

    private void OnClickChangeVocalDialogOK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B25;
        _ = ChangeVocalSubWindowDialog.SelectVocalId;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        MusicUtility.GetJacketVariableResourceInfo(/* … */);
        if (x0 == 0) goto B25;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterMusicVocal(/* … */);
        MusicSettingDataList.LoadFromStorage(/* … */);
        if (x0 == 0) goto B25;
        MusicSettingDataList.GetOrCreateSettingData(/* … */);
        if (x0 == 0) goto B25;
        MusicSettingDataList.SaveToStorage(/* … */);
        if (w8 == 0) goto B15;
        SpecialSeasonUtility.IsAprilFool(/* … */);
        if (w0 != 0) goto B26;
        goto B24;

    B15:
        UnresolvedCall();
        SpecialSeasonUtility.IsAprilFool(/* … */);
        if (w0 == 0) goto B24;

    B26:
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        SpecialSeasonUtility.GetAprilFoolVocalId(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B24;
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        SpecialSeasonUtility.SetAprilFoolVocalId(/* … */);

    B24:
        CP.SystemUtility.SafeCallback(/* … */);
        return;

    B25:
        UnresolvedCall();
    }

    public void SetDifficulty(MusicDifficulty difficulty)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B16;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B6:
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        MusicUtility.GetDifficultyString(/* … */);
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        ColorUtility.GetDifficultyColor(/* … */);
        if (x19 == 0) goto B17;
        TailJumpIndirect(x2);

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    public void Setup(MasterMusicAllModel masterMusicAll, MasterMusicVocal masterMusicVocal, MusicDifficulty difficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B21;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B21;
        _ = MasterMusicModel.Id;
        if (x22 == 0) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        MusicUtility.GetJacketVariableResourceInfo(/* … */);
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B21;
        _ = MasterMusicModel.Title;
        UITextUtility.UpdateFittingShowAreaText(/* … */);
        FinalConfirmationMusicInfo.SetDifficulty(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        MusicUtility.GetValidMusicVocalCount(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        // cmp w21, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (w9 == 0) goto B24;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B17:
        FinalConfirmationMusicInfo.CheckAttention(/* … */);
        if (x0 == 0) goto B21;
        TailCall(UnityEngine.GameObject.SetActive);

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    public int get_MusicId()
    {
        return Result();
    }

    public Action get_OnChangeVocal()
    {
        return Result();
    }

    public void set_OnChangeVocal(Action value)
    {
        TailCall(Unresolved);
    }

}
