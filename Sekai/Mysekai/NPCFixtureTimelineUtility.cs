// Sekai.Mysekai.NPCFixtureTimelineUtility
namespace Sekai.Mysekai;

class NPCFixtureTimelineUtility
{
    public static UniTask PlayMultiFixtureTimelineAsync(NPCAvatarPresenter presenter, NPCAvatarModel model, CancellationToken ct)
    {
        // Async MoveNext: 2864 bytes, 178 blocks, 67 conditional branches.
        // Async call: CP.LogUtility.LogError x4
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.MasterDataManager.GetMasterFixture x1
        // Async call: Sekai.MasterDataManager.GetMysekaiFixtureTimelinesByGroupId x1
        // Async call: Sekai.Mysekai.FixtureController.get_FixtureId x1
        // Async call: Sekai.Mysekai.FixtureController.get_UId x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x1
        // Async call: Sekai.Mysekai.MysekaiTalkUtility.CreateFixtureNpcActionLocateDataList x1
        // Async call: Sekai.Mysekai.NPCAvatarAITalkData.ConvertNPCAvatarAITalkDataToNPCAvatarAITalkDataPayload x1
        // Async call: Sekai.Mysekai.NPCAvatarAITalkData.get_TargetFixture x1
        // Async call: Sekai.Mysekai.Timeline.FixtureTimelineFactory.CreateFixtureTimelineForNPCAsync x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.Concat x2
        // Generated implementations: 4, 3052 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask PlaySingleFixtureTimelineAsync(NPCAvatarPresenter presenter, NPCAvatarModel model, CancellationToken ct)
    {
        // Async MoveNext: 3856 bytes, 244 blocks, 95 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.MasterDataManager.GetMasterFixture x1
        // Async call: Sekai.Mysekai.FixtureController.get_FixtureId x1
        // Async call: Sekai.Mysekai.FixtureController.get_UId x3
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x2
        // Async call: Sekai.Mysekai.MysekaiUniqueID.op_Equality x1
        // Async call: Sekai.Mysekai.NPCAvatarAITalkData.ConvertNPCAvatarAITalkDataToNPCAvatarAITalkDataPayload x2
        // Async call: Sekai.Mysekai.NPCAvatarAITalkData.get_TargetFixture x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetMeshRendererUpdateWhenOffScreen x2
        // Async call: Sekai.Mysekai.Timeline.FixtureTimelineFactory.CreateFixtureTimelineForNPCAsync x1
        // Async call: Sekai.Mysekai.Timeline.FixtureTimelineFactory.ImmediateCreateFixtureTimelineForNPCAsync x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x3
        // Async call: System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x2
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x2
        // Async call: System.Object..ctor x1
        // Generated implementations: 5, 4068 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
