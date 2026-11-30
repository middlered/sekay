// Sekai.UI.TextAppearFade
namespace Sekai.UI;

class TextAppearFade
{
    public TextAppearFade()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void ChangeColor(TMP_CharacterInfo characterInfo, byte alpha)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        return;

    B2:
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        // cmp w10, w9
        if (ArmCondition.HS) goto B13;
        if (x8 == 0) goto B14;
        // cmp x10, x9
        if (ArmCondition.LS) goto B13;
        // cmp x10, x11
        if (ArmCondition.HS) goto B13;
        // cmp x10, x11
        if (ArmCondition.HS) goto B13;
        // cmp x9, x10
        if (ArmCondition.HS) goto B13;
        if (x0 == 0) goto B14;
        TailJumpIndirect(x3);

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

    public UniTask FadeOutAll(float duration)
    {
        // Async MoveNext: 600 bytes, 32 blocks, 11 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Generated implementations: 2, 612 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void HideAll()
    {
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        if (x0 == 0) goto B9;
        TMPro.TMP_Text.set_alpha(/* … */);
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x21 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B7:
        UnresolvedCall();
        UI.TextAppearFade.ChangeColor(/* … */);
        // cmp x22, x8
        if (ArmCondition.LT) goto B7;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void Initialize(string message)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        UnresolvedCall();
        UI.TextAppearFade.HideAll(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public UniTask Play(CancellationTokenSource cancellationTokenSource)
    {
        // Async MoveNext: 1448 bytes, 89 blocks, 36 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.UI.TextAppearFade.ChangeColor x2
        // Async call: Sekai.UI.TextAppearFade.HideAll x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Time.get_deltaTime x1
        // Generated implementations: 2, 1460 bytes total.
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

    private void Reset()
    {
        if (x0 == 0) goto B3;
        CallIndirect(x9);
        if (x0 == 0) goto B3;
        TailCall(TMPro.TMP_Text.set_alpha);

    B3:
        UnresolvedCall();
    }

    public void ShowAll()
    {
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        if (x0 == 0) goto B9;
        TMPro.TMP_Text.set_alpha(/* … */);
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x21 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B7:
        UnresolvedCall();
        UI.TextAppearFade.ChangeColor(/* … */);
        // cmp x22, x8
        if (ArmCondition.LT) goto B7;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

}
