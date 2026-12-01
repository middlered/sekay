// Sekai.MusicScoreMaker.OutGame.Common.MusicScoreReviewButton
namespace Sekai.MusicScoreMaker.OutGame.Common;

class MusicScoreReviewButton
{
    public MusicScoreReviewButton()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void CancelFade()
    {
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B3:
        TailCall(Unresolved);
    }

    public void Dispose()
    {
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllListeners);
    }

    public UniTask HideAsync(CancellationToken ct)
    {
        // Async MoveNext: 2208 bytes, 136 blocks, 53 conditional branches.
        // Async call: Sekai.DOTweenAnimation.DOTweenAnimationUtility.FadeOutAsync x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.Dispose x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x2
        // Async call: UnityEngine.MonoBehaviour.get_destroyCancellationToken x1
        // Generated implementations: 2, 2220 bytes total.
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

    private void OnClick()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if (x19 == 0) goto B18;
        _ = UnityEngine.GameObject.activeSelf;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        if (x0 == 0) goto B18;
        // cmp w8, #0
        UnityEngine.Animator.Play(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UI.CustomSelectableDefine.PlaySE(/* … */);
        UI.CustomSelectableDefine.PlaySE(/* … */);
        if (x8 != 0) goto B16;
        goto B17;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UI.CustomSelectableDefine.PlaySE(/* … */);
        if (x8 == 0) goto B17;

    B16:
        CallIndirect(x9);

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    private void OnEnable()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        // cmp w8, #0
        TailCall(UnityEngine.Animator.Play);

    B5:
        UnresolvedCall();
        UnresolvedCall();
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

    private void OnOnlyOneClick()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if (x19 == 0) goto B13;
        _ = UnityEngine.GameObject.activeSelf;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        if (x0 == 0) goto B13;
        UnityEngine.Animator.Play(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UI.CustomSelectableDefine.PlaySE(/* … */);
        UI.CustomSelectableDefine.PlaySE(/* … */);
        if (x8 == 0) goto B12;
        CallIndirect(x9);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void PlayReviewSE()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UI.CustomSelectableDefine.PlaySE(/* … */);
        TailCall(Sekai.UI.CustomSelectableDefine.PlaySE);
    }

    public void Reset()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Animator.Play);

    B5:
        UnresolvedCall();
    }

    public void SetActive(bool isActive)
    {
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B3:
        UnresolvedCall();
        if ((w20 & (1UL << 0)) != 0) goto B6;
        if (x0 == 0) goto B9;
        UnityEngine.CanvasGroup.set_alpha(/* … */);

    B6:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.SetActive);

    B9:
        UnresolvedCall();
    }

    public void Setup(string userName, string title, string musicDifficultyType, bool reviewed, Action<bool> onClick, bool onlyOneClick = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B8;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B8;
        UIPartsMusicDifficulty.Setup(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B8;
        UnresolvedCall();
        // cmp w21, #0
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B8;
        // cmp w19, #0
        TailCall(UnityEngine.Animator.Play);

    B8:
        UnresolvedCall();
    }

    public UniTask ShowAsync(CancellationToken ct)
    {
        // Async MoveNext: 2192 bytes, 131 blocks, 52 conditional branches.
        // Async call: Sekai.DOTweenAnimation.DOTweenAnimationUtility.FadeInAsync x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.Dispose x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x2
        // Async call: UnityEngine.MonoBehaviour.get_destroyCancellationToken x1
        // Generated implementations: 2, 2204 bytes total.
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

    public void ShowReviewedBalloon()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}
