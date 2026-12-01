// Sekai.MusicScoreMaker.OutGame.Created.Content.AutoSaveMusicScoreListSelectModel
namespace Sekai.MusicScoreMaker.OutGame.Created.Content;

class AutoSaveMusicScoreListSelectModel
{
    public AutoSaveMusicScoreListSelectModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.AutoSaveMusicScoreLoader>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B6:
        if (w8 == 0) goto B12;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentModelBase<object>..ctor);

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B12:
        UnresolvedCall();
        goto B7;
    }

    public void ApplySelectedSlot(int slotNumber)
    {
        if (x9 == 0) goto B9;
        if (x21 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;
        goto B5;

    B4:
        // cmp x22, w8, sxtw
        if (ArmCondition.GE) goto B7;

    B5:
        if (x0 == 0) goto B4;
        // cmp w8, w20
        MusicScoreMaker.Outgame.AutoSaveMusicScoreSlotCellData.ApplySelected(/* … */);
        goto B4;

    B7:
        if (x9 == 0) goto B9;

    B8:
        // cmp w8, #0
        return;

    B9:
        UnresolvedCall();
    }

    private void CreateSlotCellDataArray(AutoSaveMusicScoreLoadResult[] loadResults)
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
        if (x20 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;
        goto B7;

    B5:
        UnresolvedCall();

    B6:
        // cmp x27, x8
        if (ArmCondition.GE) goto B15;

    B7:
        if (x19 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        MusicUtility.GetJacketResourceInfo(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Outgame.AutoSaveMusicScoreSlotCellData>(/* … */);
        if (x25 == 0) goto B14;
        MusicScoreMaker.Outgame.AutoSaveMusicScoreSlotCellData.Apply(/* … */);
        if (x21 != 0) goto B5;

    B14:
        UnresolvedCall();

    B15:
        if (x21 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x19 == 0) goto B14;
        TailCall(Unresolved);
    }

    public AutoSaveMusicScoreLoadResult GetLoadResultBySelected(CancellationToken ct)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x0 == 0) goto B5;
        MusicScoreMaker.OutGame.Created.Content.AutoSaveMusicScoreListSelectViewData.GetMusicScoreFileNameBySlotNumber(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    public UniTask SetupAsync(CancellationToken ct)
    {
        // Async MoveNext: 912 bytes, 45 blocks, 16 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.AutoSaveMusicScoreLoader.LoadAllAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Created.Content.AutoSaveMusicScoreListSelectModel.CreateSlotCellDataArray x1
        // Generated implementations: 2, 924 bytes total.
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

    public bool get_IsSelected()
    {
        // cmp w8, #0
        return Result();
    }

}
