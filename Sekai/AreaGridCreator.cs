// Sekai.AreaGridCreator
namespace Sekai;

class AreaGridCreator
{
    public AreaGridCreator()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void AttachGridData(AreaGridData gridData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B6:
        if (x8 == 0) goto B10;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.Transform.set_localPosition);

    B10:
        UnresolvedCall();
    }

    private void AttachTextInfo(GameObject targetObject, int layer, int x, int y)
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
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x21 == 0) goto B15;
        _ = UnityEngine.GameObject.transform;
        if (x23 == 0) goto B15;
        _ = UnityEngine.GameObject.transform;
        if (x24 == 0) goto B15;
        UnityEngine.Transform.set_parent(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B15;
        UnityEngine.Transform.set_localPosition(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x23 == 0) goto B15;
        UnityEngine.Transform.set_localScale(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x23 == 0) goto B15;
        UnityEngine.Transform.set_localRotation(/* … */);
        UnityEngine.GameObject.set_layer(/* … */);
        UnityEngine.Object.set_name(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.TextMesh.set_fontSize(/* … */);
        UnityEngine.TextMesh.set_characterSize(/* … */);
        UnityEngine.TextMesh.set_anchor(/* … */);
        UnityEngine.TextMesh.set_alignment(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnityEngine.TextMesh.set_text(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B15;
        CP.OrderInLayerSetter.set_LayerName(/* … */);
        CP.OrderInLayerSetter.set_OrderInLayer(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    public void Create(AreaGridData gridData)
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

    B2:
        AreaGridCreator.AttachGridData(/* … */);
        _ = UnityEngine.Component.gameObject;
        UnityEngine.LayerMask.NameToLayer(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        if (x19 == 0) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B75;
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B73;

    B6:
        if (w8 == 0) goto B72;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B73;

    B9:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B72;
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Debug.LogFormat(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B75;
        UnresolvedCall();
        if (x21 == 0) goto B75;
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B73;

    B16:
        if (w8 == 0) goto B72;
        UnresolvedCall();
        UnityEngine.Debug.LogFormat(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B71;
        if (x8 == 0) goto B74;
        goto B21;

    B20:
        // cmp w8, w9
        if (ArmCondition.GE) goto B71;

    B21:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x27 == 0) goto B75;
        _ = UnityEngine.GameObject.transform;
        _ = UnityEngine.GameObject.transform;
        if (x21 == 0) goto B75;
        UnityEngine.Transform.set_parent(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        UnityEngine.Object.set_name(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x21 == 0) goto B75;
        UnityEngine.Transform.set_localScale(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        if (x21 == 0) goto B75;
        UnityEngine.Transform.set_localPosition(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        if (x21 == 0) goto B75;
        UnityEngine.Transform.set_localRotation(/* … */);
        UnityEngine.GameObject.set_layer(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B75;
        UnityEngine.Transform.set_localPosition(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B20;
        goto B36;

    B35:
        // cmp x28, x8
        if (ArmCondition.GE) goto B20;

    B36:
        if (x9 == 0) goto B75;
        // cmp w8, w10
        if (ArmCondition.GE) goto B40;
        // cmp w8, w10
        if (ArmCondition.HS) goto B72;
        goto B41;

    B40:

    B41:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x21 == 0) goto B75;
        _ = UnityEngine.GameObject.transform;
        _ = UnityEngine.GameObject.transform;
        if (x23 == 0) goto B75;
        UnityEngine.Transform.set_parent(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        if (x23 == 0) goto B75;
        UnityEngine.Transform.set_localPosition(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        if (x23 == 0) goto B75;
        UnityEngine.Transform.set_localScale(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        if (x23 == 0) goto B75;
        UnityEngine.Transform.set_localRotation(/* … */);
        UnityEngine.GameObject.set_layer(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B75;
        if (x26 == 0) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnityEngine.Object.set_name(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B75;
        UnityEngine.SpriteRenderer.set_sprite(/* … */);
        UnityEngine.Renderer.set_sortingLayerName(/* … */);
        UnityEngine.Renderer.set_sortingOrder(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B75;
        AreaSpriteRenderer.set_SizeType(/* … */);
        AreaSpriteRenderer.set_PixcelSize(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B58;
        UnresolvedCall();

    B58:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        // cmn w8, #4
        if (ArmCondition.LO) goto B63;
        // cmp w8, #9
        if (ArmCondition.LT) goto B63;
        // cmp w8, w9
        if (ArmCondition.GE) goto B63;
        if (x23 != 0) goto B64;
        goto B75;

    B63:
        if (x23 == 0) goto B75;

    B64:
        AreaSpriteRenderer.set_BaseColor(/* … */);
        AreaSpriteRenderer.set_BaseColor(/* … */);
        AreaSpriteRenderer.set_SortingOrder(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (x8 == 0) goto B75;
        // cmp w9, w10
        if (ArmCondition.GE) goto B75;
        // cmp w9, w10
        if (ArmCondition.HS) goto B72;
        if (x8 == 0) goto B75;
        if (x0 == 0) goto B75;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (w8 == 0) goto B35;
        AreaGridCreator.AttachTextInfo(/* … */);
        goto B35;

    B71:
        return;

    B72:
        UnresolvedCall();

    B73:
        UnresolvedCall();
        UnresolvedCall();

    B74:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x19 != 0) goto B76;

    B75:
        UnresolvedCall();

    B76:
        _ = UnityEngine.GameObject.transform;
        UnresolvedCall();
    }

    public void Create(Vector2Int cellRange, Vector2 cellSize)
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
        _ = UnityEngine.Component.gameObject;
        UnityEngine.LayerMask.NameToLayer(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        AreaGridCreator.Delete(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B46;
        if (x8 == 0) goto B47;
        goto B6;

    B5:
        // cmp w8, w9
        if (ArmCondition.GE) goto B46;

    B6:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x27 == 0) goto B48;
        _ = UnityEngine.GameObject.transform;
        _ = UnityEngine.GameObject.transform;
        if (x19 == 0) goto B48;
        UnityEngine.Transform.set_parent(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        UnityEngine.Object.set_name(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x19 == 0) goto B48;
        UnityEngine.Transform.set_localScale(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x19 == 0) goto B48;
        UnityEngine.Transform.set_localPosition(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x19 == 0) goto B48;
        UnityEngine.Transform.set_localRotation(/* … */);
        UnityEngine.GameObject.set_layer(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B48;
        UnityEngine.Transform.set_localPosition(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;
        goto B21;

    B20:
        // cmp x23, x28
        if (ArmCondition.EQ) goto B5;

    B21:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x19 == 0) goto B48;
        _ = UnityEngine.GameObject.transform;
        _ = UnityEngine.GameObject.transform;
        if (x21 == 0) goto B48;
        UnityEngine.Transform.set_parent(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x21 == 0) goto B48;
        UnityEngine.Transform.set_localPosition(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        if (x21 == 0) goto B48;
        UnityEngine.Transform.set_localScale(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        if (x21 == 0) goto B48;
        UnityEngine.Transform.set_localRotation(/* … */);
        UnityEngine.GameObject.set_layer(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnityEngine.Object.set_name(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B48;
        UnityEngine.SpriteRenderer.set_sprite(/* … */);
        UnityEngine.Renderer.set_sortingLayerName(/* … */);
        UnityEngine.Renderer.set_sortingOrder(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B48;
        AreaSpriteRenderer.set_SizeType(/* … */);
        AreaSpriteRenderer.set_PixcelSize(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        // cmn w8, #4
        if (ArmCondition.LO) goto B42;
        // cmp w8, #9
        if (ArmCondition.LT) goto B42;
        // cmp w8, w9
        if (ArmCondition.GE) goto B42;
        if (x26 != 0) goto B43;
        goto B48;

    B42:
        if (x26 == 0) goto B48;

    B43:
        AreaSpriteRenderer.set_BaseColor(/* … */);
        AreaSpriteRenderer.set_BaseColor(/* … */);
        AreaSpriteRenderer.set_SortingOrder(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B48;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (w8 == 0) goto B20;
        AreaGridCreator.AttachTextInfo(/* … */);
        goto B20;

    B46:
        return;

    B47:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x19 != 0) goto B49;

    B48:
        UnresolvedCall();

    B49:
        _ = UnityEngine.GameObject.transform;
        UnresolvedCall();
    }

    public void Delete()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Transform.childCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B11;
        goto B7;

    B6:
        UnityEngine.Object.DestroyImmediate(/* … */);
        if (ArmCondition.EQ) goto B11;

    B7:
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B12;
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B6;
        UnresolvedCall();
        goto B6;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void UpdateView(AreaGridEditorCell editorCell)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        // cmn w8, #4
        if (ArmCondition.LO) goto B8;
        // cmp w8, #9
        if (ArmCondition.LT) goto B8;
        // cmp w8, w9
        if (ArmCondition.GE) goto B8;
        if (x20 == 0) goto B11;
        goto B10;

    B8:
        if (x20 == 0) goto B11;

    B10:
        AreaSpriteRenderer.set_BaseColor(/* … */);
        AreaSpriteRenderer.set_BaseColor(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public bool get_ShowCellPointInfo()
    {
        return Result();
    }

    public void set_ShowCellPointInfo(bool value)
    {
        return;
    }

}
