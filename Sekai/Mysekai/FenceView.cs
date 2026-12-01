// Sekai.Mysekai.FenceView
namespace Sekai.Mysekai;

class FenceView
{
    static FenceView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B7;
        if (w8 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        TailCall(Unresolved);

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    public FenceView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B4:
        if (w8 == 0) goto B10;

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B6;
        goto B7;
    }

    public void CacheMeshFilters()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);
    }

    private Vector3 GetFenceSamplePosition(int index)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x8 == 0) goto B7;

    B3:
        // cmp w9, w19
        if (ArmCondition.LS) goto B8;
        return Result();

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    public void HideAll()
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

    B2:
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B49:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B4;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if ((w9 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B50:
        if ((w9 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B16;

    B25:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B26:
        return;

    B27:
        UnresolvedCall();
        goto B31;

    B28:
        UnresolvedCall();
        goto B31;

    B29:
        UnresolvedCall();
        goto B31;

    B30:
        UnresolvedCall();

    B31:

    B32:
        UnresolvedCall();
        goto B40;
        goto B40;
        goto B40;
        goto B44;
        goto B44;
        goto B44;
        goto B40;
        goto B44;

    B40:
        // cmp w1, #1
        if (ArmCondition.NE) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B26;
        UnresolvedCall();

    B43:
        UnresolvedCall();
        goto B48;

    B44:
        // cmp w1, #1
        if (ArmCondition.NE) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Initialize()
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

    B2:
        if (w8 == 0) goto B6;
        if (x8 == 0) goto B7;

    B4:
        if (x0 != 0) goto B10;
        goto B63;

    B6:
        UnresolvedCall();
        if (x8 != 0) goto B4;

    B7:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiMaterialBuilder>(/* … */);
        if (w8 != 0) goto B95;
        UnresolvedCall();

    B95:
        UnresolvedCall();
        if (x0 == 0) goto B63;

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B11:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if ((w9 & (1UL << 0)) != 0) goto B96;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B96:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B55;
        if (x0 == 0) goto B56;
        // cmp w8, #6
        // ccmp w8, #3, #4, ne
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B54;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.Renderer.sharedMaterial;
        if (w8 != 0) goto B25;
        goto B24;

    B23:
        if (w8 != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        if (x0 == 0) goto B60;
        Mysekai.MysekaiMaterialBuilder.SetRenderQueue(/* … */);
        goto B11;

    B30:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B31:
        if (x0 == 0) goto B63;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B33:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B52;
        if ((w9 & (1UL << 0)) != 0) goto B97;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B38;
        goto B39;

    B97:
        if ((w9 & (1UL << 0)) != 0) goto B39;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B58;
        if (x0 == 0) goto B59;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B57;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B45;
        _ = UnityEngine.Renderer.sharedMaterial;
        if (w8 != 0) goto B47;
        goto B46;

    B45:
        if (w8 != 0) goto B47;

    B46:
        UnresolvedCall();

    B47:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        if (x0 == 0) goto B61;
        Mysekai.MysekaiMaterialBuilder.SetRenderQueue(/* … */);
        goto B33;

    B52:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B53:
        return;

    B54:
        UnresolvedCall();
        goto B62;

    B55:
        UnresolvedCall();
        goto B62;

    B56:
        UnresolvedCall();
        goto B62;

    B57:
        UnresolvedCall();
        goto B62;

    B58:
        UnresolvedCall();
        goto B62;

    B59:
        UnresolvedCall();
        goto B62;

    B60:
        UnresolvedCall();
        goto B62;

    B61:
        UnresolvedCall();

    B62:

    B63:
        UnresolvedCall();
        goto B86;
        goto B86;
        goto B90;
        goto B86;
        goto B86;
        goto B90;
        goto B90;
        goto B86;
        goto B90;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B86;
        goto B90;
        goto B90;

    B86:
        // cmp w1, #1
        if (ArmCondition.NE) goto B89;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B53;
        UnresolvedCall();

    B89:
        UnresolvedCall();
        goto B94;

    B90:
        // cmp w1, #1
        if (ArmCondition.NE) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B31;
        UnresolvedCall();

    B93:
        UnresolvedCall();

    B94:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetupPreview(int i)
    {
        Mysekai.FenceView.HideAll(/* … */);
        Mysekai.FenceView.SwitchWing(/* … */);
        Mysekai.FenceView.SwitchPole(/* … */);
        if (w20 != 0) goto B2;
        Mysekai.FenceView.SwitchPole(/* … */);

    B2:
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B4:
        if (x8 != 0) goto B8;
        goto B12;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B7:
        UnresolvedCall();
        if (x8 == 0) goto B12;

    B8:
        // cmp w9, w20
        if (ArmCondition.LS) goto B13;
        if (x21 == 0) goto B12;
        UnityEngine.Transform.set_localPosition(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.GameObject.SetActive);

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
    }

    public void SetupTutorialPreview(FenceView.TutorialPreviewSet previewSet)
    {
        Mysekai.FenceView.HideAll(/* … */);
        // cmp w20, #1
        if (ArmCondition.LE) goto B15;
        // cmp w20, #2
        if (ArmCondition.EQ) goto B3;
        // cmp w20, #3
        if (ArmCondition.EQ) goto B3;
        // cmp w20, #4
        if (ArmCondition.EQ) goto B2;
        goto B6;

    B15:
        if (w20 == 0) goto B8;
        // cmp w20, #1
        if (ArmCondition.NE) goto B6;

    B2:
        goto B4;

    B3:

    B4:
        Mysekai.FenceView.SwitchWing(/* … */);

    B5:
        Mysekai.FenceView.SwitchPole(/* … */);

    B6:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        Mysekai.FenceView.SwitchWing(/* … */);
        Mysekai.FenceView.SwitchPole(/* … */);
        goto B5;

    B9:
        UnresolvedCall();
    }

    public void SwitchPole(PoleType poleType, bool active)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B26:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B16;
        // cmp w9, w20
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();
        goto B19;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();

    B19:
        goto B22;
        goto B22;
        goto B22;

    B22:
        // cmp w1, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B15;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SwitchWing(WingType wingType, bool active)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B26:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B16;
        // cmp w9, w20
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();
        goto B19;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();

    B19:
        goto B22;
        goto B22;
        goto B22;

    B22:
        // cmp w1, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B15;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public MeshFilter[] get_MeshFilters()
    {
        return Result();
    }

    private void set_MeshFilters(MeshFilter[] value)
    {
        TailCall(Unresolved);
    }

}
