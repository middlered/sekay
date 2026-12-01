// Sekai.MusicScoreMaker.OutGame.Created.Content.AutoSaveMusicScoreListSelectViewData
namespace Sekai.MusicScoreMaker.OutGame.Created.Content;

class AutoSaveMusicScoreListSelectViewData
{
    public AutoSaveMusicScoreListSelectViewData()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (x8 == 0) goto B8;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B3:
        if (w8 == 0) goto B10;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentViewDataBase..ctor);

    B7:
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B5;
        goto B6;
    }

    public void ApplyCreateRestartButtonEnabled(bool enabled)
    {
        return;
    }

    public void ApplySelectedSlot(int selectedSlotNumber)
    {
        if (x20 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;
        goto B4;

    B3:
        // cmp x21, w8, sxtw
        if (ArmCondition.GE) goto B6;

    B4:
        if (x0 == 0) goto B3;
        // cmp w8, w19
        MusicScoreMaker.Outgame.AutoSaveMusicScoreSlotCellData.ApplySelected(/* … */);
        goto B3;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void ApplySlotCellDataArray(AutoSaveMusicScoreSlotCellData[] slotCellDataArray)
    {
        TailCall(Unresolved);
    }

    public string GetMusicScoreFileNameBySlotNumber(int slotNumber)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public AutoSaveMusicScoreSlotCellData GetSlotCellData(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w20 & (1UL << 31)) != 0) goto B6;
        if (x8 == 0) goto B18;
        // cmp w9, w20
        if (ArmCondition.LE) goto B6;
        return Result();

    B6:
        UnresolvedCall();
        if (x8 == 0) goto B18;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B9:
        if (w8 == 0) goto B17;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B17:
        UnresolvedCall();
        goto B10;

    B18:
        UnresolvedCall();
    }

    public int get_CellCount()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public bool get_IsCreateRestartButtonEnabled()
    {
        return Result();
    }

    public bool get_IsEmpty()
    {
        if (x8 == 0) goto B2;
        // cmp w8, #0
        return Result();

    B2:
        UnresolvedCall();
    }

    private void set_IsCreateRestartButtonEnabled(bool value)
    {
        return;
    }

}
