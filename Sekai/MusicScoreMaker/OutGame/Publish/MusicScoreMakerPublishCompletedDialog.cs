// Sekai.MusicScoreMaker.OutGame.Publish.MusicScoreMakerPublishCompletedDialog
namespace Sekai.MusicScoreMaker.OutGame.Publish;

class MusicScoreMakerPublishCompletedDialog
{
    static MusicScoreMakerPublishCompletedDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        TailCall(Unresolved);
    }

    public MusicScoreMakerPublishCompletedDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public override void Close()
    {
        if (x0 == 0) goto B2;
        UI.UITextureLoader.Unload(/* … */);
        TailCall(Sekai.SubWindowDialog.Close);

    B2:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.UITextureLoader.Unload);

    B2:
        UnresolvedCall();
    }

    private void FitLevelPlate(RectTransform row)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        UIPartsMusicDifficultyPlayLevel.KeepDigitHeight(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(/* … */);
        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(/* … */);
        UnityEngine.UI.LayoutUtility.GetPreferredWidth(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B12;
        _ = UnityEngine.RectTransform.anchoredPosition;
        // fcmp s10, s0
        if (x21 == 0) goto B12;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x21 == 0) goto B12;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x20 == 0) goto B12;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x19 == 0) goto B12;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        TailCall(UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate);

    B12:
        UnresolvedCall();
    }

    protected override void InitializeAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        SubWindowDialog.InitializeAnimation(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.Extensions.AnimatorExtensions.InitializeState);
    }

    protected override void OnFinishOpenAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        DialogBase.OnFinishOpenAnimation(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x19 == 0) goto B6;
        TailCall(UnityEngine.Animator.Play);

    B6:
        UnresolvedCall();
    }

    private void Setup(MusicScorePublishCompletedViewData viewData)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B19;
        UnresolvedCall();
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        UIPartsMusicDifficultyPlayLevel.Setup(/* … */);
        if (x8 == 0) goto B19;
        Extensions.MusicDifficultyExtensions.IsAppend(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w22, #0
        if (x0 == 0) goto B19;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B27;
        // cmp x9, x1
        if (ArmCondition.NE) goto B29;

    B27:
        MusicScoreMaker.OutGame.Publish.MusicScoreMakerPublishCompletedDialog.FitLevelPlate(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        UI.UITextureLoader.Load(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        UIPartsMusicDifficulty.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B19:
        UnresolvedCall();

    B29:
        UnresolvedCall();
    }

    public static UniTask ShowAsync(MusicScorePublishCompletedViewData viewData, CancellationToken ct)
    {
        // Async MoveNext: 1520 bytes, 78 blocks, 30 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Publish.MusicScoreMakerPublishCompletedDialog.Setup x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1552 bytes total.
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

}
