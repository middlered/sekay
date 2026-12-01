// Sekai.Mysekai.MysekaiHousingCompetition.CurrentLotterySubmitList.CacheData
namespace Sekai.Mysekai.MysekaiHousingCompetition.CurrentLotterySubmitList;

class CacheData
{
    public CacheData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.CurrentLotterySubmitList.CacheData.Clear);
    }

    public void Clear()
    {
        // Generated implementations: 1, 216 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x20 == 0) goto B7;

    B3:
        if (x19 == 0) goto B10;

    B4:
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B4;

    B10:
        UnresolvedCall();
    }

    public void ClearOfStorage()
    {
        Mysekai.MysekaiHousingCompetition.CurrentLotterySubmitList.CacheData.Clear(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B2;
        UnresolvedCall();
        TailCall(Sekai.ApplicationLocalSettings.SaveToStorage);

    B2:
        UnresolvedCall();
    }

    public CacheData.Element GetElement(int mysekaiHousingCompetitionId)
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
        if (x21 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public CacheData.Element GetOrAddElement(int mysekaiHousingCompetitionId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();

    B11:
        Mysekai.MysekaiHousingCompetition.CurrentLotterySubmitList.CacheData.GetElement(/* … */);
        if (x0 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x0 == 0) goto B8;
        UnresolvedCall();
        return Result();

    B8:
        UnresolvedCall();
    }

    public static CacheData LoadOrCreate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B5;
        if (x19 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiHousingCompetition.CurrentLotterySubmitList.CacheData>(/* … */);
        return Result();
    }

    public void RemoveElement(int mysekaiHousingCompetitionId)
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
        if (x1 == 0) goto B6;
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void RemoveElements(IEnumerable<int> mysekaiHousingCompetitionIds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B39;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);

    B10:
        if (x20 == 0) goto B36;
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
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if (x20 == 0) goto B37;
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
        Mysekai.MysekaiHousingCompetition.CurrentLotterySubmitList.CacheData.RemoveElement(/* … */);
        goto B10;

    B26:
        if (x20 == 0) goto B34;

    B27:
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);

    B34:
        if (x19 != 0) goto B40;
        return;

    B36:
        UnresolvedCall();
        goto B38;

    B37:
        UnresolvedCall();

    B38:

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        goto B49;
        goto B49;
        goto B49;
        goto B49;

    B49:
        // cmp w1, #1
        if (ArmCondition.NE) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B27;
        goto B34;

    B51:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SaveToStorage()
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B2;
        UnresolvedCall();
        TailCall(Sekai.ApplicationLocalSettings.SaveToStorage);

    B2:
        UnresolvedCall();
    }

    public void UpdateElementByEnteredSubmitOwnerId(int mysekaiHousingCompetitionId, long enteredSubmitOwnerId, long submittedAt)
    {
        Mysekai.MysekaiHousingCompetition.CurrentLotterySubmitList.CacheData.GetOrAddElement(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.CurrentLotterySubmitList.CacheData.Element.UpdateEnteredSubmitData);

    B2:
        UnresolvedCall();
    }

    public void UpdateElementByLastLotteryAt(int mysekaiHousingCompetitionId, long lastLotteryAt)
    {
        Mysekai.MysekaiHousingCompetition.CurrentLotterySubmitList.CacheData.GetOrAddElement(/* … */);
        if (x0 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

}
