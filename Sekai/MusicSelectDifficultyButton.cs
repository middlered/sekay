// Sekai.MusicSelectDifficultyButton
namespace Sekai;

class MusicSelectDifficultyButton
{
    public MusicSelectDifficultyButton()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void AdjustDifficultyButtonPosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B9;
        // cmp x9, x8
        if (ArmCondition.NE) goto B9;
        _ = UnityEngine.Transform.parent;
        _ = UnityEngine.RectTransform.rect;
        if (x21 == 0) goto B9;
        // cmp x9, x8
        if (ArmCondition.NE) goto B9;
        _ = UnityEngine.RectTransform.rect;
        _ = UnityEngine.RectTransform.anchoredPosition;
        // fcmp s1, s0
        if (ArmCondition.LE) goto B8;
        _ = UnityEngine.RectTransform.anchoredPosition;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void ChangePreliminaryTournamentDifficulty(bool isEnable)
    {
        if (x0 == 0) goto B5;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B5;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B5;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    public void OnClickDifficultyEasy()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.ScreenLayerMusicSelectBase.UpdateDifficulty);

    B2:
        UnresolvedCall();
    }

    public void OnClickDifficultyExpert()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.ScreenLayerMusicSelectBase.UpdateDifficulty);

    B2:
        UnresolvedCall();
    }

    public void OnClickDifficultyHard()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.ScreenLayerMusicSelectBase.UpdateDifficulty);

    B2:
        UnresolvedCall();
    }

    public void OnClickDifficultyMaster()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.ScreenLayerMusicSelectBase.UpdateDifficulty);

    B2:
        UnresolvedCall();
    }

    public void OnClickDifficultyNormal()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.ScreenLayerMusicSelectBase.UpdateDifficulty);

    B2:
        UnresolvedCall();
    }

    public void Setup(ScreenLayerMusicSelectBase musicSelect)
    {
        UnresolvedCall();
        TailCall(Sekai.MusicSelectDifficultyButton.AdjustDifficultyButtonPosition);
    }

    public void UpdateDifficulty(MusicDifficulty difficulty)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.ScreenLayerMusicSelectBase.UpdateDifficulty);

    B2:
        UnresolvedCall();
    }

    public void UpdateDifficultyButton(MusicDifficulty difficultyType, MusicViewDataBase selectMusicCellData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        // cmp w9, #4
        if (ArmCondition.HI) goto B6;
        TailJumpIndirect(x11);
        if (w8 != 0) goto B21;
        goto B20;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B65;
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B67;

    B9:
        if (w8 == 0) goto B66;
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        return;
        if (w8 != 0) goto B21;
        goto B20;
        if (w8 != 0) goto B21;
        goto B20;
        if (w8 != 0) goto B21;
        goto B20;
        if (w8 != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnityEngine.Object.op_Equality(/* … */);
        if (x22 == 0) goto B65;
        UnityEngine.GameObject.SetActive(/* … */);
        UnityEngine.Object.op_Inequality(/* … */);
        if (x22 == 0) goto B65;
        UnityEngine.GameObject.SetActive(/* … */);
        UnityEngine.Object.op_Equality(/* … */);
        if (x22 == 0) goto B65;
        UnityEngine.GameObject.SetActive(/* … */);
        UnityEngine.Object.op_Inequality(/* … */);
        if (x22 == 0) goto B65;
        UnityEngine.GameObject.SetActive(/* … */);
        UnityEngine.Object.op_Equality(/* … */);
        if (x22 == 0) goto B65;
        UnityEngine.GameObject.SetActive(/* … */);
        UnityEngine.Object.op_Inequality(/* … */);
        if (x22 == 0) goto B65;
        UnityEngine.GameObject.SetActive(/* … */);
        UnityEngine.Object.op_Equality(/* … */);
        if (x22 == 0) goto B65;
        UnityEngine.GameObject.SetActive(/* … */);
        UnityEngine.Object.op_Inequality(/* … */);
        if (x22 == 0) goto B65;
        UnityEngine.GameObject.SetActive(/* … */);
        UnityEngine.Object.op_Equality(/* … */);
        if (x22 == 0) goto B65;
        UnityEngine.GameObject.SetActive(/* … */);
        UnityEngine.Object.op_Inequality(/* … */);
        if (x22 == 0) goto B65;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B45;
        if (x0 == 0) goto B65;
        _ = UnityEngine.Component.gameObject;
        MusicViewDataBase.ExistsDifficulty(/* … */);
        if (x21 == 0) goto B65;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B65;
        _ = UnityEngine.Component.gameObject;
        MusicViewDataBase.ExistsDifficulty(/* … */);
        if (x21 == 0) goto B65;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B65;
        _ = UnityEngine.Component.gameObject;
        MusicViewDataBase.ExistsDifficulty(/* … */);
        if (x21 == 0) goto B65;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B65;
        _ = UnityEngine.Component.gameObject;
        MusicViewDataBase.ExistsDifficulty(/* … */);
        if (x21 == 0) goto B65;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B65;
        _ = UnityEngine.Component.gameObject;
        MusicViewDataBase.ExistsDifficulty(/* … */);
        if (x21 == 0) goto B65;
        UnityEngine.GameObject.SetActive(/* … */);
        MusicViewDataBase.IsReleased(/* … */);
        if (w20 == 0) goto B59;
        if (x0 == 0) goto B65;
        UI.CustomButton.HideCover(/* … */);
        goto B61;

    B45:
        if (x0 == 0) goto B65;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B65;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B65;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B65;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B65;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B65;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B65;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B65;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B65;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B65;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B65;
        UI.CustomButton.HideCover(/* … */);
        if (x0 == 0) goto B65;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B65;
        goto B64;

    B59:
        if (x0 == 0) goto B65;
        UI.CustomButton.ShowCover(/* … */);

    B61:
        if (x0 == 0) goto B65;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B65;

    B64:
        TailCall(UnityEngine.GameObject.SetActive);

    B65:
        UnresolvedCall();

    B66:
        UnresolvedCall();

    B67:
        UnresolvedCall();
        UnresolvedCall();
    }

}
