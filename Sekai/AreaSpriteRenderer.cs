// Sekai.AreaSpriteRenderer
namespace Sekai;

class AreaSpriteRenderer
{
    static AreaSpriteRenderer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public AreaSpriteRenderer()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void AttachDefaultMaterial()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w20, #2
        if (ArmCondition.NE) goto B4;
        return;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AreaSpriteRenderer.GetUseMaterial(/* … */);
        if (x19 == 0) goto B8;
        TailCall(UnityEngine.Renderer.set_material);

    B8:
        UnresolvedCall();
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        // cmp w21, #2
        if (ArmCondition.EQ) goto B9;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AreaSpriteRenderer.GetUseMaterial(/* … */);
        if (x20 == 0) goto B10;
        UnityEngine.Renderer.set_material(/* … */);

    B9:
        AreaSpriteRenderer.UpdateColor(/* … */);
        AreaSpriteRenderer.SetupPixcelSize(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    public static Material GetUseMaterial(AreaSpriteRenderer.MaterialType materialType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B25;

    B4:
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
        if (x0 == 0) goto B25;

    B6:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B10;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        goto B23;

    B10:
        // cmp w19, #1
        if (ArmCondition.EQ) goto B14;
        if (w19 != 0) goto B20;
        UnityEngine.Resources.Load(/* … */);
        if (x0 != 0) goto B15;
        goto B17;

    B14:
        UnityEngine.Resources.Load(/* … */);
        if (x0 == 0) goto B17;

    B15:
        // cmp w10, w9
        if (ArmCondition.LO) goto B26;
        // cmp x8, x1
        if (ArmCondition.NE) goto B26;

    B17:
        if (w8 == 0) goto B21;

    B18:
        if (x0 != 0) goto B22;
        goto B25;

    B20:
        if (w8 != 0) goto B18;

    B21:
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B22:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B23:
        if (x0 == 0) goto B25;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
    }

    private void OnValidate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        AreaSpriteRenderer.SetupPixcelSize(/* … */);
        AreaSpriteRenderer.UpdateScale(/* … */);
        AreaSpriteRenderer.UpdateColor(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.Renderer.set_sortingOrder(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        // cmp w21, #2
        if (ArmCondition.EQ) goto B10;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        AreaSpriteRenderer.GetUseMaterial(/* … */);
        if (x19 == 0) goto B11;
        UnityEngine.Renderer.set_material(/* … */);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void SetOrderInLayerOfGroup(int orderInLayer)
    {
        if ((w8 & (1UL << 0)) == 0) goto B18;
        if (w9 == 0) goto B19;

    B17:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B3:
        if (x0 != 0) goto B20;
        goto B14;

    B18:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w9 != 0) goto B17;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B7:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B14;

    B20:
        UnityEngine.Renderer.set_sortingOrder(/* … */);
        if (x0 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;

    B11:
        // cmp w21, w8
        if (ArmCondition.GE) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B14;
        AreaSpriteRenderer.set_SortingOrder(/* … */);
        if (x0 != 0) goto B11;

    B14:
        UnresolvedCall();

    B15:
        return;
    }

    public void SetSortingLayerNameOfGroup(string sortingLayerName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B20;
        if (w9 == 0) goto B21;

    B19:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B3:
        if (x0 != 0) goto B8;
        goto B15;

    B20:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w9 != 0) goto B19;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B7:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B15;

    B8:
        UnityEngine.Renderer.set_sortingLayerName(/* … */);
        if (x0 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;

    B11:
        // cmp w21, w8
        if (ArmCondition.GE) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        UnityEngine.Renderer.set_sortingLayerName(/* … */);
        if (x0 != 0) goto B11;

    B15:
        UnresolvedCall();

    B22:
        return;
    }

    private void SetupPixcelSize()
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
        if (x0 == 0) goto B17;
        _ = UnityEngine.SpriteRenderer.sprite;
        if (w9 == 0) goto B20;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        goto B11;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B11:
        if (w8 != 0) goto B3;
        if (x0 == 0) goto B17;
        _ = UnityEngine.SpriteRenderer.sprite;
        if (x0 == 0) goto B17;
        _ = UnityEngine.Sprite.bounds;
        if (x0 == 0) goto B17;
        _ = UnityEngine.SpriteRenderer.sprite;
        if (x0 == 0) goto B17;
        _ = UnityEngine.Sprite.bounds;
        return;

    B17:
        UnresolvedCall();
    }

    public void UpdateColor()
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
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.SpriteRenderer.set_color);

    B8:
        UnresolvedCall();
    }

    public void UpdateOrder()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Renderer.set_sortingOrder);

    B5:
        UnresolvedCall();
    }

    private void UpdateScale()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B19;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;

    B6:
        if (x0 == 0) goto B20;
        _ = UnityEngine.SpriteRenderer.sprite;
        if (w9 == 0) goto B23;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        goto B19;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;

    B11:
        if (w8 == 0) goto B19;
        if (x0 == 0) goto B20;
        _ = UnityEngine.SpriteRenderer.sprite;
        if (x0 == 0) goto B20;
        _ = UnityEngine.Sprite.bounds;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B20;
        UnityEngine.Transform.set_localScale(/* … */);

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    public Color get_BaseColor()
    {
        return Result();
    }

    public float get_Height()
    {
        return Result();
    }

    public Color get_MultiplicationColor()
    {
        return Result();
    }

    public int get_OrderInLayerOffset()
    {
        return Result();
    }

    public Vector2 get_Pivot()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.SpriteRenderer.sprite;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Sprite.get_pivot);

    B3:
        UnresolvedCall();
    }

    public Vector2 get_PixcelSize()
    {
        return Result();
    }

    public AreaSpriteRenderer.PixcelSizeType get_SizeType()
    {
        return Result();
    }

    public string get_SortingLayerName()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Renderer.get_sortingLayerName);

    B5:
        UnresolvedCall();
    }

    public int get_SortingOrder()
    {
        return Result();
    }

    public SpriteRenderer get_Sprite()
    {
        return Result();
    }

    public float get_Width()
    {
        return Result();
    }

    public void set_BaseColor(Color value)
    {
        TailCall(Sekai.AreaSpriteRenderer.UpdateColor);
    }

    public void set_Height(float value)
    {
        TailCall(Sekai.AreaSpriteRenderer.UpdateScale);
    }

    public void set_MultiplicationColor(Color value)
    {
        TailCall(Sekai.AreaSpriteRenderer.UpdateColor);
    }

    public void set_OrderInLayerOffset(int value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B3:
        if (x0 == 0) goto B8;

    B4:
        UnityEngine.Renderer.set_sortingOrder(/* … */);
        return;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B7:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 != 0) goto B4;

    B8:
        UnresolvedCall();
    }

    public void set_PixcelSize(Vector2 value)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        TailCall(Sekai.AreaSpriteRenderer.UpdateScale);

    B2:
        return;
    }

    public void set_SizeType(AreaSpriteRenderer.PixcelSizeType value)
    {
        // cmp w1, #1
        if (ArmCondition.NE) goto B2;
        TailCall(Sekai.AreaSpriteRenderer.UpdateScale);

    B2:
        TailCall(Sekai.AreaSpriteRenderer.SetupPixcelSize);
    }

    public void set_SortingLayerName(string value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Renderer.set_sortingLayerName);

    B5:
        UnresolvedCall();
    }

    public void set_SortingOrder(int value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B3:
        if (x0 == 0) goto B8;

    B4:
        UnityEngine.Renderer.set_sortingOrder(/* … */);
        return;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B7:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 != 0) goto B4;

    B8:
        UnresolvedCall();
    }

    public void set_Width(float value)
    {
        TailCall(Sekai.AreaSpriteRenderer.UpdateScale);
    }

}
