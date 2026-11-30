// Sekai.MyListDifficultyButton
namespace Sekai;

class MyListDifficultyButton
{
    public MyListDifficultyButton()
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

    private void InitializeDisplay()
    {
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.GameObject.SetActive);

    B11:
        UnresolvedCall();
    }

    public void OnClickDifficultyEasy()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    public void OnClickDifficultyExpert()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    public void OnClickDifficultyHard()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    public void OnClickDifficultyMaster()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    public void OnClickDifficultyNormal()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    public void Setup(Action<MusicDifficulty> callBack)
    {
        UnresolvedCall();
        TailCall(Sekai.MyListDifficultyButton.AdjustDifficultyButtonPosition);
    }

    public void UpdateDifficulty(MusicDifficulty difficulty)
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    public void UpdateDifficultyButton(MusicDifficulty difficultyType, MusicItemData itemData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        MyListDifficultyButton.InitializeDisplay(/* … */);
        // cmp w20, #5
        if (ArmCondition.HI) goto B7;
        TailJumpIndirect(x10);
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B25;
        goto B26;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B26;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B28;

    B10:
        if (w8 == 0) goto B27;
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        return;
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B25;
        goto B26;
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B25;
        goto B26;
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B25;
        goto B26;
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B26;

    B25:
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.MyListDifficultyButton.UpdateDisplayButton);

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateDisplayButton()
    {
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B54;
        _ = UnityEngine.Component.gameObject;
        if (x22 == 0) goto B54;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B54;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (x20 == 0) goto B54;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B54;
        _ = UnityEngine.Component.gameObject;
        if (x23 == 0) goto B54;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B54;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (x20 == 0) goto B54;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B54;
        _ = UnityEngine.Component.gameObject;
        if (x23 == 0) goto B54;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x0 == 0) goto B54;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (x20 == 0) goto B54;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B54;
        _ = UnityEngine.Component.gameObject;
        if (x23 == 0) goto B54;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        if (x0 == 0) goto B54;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (x20 == 0) goto B54;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B54;
        _ = UnityEngine.Component.gameObject;
        if (x23 == 0) goto B54;
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        if (x0 == 0) goto B54;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (x20 == 0) goto B54;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B54;
        MusicItemData.IsReleased(/* … */);
        if (w20 == 0) goto B49;
        if (x0 == 0) goto B54;
        UI.CustomButton.HideCover(/* … */);
        goto B51;

    B35:
        if (x0 == 0) goto B54;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B54;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B54;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B54;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B54;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B54;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B54;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B54;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B54;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B54;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B54;
        UI.CustomButton.HideCover(/* … */);
        if (x0 == 0) goto B54;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B54;
        TailCall(UnityEngine.GameObject.SetActive);

    B49:
        if (x0 == 0) goto B54;
        UI.CustomButton.ShowCover(/* … */);

    B51:
        if (x0 == 0) goto B54;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B54;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B54:
        UnresolvedCall();
    }

}
