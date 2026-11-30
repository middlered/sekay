// Sekai.Extensions.Mixin.CharacterRankExtentions
namespace Sekai.Extensions.Mixin;

class CharacterRankExtentions
{
    public static ReadHistoryData AlreadyReadHistory(CharacterRankMixin self, ReadHistoryData historyData)
    {
        Extensions.Mixin.CharacterRankExtentions.CharacterRankBadgeSum(/* … */);
        if (x19 == 0) goto B6;
        if (x8 == 0) goto B6;
        // cmp w9, w0
        if (ArmCondition.LT) goto B4;
        if (w10 == 0) goto B5;

    B4:
        // cmp w9, w0
        ReadHistoryData.SaveToStorage(/* … */);

    B5:
        TailCall(Sekai.ReadHistoryData.LoadFromStorage);

    B6:
        UnresolvedCall();
    }

    public static int CharacterRankBadgeSum(CharacterRankMixin self)
    {
        // Generated implementations: 3, 1708 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterGameCharacterList(/* … */);
        if (w8 == 0) goto B7;
        if (x21 == 0) goto B8;

    B5:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B11;

    B6:
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B7:
        UnresolvedCall();
        if (x21 != 0) goto B5;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 != 0) goto B6;

    B11:
        UnresolvedCall();
    }

    public static UniTask<int> CharacterRankBadgeSumAsync(CharacterRankMixin self, CancellationToken ct)
    {
        // Async MoveNext: 3904 bytes, 252 blocks, 102 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.CharacterArchiveMissionUtility.GetCharacterMissionsEnumerable x1
        // Async call: Sekai.MasterDataManager.GetMasterGameCharacterList x1
        // Async call: Sekai.UserDataManager.GetCharacterMissionStatusAllEnumerable x1
        // Async call: System.Enum.ToString x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x2
        // Async call: System.Object..ctor x1
        // Async call: System.String.op_Equality x1
        // Generated implementations: 4, 4080 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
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

    public static bool CheckHistory(CharacterRankMixin self, ReadHistoryData historyData, CharacterRankExtentions.Setting setting)
    {
        // tst x2, #0xff00000000
        if (ArmCondition.EQ) goto B5;
        if (x1 == 0) goto B9;
        if (x8 == 0) goto B9;
        // cmp w9, w2
        if (ArmCondition.GE) goto B8;
        return Result();

    B5:
        if (x1 == 0) goto B9;
        if (x8 == 0) goto B9;
        // cmp w8, w2
        return Result();

    B8:
        // cmp w8, #0
        return Result();

    B9:
        UnresolvedCall();
    }

    public static ReadHistoryData LoadReadHistory(CharacterRankMixin self)
    {
        TailCall(Sekai.ReadHistoryData.LoadFromStorage);
    }

    public static void SaveHistory(CharacterRankMixin self, ReadHistoryData historyData, CharacterRankExtentions.Setting setting)
    {
        if (x1 == 0) goto B3;
        if (x8 == 0) goto B3;
        // cmp w9, w2
        TailCall(Sekai.ReadHistoryData.SaveToStorage);

    B3:
        UnresolvedCall();
    }

}
