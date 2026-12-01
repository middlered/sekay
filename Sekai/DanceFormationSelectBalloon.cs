// Sekai.DanceFormationSelectBalloon
namespace Sekai;

class DanceFormationSelectBalloon
{
    public DanceFormationSelectBalloon()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Close()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        TweenBase.AddCallback(/* … */);
        if (x0 == 0) goto B5;
        TailJumpIndirect(x3);

    B5:
        UnresolvedCall();
    }

    public void Initialize(List<int> charactersIds, int[] editFormation, int formationNumberMax, Action<int> onChangeFormation)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B30;
        // cmp w8, #1
        if (x22 == 0) goto B17;
        if (ArmCondition.LT) goto B18;

    B6:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B35;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w1, w8
        if (ArmCondition.HS) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B25;
        DanceFormationCharacterIcon.Setup(/* … */);
        // cmp w28, w21
        if (ArmCondition.LE) goto B13;
        if (x0 == 0) goto B26;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);

    B13:
        if (x0 == 0) goto B27;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B28;
        UnresolvedCall();
        // cmp w8, w9
        if (ArmCondition.LT) goto B6;
        goto B18;

    B17:
        if (ArmCondition.GE) goto B34;

    B18:
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x21 == 0) goto B32;
        UnityEngine.Transform.set_localScale(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();

    B24:
        return;

    B25:
        UnresolvedCall();
        goto B79;

    B26:
        UnresolvedCall();
        goto B79;

    B27:
        UnresolvedCall();
        goto B79;

    B28:
        UnresolvedCall();
        goto B79;

    B29:
        UnresolvedCall();
        goto B79;

    B30:
        UnresolvedCall();
        goto B79;

    B31:
        UnresolvedCall();
        goto B79;

    B32:
        UnresolvedCall();
        goto B79;

    B33:
        UnresolvedCall();
        goto B79;

    B34:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 != 0) goto B36;

    B35:
        UnresolvedCall();
        goto B79;

    B36:
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        goto B79;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;

    B76:
        // cmp w1, #1
        if (ArmCondition.NE) goto B78;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B69;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B68;
        UnresolvedCall();

    B68:
        CP.LogUtility.LogException(/* … */);
        goto B24;

    B78:
        UnresolvedCall();

    B69:
        UnresolvedCall();
        UnresolvedCall();

    B79:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnClickCancel()
    {
        TailCall(Sekai.DanceFormationSelectBalloon.Close);
    }

    private void OnClickIcon(DanceFormationCharacterIcon icon)
    {
        if (x1 == 0) goto B3;
        if (x8 == 0) goto B3;
        CallIndirect(x9);
        DanceFormationSelectBalloon.Close(/* … */);
        return;

    B3:
        UnresolvedCall();
    }

    private void OnFinishCloseTween(TweenBase tween)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Open(DanceFormationCharacterIcon targetIcon, int selectDeckIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();

    B41:
        if (x0 == 0) goto B33;
        UnityEngine.Transform.set_localScale(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B33;
        TweenBase.ClearCallback(/* … */);
        if (x0 == 0) goto B33;
        CallIndirect(x9);
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.transform;
        if (x21 == 0) goto B33;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B33;
        _ = UnityEngine.Transform.localPosition;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B33;
        _ = UnityEngine.Transform.localPosition;
        if (x22 == 0) goto B33;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if ((w9 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B43:
        if ((w9 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B32;
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B32;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B16;

    B26:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B27:
        if (x0 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x19 == 0) goto B33;
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B33;
        UnityEngine.Behaviour.set_enabled(/* … */);
        return;

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        goto B44;
        goto B44;

    B44:
        // cmp w1, #1
        if (ArmCondition.NE) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B27;
        UnresolvedCall();

    B47:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateFormation(int[] editFormation)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        if (x19 == 0) goto B20;

    B5:
        // cmp x21, x8
        if (ArmCondition.GE) goto B21;
        // cmp x21, x8
        if (ArmCondition.HS) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B19;
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B19;
        CallIndirect(x9);
        // cmp w26, w8
        if (ArmCondition.LE) goto B13;
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B19;
        goto B16;

    B13:
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B19;

    B16:
        if (x0 == 0) goto B19;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B5;

    B19:
        UnresolvedCall();

    B20:
        // cmp w8, #0
        if (ArmCondition.GT) goto B19;

    B21:
        return;

    B22:
        UnresolvedCall();
    }

    public Action<int> get_OnChangeFormation()
    {
        return Result();
    }

    public void set_OnChangeFormation(Action<int> value)
    {
        TailCall(Unresolved);
    }

}
