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
        if (x0 == 0) goto B5;
        TailCall(Sekai.ScreenLayerMusicSelectBase.UpdateDifficulty);

    B5:
        UnresolvedCall();
    }

    public void OnClickDifficultyExpert()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.ScreenLayerMusicSelectBase.UpdateDifficulty);

    B5:
        UnresolvedCall();
    }

    public void OnClickDifficultyHard()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.ScreenLayerMusicSelectBase.UpdateDifficulty);

    B5:
        UnresolvedCall();
    }

    public void OnClickDifficultyMaster()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.ScreenLayerMusicSelectBase.UpdateDifficulty);

    B5:
        UnresolvedCall();
    }

    public void OnClickDifficultyNormal()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.ScreenLayerMusicSelectBase.UpdateDifficulty);

    B5:
        UnresolvedCall();
    }

    public void Setup(ScreenLayerMusicSelectBase musicSelect)
    {
        UnresolvedCall();
        TailCall(Sekai.MusicSelectDifficultyButton.AdjustDifficultyButtonPosition);
    }

    public void UpdateDifficulty(MusicDifficulty difficulty)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.ScreenLayerMusicSelectBase.UpdateDifficulty);

    B5:
        UnresolvedCall();
    }

    public void UpdateDifficultyButton(MusicDifficulty difficultyType, MusicViewDataBase selectMusicCellData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B68;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B68:
        UnresolvedCall();
        // cmp w8, #5
        if (ArmCondition.HS) goto B6;
        if (w8 != 0) goto B21;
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
        if ((w8 & (1UL << 0)) != 0) goto B74;
        UnresolvedCall();

    B74:
        if (x0 == 0) goto B65;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B78;
        MusicViewDataBase.GetPlayLevel(/* … */);
        // cmp w0, #0
        goto B79;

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
        TailCall(UnityEngine.GameObject.SetActive);

    B78:

    B79:
        if (x21 == 0) goto B65;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B65;
        _ = UnityEngine.Component.gameObject;
        if ((w8 & (1UL << 0)) != 0) goto B83;
        UnresolvedCall();

    B83:
        if (x0 == 0) goto B65;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B86;
        MusicViewDataBase.GetPlayLevel(/* … */);
        // cmp w0, #0
        goto B87;

    B86:

    B87:
        if (x21 == 0) goto B65;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B65;
        _ = UnityEngine.Component.gameObject;
        if ((w8 & (1UL << 0)) != 0) goto B91;
        UnresolvedCall();

    B91:
        if (x0 == 0) goto B65;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B94;
        MusicViewDataBase.GetPlayLevel(/* … */);
        // cmp w0, #0
        goto B95;

    B94:

    B95:
        if (x21 == 0) goto B65;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B65;
        _ = UnityEngine.Component.gameObject;
        if ((w8 & (1UL << 0)) != 0) goto B99;
        UnresolvedCall();

    B99:
        if (x0 == 0) goto B65;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B102;
        MusicViewDataBase.GetPlayLevel(/* … */);
        // cmp w0, #0
        goto B103;

    B102:

    B103:
        if (x21 == 0) goto B65;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B65;
        _ = UnityEngine.Component.gameObject;
        if ((w8 & (1UL << 0)) != 0) goto B107;
        UnresolvedCall();

    B107:
        if (x0 == 0) goto B65;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B110;
        MusicViewDataBase.GetPlayLevel(/* … */);
        // cmp w0, #0
        goto B111;

    B110:

    B111:
        if (x21 == 0) goto B65;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B114;
        UnresolvedCall();

    B114:
        if (x0 == 0) goto B65;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B120;
        if (w9 == 0) goto B121;
        if ((w8 & (1UL << 0)) == 0) goto B121;

    B118:
        if (x0 == 0) goto B65;
        UI.CustomButton.HideCover(/* … */);
        goto B61;

    B120:
        if (w8 != 0) goto B118;

    B121:
        if (x0 == 0) goto B65;
        UI.CustomButton.ShowCover(/* … */);

    B61:
        if (x0 == 0) goto B65;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B65;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B65:
        UnresolvedCall();

    B66:
        UnresolvedCall();

    B67:
        UnresolvedCall();
        UnresolvedCall();
    }

}
