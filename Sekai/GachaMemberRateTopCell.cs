// Sekai.GachaMemberRateTopCell
namespace Sekai;

class GachaMemberRateTopCell
{
    public GachaMemberRateTopCell()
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.MonoBehaviour>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private string GetCardExtraText(ResourceType resourceType)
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
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B6:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B18:
        UnresolvedCall();
    }

    private List<string> GetExtraIconNames(MasterCard masterCard, bool hasCostume, bool hasAnotherCutIn)
    {
        // Generated implementations: 2, 80 bytes total.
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
        if (w23 == 0) goto B5;
        if (x20 == 0) goto B28;
        UnresolvedCall();

    B5:
        if (w22 == 0) goto B8;
        if (x20 == 0) goto B28;
        UnresolvedCall();

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B28;
        if (x0 == 0) goto B28;
        MasterDataManager.GetCardExtraByCardId(/* … */);
        if (x0 == 0) goto B27;
        if (w8 == 0) goto B27;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B24;
        if (x21 == 0) goto B24;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x22 != 0) goto B21;
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B21:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B24;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B25;

    B24:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B25:
        if (x20 == 0) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);

    B27:
        return Result();

    B28:
        UnresolvedCall();
    }

    public void HideLastCellLine()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        if (w8 == 0) goto B7;
        ImprovedLinq.Last<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public UniTask Setup(List<MasterGachaDetail> details, CardRarityType rarity, float rarityRate, int wishListCount)
    {
        // Async MoveNext: 1812 bytes, 118 blocks, 45 conditional branches.
        // Async call: CP.GameObjectUtility.Instantiate<object> x1
        // Async call: Sekai.GachaMemberRateCell.Setup x2
        // Async call: Sekai.GachaMemberRateTopCell.SetupCell x1
        // Async call: Sekai.WordingManager.Get x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x4
        // Async call: System.Int32.ToString x1
        // Async call: System.String.Concat x1
        // Async call: UnityEngine.GameObject.SetActive x3
        // Async call: UnityEngine.GameObject.get_gameObject x1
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

    public UniTask Setup(List<MasterGachaDetail> details, CardRarityType rarity, int weightSum, float rarityRate)
    {
        // Async MoveNext: 1640 bytes, 111 blocks, 43 conditional branches.
        // Async call: CP.GameObjectUtility.Instantiate<object> x1
        // Async call: Sekai.GachaMemberRateCell.SetLineActive x1
        // Async call: Sekai.GachaMemberRateTopCell.SetupCell x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x5
        // Async call: UnityEngine.GameObject.SetActive x2
        // Async call: UnityEngine.GameObject.get_gameObject x1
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

    public UniTask Setup(List<MasterGachaDetail> details, float rarityRate)
    {
        // Async MoveNext: 2740 bytes, 167 blocks, 63 conditional branches.
        // Async call: CP.GameObjectUtility.Instantiate<object> x1
        // Async call: ImprovedLinq.Any<__Il2CppFullySharedGenericType> x1
        // Async call: ImprovedLinq.Count<__Il2CppFullySharedGenericType> x2
        // Async call: Sekai.GachaMemberRateCell.SetLineActive x1
        // Async call: Sekai.GachaMemberRateTopCell.SetupCell x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x3
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x5
        // Async call: System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType> x2
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.GameObject.SetActive x1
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

    public UniTask Setup(MasterGacha master, List<MasterGachaDetail> allList, float rate, int selectedCount)
    {
        // Async MoveNext: 1956 bytes, 126 blocks, 47 conditional branches.
        // Async call: CP.GameObjectUtility.Instantiate<object> x1
        // Async call: Sekai.GachaMemberRateCell.SetLineActive x1
        // Async call: Sekai.GachaMemberRateTopCell.SetupCell x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetRange x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x4
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Sum x1
        // Async call: UnityEngine.GameObject.SetActive x2
        // Async call: UnityEngine.GameObject.get_gameObject x1
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask Setup(MasterGacha master, List<MasterGachaDetail> wishList, CardRarityType rarity)
    {
        // Async MoveNext: 1824 bytes, 121 blocks, 45 conditional branches.
        // Async call: CP.GameObjectUtility.Instantiate<object> x1
        // Async call: Sekai.GachaMemberRateCell.SetLineActive x1
        // Async call: Sekai.GachaMemberRateCell.Setup x1
        // Async call: Sekai.GachaMemberRateTopCell.SetupCell x1
        // Async call: Sekai.GachaUtility.TryGetRarityRateOf x1
        // Async call: Sekai.WordingManager.Get x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x3
        // Async call: System.Int32.ToString x1
        // Async call: System.String.Concat x1
        // Async call: UnityEngine.GameObject.SetActive x2
        // Async call: UnityEngine.GameObject.get_gameObject x1
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Setup(List<MasterGachaDetail> details, CardRarityType rarity, int weightSum, float rarityRate, bool switchFixedBonusWeight = false)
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
        if (x0 == 0) goto B27;

    B4:
        // cmp w24, w8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B4;

    B27:
        UnresolvedCall();

    B8:
        if (x22 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;

    B14:
        if (x0 == 0) goto B27;
        // cmp w8, w23
        if (ArmCondition.LE) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if ((w19 & (1UL << 0)) == 0) goto B33;

    B30:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B27;
        goto B22;

    B18:
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B27;
        UnresolvedCall();
        if ((w19 & (1UL << 0)) != 0) goto B30;

    B33:

    B22:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B27;
        GachaMemberRateTopCell.SetupCell(/* … */);
        // cmp w23, w8
        if (ArmCondition.LT) goto B14;

    B24:
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        return;
    }

    private void SetupCell(int cardId, int weight, int weightSum, float rarityRate, bool isObtained = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B11;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterCardCostume3DList(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetAnother3DMVCutInsByCardId(/* … */);
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        GachaMemberRateTopCell.GetExtraIconNames(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        AssetManager.LoadResource<object>(/* … */);
        if (x24 == 0) goto B11;
        _ = MasterGameCharacter.FullName;
        if (x27 == 0) goto B11;
        GachaMemberRateCell.Setup(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    private void SetupCellWithDashRate(int cardId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B11;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterCardCostume3DList(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetAnother3DMVCutInsByCardId(/* … */);
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        GachaMemberRateTopCell.GetExtraIconNames(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        AssetManager.LoadResource<object>(/* … */);
        if (x21 == 0) goto B11;
        _ = MasterGameCharacter.FullName;
        if (x24 == 0) goto B11;
        TailCall(Sekai.GachaMemberRateCell.SetupWithDashRate);

    B11:
        UnresolvedCall();
    }

    public UniTask SetupForSelectCharacterGacha(List<MasterGachaDetail> details, CardRarityType rarity, int weightSum, float rarityRate, bool useDashRate)
    {
        // Async MoveNext: 1736 bytes, 122 blocks, 46 conditional branches.
        // Async call: CP.GameObjectUtility.Instantiate<object> x1
        // Async call: Sekai.GachaMemberRateCell.SetLineActive x1
        // Async call: Sekai.GachaMemberRateTopCell.SetupCell x1
        // Async call: Sekai.GachaMemberRateTopCell.SetupCellWithDashRate x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x6
        // Async call: UnityEngine.GameObject.SetActive x2
        // Async call: UnityEngine.GameObject.get_gameObject x1
        // Generated implementations: 2, 1748 bytes total.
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

    public UniTask SetupRateChoiceGacha(List<MasterGachaDetail> details, CardRarityType rarity, float rarityRate, int wishListCount)
    {
        // Async MoveNext: 1640 bytes, 104 blocks, 40 conditional branches.
        // Async call: CP.GameObjectUtility.Instantiate<object> x1
        // Async call: Sekai.GachaMemberRateCell.Setup x1
        // Async call: Sekai.GachaMemberRateTopCell.SetupCell x1
        // Async call: Sekai.WordingManager.Get x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x2
        // Async call: System.Int32.ToString x1
        // Async call: System.String.Concat x1
        // Async call: UnityEngine.GameObject.SetActive x2
        // Async call: UnityEngine.GameObject.get_gameObject x1
        // Generated implementations: 2, 1652 bytes total.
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

    // Generated implementations without a unique parent method: 16.
}
