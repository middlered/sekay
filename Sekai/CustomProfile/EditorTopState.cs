// Sekai.CustomProfile.EditorTopState
namespace Sekai.CustomProfile;

class EditorTopState
{
    public EditorTopState(ScreenLayerCustomProfileCardEditor owner)
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public void OnEnter()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.CustomProfile.ScreenLayerCustomProfileCardEditor.RemoveScreenEditParameterIfActive);

    B5:
        UnresolvedCall();
    }

    public void OnExit()
    {
        return;
    }

    public void OnUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = NativeInput.Touches;
        if (x0 == 0) goto B34;
        if (x8 == 0) goto B33;
        goto B9;

    B7:

    B8:

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = NativeInput.Touches;
        if (x0 == 0) goto B34;
        // cmp x22, x8
        if ((w8 & (1UL << 0)) == 0) goto B33;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = NativeInput.Touches;
        if (x0 == 0) goto B34;
        // cmp x22, x9
        if (ArmCondition.HS) goto B35;
        UnresolvedCall();
        _ = UnityEngine.Touch.phase;
        // cmp w0, #3
        if (ArmCondition.EQ) goto B27;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B21;
        if (w0 != 0) goto B7;
        _ = UnityEngine.Touch.position;
        goto B8;

    B21:
        _ = UnityEngine.Touch.position;
        if (x20 == 0) goto B34;
        CustomProfile.ScreenLayerCustomProfileCardEditor.TryGetRaycastHitAllContent(/* … */);
        if (w0 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        if (x0 != 0) goto B31;
        goto B34;

    B27:
        _ = UnityEngine.Touch.position;
        if (x20 == 0) goto B34;
        CustomProfile.ScreenLayerCustomProfileCardEditor.TryGetRaycastHitAllContent(/* … */);
        if (w0 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        _ = UnityEngine.Touch.position;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B7;
        if (x0 == 0) goto B34;

    B31:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B34;
        CustomProfile.ScreenLayerCustomProfileCardEditor.SelectEditTarget(/* … */);
        goto B8;

    B33:
        return;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
    }

}
