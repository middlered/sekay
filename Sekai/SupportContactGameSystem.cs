// Sekai.SupportContactGameSystem
namespace Sekai;

class SupportContactGameSystem
{
    public SupportContactGameSystem()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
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

    B2:
        if (x0 == 0) goto B15;
        SupportContactCommonParts.Initialize(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B15;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B15;
        SupportContactItemParts.Initialize(/* … */);
        WordingManager.Get(/* … */);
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

    B4:
        return;

    B15:
        UnresolvedCall();
    }

    private void OnClickSend()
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
        if (x0 == 0) goto B42;
        SupportContactCommonParts.GetContents(/* … */);
        if (x0 == 0) goto B42;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B73;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B73:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B33;
        if ((w8 & (1UL << 0)) == 0) goto B76;
        SupportContactItemParts.GetContents(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B80;

    B76:
        UnresolvedCall();
        if (x0 == 0) goto B36;
        if (w8 == 0) goto B39;
        UnresolvedCall();
        _ = SupportContactItemParts.Title;
        if (x0 == 0) goto B34;
        System.String.Replace(/* … */);
        if (x0 == 0) goto B35;
        System.String.Replace(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B37;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B38;
        UnresolvedCall();
        SupportContactItemParts.GetContents(/* … */);
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B41;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B40;
        UnresolvedCall();
        System.String.Concat(/* … */);
        goto B5;

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B78:
        if (x0 == 0) goto B42;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B42;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x19 == 0) goto B32;
        if (x0 == 0) goto B42;
        _ = UI.CustomTextMesh.Text;
        CallIndirect(x8);
        goto B32;

    B80:
        if (x0 == 0) goto B43;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B44;
        UnityEngine.GameObject.SetActive(/* … */);
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B32:
        return;

    B33:
        UnresolvedCall();
        goto B45;

    B34:
        UnresolvedCall();
        goto B45;

    B35:
        UnresolvedCall();
        goto B45;

    B36:
        UnresolvedCall();
        goto B45;

    B37:
        UnresolvedCall();
        goto B45;

    B38:
        UnresolvedCall();
        goto B45;

    B39:
        UnresolvedCall();
        goto B45;

    B40:
        UnresolvedCall();
        goto B45;

    B41:
        UnresolvedCall();
        goto B45;

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
        goto B45;

    B44:
        UnresolvedCall();

    B45:
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;

    B67:
        // cmp w1, #1
        if (ArmCondition.NE) goto B70;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B78;
        UnresolvedCall();

    B70:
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
