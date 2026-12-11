// Sekai.UI.ReorderableList
namespace Sekai.UI;

class ReorderableList
{
    public ReorderableList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void AddElement(GameObject element)
    {
        if (x1 == 0) goto B5;
        _ = UnityEngine.GameObject.transform;
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        UnityEngine.Transform.SetParent(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Transform.SetAsLastSibling);

    B5:
        UnresolvedCall();
    }

    public void AddElementRange(IEnumerable<GameObject> elements)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B39;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);

    B10:
        if (x20 == 0) goto B36;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if (x20 == 0) goto B37;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        UI.ReorderableList.AddElement(/* … */);
        goto B10;

    B26:
        if (x20 == 0) goto B34;

    B27:
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);

    B34:
        if (x19 != 0) goto B40;
        return;

    B36:
        UnresolvedCall();
        goto B38;

    B37:
        UnresolvedCall();

    B38:

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        goto B49;
        goto B49;
        goto B49;
        goto B49;

    B49:
        // cmp w1, #1
        if (ArmCondition.NE) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B27;
        goto B34;

    B51:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void Awake()
    {
        TailCall(Sekai.UI.ReorderableList.set_Interactable);
    }

    public void BeginOrder(ReorderableElement element, PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        goto B6;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B6:
        if (x0 == 0) goto B12;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.Invoke(/* … */);

    B8:
        UnresolvedCall();
        if (x20 == 0) goto B12;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B12;
        UnityEngine.Transform.GetSiblingIndex(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.Invoke(/* … */);
        _ = UnityEngine.Component.gameObject;
        UI.ReorderableList.CreateEmptySpace(/* … */);
        UnresolvedCall();
        return;

    B12:
        UnresolvedCall();
    }

    public bool CanControlElement(ReorderableElement element)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TailCall(UnityEngine.Object.op_Equality);
    }

    public void ClearElement()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.Destroy(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Transform.childCount;
        // cmp w0, #1
        if (ArmCondition.MI) goto B14;
        goto B9;

    B16:
        UnityEngine.Object.Destroy(/* … */);
        // cmp w20, #0
        if (ArmCondition.LE) goto B14;

    B9:
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B16;
        UnresolvedCall();
        goto B16;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private GameObject CreateEmptySpace(GameObject element)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Type.GetTypeFromHandle(/* … */);
        if (x23 == 0) goto B18;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B7:
        if (w8 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x20 == 0) goto B18;
        _ = UnityEngine.GameObject.transform;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        UnityEngine.Transform.SetParent(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (x19 == 0) goto B18;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B18;
        UnityEngine.Transform.GetSiblingIndex(/* … */);
        if (x22 == 0) goto B18;
        UnityEngine.Transform.SetSiblingIndex(/* … */);
        _ = UnityEngine.GameObject.transform;
        _ = UnityEngine.Component.transform;
        if (x22 == 0) goto B18;
        UnityEngine.Transform.SetParent(/* … */);
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B18;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x21 == 0) goto B18;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        _ = UnityEngine.RectTransform.pivot;
        UnityEngine.RectTransform.set_pivot(/* … */);
        _ = UnityEngine.Transform.localRotation;
        UnityEngine.Transform.set_localRotation(/* … */);
        _ = UnityEngine.Transform.localScale;
        UnityEngine.Transform.set_localScale(/* … */);
        return Result();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
    }

    private IEnumerator DelayCallFunction(Action callback)
    {
        // Generated implementations: 6, 340 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<UI.ReorderableList.<DelayCallFunction>d__63>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    private void DestroyEmptySpace(ReorderableElement element)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.Transform.SetParent(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B11;
        UnityEngine.Transform.GetSiblingIndex(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        UnityEngine.Transform.SetSiblingIndex(/* … */);
        if (w9 == 0) goto B14;
        TailCall(UnityEngine.Object.Destroy);

    B14:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);

    B11:
        UnresolvedCall();
    }

    public void EndOrder(ReorderableElement element, PointerEventData eventData)
    {
        // Generated implementations: 1, 144 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<UI.ReorderableList.<>c__DisplayClass55_0>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (w8 == 0) goto B19;
        if (x0 == 0) goto B14;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.Invoke(/* … */);

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x21 == 0) goto B14;
        UI.ReorderableList.DestroyEmptySpace(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<UI.ReorderableList.<DelayCallFunction>d__63>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    public GameObject GetElementOf(int index)
    {
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Component.get_gameObject);

    B4:
        UnresolvedCall();
    }

    private void LateUpdate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B178;
        if (w9 == 0) goto B179;

    B177:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B174;

    B178:
        UnresolvedCall();
        UnresolvedCall();
        if (w9 != 0) goto B177;

    B179:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B174;

    B6:
        if (x0 == 0) goto B175;
        // cmp w8, #1
        if (ArmCondition.NE) goto B174;
        _ = UI.ReorderableElement.RectTransform;
        if (x0 == 0) goto B175;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x8 == 0) goto B175;
        if (x0 == 0) goto B175;
        _ = UnityEngine.Transform.childCount;
        if (x8 == 0) goto B175;
        if (x0 == 0) goto B175;
        _ = UnityEngine.RectTransform.rect;
        // cmp w8, #1
        if (ArmCondition.NE) goto B29;
        if (x8 == 0) goto B175;
        if (x0 == 0) goto B175;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B175;
        _ = UI.ReorderableElement.RectTransform;
        if (x0 == 0) goto B175;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B175;
        _ = UI.ReorderableElement.RectTransform;
        if (x0 == 0) goto B175;
        _ = UnityEngine.RectTransform.pivot;
        if ((w8 & (1UL << 0)) != 0) goto B183;
        UnresolvedCall();

    B183:
        // fcmp s8, s0
        // fcmp s9, s1
        if ((w9 & (1UL << 0)) != 0) goto B184;
        UnresolvedCall();

    B184:
        // fcmp s8, s0
        // fcmp s9, s1
        if ((w8 & (1UL << 0)) == 0) goto B47;
        if (w8 == 0) goto B48;

    B26:
        UnresolvedCall();
        // fcmp s10, #0.0
        if (ArmCondition.GE) goto B49;

    B27:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B60;
        goto B51;

    B29:
        if (x8 == 0) goto B175;
        if (x0 == 0) goto B175;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B175;
        _ = UI.ReorderableElement.RectTransform;
        if (x0 == 0) goto B175;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B175;
        _ = UI.ReorderableElement.RectTransform;
        if (x0 == 0) goto B175;
        _ = UnityEngine.RectTransform.pivot;
        if ((w8 & (1UL << 0)) != 0) goto B186;
        UnresolvedCall();

    B186:
        // fcmp s8, s0
        // fcmp s9, s1
        if ((w9 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        // fcmp s8, s0
        // fcmp s9, s1
        if (x8 == 0) goto B175;
        // cmp w9, #1
        if (ArmCondition.NE) goto B191;
        if ((w8 & (1UL << 0)) != 0) goto B189;
        UnresolvedCall();

    B189:
        if (w8 != 0) goto B44;

    B190:
        UnresolvedCall();

    B44:
        UnresolvedCall();
        // fcmp s9, #0.0
        if (ArmCondition.GE) goto B57;
        // fcmp d0, d1
        if (ArmCondition.NE) goto B94;
        goto B59;

    B47:
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B48:
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s10, #0.0
        if (ArmCondition.LT) goto B27;

    B49:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B61;

    B51:
        // tst x8, #1
        goto B195;

    B191:
        // cmp w8, #1
        if (ArmCondition.NE) goto B103;
        if ((w8 & (1UL << 0)) != 0) goto B193;
        UnresolvedCall();

    B193:
        if (w8 != 0) goto B44;
        goto B190;

    B57:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B95;

    B59:
        // tst x8, #1
        goto B96;

    B60:
        goto B195;

    B61:

    B195:
        // fcmp d0, d1
        if ((w8 & (1UL << 0)) == 0) goto B67;
        if (w8 == 0) goto B68;

    B64:
        UnresolvedCall();
        // fcmp s10, #0.0
        if (ArmCondition.GE) goto B69;

    B65:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B72;
        goto B71;

    B67:
        UnresolvedCall();
        if (w8 != 0) goto B64;

    B68:
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s10, #0.0
        if (ArmCondition.LT) goto B65;

    B69:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B73;

    B71:
        // tst x8, #1
        goto B196;

    B72:
        goto B196;

    B73:

    B196:
        // fcmp d0, d3
        if ((w8 & (1UL << 0)) != 0) goto B76;
        UnresolvedCall();

    B76:
        if (w8 != 0) goto B78;
        UnresolvedCall();

    B78:
        // fcmp s0, s1
        // cmp w8, w9
        // cmp w8, #0
        if (x0 == 0) goto B175;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B175;
        UnityEngine.Transform.GetSiblingIndex(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B92;
        if (x8 == 0) goto B175;

    B83:
        if (x0 == 0) goto B175;
        _ = UnityEngine.Transform.childCount;
        // cmp w24, w0
        if (ArmCondition.GE) goto B92;
        // cmp w25, w24
        if (ArmCondition.EQ) goto B88;
        if (x8 != 0) goto B83;
        goto B175;

    B88:
        if (x8 == 0) goto B175;
        if (x0 == 0) goto B175;
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B175;
        UnityEngine.Transform.SetSiblingIndex(/* … */);

    B92:
        // cmp w22, w21
        if (ArmCondition.NE) goto B99;
        goto B103;

    B94:
        goto B96;

    B95:

    B96:
        // fcmp d0, d1
        // cmp w8, w9
        // cmp w8, #0
        if (x0 == 0) goto B175;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B175;
        UnityEngine.Transform.GetSiblingIndex(/* … */);
        // cmp w0, w21
        if (ArmCondition.EQ) goto B103;

    B99:
        if (x0 == 0) goto B175;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B175;
        UnityEngine.Transform.SetSiblingIndex(/* … */);
        if (x0 == 0) goto B175;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.Invoke(/* … */);

    B103:
        if (x8 == 0) goto B175;
        if (x0 == 0) goto B175;
        _ = UnityEngine.RectTransform.rect;
        if (x8 == 0) goto B175;
        if (x0 == 0) goto B175;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B175;
        _ = UI.ReorderableElement.RectTransform;
        if (x0 == 0) goto B175;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B175;
        _ = UI.ReorderableElement.RectTransform;
        if (x0 == 0) goto B175;
        _ = UnityEngine.Transform.localPosition;
        if ((w8 & (1UL << 0)) != 0) goto B112;
        UnresolvedCall();

    B112:
        // fcmp s10, s12
        if (ArmCondition.PL) goto B201;
        goto B134;

    B201:
        // fcmp s2, s3
        if (ArmCondition.LE) goto B117;

    B134:

    B117:
        // fcmp s1, s0
        if (ArmCondition.PL) goto B202;
        goto B206;

    B202:
        // fcmp s1, s2
        if (ArmCondition.GT) goto B120;
        if ((w8 & (1UL << 0)) == 0) goto B207;

    B204:
        if (x8 != 0) goto B208;
        goto B175;

    B120:

    B206:
        if ((w8 & (1UL << 0)) != 0) goto B204;

    B207:
        UnresolvedCall();
        if (x8 == 0) goto B175;

    B208:
        // cmp w9, #1
        if (ArmCondition.NE) goto B211;
        if (x0 == 0) goto B175;
        _ = UnityEngine.RectTransform.rect;
        if (x8 == 0) goto B175;
        if (x0 == 0) goto B175;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s8, s2
        if (ArmCondition.PL) goto B211;
        // fcmp s0, #0.0
        if (ArmCondition.PL) goto B210;
        if (x0 == 0) goto B175;
        _ = UnityEngine.UI.ScrollRect.horizontalNormalizedPosition;
        // fcmp s0, #0.0
        if (ArmCondition.GE) goto B148;

    B210:
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B133;
        if (x0 == 0) goto B175;
        _ = UnityEngine.UI.ScrollRect.horizontalNormalizedPosition;
        // fcmp s0, s1
        if (ArmCondition.LS) goto B148;

    B133:
        goto B135;

    B211:

    B135:
        if (x8 == 0) goto B175;
        // cmp w9, #1
        if (ArmCondition.NE) goto B222;
        if (x0 == 0) goto B175;
        _ = UnityEngine.RectTransform.rect;
        if (x8 == 0) goto B175;
        if (x0 == 0) goto B175;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s8, s3
        if (ArmCondition.PL) goto B222;
        // fcmp s0, #0.0
        if (ArmCondition.PL) goto B214;
        if (x0 == 0) goto B175;
        _ = UnityEngine.UI.ScrollRect.verticalNormalizedPosition;
        // fcmp s0, #0.0
        if (ArmCondition.GE) goto B157;

    B214:
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B147;
        if (x0 == 0) goto B175;
        _ = UnityEngine.UI.ScrollRect.verticalNormalizedPosition;
        // fcmp s0, s1
        if (ArmCondition.LS) goto B157;

    B147:
        goto B222;

    B148:
        if (x0 == 0) goto B175;
        _ = UI.ReorderableElement.RectTransform;
        if (x0 == 0) goto B175;
        _ = UnityEngine.RectTransform.sizeDelta;
        // fcmp s1, #0.0
        if (ArmCondition.LE) goto B216;
        if (x8 == 0) goto B175;
        // fcmp s0, #0.0
        if (ArmCondition.GT) goto B217;

    B216:
        // fcmp s1, #0.0
        if (ArmCondition.PL) goto B135;
        if (x8 == 0) goto B175;
        // fcmp s0, #0.0
        if (ArmCondition.PL) goto B135;

    B217:
        UnresolvedCall();
        goto B135;

    B157:
        if (x0 == 0) goto B175;
        _ = UI.ReorderableElement.RectTransform;
        if (x0 == 0) goto B175;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x8 == 0) goto B175;
        // fcmp s1, #0.0
        if (ArmCondition.LE) goto B163;
        // fcmp s0, #0.0
        if (ArmCondition.GT) goto B221;

    B163:
        // fcmp s1, #0.0
        if (ArmCondition.PL) goto B222;
        // fcmp s0, #0.0
        if (ArmCondition.PL) goto B222;

    B221:
        UnresolvedCall();

    B222:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B225;
        _ = UnityEngine.Time.deltaTime;
        // fcmp s1, #0.0
        if ((w8 & (1UL << 0)) != 0) goto B168;
        UnresolvedCall();

    B168:
        if (x19 == 0) goto B175;
        // fcmp s8, s0
        // fcmp s8, #0.0
        goto B174;

    B225:
        if ((w8 & (1UL << 0)) != 0) goto B172;
        UnresolvedCall();

    B172:
        if (x21 == 0) goto B175;

    B174:
        return;

    B175:
        UnresolvedCall();
    }

    private Vector2 OutArea(Vector2 min, Vector2 max, Rect area)
    {
        if ((w8 & (1UL << 0)) != 0) goto B1;
        UnresolvedCall();

    B1:
        // fcmp s15, s13
        if (ArmCondition.PL) goto B4;
        goto B6;

    B4:
        // fcmp s14, s1
        if (ArmCondition.LE) goto B6;

    B6:
        // fcmp s11, s9
        if (ArmCondition.PL) goto B8;
        goto B10;

    B8:
        // fcmp s10, s2
        if (ArmCondition.LE) goto B10;

    B10:
        return Result();
    }

    public void RemoveElementAt(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B14;
        TailCall(UnityEngine.Object.Destroy);

    B14:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);

    B8:
        UnresolvedCall();
    }

    public bool ScreenPointToLocalPoint(Vector2 inputScreenPoint, out Vector2 localPoint)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B3:
        if (x8 != 0) goto B8;
        goto B12;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B7:
        UnityEngine.Component.GetComponentInParent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B12;

    B8:
        if (x0 == 0) goto B12;
        _ = UnityEngine.Canvas.worldCamera;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(/* … */);
        return Result();

    B12:
        UnresolvedCall();
    }

    public void SelectTo(ReorderableElement element, PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        UnityEngine.Transform.GetSiblingIndex(/* … */);
        if (x19 == 0) goto B6;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.Invoke(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public ReorderableElement get_ActiveOrderableElement()
    {
        return Result();
    }

    public int get_ElementCount()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Transform.get_childCount);

    B3:
        UnresolvedCall();
    }

    public bool get_Interactable()
    {
        return Result();
    }

    public float get_LongPressTimeSec()
    {
        return Result();
    }

    public ReorderableList.OnReorderCallback get_OnBeginOrder()
    {
        return Result();
    }

    public ReorderableList.OnChangeModeCallback get_OnChangeMode()
    {
        return Result();
    }

    public ReorderableList.OnReorderCallback get_OnEndOrder()
    {
        return Result();
    }

    public ReorderableList.OnReorderCallback get_OnSelect()
    {
        return Result();
    }

    public ReorderableList.OnReorderCallback get_OnUpdateOrder()
    {
        return Result();
    }

    public bool get_Orderable()
    {
        return Result();
    }

    public ScrollRect get_ScrollRect()
    {
        return Result();
    }

    private void set_ActiveOrderableElement(ReorderableElement value)
    {
        TailCall(Unresolved);
    }

    public void set_Interactable(bool value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;
        goto B23;

    B5:

    B6:
        // cmp w22, w8
        if (ArmCondition.GE) goto B14;

    B23:
        if (x24 == 0) goto B20;
        if (x9 == 0) goto B6;

    B24:
        // cmp x25, x8
        if (ArmCondition.GE) goto B5;
        if (x0 == 0) goto B20;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x9 != 0) goto B24;
        goto B5;

    B14:
        if ((w20 & (1UL << 0)) != 0) goto B26;
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B26;

    B25:
        TailCall(Sekai.UI.ReorderableList.EndOrder);

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B25;

    B26:
        return;

    B20:
        UnresolvedCall();
    }

    public void set_LongPressTimeSec(float value)
    {
        return;
    }

    private void set_Orderable(bool value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, w19
        if (ArmCondition.EQ) goto B5;
        if (x0 == 0) goto B6;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.Invoke(/* … */);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

}
