// Sekai.CommunityReportUtility
namespace Sekai;

class CommunityReportUtility
{
    static CommunityReportUtility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public static void AddReportedUserId(long id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (w8 == 0) goto B5;
        CommunityReportUtility.CanReportUserId(/* … */);
        if (w0 != 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        CommunityReportUtility.CanReportUserId(/* … */);
        if (w0 == 0) goto B4;

    B6:
        if (x20 == 0) goto B22;
        _ = ApplicationLocalSettings.JustReportedUserIdTimesDictionary;
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        _ = ApplicationLocalSettings.JustReportedUserIdTimesDictionary;
        if (w22 == 0) goto B15;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = System.DateTime.Ticks;
        if (x21 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B21;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        _ = System.DateTime.Ticks;
        if (x21 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B21:
        ApplicationLocalSettings.SaveToStorage(/* … */);
        return;

    B22:
        UnresolvedCall();
    }

    public static bool CanReportUserId(long id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B12;
        _ = ApplicationLocalSettings.JustReportedUserIdTimesDictionary;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B11;
        _ = ApplicationLocalSettings.JustReportedUserIdTimesDictionary;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallConstructor<System.DateTime>(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        System.DateTime.AddDays(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TimeUtility.GetCurrentTime(/* … */);
        System.DateTime.op_GreaterThan(/* … */);
        return Result();

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    private static string[] ConvertCommunityReportTypeIndexList(CommunityReportUtility.CommunityReportType[] communityReportTypeList)
    {
        // Generated implementations: 1, 112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x20 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);
    }

    private static APIErrorHandleActionAssign ErrorHandledCommunityReport(UnityWebRequestClient httpInfo, ClientErrorInfomation clientErrorInfo)
    {
        // Generated implementations: 1, 128 bytes total.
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

    B2:
        if (x19 == 0) goto B19;
        if (x8 == 0) goto B19;
        // cmp w8, #0x199
        if (ArmCondition.NE) goto B8;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        goto B18;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x23 != 0) goto B16;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B16:
        if (x19 == 0) goto B19;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        UnresolvedCall();

    B18:
        CallConstructor<APIErrorHandleActionAssign>(/* … */);
        return Result();

    B19:
        UnresolvedCall();
    }

    public static void ExecuteCustomProfileCommunityReport(long userId, int customProfileId, CommunityReportUtility.CommunityReportType[] communityReportTypeList, Action onFinish)
    {
        // Generated implementations: 1, 176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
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

    B11:
        UnresolvedCall();
        CallConstructor<CommunityReportUtility.<>c__DisplayClass23_0>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        CommunityReportUtility.AddReportedUserId(/* … */);
        UnresolvedCall();
        CallConstructor<PostCustomProfileCommunityReportRequest>(/* … */);
        UnresolvedCall();
        CallConstructor<UserReportReason>(/* … */);
        CommunityReportUtility.ConvertCommunityReportTypeIndexList(/* … */);
        if (x23 == 0) goto B9;
        UnresolvedCall();
        CommunityReportUtility.GetLocationTypeByScreen(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B9;
        UnresolvedCall();
        System.Int64.ToString(/* … */);
        UnresolvedCall();
        CallConstructor<PostCustomProfileCommunityReport>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B9;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public static void ExecuteFriendRequestCommunityReport(long userId, CommunityReportUtility.CommunityReportType[] communityReportTypeList, Action onFinish)
    {
        // Generated implementations: 1, 176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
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

    B11:
        UnresolvedCall();
        CallConstructor<CommunityReportUtility.<>c__DisplayClass20_0>(/* … */);
        if (x19 == 0) goto B9;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        CommunityReportUtility.AddReportedUserId(/* … */);
        UnresolvedCall();
        CallConstructor<PostFriendCommunityReportRequest>(/* … */);
        UnresolvedCall();
        CallConstructor<UserReportReason>(/* … */);
        CommunityReportUtility.ConvertCommunityReportTypeIndexList(/* … */);
        if (x22 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B9;
        UnresolvedCall();
        System.Int64.ToString(/* … */);
        UnresolvedCall();
        CallConstructor<PostFriendRequestCommunityReport>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B9;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public static UniTask<bool> ExecuteMysekaiHousingCompetitionReportAsync(long reportedUserId, MysekaiReportCategoryCompetitionData data, CommunityReportUtility.CommunityReportType[] reportTypes, UserMysekaiHousingCompetitionReportPartType[] reportPartTypes)
    {
        // Async MoveNext: 800 bytes, 34 blocks, 11 conditional branches.
        // Async call: Sekai.CommunityReportUtility.AddReportedUserId x1
        // Async call: Sekai.CommunityReportUtility.ShowCommunityReportCompleteDialog x1
        // Async call: Sekai.Mysekai.Service.ReportHousingCompetitionService..ctor x1
        // Async call: Sekai.Mysekai.Service.ReportHousingCompetitionService.ExecuteAsync x1
        // Generated implementations: 2, 892 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask<bool> ExecuteMysekaiHousingReportAsync(long reportedUserId, CommunityReportUtility.CommunityReportType[] reportTypes, UserMysekaiHousingReportPartType[] reportPartTypes)
    {
        // Async MoveNext: 792 bytes, 34 blocks, 11 conditional branches.
        // Async call: Sekai.CommunityReportUtility.AddReportedUserId x1
        // Async call: Sekai.CommunityReportUtility.ShowCommunityReportCompleteDialog x1
        // Async call: Sekai.Mysekai.Service.ReportHousingService..ctor x1
        // Async call: Sekai.Mysekai.Service.ReportHousingService.ExecuteAsync x1
        // Generated implementations: 2, 884 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static void ExecutePostChekiCommunityReport(string roomId, long userId, long mysekaiOwnerUserId, CommunityReportUtility.CommunityReportType[] communityReportTypeList, UserReportChat[] userReportChats, Action onFinish)
    {
        // Generated implementations: 1, 176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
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

    B13:
        UnresolvedCall();
        CallConstructor<CommunityReportUtility.<>c__DisplayClass27_0>(/* … */);
        if (x22 == 0) goto B11;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        CommunityReportUtility.AddReportedUserId(/* … */);
        UnresolvedCall();
        CallConstructor<ApiData.UserReportMysekaiChatRequest>(/* … */);
        if (x25 == 0) goto B11;
        UnresolvedCall();
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UserReportReason>(/* … */);
        if (x23 == 0) goto B11;
        UnresolvedCall();
        CommunityReportUtility.ConvertCommunityReportTypeIndexList(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x0 == 0) goto B11;
        _ = UserInformationModel.UserId;
        UnresolvedCall();
        CallConstructor<Api.PostUserReportMysekaiRoomChatApi>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        TailCall(CP.API.APIUtility.SetErrorHandlingMessageChangeHandler);

    B11:
        UnresolvedCall();
    }

    public static void ExecutePostVirtualLiveChatCommunityReport(int virtualLiveScheduleId, int virtualLiveId, string roomId, long userId, VirtualLiveType virtualLiveType, CommunityReportUtility.CommunityReportType[] communityReportTypeList, UserReportVirtualLiveChat[] userReportVirtualLiveChats, Action onFinish)
    {
        // Generated implementations: 1, 176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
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

    B11:
        UnresolvedCall();
        CallConstructor<CommunityReportUtility.<>c__DisplayClass25_0>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        CommunityReportUtility.AddReportedUserId(/* … */);
        UnresolvedCall();
        CallConstructor<PostVirtualLiveCommunityReportRequest>(/* … */);
        if (x26 == 0) goto B9;
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UserReportReason>(/* … */);
        CommunityReportUtility.ConvertCommunityReportTypeIndexList(/* … */);
        if (x22 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Int64.ToString(/* … */);
        UnresolvedCall();
        CallConstructor<PostVirtualLiveChatCommunityReport>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B9;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public static void ExecutePostVirtualLiveCheerMessageCommunityReport(int virtualLiveScheduleId, int virtualLiveId, string roomId, long userId, VirtualLiveType virtualLiveType, CommunityReportUtility.CommunityReportType[] communityReportTypeList, UserReportVirtualLiveChat userReportVirtualLiveChat, Action onFinish)
    {
        // Generated implementations: 1, 176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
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

    B11:
        UnresolvedCall();
        CallConstructor<CommunityReportUtility.<>c__DisplayClass26_0>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        CommunityReportUtility.AddReportedUserId(/* … */);
        UnresolvedCall();
        CallConstructor<PostVirtualLiveCheerMessageCommunityReportRequest>(/* … */);
        if (x26 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UserReportReason>(/* … */);
        CommunityReportUtility.ConvertCommunityReportTypeIndexList(/* … */);
        if (x22 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Int64.ToString(/* … */);
        UnresolvedCall();
        CallConstructor<PostVirtualLiveSuperChatCommunityReport>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B9;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public static void ExecuteProfileCommunityReport(long userId, CommunityReportUtility.CommunityReportType[] communityReportTypeList, Action onFinish, string locationType)
    {
        // Generated implementations: 1, 176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B15;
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

    B15:
        UnresolvedCall();
        CallConstructor<CommunityReportUtility.<>c__DisplayClass24_0>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        CommunityReportUtility.AddReportedUserId(/* … */);
        UnresolvedCall();
        CallConstructor<PostProfileCommunityReportRequest>(/* … */);
        UnresolvedCall();
        CallConstructor<UserReportReason>(/* … */);
        CommunityReportUtility.ConvertCommunityReportTypeIndexList(/* … */);
        if (x23 == 0) goto B13;
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B10;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        CommunityReportUtility.GetLocationTypeByScreen(/* … */);

    B10:
        UnresolvedCall();
        if (x22 == 0) goto B13;
        UnresolvedCall();
        System.Int64.ToString(/* … */);
        UnresolvedCall();
        CallConstructor<PostProfileCommunityReport>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B13;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    public static void ExecuteStoryFavoriteCommunityReport(long userId, string storyType, int storyId, CommunityReportUtility.CommunityReportType[] communityReportTypeList, Action onFinish)
    {
        // Generated implementations: 1, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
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

    B11:
        UnresolvedCall();
        CallConstructor<CommunityReportUtility.<>c__DisplayClass22_0>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        CommunityReportUtility.AddReportedUserId(/* … */);
        UnresolvedCall();
        CallConstructor<PostStoryFavoriteCommunityReportRequest>(/* … */);
        UnresolvedCall();
        CallConstructor<UserReportReason>(/* … */);
        CommunityReportUtility.ConvertCommunityReportTypeIndexList(/* … */);
        if (x24 == 0) goto B9;
        UnresolvedCall();
        CommunityReportUtility.GetStoryFavoriteLocationTypeByScreen(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B9;
        UnresolvedCall();
        System.Int64.ToString(/* … */);
        UnresolvedCall();
        CallConstructor<PostStoryFavoriteCommunityReport>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public static void ExecuteUserNameCommunityReport(long userId, CommunityReportUtility.CommunityReportType[] communityReportTypeList, Action onFinish, string locationType)
    {
        // Generated implementations: 1, 176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B15;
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

    B15:
        UnresolvedCall();
        CallConstructor<CommunityReportUtility.<>c__DisplayClass21_0>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        CommunityReportUtility.AddReportedUserId(/* … */);
        UnresolvedCall();
        CallConstructor<PostUserNameCommunityReportRequest>(/* … */);
        UnresolvedCall();
        CallConstructor<UserReportReason>(/* … */);
        CommunityReportUtility.ConvertCommunityReportTypeIndexList(/* … */);
        if (x23 == 0) goto B13;
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B10;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        CommunityReportUtility.GetLocationTypeByScreen(/* … */);

    B10:
        UnresolvedCall();
        if (x22 == 0) goto B13;
        UnresolvedCall();
        System.Int64.ToString(/* … */);
        UnresolvedCall();
        CallConstructor<PostUserNameCommunityReport>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B13;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    private static string GetLocationTypeByScreen()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B68;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B68;

    B6:
        ScreenManager.GetPrevUIScreenType(/* … */);
        // cmp w0, #0x6e
        if (ArmCondition.LE) goto B11;
        // cmp w0, #0x7a
        if (ArmCondition.LS) goto B17;
        // cmp w0, #0xfb
        if (ArmCondition.EQ) goto B38;
        // cmp w0, #0xfc
        if (ArmCondition.EQ) goto B57;
        goto B21;

    B11:
        // cmp w0, #0x34
        if (ArmCondition.EQ) goto B31;
        // cmp w0, #0x66
        if (ArmCondition.EQ) goto B57;
        // cmp w0, #0x6e
        if (ArmCondition.NE) goto B21;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        return Result();

    B17:
        // cmp w0, #0x71
        if (ArmCondition.EQ) goto B25;
        // cmp w0, #0x7a
        if (ArmCondition.NE) goto B21;

    B19:
        if (w8 == 0) goto B41;
        return Result();

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B68;
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B27;

    B25:
        if (w8 == 0) goto B66;

    B26:
        return Result();

    B27:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B68;
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B34;

    B31:
        if (w8 == 0) goto B33;
        return Result();

    B33:
        UnresolvedCall();
        return Result();

    B34:
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B68;
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B42;

    B38:
        if (w8 == 0) goto B40;
        return Result();

    B40:
        UnresolvedCall();
        return Result();

    B41:
        UnresolvedCall();
        return Result();

    B42:
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B68;
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 != 0) goto B19;
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B68;
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B53;
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        return Result();

    B53:
        if (w8 != 0) goto B55;
        UnresolvedCall();

    B55:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B68;
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B59;

    B57:
        if (w8 == 0) goto B64;

    B58:
        return Result();

    B59:
        if (w8 != 0) goto B61;
        UnresolvedCall();

    B61:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B68;
        ScreenManager.IsActiveScreen(/* … */);
        if (w8 == 0) goto B65;
        if (w9 != 0) goto B58;

    B64:
        UnresolvedCall();
        return Result();

    B65:
        if (w9 != 0) goto B26;

    B66:
        UnresolvedCall();
        return Result();

    B68:
        UnresolvedCall();
    }

    public static string GetLocationTypeMysekai()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    private static string GetStoryFavoriteLocationTypeByScreen()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        ScreenManager.GetCurrentUIScreenType(/* … */);
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        return Result();

    B9:
        if (w9 == 0) goto B11;
        CommunityReportUtility.GetLocationTypeByScreen(/* … */);
        return Result();

    B11:
        UnresolvedCall();
        CommunityReportUtility.GetLocationTypeByScreen(/* … */);
        return Result();

    B12:
        UnresolvedCall();
    }

    public static void ShowCommunityReportCompleteDialog()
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
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B8;
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B8:
        UnresolvedCall();
    }

    public static CommunityReportDialog ShowCommunityReportDialog(CommunityReportUtility.CommunityReportCategory[] additionalCategories, Action onCancel)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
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

    B12:
        UnresolvedCall();
        CallConstructor<CommunityReportUtility.<>c__DisplayClass17_0>(/* … */);
        if (x21 == 0) goto B11;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B11;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B11;
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);

    B9:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x20 == 0) goto B11;
        CommunityReportDialog.Setup(/* … */);
        return Result();

    B11:
        UnresolvedCall();
    }

    private static UniTask ShowGoToTitleDialog()
    {
        // Async MoveNext: 1628 bytes, 93 blocks, 37 conditional branches.
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.SuperVirtualLive.LobbyControllerBase.TitleExit x1
        // Async call: Sekai.SuperVirtualLive.MultiplayControllerBase.ExitRoom x1
        // Async call: System.Action..ctor x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 3, 1728 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static ThanksCommunityReportSubWindowDialog ShowThanksCommunityReportSubWindow(string message)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x19 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x19 == 0) goto B9;

    B6:
        System.String.Replace(/* … */);
        if (x20 == 0) goto B9;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x0 == 0) goto B9;
        ThanksCommunityReportSubWindowDialog.SetUp(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    public static void UpdateReportedUserIdCache()
    {
        // Generated implementations: 1, 736 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<CommunityReportUtility.<>c__DisplayClass13_0>(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B5;
        UnresolvedCall();
        if (x20 == 0) goto B5;
        _ = ApplicationLocalSettings.JustReportedUserIdTimesDictionary;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        ApplicationLocalSettings.set_JustReportedUserIdTimesDictionary(/* … */);
        TailCall(Sekai.ApplicationLocalSettings.SaveToStorage);

    B5:
        UnresolvedCall();
    }

}
