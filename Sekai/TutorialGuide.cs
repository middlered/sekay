// Sekai.TutorialGuide
namespace Sekai;

class TutorialGuide
{
    public TutorialGuide()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void InvokeFinish()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void Kill()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B9;

    B7:
        TailCall(UnityEngine.Object.Destroy);

    B8:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B7;

    B9:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);
    }

    public void RestoreTargetButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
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
        if (x8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B15;
        UnityEngine.Events.UnityEvent.RemoveListener(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.Transform.SetParent);

    B15:
        UnresolvedCall();
    }

    public void Setup(GameObject obj, TutorialManager.NavigatinType naviType, Vector2 balloonPositionOffset, Action onClickCover)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B7;
        // cmp x9, x8
        if (x22 != 0) goto B8;
        goto B16;

    B7:
        if (x22 == 0) goto B16;

    B8:
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Transform.position;
        if (x23 == 0) goto B16;
        UnityEngine.Transform.set_position(/* … */);
        if (x0 == 0) goto B16;
        UIPartsTutorialCursor.SetupBalloon(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Transform.position;
        if (x21 == 0) goto B16;
        UnityEngine.Transform.set_position(/* … */);
        if (x8 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x19 == 0) goto B16;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B16:
        UnresolvedCall();
    }

    public void SetupTapNavigate(GameObject targetObject, Vector2 positionOffset, Action onClickCover, CustomButton targetButton, UIPartsTutorialCursor.CursorType cursorType = (UIPartsTutorialCursor.CursorType)2, string balloonText)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x23 == 0) goto B26;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        // cmp w0, #0
        UnresolvedCall();
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Transform.parent;
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B26;
        UnityEngine.Transform.SetParent(/* … */);
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Transform.position;
        if (x24 == 0) goto B26;
        UnityEngine.Transform.set_position(/* … */);
        if (w22 == 0) goto B28;
        // cmp w22, #1
        if (ArmCondition.EQ) goto B15;
        // cmp w22, #2
        if (ArmCondition.NE) goto B20;
        if (x0 == 0) goto B26;
        UIPartsTutorialCursor.SetupCusrorOnly(/* … */);
        goto B20;

    B15:
        if (x0 == 0) goto B26;
        UIPartsTutorialCursor.SetupBalloon(/* … */);
        goto B20;

    B28:
        if (x0 == 0) goto B26;
        UIPartsTutorialCursor.SetupArrow(/* … */);
        if (x0 == 0) goto B26;
        UIPartsTutorialCursor.SetArrowParent(/* … */);

    B20:
        if (x0 == 0) goto B26;
        UIPartsTutorialCursor.SetCircleOffset(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B26;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B26;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B26;
        UnityEngine.Transform.SetAsLastSibling(/* … */);
        return;

    B26:
        UnresolvedCall();
    }

}
