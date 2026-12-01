// Sekai.GachaRateChoiceMemberContent
namespace Sekai;

class GachaRateChoiceMemberContent
{
    public GachaRateChoiceMemberContent()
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

    private int CreateCellDictKey(CardRarityType rarity, GachaRateChoiceMemberContent.ContentType contentType, float rarityRate)
    {
        // fcmp s0, s1
        return Result();
    }

    protected UniTask CreateContent(CardRarityType rarityType, List<MasterGachaDetail> gachaDetails, int weightSum, float rate)
    {
        // Async MoveNext: 1112 bytes, 63 blocks, 26 conditional branches.
        // Async call: ImprovedLinq.Any<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.GachaMemberRateTopCell.Setup x1
        // Async call: Sekai.GachaRateChoiceMemberContent.GetTargetTopCell x1
        // Generated implementations: 2, 1124 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected virtual UniTask CreateNormalRarityContent(CardRarityType rarityType, List<MasterGachaDetail> gachaDetails, int weightSum)
    {
        // Async MoveNext: 1128 bytes, 60 blocks, 25 conditional branches.
        // Async call: Sekai.GachaUtility.TryGetRarityRateOf x1
        // Generated implementations: 2, 1140 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask CreateNotSelectedContent(CardRarityType rarityType, List<MasterGachaDetail> gachaDetails, int weightSum)
    {
        // Async MoveNext: 1128 bytes, 60 blocks, 25 conditional branches.
        // Async call: Sekai.GachaUtility.TryGetRarityRateOf x1
        // Generated implementations: 2, 1140 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask CreateRateChoiceContent()
    {
        // Async MoveNext: 2360 bytes, 122 blocks, 51 conditional branches.
        // Async call: ImprovedLinq.Any<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.GachaRateChoiceMemberContent.CreateWordCell x2
        // Async call: Sekai.GachaRateChoiceMemberContent.GetNotSelectedGachaDetails x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 4, 2444 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private GachaRateChoiceMemberContent.RateChoiceGachaWishGroup[] CreateRateChoiceGachaWishGroups()
    {
        // Generated implementations: 4, 628 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        MasterDataManager.GetMasterRateChoiceGachaWishesByGroupId(/* … */);
        if (x0 == 0) goto B12;
        if (x8 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        UserDataManager.GetUserRateChoiceGachaWishes(/* … */);
        if (x0 == 0) goto B31;
        if (w9 == 0) goto B13;
        if (x1 != 0) goto B17;
        goto B14;

    B12:
        TailCall(Unresolved);

    B13:
        UnresolvedCall();
        if (x1 != 0) goto B17;

    B14:
        if (w10 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        System.Linq.Enumerable.GroupBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B22;
        if (x22 == 0) goto B23;

    B19:
        if (w8 == 0) goto B26;

    B20:
        if (x2 != 0) goto B30;
        goto B27;

    B22:
        UnresolvedCall();
        if (x22 != 0) goto B19;

    B23:
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B26:
        UnresolvedCall();
        if (x2 != 0) goto B30;

    B27:
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B30:
        System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B32;

    B31:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B32:
        if (x19 == 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B34:
        UnresolvedCall();
    }

    private UniTask CreateRateChoiceNotSelectedContent(CardRarityType rarityType)
    {
        // Async MoveNext: 3208 bytes, 202 blocks, 75 conditional branches.
        // Async call: CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType> x1
        // Async call: ImprovedLinq.Any<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.GachaMemberRateTopCell.HideLastCellLine x1
        // Async call: Sekai.GachaMemberRateTopCell.Setup x1
        // Async call: Sekai.GachaMemberRateTopCell.SetupRateChoiceGacha x1
        // Async call: Sekai.GachaRateChoiceMemberContent.CreateWordCell x1
        // Async call: Sekai.GachaRateChoiceMemberContent.GetTargetTopCell x3
        // Async call: Sekai.GachaUtility.TryGetRarityRateOf x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindAll x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveRange x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType> x2
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x1
        // Async call: System.Math.ThrowMinMaxException<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
        // Async call: System.Predicate<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 5, 3340 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask CreateSelectedCardContent(CardRarityType cardRarityType)
    {
        // Async MoveNext: 1636 bytes, 111 blocks, 44 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType> x1
        // Async call: Sekai.GachaMemberRateTopCell.HideLastCellLine x1
        // Async call: Sekai.GachaMemberRateTopCell.SetupRateChoiceGacha x1
        // Async call: Sekai.GachaRateChoiceMemberContent.CreateSelectedGachaDetails x1
        // Async call: Sekai.GachaRateChoiceMemberContent.GetTargetTopCell x1
        // Async call: Sekai.GachaUtility.TryGetRarityRateOf x1
        // Async call: System.String.Concat x1
        // Generated implementations: 2, 1648 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private List<MasterGachaDetail> CreateSelectedGachaDetails(GachaRateChoiceMemberContent.RateChoiceGachaWishGroup rateChoiceGachaWishGroup)
    {
        // Generated implementations: 3, 304 bytes total.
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

    B2:
        if (x8 == 0) goto B49;
        if (w8 == 0) goto B6;
        if (x21 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.GroupBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B16;
        if (x21 == 0) goto B17;

    B12:
        if (w8 == 0) goto B20;

    B13:
        if (x22 == 0) goto B21;

    B14:
        System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x19 != 0) goto B24;
        goto B49;

    B16:
        UnresolvedCall();
        if (x21 != 0) goto B12;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B20:
        UnresolvedCall();
        if (x22 != 0) goto B14;

    B21:
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B49;

    B24:
        if (x22 == 0) goto B49;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B49;
        // cmp w8, #1
        if (x20 == 0) goto B46;
        if (ArmCondition.LT) goto B47;
        goto B30;

    B29:
        CP.LogUtility.LogError(/* … */);
        // cmp w25, w8
        if (ArmCondition.GE) goto B47;

    B30:
        if (x27 == 0) goto B49;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B35;
        if (x21 == 0) goto B49;
        UnresolvedCall();
        // cmp w25, w8
        if (ArmCondition.LT) goto B30;
        goto B47;

    B35:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B42;
        if ((w8 & (1UL << 0)) == 0) goto B43;

    B37:
        if (w8 == 0) goto B44;

    B38:
        if ((w8 & (1UL << 0)) != 0) goto B40;

    B39:
        UnresolvedCall();

    B40:
        if (w8 != 0) goto B29;
        UnresolvedCall();
        goto B29;

    B42:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B37;

    B43:
        UnresolvedCall();
        if (w8 != 0) goto B38;

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B39;
        goto B40;

    B46:
        if (ArmCondition.GE) goto B48;

    B47:
        return Result();

    B48:

    B49:
        UnresolvedCall();
    }

    protected virtual List<CardRarityType> CreateTargetRarityList()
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B6;
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 == 0) goto B7;

    B4:
        System.Enum.GetValues(/* … */);
        if (x0 != 0) goto B8;
        goto B48;

    B6:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B4;

    B7:
        UnresolvedCall();
        System.Enum.GetValues(/* … */);
        if (x0 == 0) goto B48;

    B8:
        System.Array.GetEnumerator(/* … */);
        if (x0 == 0) goto B42;
        goto B11;

    B10:
        if (x20 == 0) goto B42;

    B11:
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
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if (x20 == 0) goto B44;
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
        if (x0 == 0) goto B43;
        // cmp x8, x9
        if (ArmCondition.NE) goto B45;
        UnresolvedCall();
        // cmp w8, #6
        // ccmp w9, #0, #4, ls
        if (ArmCondition.NE) goto B10;
        if (x19 == 0) goto B46;
        UnresolvedCall();
        goto B10;

    B30:

    B31:
        UnresolvedCall();
        if (x0 == 0) goto B39;
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        goto B38;

    B37:

    B38:
        CallIndirect(x9);

    B39:
        if (x20 != 0) goto B49;
        if (x19 == 0) goto B48;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Reverse(/* … */);
        return Result();

    B42:
        UnresolvedCall();
        goto B47;

    B43:
        UnresolvedCall();
        goto B47;

    B44:
        UnresolvedCall();
        goto B47;

    B45:
        UnresolvedCall();
        goto B47;

    B46:
        UnresolvedCall();

    B47:

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;

    B55:
        // cmp w1, #1
        if (ArmCondition.NE) goto B57;
        UnresolvedCall();
        UnresolvedCall();
        goto B31;

    B57:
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

    private List<MasterGachaDetail> GetNotSelectedGachaDetails(CardRarityType cardRarityType)
    {
        // Generated implementations: 4, 236 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B19;
        if (w8 == 0) goto B6;
        if (x22 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x22 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x22 != 0) goto B16;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToHashSet<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindAll(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B19:
        UnresolvedCall();
    }

    private GachaMemberRateTopCell GetTargetTopCell(int cellKey)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B5;
        return Result();

    B5:
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.Object.set_name(/* … */);
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    public UniTask Setup(MasterGacha master)
    {
        // Async MoveNext: 1188 bytes, 69 blocks, 28 conditional branches.
        // Async call: Sekai.GachaMemberRateIconAnnotation.Initialize x1
        // Async call: Sekai.GachaRateChoiceMemberContent.CreateRateChoiceGachaWishGroups x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1200 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask SetupMemberContent()
    {
        // Async MoveNext: 1720 bytes, 98 blocks, 35 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.GachaRateChoiceMemberContent.CreateWordCell x1
        // Async call: Sekai.GachaUtility.GetRarityTotalWeight x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindAll x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x1
        // Async call: System.Object..ctor x1
        // Async call: System.Predicate<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1792 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
