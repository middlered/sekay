// Sekai.ScenarioMenu
namespace Sekai;

class ScenarioMenu
{
    public ScenarioMenu()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Close(bool immediately = false)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B4;
        TailCall(Sekai.Extensions.AnimatorExtensions.Skip);

    B4:
        if (x0 == 0) goto B10;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.Animator.Play(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<ScenarioMenu.<WaitAnimation>d__29>(/* … */);
        if (x21 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B10:
        UnresolvedCall();
    }

    public void CloseWithoutAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Extensions.AnimatorExtensions.Skip);
    }

    private void OnClickAuto()
    {
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B7;
        TailJumpIndirect(x2);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void OnClickBookMark()
    {
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B7;
        TailJumpIndirect(x2);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void OnClickConsecutivePlay()
    {
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B7;
        TailJumpIndirect(x2);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void OnClickFastForward()
    {
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B7;
        TailJumpIndirect(x2);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void OnClickLog()
    {
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B7;
        TailJumpIndirect(x2);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void OnClickSkip()
    {
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B7;
        TailJumpIndirect(x2);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void OnClickVisible()
    {
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B7;
        TailJumpIndirect(x2);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void Open(bool immediately = false)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B4;
        TailCall(Sekai.Extensions.AnimatorExtensions.PlaySkip);

    B4:
        if (x0 == 0) goto B10;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.Animator.Play(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<ScenarioMenu.<WaitAnimation>d__29>(/* … */);
        if (x21 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B10:
        UnresolvedCall();
    }

    public void Refresh(ScenarioPlayerData playerData)
    {
        if (x0 == 0) goto B2;
        UnresolvedCall();
        TailCall(Sekai.ScenarioMenu.SetView);

    B2:
        UnresolvedCall();
    }

    private void SetCallback()
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);

    B4:
        if (x20 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);

    B6:
        if (x20 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Scenario.ScenarioBookMarkButton.SetCallback(/* … */);

    B8:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    private void SetConsecutiveToggle()
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        // cmp w9, #1
        if (ArmCondition.NE) goto B11;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B13;
        // cmp w22, #0
        TailCall(Sekai.UI.UIPartsToggleButton.Setup);

    B11:
        if (x0 == 0) goto B13;
        TailJumpIndirect(x3);

    B13:
        UnresolvedCall();
    }

    private void SetInteractive(bool interactive)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.set_interactable);

    B5:
        UnresolvedCall();
    }

    private void SetView()
    {
        // Generated implementations: 2, 96 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B17;
        // cmp w23, #0
        UI.UIPartsToggleButton.Setup(/* … */);
        if (w9 == 0) goto B20;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B7:
        ScenarioMenu.SetConsecutiveToggle(/* … */);
        if (x0 == 0) goto B16;

    B8:
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        TailCall(Sekai.Scenario.ScenarioBookMarkButton.Setup);

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B12:
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B17;
        // cmp w23, #0
        UI.UIPartsToggleButton.Setup(/* … */);
        ScenarioMenu.SetConsecutiveToggle(/* … */);
        if (x0 != 0) goto B8;

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    public void Setup(ScenarioMenu.ViewData viewData)
    {
        UnresolvedCall();
        ScenarioMenu.SetCallback(/* … */);
        TailCall(Sekai.ScenarioMenu.SetView);
    }

    private void SetupBookMarkButton()
    {
        if (x0 == 0) goto B4;
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        TailCall(Sekai.Scenario.ScenarioBookMarkButton.Setup);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    private IEnumerator WaitAnimation(Action onEndAnimation)
    {
        // Generated implementations: 7, 556 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<ScenarioMenu.<WaitAnimation>d__29>(/* … */);
        if (x21 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B8:
        UnresolvedCall();
    }

    public ScenarioMenu.ViewData get_Data()
    {
        return Result();
    }

    public bool get_IsOpen()
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if (w0 == 0) goto B4;
        if (x0 == 0) goto B5;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s3, #0.0

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    private void set_Data(ScenarioMenu.ViewData value)
    {
        TailCall(Unresolved);
    }

}
