// Sekai.Mysekai.MysekaiHousingCompetition.UnreadBanInfoNotificationData
namespace Sekai.Mysekai.MysekaiHousingCompetition;

class UnreadBanInfoNotificationData
{
    public UnreadBanInfoNotificationData(IReadOnlyList<UserMysekaiHousingCompetitionBanInfo> unreadBanInfoList)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x21 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B10;
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

    public NotificationType get_Type()
    {
        return Result();
    }

}
