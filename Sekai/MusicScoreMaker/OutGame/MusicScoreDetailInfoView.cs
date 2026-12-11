// Sekai.MusicScoreMaker.OutGame.MusicScoreDetailInfoView
namespace Sekai.MusicScoreMaker.OutGame;

class MusicScoreDetailInfoView
{
    static MusicScoreDetailInfoView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public MusicScoreDetailInfoView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        MusicScoreMaker.OutGame.MusicScoreTagsView.Dispose(/* … */);
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    private void FitLevelPlate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B23;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B23;
        if (x0 == 0) goto B23;
        _ = UnityEngine.RectOffset.horizontal;
        if (x0 == 0) goto B23;
        CallIndirect(x9);
        if (x0 == 0) goto B23;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;
        if (x0 == 0) goto B23;
        _ = UnityEngine.RectTransform.sizeDelta;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B16:
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 == 0) goto B23;
        // fcmp s1, s0
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x20 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;

    B20:
        if (x19 == 0) goto B23;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B20;

    B22:
        return;

    B23:
        UnresolvedCall();
    }

    public void Hide()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 == 0) goto B9;

    B6:
        UnityEngine.Animator.Play(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.Animator.Update(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.SetActive);

    B9:
        UnresolvedCall();
    }

    public void InitializeInAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Extensions.AnimatorExtensions.InitializeState);
    }

    private void KeepLevelBaseline()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B11:
        if (x8 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        if (x0 == 0) goto B19;
        _ = UI.CustomTextMesh.FontSize;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        MusicUtility.GetPlusLiftSize(/* … */);

    B17:
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B19;
        CallIndirect(x9);
        return;

    B19:
        UnresolvedCall();
    }

    public void OnPause()
    {
        return;
    }

    public void OnResume()
    {
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScoreDetailInfoView.Refresh);
    }

    public UniTask PlayInAnimationAsync(CancellationToken ct)
    {
        // Async MoveNext: 972 bytes, 57 blocks, 24 conditional branches.
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Generated implementations: 2, 984 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlaySlideInAnimationAsync(CancellationToken ct)
    {
        // Async MoveNext: 1004 bytes, 60 blocks, 25 conditional branches.
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Generated implementations: 2, 1016 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlaySlideOutAnimationAsync(CancellationToken ct)
    {
        // Async MoveNext: 1004 bytes, 60 blocks, 25 conditional branches.
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Generated implementations: 2, 1016 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Refresh()
    {
        // Generated implementations: 1, 28 bytes total.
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

    B2:
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B62;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B62;
        Extensions.MusicDifficultyExtensions.IsAppend(/* … */);
        if (x0 == 0) goto B62;
        // cmp w20, #0
        UI.CustomTextMesh.set_FontSize(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B82;
        UnresolvedCall();

    B82:
        if ((w8 & (1UL << 0)) != 0) goto B84;
        UnresolvedCall();

    B84:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B86;
        UnresolvedCall();

    B86:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B89;
        if (x0 == 0) goto B62;
        _ = UI.CustomTextMesh.FontSize;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B89:
        if ((w20 & (1UL << 0)) == 0) goto B93;
        if (x21 == 0) goto B62;
        UI.CustomTextMesh.set_FontSize(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        goto B17;

    B8:
        if (x8 == 0) goto B58;
        if ((w8 & (1UL << 0)) == 0) goto B59;

    B10:
        if (w8 == 0) goto B60;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B92;
        UnresolvedCall();

    B92:
        TailCall(CP.LogUtility.LogError);

    B93:
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 == 0) goto B62;
        UI.CustomTextMesh.set_FontSize(/* … */);

    B17:
        if (x8 == 0) goto B62;
        if (w9 != 0) goto B97;
        UnresolvedCall();

    B97:
        MusicUtility.FormatPlayLevel(/* … */);
        System.String.Concat(/* … */);
        if (x21 == 0) goto B62;
        UI.CustomTextMesh.SetText(/* … */);
        MusicScoreMaker.OutGame.MusicScoreDetailInfoView.KeepLevelBaseline(/* … */);
        MusicScoreMaker.OutGame.MusicScoreDetailInfoView.FitLevelPlate(/* … */);
        if (x8 == 0) goto B62;
        if (x0 == 0) goto B62;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B62;
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B62;
        UI.CustomTextMesh.SetText(/* … */);
        if (x21 == 0) goto B62;
        if ((w8 & (1UL << 0)) != 0) goto B71;
        UnresolvedCall();

    B71:
        if (x9 == 0) goto B76;
        if (w8 != 0) goto B74;

    B73:
        UnresolvedCall();

    B74:
        System.Math.Min(/* … */);
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B62;
        UI.CustomTextMesh.SetText(/* … */);
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B62;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B62;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B62;
        if (x0 == 0) goto B62;
        MusicScoreMaker.OutGame.MusicScoreTagsView.Setup(/* … */);
        if (x8 == 0) goto B62;
        if (x0 == 0) goto B62;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B62;
        if (x0 == 0) goto B62;
        UIPartsMusicDifficultyLabel.Setup(/* … */);
        if (x20 == 0) goto B62;
        // cmp w9, #1
        if (ArmCondition.LT) goto B47;

    B43:
        // cmp w8, w9
        if (ArmCondition.HS) goto B63;
        if (x9 == 0) goto B62;
        if (x0 == 0) goto B62;
        UIPartsMusicDifficulty.Setup(/* … */);
        // cmp w8, w9
        if (ArmCondition.LT) goto B43;

    B47:
        if (x8 == 0) goto B62;
        if (x0 == 0) goto B62;
        UIPartsMusicDifficultyClearStatus.Setup(/* … */);
        if (x8 == 0) goto B62;
        if (x0 == 0) goto B62;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B62;
        if (x0 == 0) goto B62;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B62;
        if (x0 == 0) goto B62;
        UI.CustomButton.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        return;

    B76:
        if (w8 != 0) goto B74;
        goto B73;

    B58:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B59:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B60:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B62:
        UnresolvedCall();

    B63:
        UnresolvedCall();
    }

    public void RefreshReviewCount()
    {
        if (x20 == 0) goto B23;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x9 == 0) goto B21;
        if (w8 != 0) goto B19;

    B5:
        UnresolvedCall();

    B19:
        System.Math.Min(/* … */);
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B23;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B21:
        if (w8 != 0) goto B19;
        goto B5;

    B23:
        UnresolvedCall();
    }

    public void ResetAnimatorState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B9;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x20 == 0) goto B10;
        UnityEngine.Animator.Play(/* … */);
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.Animator.Update);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void Setup(MusicScoreDetailInfoViewData viewData, Action onToCreatorButtonClicked)
    {
        UnresolvedCall();
        UnresolvedCall();
        if (x9 == 0) goto B3;
        if (x9 == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
    }

    public void Show()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Extensions.AnimatorExtensions.PlaySkip(/* … */);
        Extensions.AnimatorExtensions.InitializeState(/* … */);
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.Animator.Update);

    B7:
        UnresolvedCall();
    }

}
