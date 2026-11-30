// Sekai.Mysekai.Timeline.FixtureTimelineFactory
namespace Sekai.Mysekai.Timeline;

class FixtureTimelineFactory
{
    public static UniTask CreateFixtureTimelineForNPCAsync(string fixtureAssetBundleName, string fixtureTimelineAssetName, FixtureController fixture, ICollection<NPCAvatarPresenter> actionCharacters, NPCAvatarPresenter mainCharacter, List<FixtureNpcActionLocateData> fixtureNpcActionLocateDataList, bool startedFixtureTimelineOccured, CancellationToken ct, Action onEndCallback)
    {
        // Async MoveNext: 3528 bytes, 223 blocks, 86 conditional branches.
        // Async call: CP.LogUtility.LogError x3
        // Async call: Sekai.Mysekai.FixtureController.get_PutType x1
        // Async call: Sekai.Mysekai.FixtureController.get_ViewObject x4
        // Async call: Sekai.Mysekai.Timeline.FixtureTimelineFactory.TimelineExtractFixtureName x1
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController.SetupAsync x1
        // Async call: System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.Concat x5
        // Async call: System.String.Contains x1
        // Async call: System.String.Format x2
        // Async call: System.String.Replace x1
        // Async call: UnityEngine.GameObject.get_transform x3
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.Transform.get_localPosition x3
        // Generated implementations: 2, 3540 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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
        // Async MoveNext: 2260 bytes, 125 blocks, 56 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: ImprovedLinq.First<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController.SetupAsync x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 2, 2272 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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
        // Async MoveNext: 2728 bytes, 156 blocks, 74 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController.SetupWithoutNPCAsync x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.Concat x1
        // Generated implementations: 2, 2740 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B9;
        if (x19 == 0) goto B10;
        System.String.IndexOf(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B9;
        System.String.IndexOf(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B9;
        System.String.IndexOf(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B9;
        System.String.IndexOf(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B9;
        TailCall(System.String.Substring);

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

}
