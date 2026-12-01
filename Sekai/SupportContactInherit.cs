// Sekai.SupportContactInherit
namespace Sekai;

class SupportContactInherit
{
    public SupportContactInherit()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private List<string> CreateInheritReasonItems()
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B6;
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        return Result();

    B6:
        UnresolvedCall();
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Initialize(Action<string, string> onSucceededValidation)
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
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

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B15;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        WordingManager.Get(/* … */);
        if (x23 == 0) goto B15;
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B15;
        SupportContactItemParts.Initialize(/* … */);
        WordingManager.Get(/* … */);
        SupportContactInherit.CreateInheritReasonItems(/* … */);
        if (x21 == 0) goto B15;
        SupportContactItemParts.Initialize(/* … */);
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B15;
        SupportContactItemParts.Initialize(/* … */);
        if (x0 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);

    B3:
        return;

    B15:
        UnresolvedCall();
    }

    private void OnClickSend()
    {
        if ((w8 & (1UL << 0)) != 0) goto B70;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B70:
        if (x0 == 0) goto B41;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        if ((w9 & (1UL << 0)) != 0) goto B72;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B72:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B75;
        SupportContactItemParts.GetContents(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B79;

    B75:
        UnresolvedCall();
        if (x0 == 0) goto B35;
        if (w8 == 0) goto B38;
        UnresolvedCall();
        _ = SupportContactItemParts.Title;
        if (x0 == 0) goto B33;
        System.String.Replace(/* … */);
        if (x0 == 0) goto B34;
        System.String.Replace(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B36;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B37;
        UnresolvedCall();
        SupportContactItemParts.GetContents(/* … */);
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B40;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B39;
        UnresolvedCall();
        System.String.Concat(/* … */);
        goto B4;

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B77:
        if (x0 == 0) goto B41;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B41;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x19 == 0) goto B31;
        if (x0 == 0) goto B41;
        _ = UI.CustomTextMesh.Text;
        CallIndirect(x8);
        goto B31;

    B79:
        if (x0 == 0) goto B42;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B43;
        UnityEngine.GameObject.SetActive(/* … */);
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B31:
        return;

    B32:
        UnresolvedCall();
        goto B44;

    B33:
        UnresolvedCall();
        goto B44;

    B34:
        UnresolvedCall();
        goto B44;

    B35:
        UnresolvedCall();
        goto B44;

    B36:
        UnresolvedCall();
        goto B44;

    B37:
        UnresolvedCall();
        goto B44;

    B38:
        UnresolvedCall();
        goto B44;

    B39:
        UnresolvedCall();
        goto B44;

    B40:
        UnresolvedCall();
        goto B44;

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        goto B44;

    B43:
        UnresolvedCall();

    B44:
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;

    B66:
        // cmp w1, #1
        if (ArmCondition.NE) goto B69;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B77;
        UnresolvedCall();

    B69:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}
