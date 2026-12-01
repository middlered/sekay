// Sekai.RankLive.Realtime.Utility.RankMatchRoomMatchmakerUtility
namespace Sekai.RankLive.Realtime.Utility;

class RankMatchRoomMatchmakerUtility
{
    public static RoomUserBasicInfo CreateBasicInfo()
    {
        TailCall(Sekai.Multiplay.MultiLiveUtility.CreateMyBasicInfo);
    }

    public static EntryMatchmakeConditionPayload CreateEntryMatchmakeConditionPayload(string matchingName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(CP.Realtime.EntryMatchmakeConditionPayload..ctor);
    }

    public static JoinRankMatchRoomPayload CreateJoinRankMatchRoomPayload(DynamicPropertyPayload roomProperty, DynamicPropertyPayload playerProperty, int myRankId, int scaleUpLimit, int scaleDownLimit)
    {
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static RankConditionPayload CreateRankConditionPayload(int myRank, int scaleUpLimit, int scaleDownLimit)
    {
        CallConstructor<RankLive.Payload.RankConditionPayload>(/* … */);
        return Result();
    }

    public static RoomCreateOption CreateRoomCreateOption()
    {
        return Result();
    }

    public static RoomInitialData CreateRoomInitialData(RoomCreateOption roomCreateOptionSource, DynamicPropertyPayload roomPropertySource, DynamicPropertyPayload playerPropertySource)
    {
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static SearchMatchmakeConditionPayload CreateSearchMatchMakeConditionPayload(string matchingName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(CP.Realtime.SearchMatchmakeConditionPayload..ctor);
    }

    public static bool GetIsCreateOption()
    {
        return Result();
    }

    public static string GetMatchingName(string matchingId, string multiPlayVersion)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(System.String.Concat);
    }

}
