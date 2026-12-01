// Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheData
namespace Sekai.MusicScoreMaker.Ingame.Models;

class ClipboardCacheData
{
    public ClipboardCacheData()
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
        CallConstructor<System.Object>(/* … */);
        System.Guid.NewGuid(/* … */);
        System.Guid.ToString(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.DateTime.ToString(/* … */);
        UnresolvedCall();
        return Result();
    }

    public ClipboardCacheData(List<MusicScoreNoteBase> copiedNoteList, List<MusicScoreEventData> copiedEventDataList)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B23;
        if (x20 == 0) goto B24;
        System.Guid.NewGuid(/* … */);
        System.Guid.ToString(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B6:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B22;
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.Clone(/* … */);
        if (x24 == 0) goto B22;
        UnresolvedCall();
        // cmp w23, w8
        if (ArmCondition.LT) goto B6;

    B9:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;

    B11:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x19 == 0) goto B22;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x25 == 0) goto B22;
        UnresolvedCall();
        if (x24 == 0) goto B22;
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.LT) goto B11;

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        System.DateTime.ToString(/* … */);
        UnresolvedCall();
        return Result();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        goto B25;

    B24:
        UnresolvedCall();
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<System.ArgumentNullException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public List<MusicScoreEventData> get_CopiedEventDataList()
    {
        return Result();
    }

    public List<MusicScoreNoteBase> get_CopiedNoteList()
    {
        return Result();
    }

    public string get_CreatedAt()
    {
        return Result();
    }

    public string get_Id()
    {
        return Result();
    }

    public void set_CopiedEventDataList(List<MusicScoreEventData> value)
    {
        TailCall(Unresolved);
    }

    public void set_CopiedNoteList(List<MusicScoreNoteBase> value)
    {
        TailCall(Unresolved);
    }

    public void set_CreatedAt(string value)
    {
        TailCall(Unresolved);
    }

    public void set_Id(string value)
    {
        TailCall(Unresolved);
    }

}
