// Sekai.MusicScoreMaker.Ingame.Views.InvalidPlacementMessageView
namespace Sekai.MusicScoreMaker.Ingame.Views;

class InvalidPlacementMessageView
{
    public InvalidPlacementMessageView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private string GenerateMessage(InvalidPlacementInfo info)
    {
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
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B84;
        // cmp w8, #3
        if (ArmCondition.LE) goto B18;
        // cmp w8, #5
        if (ArmCondition.LE) goto B36;
        // cmp w8, #6
        if (ArmCondition.EQ) goto B54;
        // cmp w8, #7
        if (ArmCondition.EQ) goto B68;
        // cmp w8, #8
        if (ArmCondition.NE) goto B72;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B84;
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B86;

    B11:
        if (w8 == 0) goto B85;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B86;

    B14:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B85;
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        goto B67;

    B18:
        // cmp w8, #1
        if (ArmCondition.GT) goto B24;
        if (w8 == 0) goto B41;
        // cmp w8, #1
        if (ArmCondition.NE) goto B72;
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        goto B71;

    B24:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B44;
        // cmp w8, #3
        if (ArmCondition.NE) goto B72;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B84;
        if (x0 == 0) goto B29;
        UnresolvedCall();
        if (x0 == 0) goto B86;

    B29:
        if (w8 == 0) goto B85;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B32;
        UnresolvedCall();
        if (x0 == 0) goto B86;

    B32:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B85;
        UnresolvedCall();
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        goto B67;

    B36:
        // cmp w8, #4
        if (ArmCondition.EQ) goto B57;
        // cmp w8, #5
        if (ArmCondition.NE) goto B72;
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        goto B71;

    B41:
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        goto B71;

    B44:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B84;
        if (x0 == 0) goto B47;
        UnresolvedCall();
        if (x0 == 0) goto B86;

    B47:
        if (w8 == 0) goto B85;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B50;
        UnresolvedCall();
        if (x0 == 0) goto B86;

    B50:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B85;
        UnresolvedCall();
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        goto B67;

    B54:
        if (w8 != 0) goto B56;
        UnresolvedCall();

    B56:
        goto B71;

    B57:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B84;
        if (x0 == 0) goto B60;
        UnresolvedCall();
        if (x0 == 0) goto B86;

    B60:
        if (w8 == 0) goto B85;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B63;
        UnresolvedCall();
        if (x0 == 0) goto B86;

    B63:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B85;
        UnresolvedCall();
        if (w8 != 0) goto B66;
        UnresolvedCall();

    B66:

    B67:
        WordingManager.GetFormat(/* … */);
        return Result();

    B68:
        if (w8 != 0) goto B70;
        UnresolvedCall();

    B70:

    B71:
        TailCall(Sekai.WordingManager.Get);

    B72:
        System.Enum.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B80;
        if ((w8 & (1UL << 0)) == 0) goto B81;

    B74:
        if (w8 == 0) goto B82;

    B75:
        if ((w8 & (1UL << 0)) != 0) goto B77;

    B76:
        UnresolvedCall();

    B77:
        if (w8 != 0) goto B79;
        UnresolvedCall();

    B79:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B80:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B74;

    B81:
        UnresolvedCall();
        if (w8 != 0) goto B75;

    B82:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B76;
        goto B77;

    B84:
        UnresolvedCall();

    B85:
        UnresolvedCall();

    B86:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void HideMessageImmediate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x1 == 0) goto B4;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        UnresolvedCall();

    B4:
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B13;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B8:
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        if (x0 == 0) goto B19;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);

    B13:
        if (w9 == 0) goto B17;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B15:
        if (x0 == 0) goto B19;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    private void OnDisable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        if (x1 == 0) goto B5;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        TailCall(Unresolved);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void OnEnable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>);

    B4:
        UnresolvedCall();
    }

    private void OnShowMessage(ShowInvalidPlacementMessageEvent evt)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        if (x8 == 0) goto B5;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerRuleSlideTutorialUtility.TryShowTutorialSlideIfFirstTime(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.InvalidPlacementMessageView.ShowMessage);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.InvalidPlacementMessageView.HideMessageImmediate);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B3;
        if (x0 == 0) goto B9;
        _ = UnityEngine.RectTransform.anchoredPosition;
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.InvalidPlacementMessageView.HideMessageImmediate);

    B9:
        UnresolvedCall();
    }

    public void ShowMessage(InvalidPlacementInfo info)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (x1 == 0) goto B12;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B12:
        MusicScoreMaker.Ingame.Views.InvalidPlacementMessageView.GenerateMessage(/* … */);
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        TailCall(Unresolved);

    B16:
        UnresolvedCall();
    }

    private IEnumerator ShowMessageCoroutine()
    {
        // Generated implementations: 6, 1136 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

}
