// Sekai.TopicUtility
namespace Sekai;

class TopicUtility
{
    public static bool IsUnreadTopic(string type, out MasterTopic masterData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        UserDataManager.GetUnreadTopics(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x20 == 0) goto B8;
        if (w8 == 0) goto B9;
        UnresolvedCall();

    B7:
        // cmp x8, #0
        return Result();

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    public static void ReadTopicAPI(MasterTopic masterTopic)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.UIUtility.ExecuteTopicAPI);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.UIUtility.ExecuteTopicAPI);
    }

}
