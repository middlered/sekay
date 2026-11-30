// Sekai.Mysekai.MysekaiHousingCompetition.ReviewedNotificationData
namespace Sekai.Mysekai.MysekaiHousingCompetition;

class ReviewedNotificationData
{
    public ReviewedNotificationData()
    {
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
        WordingManager.Get(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public NotificationType get_Type()
    {
        return Result();
    }

}
