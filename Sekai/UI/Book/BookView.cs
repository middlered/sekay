// Sekai.UI.Book.BookView
namespace Sekai.UI.Book;

class BookView
{
    public BookView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void AddCurrentPageIndex(float addValue)
    {
        // fcmp s0, #0.0
        if (ArmCondition.NE) goto B2;
        return;

    B2:
        UI.Book.BookView.SetChangeValue(/* … */);
        TailCall(Sekai.UI.Book.BookView.set_CurrentPosition);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B5:
        _ = UI.Book.BookView.material;
        if (x21 == 0) goto B8;
        CallIndirect(x9);
        // cmp w22, w8
        if (ArmCondition.LT) goto B5;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private Matrix4x4 CalcCanvas2LocalMatrix()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponentsInParent<__Il2CppFullySharedGenericType>(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Transform.worldToLocalMatrix;
        if (x20 == 0) goto B8;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Transform.worldToLocalMatrix;
        _ = UnityEngine.Matrix4x4.inverse;
        UnityEngine.Matrix4x4.op_Multiply(/* … */);
        return Result();

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    private Vector2 CalcResolution()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B11;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B6:
        if (x20 == 0) goto B13;
        if (w8 == 0) goto B11;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Canvas.isRootCanvas;
        if (w0 == 0) goto B11;
        return Result();

    B11:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.RectTransform.rect;
        return Result();

    B13:
        UnresolvedCall();
    }

    public void Release()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B6;

    B5:
        UnityEngine.Object.Destroy(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B30:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B22;
        _ = UnityEngine.GameObject.gameObject;
        if (w8 != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        if (x19 == 0) goto B23;
        UnresolvedCall();
        if (w0 == 0) goto B21;
        // cmp w2, #1
        if (ArmCondition.LT) goto B20;
        System.Array.Clear(/* … */);

    B20:
        return;

    B21:
        return;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        goto B26;
        goto B26;
        goto B26;

    B26:
        // cmp w1, #1
        if (ArmCondition.NE) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetChangeValue(float value)
    {
        System.Single.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Transform.childCount;
        // fcmp s0, s8
        if (ArmCondition.HI) goto B22;

    B18:
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Transform.childCount;
        if (x8 != 0) goto B11;
        goto B14;

    B6:
        if (x0 == 0) goto B15;
        _ = UnityEngine.Transform.childCount;
        // fcmp s0, s8
        if (ArmCondition.LS) goto B18;

    B22:
        // fcmp s8, #0.0
        if (x8 == 0) goto B14;

    B11:
        TailJumpIndirect(x2);

    B12:
        if (x0 == 0) goto B15;
        _ = UnityEngine.Transform.childCount;
        if (x8 != 0) goto B11;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void SetCurrentPageIndex(float value)
    {
        UI.Book.BookView.SetChangeValue(/* … */);
        TailCall(Sekai.UI.Book.BookView.set_CurrentPosition);
    }

    public void SetPageAnim(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Transform.childCount;
        goto B14;

    B4:
        goto B15;

    B5:
        if (x0 == 0) goto B9;
        _ = UnityEngine.Transform.childCount;

    B14:

    B15:
        UI.Book.BookView.SetChangeValue(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public void Setup(List<Texture> textures, bool isHalf, bool isCanClose, Vector2 baseSize)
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        SRF.SRFTransformExtensions.GetChildren(/* … */);
        if (x0 == 0) goto B77;
        if (x9 == 0) goto B96;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B96:
        UnresolvedCall();
        goto B97;

    B8:

    B97:
        CallIndirect(x9);
        goto B11;

    B10:
        UnityEngine.Object.Destroy(/* … */);

    B11:
        if (x23 == 0) goto B78;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if (x23 == 0) goto B80;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if (x0 == 0) goto B81;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B79;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B10;
        UnresolvedCall();
        goto B10;

    B30:
        if (x24 == 0) goto B38;

    B31:
        if (x9 == 0) goto B35;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B33;

    B35:
        UnresolvedCall();
        goto B37;

    B36:

    B37:
        CallIndirect(x8);

    B38:
        if (x23 != 0) goto B83;
        if (x22 == 0) goto B77;
        // cmp w8, #1
        if (ArmCondition.LT) goto B50;

    B42:
        System.Int32.ToString(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x24 == 0) goto B77;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B77;
        UnityEngine.Transform.set_parent(/* … */);
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B101;
        UnresolvedCall();

    B101:
        if (x0 == 0) goto B77;
        UnityEngine.Transform.set_localScale(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x25 == 0) goto B77;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        CallIndirect(x9);
        CallIndirect(x9);
        if (x0 == 0) goto B77;
        UnresolvedCall();
        // cmp w8, w9
        if (ArmCondition.LT) goto B42;

    B50:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x24 == 0) goto B77;
        CallIndirect(x9);
        CallIndirect(x9);
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        _ = Core.SekaiCameraAspect.CurrentAspect;
        if (w8 == 0) goto B56;
        // fcmp s1, s0
        if (ArmCondition.PL) goto B58;
        goto B59;

    B56:
        // fcmp s1, s2
        if (ArmCondition.PL) goto B61;
        goto B62;

    B58:

    B59:
        if (x23 == 0) goto B77;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        goto B64;

    B61:

    B62:
        if (x23 == 0) goto B77;

    B64:
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        UnityEngine.Transform.set_localScale(/* … */);
        UI.Book.BookView.CalcResolution(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x0 == 0) goto B77;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B77;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B77;
        CallIndirect(x9);
        if (x0 == 0) goto B77;
        CallIndirect(x9);
        if (x0 == 0) goto B77;
        CallIndirect(x9);
        if (x0 == 0) goto B77;
        CallIndirect(x9);
        if (x0 == 0) goto B77;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        UI.Book.BookView.UpdateMaterial(/* … */);
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B77;
        // cmp w8, #1
        if (ArmCondition.LT) goto B76;

    B74:
        _ = UI.Book.BookView.material;
        if (x21 == 0) goto B77;
        CallIndirect(x9);
        // cmp w19, w8
        if (ArmCondition.LT) goto B74;

    B76:
        return;

    B77:
        UnresolvedCall();

    B78:
        UnresolvedCall();
        goto B82;

    B79:
        UnresolvedCall();
        goto B82;

    B80:
        UnresolvedCall();
        goto B82;

    B81:
        UnresolvedCall();

    B82:

    B83:
        UnresolvedCall();
        goto B105;
        goto B105;
        goto B105;
        goto B105;
        goto B105;
        goto B105;
        goto B105;

    B105:
        // cmp w1, #1
        if (ArmCondition.NE) goto B107;
        UnresolvedCall();
        UnresolvedCall();
        if (x24 != 0) goto B31;
        goto B38;

    B107:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void Update()
    {
        UI.Book.BookView.UpdateMaterial(/* … */);
        // fcmp s8, #0.0
        if (ArmCondition.PL) goto B2;
        return;

    B2:
        _ = UnityEngine.Time.unscaledDeltaTime;
        // fcmp s0, s1
        if (ArmCondition.GE) goto B4;
        goto B5;

    B4:

    B5:
        // fcmp s0, s3
        // fcmp s0, #0.0
        TailCall(Sekai.UI.Book.BookView.set_CurrentPosition);
    }

    private void UpdateMaterial()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        UnresolvedCall();

    B6:
        _ = UI.Book.BookView.Resolution;
        _ = UI.Book.BookView.Resolution;
        UnityEngine.Matrix4x4.Scale(/* … */);
        UI.Book.BookView.CalcCanvas2LocalMatrix(/* … */);
        UnityEngine.Matrix4x4.op_Multiply(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        CharacterArchiveUtility.SetBookViewMaterial(/* … */);
        return;
    }

    public float get_CurrentPageIndex()
    {
        return Result();
    }

    public float get_CurrentPosition()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if (x0 == 0) goto B7;
        _ = UnityEngine.Transform.childCount;
        return Result();

    B4:
        return Result();

    B5:
        if (x0 == 0) goto B7;
        _ = UnityEngine.Transform.childCount;
        return Result();

    B7:
        UnresolvedCall();
    }

    public Vector2 get_Resolution()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UI.Book.BookView.CalcResolution(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B6:
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        return Result();
    }

    public int get_ViewCount()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Transform.childCount;
        return Result();

    B3:
        if (x0 == 0) goto B5;
        _ = UnityEngine.Transform.childCount;
        return Result();

    B5:
        UnresolvedCall();
    }

    private Material get_material()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        UnresolvedCall();
        UI.Book.BookView.UpdateMaterial(/* … */);
        return Result();
    }

    public void set_CurrentPageIndex(float value)
    {
        UI.Book.BookView.SetChangeValue(/* … */);
        TailCall(Sekai.UI.Book.BookView.set_CurrentPosition);
    }

    private void set_CurrentPosition(float value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B47:
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B46;
        _ = UnityEngine.Transform.childCount;
        // fcmp s0, s1
        if (ArmCondition.GE) goto B50;

    B48:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B53;
        goto B21;

    B7:
        if (x0 == 0) goto B46;
        _ = UnityEngine.Transform.childCount;
        // fcmp s0, s1
        if (ArmCondition.LT) goto B48;

    B50:
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        if (x0 == 0) goto B46;
        _ = UnityEngine.Transform.childCount;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B53;
        goto B21;

    B13:
        if (x0 == 0) goto B46;
        _ = UnityEngine.Transform.childCount;
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;

    B53:
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        if (x0 == 0) goto B46;
        _ = UnityEngine.Transform.childCount;
        goto B20;

    B18:
        if (x0 == 0) goto B46;
        _ = UnityEngine.Transform.childCount;

    B20:

    B21:
        _ = UI.Book.BookView.material;
        if (x0 == 0) goto B46;
        UnityEngine.Material.SetFloat(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B55;

    B23:
        return;

    B55:
        // fcmp s0, s3
        if ((w8 & (1UL << 0)) == 0) goto B32;
        // fcmp s1, s2
        if (ArmCondition.PL) goto B41;
        if (x0 == 0) goto B46;

    B28:
        // cmp w20, w8
        if (ArmCondition.GE) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B46;
        // fcmp s9, s0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B28;
        goto B46;

    B32:
        if (x0 == 0) goto B46;
        goto B35;

    B34:
        if (x0 == 0) goto B46;

    B35:
        // cmp w20, w8
        if (ArmCondition.GE) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B46;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B34;
        if (x0 == 0) goto B46;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B46;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B34;

    B41:
        if (x0 == 0) goto B46;

    B43:
        // cmp w20, w8
        if (ArmCondition.GE) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B46;
        // fcmp s9, s0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B43;

    B46:
        UnresolvedCall();
    }

}
