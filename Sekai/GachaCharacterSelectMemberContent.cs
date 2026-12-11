// Sekai.GachaCharacterSelectMemberContent
namespace Sekai;

class GachaCharacterSelectMemberContent
{
    public GachaCharacterSelectMemberContent()
    {
        TailCall(Sekai.GachaMemberContent..ctor);
    }

    private UniTask CaseSelectCharacterGacha()
    {
        // Async MoveNext: 1428 bytes, 82 blocks, 30 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.GachaMemberContent.CreateWordCell x1
        // Async call: Sekai.GachaUtility.TryGetRarityRateOf x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x4
        // Generated implementations: 2, 1440 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected virtual UniTask CreateSelectCharacterCell(CardRarityType rarity, float rarityRate)
    {
        // Async MoveNext: 2308 bytes, 135 blocks, 52 conditional branches.
        // Async call: CP.GameObjectUtility.Instantiate<object> x1
        // Async call: ImprovedLinq.Any<__Il2CppFullySharedGenericType> x2
        // Async call: Sekai.GachaCharacterSelectMemberContent.GetTargetListCaseSelectCharacterGacha x1
        // Async call: Sekai.GachaMemberRateTopCell.SetupForSelectCharacterGacha x1
        // Async call: Sekai.GachaUtility.GetRarityTotalWeight x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindAll x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x1
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>.get_Value x1
        // Async call: System.Object..ctor x1
        // Async call: System.Predicate<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.Object.set_name x1
        // Generated implementations: 4, 2404 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private List<MasterGachaDetail> GetTargetListCaseSelectCharacterGacha(List<MasterGachaDetail> origin, int selectedGameCharacterId)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B18;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B4;
        // cmp w8, w20
        if (ArmCondition.NE) goto B4;
        if (x19 == 0) goto B20;
        UnresolvedCall();
        goto B4;

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        return Result();

    B18:
        UnresolvedCall();
        goto B21;

    B19:
        UnresolvedCall();
        goto B21;

    B20:
        UnresolvedCall();

    B21:

    B22:
        UnresolvedCall();
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;

    B29:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public UniTask Setup(MasterGacha master, Nullable<int> selectedGameCharacterId)
    {
        // Async MoveNext: 1072 bytes, 59 blocks, 25 conditional branches.
        // Generated implementations: 2, 1084 bytes total.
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

}
