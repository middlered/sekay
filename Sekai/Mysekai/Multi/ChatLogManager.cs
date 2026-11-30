// Sekai.Mysekai.Multi.ChatLogManager
namespace Sekai.Mysekai.Multi;

class ChatLogManager
{
    public ChatLogManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiSingletonMonoBehaviour<object>..ctor);
    }

    public void AddChatMessage(string userId, string userName, string message)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<ApiData.UserReportChat>(/* … */);
        CP.TextUtility.StringToLong(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    public List<UserReportChat> GetAllChatMessages()
    {
        return Result();
    }

    public UserReportChat GetLastChatMessage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ImprovedLinq.LastOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public List<UserReportChat> GetLogsFromIndexToEnd(int startIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        // ccmp w8, w20, #4, hs
        if (ArmCondition.GT) goto B5;
        return Result();

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        System.Math.Max(/* … */);
        if (x8 == 0) goto B10;
        System.Math.Max(/* … */);
        if (x0 == 0) goto B10;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetRange);

    B10:
        UnresolvedCall();
    }

    public List<UserReportChat> GetReportContextLogs(int index)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Math.Max(/* … */);
        if (x20 == 0) goto B17;
        System.Math.Min(/* … */);
        // cmp w23, w19
        if (ArmCondition.GE) goto B8;
        if (x21 == 0) goto B18;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        // cmp w19, w23
        if (ArmCondition.NE) goto B7;

    B8:
        UnresolvedCall();
        CallConstructor<ApiData.UserReportChat>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B17;
        if (x23 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B17;
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B17;
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B17;
        if (x21 == 0) goto B17;
        UnresolvedCall();
        // cmp w22, w19
        if (ArmCondition.LE) goto B16;

    B15:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        // cmp w19, w22
        if (ArmCondition.NE) goto B15;

    B16:
        return Result();

    B17:
        UnresolvedCall();

    B18:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
    }

}
