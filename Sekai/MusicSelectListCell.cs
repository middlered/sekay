// Sekai.MusicSelectListCell
namespace Sekai;

class MusicSelectListCell
{
    public MusicSelectListCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UI.MusicSelectCellBase.ViewData>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public virtual void ChangeHighlightDisplay(bool playAnimation = true)
    {
        if (w1 == 0) goto B4;
        if (x0 == 0) goto B13;
        UI.MusicSelectListCellContentsBase.SetActiveInFade(/* … */);
        if (x0 == 0) goto B15;
        UI.MusicSelectListCellContentsBase.SetActiveInFade(/* … */);
        goto B7;

    B4:
        if (x0 == 0) goto B14;
        UI.MusicSelectListCellContentsBase.SetActive(/* … */);
        if (x0 == 0) goto B16;
        UI.MusicSelectListCellContentsBase.SetActive(/* … */);

    B7:
        if (x0 == 0) goto B12;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B11;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);

    B11:
        return;

    B12:
        UnresolvedCall();
        goto B27;

    B13:
        UnresolvedCall();
        goto B27;

    B14:
        UnresolvedCall();
        goto B27;

    B15:
        UnresolvedCall();
        goto B27;

    B16:
        UnresolvedCall();
        goto B27;
        goto B21;
        goto B21;
        goto B21;
        goto B21;

    B21:
        // cmp w1, #1
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        TailCall(CP.LogUtility.LogException);

    B26:
        UnresolvedCall();
        UnresolvedCall();

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
    }

    public virtual void ChangeNotHighlightedDisplay(bool playAnimation = true)
    {
        if (w1 == 0) goto B4;
        if (x0 == 0) goto B12;
        UI.MusicSelectListCellContentsBase.SetActiveInFade(/* … */);
        if (x0 == 0) goto B12;
        UI.MusicSelectListCellContentsBase.SetActiveInFade(/* … */);
        goto B7;

    B4:
        if (x0 == 0) goto B12;
        UI.MusicSelectListCellContentsBase.SetActive(/* … */);
        if (x0 == 0) goto B12;
        UI.MusicSelectListCellContentsBase.SetActive(/* … */);

    B7:
        if (x0 == 0) goto B12;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) == 0) goto B10;
        return;

    B10:
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.GameObject.SetActive);

    B12:
        UnresolvedCall();
    }

    public void Check(bool isCheck)
    {
        if (x0 == 0) goto B3;
        UI.MusicSelectListCellContentsBase.CheckDefault(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.MusicSelectListCellContentsBase.CheckDefault);

    B3:
        UnresolvedCall();
    }

    public virtual void Initialize()
    {
        TailJumpIndirect(x3);
    }

    public void LoadJacket()
    {
        return;
    }

    public void OnCheckCell(bool isCheck)
    {
        if (x0 == 0) goto B5;
        UI.MusicSelectListCellContentsBase.CheckDefault(/* … */);
        if (x0 == 0) goto B5;
        UI.MusicSelectListCellContentsBase.CheckDefault(/* … */);
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void OnClickSelectedCell()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    public void SetMysekaiSettingBGM()
    {
        if (x0 == 0) goto B3;
        UI.MusicSelectListCellHighLightContents.SetMysekaiSettingBGM(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.MusicSelectListCellNeutralContents.SetMysekaiSettingBGM);

    B3:
        UnresolvedCall();
    }

    public virtual void Setup(MusicViewDataBase data, MusicDifficulty difficulty, MusicSelect.CellViewMode cellViewMode = (MusicSelect.CellViewMode)0, bool isCheck = false, bool isOpenTournament = false, Dictionary<MusicDifficulty, UserCustomMusicScorePublishedResponse> selectedCustomScores)
    {
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();

    B32:
        UnresolvedCall();
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B10;
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        return;

    B9:
        UnresolvedCall();
        goto B28;

    B10:
        UnresolvedCall();
        goto B28;

    B11:
        UnresolvedCall();
        goto B28;

    B12:
        UnresolvedCall();
        goto B28;

    B13:
        UnresolvedCall();
        goto B28;

    B14:
        UnresolvedCall();
        goto B28;
        goto B22;
        goto B22;
        goto B22;
        goto B22;
        goto B22;
        goto B22;
        goto B22;

    B22:
        // cmp w1, #1
        if (ArmCondition.NE) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        TailCall(CP.LogUtility.LogException);

    B27:
        UnresolvedCall();
        UnresolvedCall();

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateTournamentBadgeActive()
    {
        if (x0 == 0) goto B3;
        UI.MusicSelectListCellContentsBase.UpdateTournamentBadgeActive(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.MusicSelectListCellContentsBase.UpdateTournamentBadgeActive);

    B3:
        UnresolvedCall();
    }

    public void UpdateViewData(MusicViewDataBase data)
    {
        if (x0 == 0) goto B3;
        UnresolvedCall();
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.MusicSelectListCellNeutralContents.UpdateViewData);

    B3:
        UnresolvedCall();
    }

    public bool get_EnableSelfButton()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.get_enabled);

    B5:
        UnresolvedCall();
    }

    public float get_HighlightSizeX()
    {
        return Result();
    }

    public float get_HighlightSizeY()
    {
        return Result();
    }

    public MusicSelectListCellNeutralContents get_NeutralContents()
    {
        return Result();
    }

    public MusicViewDataBase get_ViewData()
    {
        return Result();
    }

    public bool get_VisibleUnderLine()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B5:
        UnresolvedCall();
    }

    public void set_EnableSelfButton(bool value)
    {
        if (x0 == 0) goto B3;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B3;
        TailJumpIndirect(x3);

    B3:
        UnresolvedCall();
    }

    public void set_VisibleUnderLine(bool value)
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w0, w19
        if (ArmCondition.EQ) goto B4;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

}
