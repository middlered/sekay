// Sekai.GachaMemberContent
namespace Sekai;

class GachaMemberContent
{
    public GachaMemberContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected virtual UniTask CaseColorfulSelectListGacha()
    {
        // Async MoveNext: 1932 bytes, 99 blocks, 34 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.GachaMemberContent.CreateWordCell x3
        // Async call: Sekai.GachaUtility.TryGetRarityRateOf x3
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x4
        // Generated implementations: 2, 1944 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected virtual UniTask CaseNormalGacha()
    {
        // Async MoveNext: 1652 bytes, 86 blocks, 32 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.GachaMemberContent.CreateWordCell x1
        // Async call: Sekai.GachaUtility.TryGetRarityRateOf x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x4
        // Generated implementations: 2, 1664 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected virtual UniTask CaseSelectListGacha()
    {
        // Async MoveNext: 1680 bytes, 86 blocks, 32 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.GachaMemberContent.CreateWordCell x2
        // Async call: Sekai.GachaUtility.TryGetRarityRateOf x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x4
        // Generated implementations: 2, 1692 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private int CellDictKey(CardRarityType rarity, GachaMemberContent.ContentType contentType, float rarityRate)
    {
        // fcmp s0, s1
        return Result();
    }

    protected UniTask Create(CardRarityType rarity, GachaMemberContent.ContentType contentType, float rarityRate)
    {
        // Async MoveNext: 4516 bytes, 277 blocks, 103 conditional branches.
        // Async call: CP.GameObjectUtility.Instantiate<object> x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: ImprovedLinq.Any<__Il2CppFullySharedGenericType> x2
        // Async call: Sekai.GachaMemberContent.GetTargetListCaseColorfulSelectGacha x2
        // Async call: Sekai.GachaMemberContent.GetTargetListCaseSelectGacha x1
        // Async call: Sekai.GachaMemberRateTopCell.Setup x7
        // Async call: Sekai.GachaUtility.GetRarityTotalWeight x1
        // Async call: Sekai.MasterDataManager.GetMasterGachaBonus x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindAll x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
        // Async call: System.Predicate<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.Object.set_name x1
        // Generated implementations: 4, 4612 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected virtual List<CardRarityType> CreateTargetRarityList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B58;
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

    B58:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B62;
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 == 0) goto B63;

    B60:
        System.Enum.GetValues(/* … */);
        if (x0 != 0) goto B7;
        goto B47;

    B62:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B60;

    B63:
        UnresolvedCall();
        System.Enum.GetValues(/* … */);
        if (x0 == 0) goto B47;

    B7:
        System.Array.GetEnumerator(/* … */);
        if (x0 == 0) goto B41;
        goto B10;

    B9:
        if (x20 == 0) goto B41;

    B10:
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        goto B16;

    B15:

    B16:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if (x20 == 0) goto B44;
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        goto B24;

    B23:

    B24:
        CallIndirect(x8);
        if (x0 == 0) goto B43;
        // cmp x8, x9
        if (ArmCondition.NE) goto B42;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LS) goto B9;
        if (x19 == 0) goto B45;
        UnresolvedCall();
        goto B9;

    B29:

    B30:
        UnresolvedCall();
        if (x0 == 0) goto B38;
        if (x9 == 0) goto B65;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B33;

    B65:
        UnresolvedCall();
        goto B66;

    B36:

    B66:
        CallIndirect(x9);

    B38:
        if (x20 != 0) goto B48;
        if (x19 == 0) goto B47;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Reverse(/* … */);
        return Result();

    B41:
        UnresolvedCall();
        goto B46;

    B42:
        UnresolvedCall();
        goto B46;

    B43:
        UnresolvedCall();
        goto B46;

    B44:
        UnresolvedCall();
        goto B46;

    B45:
        UnresolvedCall();

    B46:

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;

    B67:
        // cmp w1, #1
        if (ArmCondition.NE) goto B69;
        UnresolvedCall();
        UnresolvedCall();
        goto B30;

    B69:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected void CreateWordCell(GachaMemberRateWordType type, TextAlignmentOptions align = (TextAlignmentOptions)514, float fontSize = 32)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B8;

    B6:
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B8:
        if (x22 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.Object.set_name(/* … */);
        GachaMemberRateWordCell.Setup(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    protected List<MasterGachaDetail> GetTargetListCaseColorfulSelectGacha(List<MasterGachaDetail> origin)
    {
        // Generated implementations: 1, 48 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B55;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B47;
        if ((w9 & (1UL << 0)) != 0) goto B71;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B71:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B50;
        // cmp w8, #4
        if (ArmCondition.NE) goto B15;
        if (x19 == 0) goto B52;
        UnresolvedCall();
        goto B5;

    B15:
        if (x20 == 0) goto B51;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B26;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        if ((w9 & (1UL << 0)) != 0) goto B72;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B72:
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B38;
        // cmp w8, w9
        if (ArmCondition.NE) goto B17;
        UnresolvedCall();
        goto B17;

    B26:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 == 0) goto B35;
        if ((w9 & (1UL << 0)) != 0) goto B73;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B31;
        goto B32;

    B73:
        if ((w9 & (1UL << 0)) != 0) goto B32;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B38;
        // cmp w8, w9
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        goto B54;

    B35:

    B36:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B5;
        goto B53;

    B38:
        UnresolvedCall();
        goto B54;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;

    B74:
        // cmp w1, #1
        if (ArmCondition.NE) goto B76;
        UnresolvedCall();
        UnresolvedCall();
        goto B36;

    B47:

    B48:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B75;
        return Result();

    B50:
        UnresolvedCall();
        goto B54;

    B51:
        UnresolvedCall();
        goto B54;

    B52:
        UnresolvedCall();
        goto B54;

    B53:
        UnresolvedCall();

    B54:

    B55:
        UnresolvedCall();

    B75:
        UnresolvedCall();

    B76:
        UnresolvedCall();
        goto B81;
        goto B80;
        goto B82;
        goto B82;

    B80:

    B81:
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;

    B82:
        // cmp w1, #1
        if (ArmCondition.NE) goto B84;
        UnresolvedCall();
        UnresolvedCall();
        goto B48;

    B84:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected virtual List<MasterGachaDetail> GetTargetListCaseRecollectionGacha(List<MasterGachaDetail> origin)
    {
        return Result();
    }

    protected List<MasterGachaDetail> GetTargetListCaseSelectGacha(List<MasterGachaDetail> origin)
    {
        // Generated implementations: 1, 48 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B50;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B45;

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B44;
        if ((w9 & (1UL << 0)) != 0) goto B71;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B71:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B23;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B72;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B72:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if (x1 == 0) goto B34;
        // cmp w8, w9
        if (ArmCondition.NE) goto B13;
        if (x0 == 0) goto B29;
        UnresolvedCall();
        goto B24;

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B27;

    B24:

    B25:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B6;
        goto B49;

    B27:
        if ((w9 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        goto B31;

    B29:
        UnresolvedCall();
        goto B57;

    B30:

    B31:
        if ((w9 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B35;

    B34:
        UnresolvedCall();
        goto B57;

    B35:
        UnresolvedCall();
        goto B57;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;

    B42:
        // cmp w1, #1
        if (ArmCondition.NE) goto B58;
        UnresolvedCall();
        UnresolvedCall();
        goto B25;

    B44:
        goto B47;

    B45:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B52;

    B47:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B51;
        return Result();

    B49:
        UnresolvedCall();
        goto B57;

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();

    B52:
        if ((w8 & (1UL << 0)) != 0) goto B54;
        UnresolvedCall();

    B54:
        if ((w8 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();

    B56:
        UnresolvedCall();
        UnresolvedCall();

    B57:

    B58:
        UnresolvedCall();
        goto B64;
        goto B67;
        goto B67;
        goto B67;
        goto B63;

    B63:

    B64:
        goto B68;
        goto B67;
        goto B67;

    B67:

    B68:
        // cmp w20, #1
        if (ArmCondition.NE) goto B70;
        UnresolvedCall();
        UnresolvedCall();
        goto B47;

    B70:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected bool IsColorfulSelectGacha()
    {
        if (x8 == 0) goto B5;
        // cmp w8, #0
        return Result();

    B5:
        UnresolvedCall();
    }

    protected bool IsSelectGacha()
    {
        if (x8 == 0) goto B8;
        // cmp w9, #0
        if (ArmCondition.LE) goto B7;
        return Result();

    B7:
        // cmp w8, #0
        return Result();

    B8:
        UnresolvedCall();
    }

    public UniTask Setup(MasterGacha master)
    {
        // Async MoveNext: 2120 bytes, 138 blocks, 61 conditional branches.
        // Async call: Sekai.ClientConfig.Gacha.get_ShowsCustomProfileCollectionAnnotation x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 2132 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
