// Sekai.WorldBloom.ChapterViewModel
namespace Sekai.WorldBloom;

class ChapterViewModel
{
    public ChapterViewModel(int eventId, uint chapterNo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterWorldBloomByEventIdAndChapterNo(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    public string GetChapterDatePeriodText()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B14;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B13;

    B5:
        if (w8 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B13;

    B8:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B12;
        UnresolvedCall();
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        WordingManager.GetFormat(/* … */);
        return Result();

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

    public string GetChapterHeaderText()
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (x8 == 0) goto B10;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B3:
        if (w8 == 0) goto B12;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TailCall(Sekai.WordingManager.GetFormat);

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B12:
        UnresolvedCall();
        goto B4;
    }

    public string GetChapterValueText()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();
    }

    public string GetCharacterName()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MasterGameCharacter.get_FullName);

    B2:
        UnresolvedCall();
    }

    public string GetRankingText()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B9;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B11;

    B5:
        if (w8 == 0) goto B10;
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.GetFormat(/* … */);
        return Result();

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
    }

    public uint get_ChapterNo()
    {
        return Result();
    }

    public DateTime get_EndAt()
    {
        return Result();
    }

    public int get_EventId()
    {
        return Result();
    }

    public MasterGameCharacter get_MasterGameCharacter()
    {
        return Result();
    }

    public MasterWorldBloom get_MasterWorldBloom()
    {
        return Result();
    }

    public uint get_Rank()
    {
        return Result();
    }

    public DateTime get_StartAt()
    {
        return Result();
    }

}
