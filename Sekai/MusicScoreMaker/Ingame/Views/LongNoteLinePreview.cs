// Sekai.MusicScoreMaker.Ingame.Views.LongNoteLinePreview
namespace Sekai.MusicScoreMaker.Ingame.Views;

class LongNoteLinePreview
{
    static LongNoteLinePreview()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public LongNoteLinePreview()
    {
        TailCall(UnityEngine.UI.MaskableGraphic..ctor);
    }

    private void CacheSpriteUVs(Sprite sprite)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        UnresolvedCall();
        if (x20 == 0) goto B13;
        _ = UnityEngine.Sprite.uv;
        if (x0 == 0) goto B13;
        if (w8 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B12;
        // cmp w8, #2
        if (ArmCondition.LS) goto B12;
        return;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
    }

    private int CalculateSegmentCount(Vector2 lineStartPoint, Vector2 lineEndPoint)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        _ = ClientConfig.MusicScoreMaker.LongNoteSegmentLength;
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B3;

    B3:
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B5:
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B6:
        if (w8 == 0) goto B11;

    B7:
        // cmp w8, #1
        // fcmp s1, s0
        return Result();

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B11:
        UnresolvedCall();
        goto B7;
    }

    private void EnsureSegmentLengthFromConfig()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        _ = ClientConfig.MusicScoreMaker.LongNoteSegmentLength;
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B3;

    B3:

    B4:
        return;
    }

    private static Material GetOrCreateSharedMaterial(Texture texture, bool isSelected)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w20 & (1UL << 0)) == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        goto B9;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:

    B9:
        if (x21 == 0) goto B23;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B15;
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        goto B22;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        if (x23 == 0) goto B23;
        UnityEngine.Material.set_mainTexture(/* … */);
        if (w20 == 0) goto B21;
        if (x0 == 0) goto B23;
        UnityEngine.Material.SetColor(/* … */);

    B21:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B22:
        return Result();

    B23:
        UnresolvedCall();
    }

    private bool IsPointInTriangle(Vector2 point, Vector2 v1, Vector2 v2, Vector2 v3)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        // fcmp s0, s1
        // fcmp s2, s3
        // cmp w9, w8
        if (ArmCondition.EQ) goto B6;
        // fcmp s0, s1
        // fcmp s0, s1
        goto B7;

    B6:

    B7:
        return Result();
    }

    public bool IsPointerOver(PointerEventData pointerEventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B33;
        _ = UnityEngine.EventSystems.PointerEventData.pressEventCamera;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(/* … */);
        _ = UnityEngine.UI.Graphic.canvasRenderer;
        if (x0 == 0) goto B33;
        UnityEngine.CanvasRenderer.GetMesh(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B30;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B30;

    B10:
        if (x20 == 0) goto B33;
        _ = UnityEngine.Mesh.vertices;
        _ = UnityEngine.Mesh.triangles;
        if (x0 == 0) goto B33;
        if (x19 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B30;
        goto B16;

    B15:
        // cmp w9, w8
        if (ArmCondition.GE) goto B30;

    B16:
        // cmp w10, w8
        if (ArmCondition.HS) goto B32;
        // cmp w9, w11
        if (ArmCondition.HS) goto B32;
        // cmp w12, w8
        if (ArmCondition.HS) goto B32;
        // cmp w10, w11
        if (ArmCondition.HS) goto B32;
        // cmp w28, w8
        if (ArmCondition.HS) goto B32;
        // cmp w8, w11
        if (ArmCondition.HS) goto B32;
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        // fcmp s0, s1
        // fcmp s2, s3
        // cmp w9, w8
        if (ArmCondition.EQ) goto B15;
        // fcmp s0, s1
        // fcmp s0, s1
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B31;

    B29:
        // cmp w8, #0
        if (ArmCondition.GT) goto B33;

    B30:

    B31:
        return Result();

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
    }

    private bool IsScrollOnlyChange(in LongNoteLinePreview.ViewData newData, in LongNoteLinePreview.ViewData oldData, out float yDelta)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // fcmp s0, s1
        if (ArmCondition.NE) goto B19;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B19;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B19;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        // fcmp s0, s1
        // fcmp s2, s0
        // fcmp s2, s1
        if (ArmCondition.PL) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        // fcmp s1, s2
        // fcmp s1, s0
        // fcmp s2, s1
        if (ArmCondition.PL) goto B19;
        // fcmp s1, s2
        // fcmp s1, s0
        // fcmp s1, s0
        if (ArmCondition.PL) goto B19;
        // cmp w8, w9
        if (ArmCondition.NE) goto B19;
        // cmp w8, w9
        if (ArmCondition.NE) goto B19;
        // cmp w8, w9
        if (ArmCondition.NE) goto B19;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Object.op_Inequality(/* … */);
        return Result();

    B19:
        return Result();
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        // cmp w9, #0
        if (ArmCondition.GT) goto B49;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        // cmp w9, #0
        if (ArmCondition.GT) goto B49;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B50;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B50;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B13;

    B11:
        if (w8 == 0) goto B23;

    B12:
        UnityEngine.Object.Destroy(/* … */);

    B13:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B17:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        goto B11;

    B23:
        UnresolvedCall();
        goto B12;

    B24:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x0 == 0) goto B50;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B50;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B50;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B33;

    B31:
        if (w8 == 0) goto B43;

    B32:
        UnityEngine.Object.Destroy(/* … */);

    B33:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B44;
        if ((w9 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B38;
        goto B39;

    B37:
        if ((w9 & (1UL << 0)) != 0) goto B39;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        goto B31;

    B43:
        UnresolvedCall();
        goto B32;

    B44:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B45:
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        if (x0 == 0) goto B50;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        UnresolvedCall();

    B49:
        return;

    B50:
        UnresolvedCall();
        goto B58;
        goto B63;
        goto B58;
        goto B63;
        goto B58;
        goto B63;
        goto B58;
        goto B63;

    B58:
        // cmp w1, #1
        if (ArmCondition.NE) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B45;
        goto B65;

    B62:
        UnresolvedCall();
        goto B67;

    B63:
        // cmp w1, #1
        if (ArmCondition.NE) goto B66;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B25;

    B65:
        UnresolvedCall();

    B66:
        UnresolvedCall();

    B67:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        if (x1 == 0) goto B4;
        UnityEngine.UI.VertexHelper.Clear(/* … */);
        if (w8 == 0) goto B3;
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.LongNoteLinePreview.PopulateEasedMesh);

    B3:
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.LongNoteLinePreview.PopulateStraightMesh);

    B4:
        UnresolvedCall();
    }

    private void PopulateEasedMesh(VertexHelper vh)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        MusicScoreMaker.Ingame.Views.LongNoteLinePreview.CalculateSegmentCount(/* … */);
        // fcmp s0, s13
        // fcmp s0, #0.0
        CallIndirect(x9);
        // cmp w21, #1
        if (ArmCondition.LT) goto B13;
        // fcmp s0, s13
        // fcmp s0, #0.0
        if (x19 == 0) goto B14;
        goto B8;

    B5:
        if (w8 == 0) goto B12;

    B6:
        CP.Easing.Quad.EaseIn(/* … */);
        CP.Easing.Quad.EaseIn(/* … */);

    B7:
        // fcmp s13, s3
        // fcmp s13, #0.0
        _ = UnityEngine.UI.VertexHelper.currentVertCount;
        UnresolvedCall();
        UnityEngine.UI.VertexHelper.AddVert(/* … */);
        UnresolvedCall();
        UnityEngine.UI.VertexHelper.AddVert(/* … */);
        UnresolvedCall();
        UnityEngine.UI.VertexHelper.AddVert(/* … */);
        UnresolvedCall();
        UnityEngine.UI.VertexHelper.AddVert(/* … */);
        UnityEngine.UI.VertexHelper.AddTriangle(/* … */);
        UnityEngine.UI.VertexHelper.AddTriangle(/* … */);
        // cmp w21, w26
        if (ArmCondition.EQ) goto B13;

    B8:
        // cmp w24, #1
        if (ArmCondition.NE) goto B5;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.Easing.Quad.EaseOut(/* … */);
        CP.Easing.Quad.EaseOut(/* … */);
        goto B7;

    B12:
        UnresolvedCall();
        goto B6;

    B13:
        return;

    B14:
        // cmp w24, #1
        if (ArmCondition.NE) goto B18;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.Easing.Quad.EaseOut(/* … */);
        CP.Easing.Quad.EaseOut(/* … */);
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        CP.Easing.Quad.EaseIn(/* … */);
        CP.Easing.Quad.EaseIn(/* … */);
        UnresolvedCall();
    }

    private void PopulateStraightMesh(VertexHelper vh)
    {
        CallIndirect(x9);
        if (x19 == 0) goto B2;
        // fcmp s1, s3
        // fcmp s1, #0.0
        // fcmp s2, s3
        // fcmp s2, #0.0
        _ = UnityEngine.UI.VertexHelper.currentVertCount;
        UnresolvedCall();
        UnityEngine.UI.VertexHelper.AddVert(/* … */);
        UnresolvedCall();
        UnityEngine.UI.VertexHelper.AddVert(/* … */);
        UnresolvedCall();
        UnityEngine.UI.VertexHelper.AddVert(/* … */);
        UnresolvedCall();
        UnityEngine.UI.VertexHelper.AddVert(/* … */);
        UnityEngine.UI.VertexHelper.AddTriangle(/* … */);
        TailCall(UnityEngine.UI.VertexHelper.AddTriangle);

    B2:
        UnresolvedCall();
    }

    public void ResetForPool()
    {
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B4:
        UnresolvedCall();
    }

    public void SetActive(bool flag)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w0, w19
        if (ArmCondition.EQ) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B11;
        UnityEngine.Shader.Find(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();

    B11:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;

    B12:
        UnresolvedCall();
    }

    public void UpdateColor(bool isSelected)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        CallIndirect(x9);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        MusicScoreMaker.Ingame.Views.LongNoteLinePreview.GetOrCreateSharedMaterial(/* … */);
        CallIndirect(x9);
        return;
    }

    public void UpdateView(LongNoteLinePreview.ViewData viewData, bool isSelected = false)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B6:
        if (x0 == 0) goto B54;
        _ = UnityEngine.Sprite.texture;
        if (w9 == 0) goto B23;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B24;

    B9:
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B11:
        if (w8 == 0) goto B22;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.LogUtility.LogError(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B54;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B53;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B54;
        TailCall(UnityEngine.GameObject.SetActive);

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B22:
        UnresolvedCall();
        goto B12;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;

    B24:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B54;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B54;
        UnityEngine.GameObject.SetActive(/* … */);

    B28:
        if (x0 == 0) goto B54;
        _ = UnityEngine.Sprite.texture;
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B37;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w8 != 0) goto B38;

    B35:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B41;
        goto B49;

    B37:
        if (w8 == 0) goto B35;

    B38:
        UnresolvedCall();
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        MusicScoreMaker.Ingame.Views.LongNoteLinePreview.GetOrCreateSharedMaterial(/* … */);
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.NE) goto B49;

    B41:
        MusicScoreMaker.Ingame.Views.LongNoteLinePreview.IsScrollOnlyChange(/* … */);
        if (w0 == 0) goto B49;
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();

    B44:
        // fcmp s0, s2
        // fcmp s1, s0
        if (ArmCondition.MI) goto B48;
        if (x0 == 0) goto B54;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B54;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);

    B48:
        UnresolvedCall();
        goto B53;

    B49:
        if ((w8 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();

    B51:
        if (x21 == 0) goto B54;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        MusicScoreMaker.Ingame.Views.LongNoteLinePreview.CacheSpriteUVs(/* … */);
        CallIndirect(x9);

    B53:
        return;

    B54:
        UnresolvedCall();
    }

    public int get_NoteId()
    {
        return Result();
    }

    public override Texture get_mainTexture()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        if (w9 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B12;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B6:
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Material.mainTexture;
        if (w9 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B9:
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.Material.get_mainTexture);

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B12:
        if (w8 == 0) goto B14;
        return Result();

    B14:
        UnresolvedCall();
        return Result();

    B15:
        UnresolvedCall();
    }

}
