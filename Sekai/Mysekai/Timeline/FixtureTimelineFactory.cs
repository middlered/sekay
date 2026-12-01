// Sekai.Mysekai.Timeline.FixtureTimelineFactory
namespace Sekai.Mysekai.Timeline;

class FixtureTimelineFactory
{
    public static UniTask CreateFixtureTimelineForNPCAsync(string fixtureAssetBundleName, string fixtureTimelineAssetName, FixtureController fixture, ICollection<NPCAvatarPresenter> actionCharacters, NPCAvatarPresenter mainCharacter, List<FixtureNpcActionLocateData> fixtureNpcActionLocateDataList, bool startedFixtureTimelineOccured, CancellationToken ct, Action onEndCallback)
    {
        // Async MoveNext: 3052 bytes, 199 blocks, 76 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: Sekai.Mysekai.FixtureController.get_PutType x1
        // Async call: Sekai.Mysekai.FixtureController.get_ViewObject x3
        // Async call: Sekai.Mysekai.Timeline.FixtureTimelineFactory.TimelineExtractFixtureName x1
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController..ctor x1
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController.MoveAndPlayTimelineAsync x1
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController.SetupAsync x1
        // Async call: System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType> x1
        // Async call: System.String.Concat x5
        // Async call: System.String.Contains x1
        // Async call: System.String.Format x1
        // Async call: System.String.Replace x1
        // Async call: UnityEngine.GameObject.get_transform x2
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.Transform.get_localPosition x2
        // Generated implementations: 2, 3064 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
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
        return Result();
    }

    public static UniTask ImmediateCreateFixtureTimelineForNPCAsync(string fixtureTimelineAssetBunleName, string fixtureTimelineAssetName, FixtureController fixture, List<NPCAvatarPresenter> actionCharacters, List<FixtureNpcActionLocateData> fixtureNpcActionLocateDataList, CancellationToken ct, Action onEndCallback)
    {
        // Async MoveNext: 2016 bytes, 119 blocks, 49 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: ImprovedLinq.First<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController..ctor x1
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController.SetAndPlayTimelineAsync x1
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController.SetupAsync x1
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController.SkipTrackOffsetSanitize x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange x1
        // Generated implementations: 2, 2028 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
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
        return Result();
    }

    public static UniTask ImmediateCreateFixtureTimelineForWithoutNPCAsync(string fixtureTimelineAssetBunleName, string fixtureTimelineAssetName, FixtureController fixture, CancellationToken ct, Action onEndCallback)
    {
        // Async MoveNext: 2428 bytes, 150 blocks, 65 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController..ctor x1
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController.SetAndPlayTimelineWithoutNPCAsync x1
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController.SetupWithoutNPCAsync x1
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController.SkipTrackOffsetSanitize x1
        // Async call: System.String.Concat x1
        // Generated implementations: 2, 2440 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static string TimelineExtractFixtureName(string fixtureTimelineAssetName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B13;
        if (x19 == 0) goto B10;
        System.String.IndexOf(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B13;
        System.String.IndexOf(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B13;
        System.String.IndexOf(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B13;
        System.String.IndexOf(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B13;
        TailCall(System.String.Substring);

    B13:
        return Result();

    B10:
        UnresolvedCall();
    }

}
