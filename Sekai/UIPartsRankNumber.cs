// Sekai.UIPartsRankNumber
namespace Sekai;

class UIPartsRankNumber
{
    public UIPartsRankNumber()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private int Digit(int rank)
    {
        if (w1 == 0) goto B2;
        UnresolvedCall();
        // fcmp s0, s1
        return Result();

    B2:
        return Result();
    }

    private void GetNumber(int rank, int digit)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        System.Int32.ToString(/* … */);
        if (x0 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B5:
        _ = System.String.Chars;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        System.Char.ToString(/* … */);
        System.Int32.Parse(/* … */);
        if (x23 == 0) goto B11;
        // cmp x21, x8
        if (ArmCondition.HS) goto B12;
        // cmp x21, x8
        if (ArmCondition.LT) goto B5;

    B10:
        return;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    private void Initialize()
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
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B6:
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B10:
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B14:
        if (x0 == 0) goto B31;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B17:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if ((w9 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B21:
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B17;

    B26:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B27:
        return;

    B28:
        UnresolvedCall();
        goto B30;

    B29:
        UnresolvedCall();

    B30:

    B31:
        UnresolvedCall();
        goto B35;
        goto B35;
        goto B35;
        goto B35;

    B35:
        // cmp w1, #1
        if (ArmCondition.NE) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B27;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetSprite(int digit, int size, RankUpColorType rankUpColorType, Vector3 scale)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, #1
        if (ArmCondition.LT) goto B34;

    B4:
        UnresolvedCall();
        if (x0 == 0) goto B35;
        if (w8 == 0) goto B36;
        UnresolvedCall();
        if (x8 == 0) goto B35;
        // cmp x23, x9
        if (ArmCondition.HS) goto B36;
        System.Int32.ToString(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B36;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B36;
        UnresolvedCall();
        System.Int32.ToString(/* … */);
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B36;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B36;
        UnresolvedCall();
        System.String.Concat(/* … */);
        if (x0 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B35;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B35;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B35;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w19 == 0) goto B24;
        // cmp w19, #1
        if (ArmCondition.NE) goto B30;
        if (x0 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x21 == 0) goto B35;
        goto B29;

    B24:
        if (x0 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x21 == 0) goto B35;

    B29:
        CallIndirect(x9);

    B30:
        if (x0 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B35;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B35;
        UnityEngine.Transform.set_localScale(/* … */);
        // cmp x24, x23
        if (ArmCondition.NE) goto B4;

    B34:
        return;

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
    }

    public void Setup(int rank, int size, RankUpColorType rankUpColorType)
    {
        UIPartsRankNumber.Initialize(/* … */);
        if (w22 == 0) goto B2;
        UnresolvedCall();
        // fcmp s0, s1
        goto B3;

    B2:

    B3:
        UIPartsRankNumber.GetNumber(/* … */);
        TailCall(Sekai.UIPartsRankNumber.SetSprite);
    }

    public void Setup(int rank, int size, RankUpColorType rankUpColorType, Vector3 scale)
    {
        UIPartsRankNumber.Initialize(/* … */);
        if (w22 == 0) goto B2;
        UnresolvedCall();
        // fcmp s0, s1
        goto B3;

    B2:

    B3:
        UIPartsRankNumber.GetNumber(/* … */);
        TailCall(Sekai.UIPartsRankNumber.SetSprite);
    }

}
