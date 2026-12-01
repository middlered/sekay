// Sekai.MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectModel
namespace Sekai.MusicScoreMaker.OutGame.Created.Content;

class SaveDraftMusicScoreListSelectModel
{
    public SaveDraftMusicScoreListSelectModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentModelBase<object>..ctor);
    }

    private void ApplyButtonEnabled()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        // cmp w22, w9
        if (ArmCondition.NE) goto B6;

    B3:
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        // cmp w22, w9
        if (ArmCondition.EQ) goto B3;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        // cmp w22, w8

    B9:
        if (x20 == 0) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        if (x20 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B16;

    B14:
        return;

    B15:
        if (x8 != 0) goto B14;

    B16:
        UnresolvedCall();
    }

    public void ApplySelectedSlot(int slotNumber)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B24;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B12;
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B6:
        if (w8 == 0) goto B22;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(CP.LogUtility.LogError);

    B12:
        MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectModel.ApplyButtonEnabled(/* … */);
        if (x8 == 0) goto B24;
        if (x20 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;
        goto B17;

    B16:
        // cmp x21, w8, sxtw
        if (ArmCondition.GE) goto B19;

    B17:
        if (x0 == 0) goto B16;
        // cmp w8, w9
        MusicScoreMaker.Outgame.SaveDraftMusicScoreSlotCellData.ApplySelected(/* … */);
        goto B16;

    B19:
        return;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B24:
        UnresolvedCall();
    }

    public void ApplySlotData(IEnumerable<UserCustomMusicScoreDraft> slotData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (x1 == 0) goto B5;

    B2:
        if (x19 == 0) goto B11;

    B3:
        UnresolvedCall();
        MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectModel.CreateSlotCellDataArray(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectModel.ApplyButtonEnabled);

    B4:
        UnresolvedCall();
        if (x21 != 0) goto B2;

    B5:
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B7:
        if (w8 == 0) goto B14;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (x19 != 0) goto B3;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;
    }

    public UniTask CreateDataAsync()
    {
        // Async MoveNext: 872 bytes, 40 blocks, 16 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectModel.ApplySlotData x1
        // Async call: Sekai.Service.MusicScoreSaveDraftGetService..ctor x1
        // Async call: Sekai.Service.MusicScoreSaveDraftGetService.ExecuteAsync x1
        // Generated implementations: 2, 884 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void CreateSlotCellDataArray()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnresolvedCall();
        if (x20 != 0) goto B6;
        goto B38;

    B4:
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B38;

    B6:
        UnresolvedCall();
        goto B9;

    B7:
        // cmp w19, w8
        MusicScoreMaker.Outgame.SaveDraftMusicScoreSlotCellData.Apply(/* … */);

    B8:

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        // cmp x27, x8
        if (ArmCondition.GE) goto B39;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Outgame.SaveDraftMusicScoreSlotCellData>(/* … */);
        if (x8 == 0) goto B38;
        if (x8 == 0) goto B38;
        // cmp x27, x9
        if (ArmCondition.HS) goto B40;
        UnresolvedCall();
        if (x21 == 0) goto B38;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x24 == 0) goto B29;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        MusicUtility.GetJacketResourceInfo(/* … */);
        if (x8 == 0) goto B38;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        WordingManager.Get(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        WordingManager.Get(/* … */);
        goto B34;

    B29:
        if (x20 == 0) goto B38;
        // cmp w19, w8
        MusicScoreMaker.Outgame.SaveDraftMusicScoreSlotCellData.ApplyEmpty(/* … */);
        goto B8;

    B31:
        if (x8 == 0) goto B38;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;

    B33:

    B34:
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        TimeUtility.TimestampToDateTime(/* … */);
        if (x8 == 0) goto B38;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 != 0) goto B7;

    B38:
        UnresolvedCall();

    B39:
        return;

    B40:
        UnresolvedCall();
    }

    public UserCustomMusicScoreDraft GetSelectedMusicScoreDraft()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public void ResetSelectedSlot()
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B2:
        if (x8 == 0) goto B12;

    B3:
        if (x20 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;
        goto B7;

    B6:
        // cmp x21, w8, sxtw
        if (ArmCondition.GE) goto B9;

    B7:
        if (x0 == 0) goto B6;
        MusicScoreMaker.Outgame.SaveDraftMusicScoreSlotCellData.ApplySelected(/* … */);
        goto B6;

    B9:
        TailCall(Sekai.MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectModel.ApplyButtonEnabled);

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B11:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B12:
        UnresolvedCall();
    }

    public void Setup(Defines.SaveDraftListType listType)
    {
        // cmp w1, #3
        if (ArmCondition.EQ) goto B5;
        // cmp w1, #2
        if (ArmCondition.EQ) goto B5;
        // cmp w1, #1
        if (ArmCondition.NE) goto B8;
        if (x8 == 0) goto B7;
        return;

    B5:
        if (x8 == 0) goto B7;
        return;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool get_IsSelectedSavedSlot()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>);

    B4:
        return Result();
    }

    public bool get_IsSelectedSlotValid()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        // cmp w21, w9
        if (ArmCondition.NE) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        // cmp w21, w9
        if (ArmCondition.EQ) goto B3;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        // cmp w19, w8
        return Result();
    }

    public int get_SelectedSlotNo()
    {
        return Result();
    }

    private void set_SelectedSlotNo(int value)
    {
        return;
    }

}
