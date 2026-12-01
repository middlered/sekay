// Sekai.Mysekai.MysekaiAfterEditNPCUtility
namespace Sekai.Mysekai;

class MysekaiAfterEditNPCUtility
{
    private static bool CanActionTargetFixture(FixtureController fixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        Mysekai.MysekaiTalkUtility.CanActionableFixture(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        return Result();

    B16:
        UnresolvedCall();
        goto B19;
        goto B19;
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B22;
        goto B15;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static bool CanReplayReadTalk()
    {
        _ = UnityEngine.Random.value;
        // fcmp s0, s1
        return Result();
    }

    private static bool CanUpdateObjectiveInTutorial(NPCAvatarPresenter npc)
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        // cmp w9, #1
        if (ArmCondition.NE) goto B22;
        if (x19 == 0) goto B17;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B17;
        // cmp w8, #0xa
        if (ArmCondition.NE) goto B21;
        return Result();

    B21:

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        if (x19 == 0) goto B17;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B16;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B17;
        // cmp w8, #0xa
        if (ArmCondition.NE) goto B16;
        return Result();

    B16:
        return Result();

    B17:
        UnresolvedCall();
    }

    private static UniTask ExecuteAfterEditLayout(List<NPCAvatarPresenter> afterEditCharacters, CancellationToken ct)
    {
        // Async MoveNext: 1596 bytes, 90 blocks, 38 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.Mysekai.MysekaiAfterEditNPCUtility.CanUpdateObjectiveInTutorial x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ForceUpdateAfterEditReactionObjective x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: UnityEngine.Random.Range x1
        // Generated implementations: 2, 1608 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask<List<NPCAvatarPresenter>> ExecuteAfterEditNPCAction(FixtureController[] updateFixtures, MysekaiSiteType editedSiteType, CancellationToken ct)
    {
        // Async MoveNext: 2476 bytes, 132 blocks, 52 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: ImprovedLinq.Any<__Il2CppFullySharedGenericType> x2
        // Async call: Sekai.ApiData.MasterMysekaiCharacterTalk.GetMysekaiGameCharacterUnitGroup x1
        // Async call: Sekai.Mysekai.AvatarDataStore.FindNPCs x1
        // Async call: Sekai.Mysekai.MysekaiAfterEditNPCUtility.ExecuteHighPriorityTalk x1
        // Async call: Sekai.Mysekai.MysekaiAfterEditNPCUtility.LotteryAfterEditReactionCharacters x1
        // Async call: Sekai.Mysekai.MysekaiAfterEditNPCUtility.LotteryReactionTalk x2
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x3
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x2
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Random.get_value x1
        // Generated implementations: 5, 2884 bytes total.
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

    private static UniTask ExecuteHighPriorityTalk(MasterMysekaiCharacterTalk highPriorityTalk, List<NPCAvatarPresenter> characters, FixtureController[] updateFixtures, CancellationToken ct)
    {
        // Async MoveNext: 1184 bytes, 68 blocks, 25 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: ImprovedLinq.First<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.ApiData.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions x1
        // Async call: Sekai.MasterDataManager.GetAllMysekaiTalkSomeCharacterTimeline x1
        // Async call: Sekai.Mysekai.AvatarDataStore.FindNPC x1
        // Async call: Sekai.Mysekai.MysekaiAfterEditNPCUtility.GetTargetCharacterTalkFixture x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ForceUpdateHighPriorityFixtureReactionObjective x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Linq.Enumerable.First<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1276 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static Vector3 GetCenterPosition(FixtureController[] fixtures)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x19 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B7:
        if (x0 == 0) goto B12;
        _ = Mysekai.FixtureController.ViewObject;
        if (x0 == 0) goto B12;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Transform.position;
        // cmp w21, w8
        if (ArmCondition.LT) goto B7;

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    private static MysekaiTalkData[] GetMatchConditionTalkDataList(FixtureController[] updateFixtures, bool targetsReadTalks)
    {
        // Generated implementations: 1, 32 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B58;
        if (x22 == 0) goto B58;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);
        if (x0 == 0) goto B52;
        goto B13;

    B109:
        if (x22 == 0) goto B52;

    B13:
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B82;
        if (x22 == 0) goto B54;
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        if (x0 == 0) goto B55;
        // cmp w8, w20
        if (ArmCondition.NE) goto B109;
        _ = Mysekai.MysekaiTalkData.MasterMysekaiCharacterTalk;
        if (x0 == 0) goto B56;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions(/* … */);
        if (x0 == 0) goto B109;
        if (w8 == 0) goto B113;
        if (x24 != 0) goto B114;
        goto B35;

    B113:
        UnresolvedCall();
        if (x24 != 0) goto B114;

    B35:
        if (w9 != 0) goto B98;
        UnresolvedCall();

    B98:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B114:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x25 == 0) goto B119;
        if (x21 == 0) goto B57;
        // cmp w8, #1
        if (ArmCondition.LT) goto B119;
        goto B116;

    B42:
        // cmp w27, w8
        if (ArmCondition.GE) goto B119;

    B116:
        if (x23 == 0) goto B53;
        _ = Mysekai.FixtureController.FixtureId;
        // cmp w0, w8
        if (ArmCondition.NE) goto B42;
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        Mysekai.MysekaiTalkUtility.CanUseFixtureCaseActionPoints(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B42;
        Mysekai.MysekaiAfterEditNPCUtility.CanActionTargetFixture(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B42;
        if (x0 == 0) goto B59;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B119:
        if (x22 != 0) goto B13;

    B52:
        UnresolvedCall();
        goto B60;

    B53:
        UnresolvedCall();
        goto B60;

    B54:
        UnresolvedCall();
        goto B60;

    B55:
        UnresolvedCall();
        goto B60;

    B56:
        UnresolvedCall();
        goto B60;

    B57:
        UnresolvedCall();
        goto B60;

    B58:
        UnresolvedCall();

    B59:
        UnresolvedCall();

    B60:
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;

    B102:
        // cmp w1, #1
        if (ArmCondition.NE) goto B105;
        UnresolvedCall();
        UnresolvedCall();

    B82:
        if (x20 == 0) goto B90;
        if (x9 == 0) goto B87;

    B85:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B88;
        if (ArmCondition.NE) goto B85;

    B87:
        UnresolvedCall();
        goto B89;

    B88:

    B89:
        CallIndirect(x8);

    B90:
        if (x0 != 0) goto B104;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B104:
        UnresolvedCall();

    B105:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static FixtureController GetTargetCharacterTalkFixture(int talkId, ITalkCharacter mainCharacter, int fixtureId, FixtureController[] updateFixtures)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;
        goto B7;

    B5:
        Mysekai.MysekaiTalkUtility.CanActionableFixture(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B6:
        // cmp w24, w8
        if (ArmCondition.GE) goto B15;

    B7:
        if (x23 == 0) goto B17;
        _ = Mysekai.FixtureController.FixtureId;
        // cmp w0, w20
        if (ArmCondition.NE) goto B6;
        if (w8 == 0) goto B12;
        Mysekai.MysekaiTalkUtility.CanUseFixtureCaseActionPoints(/* … */);
        if (w0 == 0) goto B6;
        goto B13;

    B12:
        UnresolvedCall();
        Mysekai.MysekaiTalkUtility.CanUseFixtureCaseActionPoints(/* … */);
        if (w0 == 0) goto B6;

    B13:
        if (w8 != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B15:

    B16:
        return Result();

    B17:
        UnresolvedCall();
    }

    private static IEnumerable<NPCAvatarPresenter> LotteryAfterEditReactionCharacters(MysekaiSiteType siteType)
    {
        // Generated implementations: 2, 240 bytes total.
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
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B23;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        if (x0 == 0) goto B23;
        _ = Mysekai.PlayerAvatarPresenter.Position;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B23;
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        // fcmp s0, s1
        UnityEngine.Random.Range(/* … */);
        TailCall(System.Linq.Enumerable.Take<__Il2CppFullySharedGenericType>);

    B11:
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B13:
        if (w8 == 0) goto B19;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        return Result();

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B23:
        UnresolvedCall();
    }

    private static MasterMysekaiCharacterTalk LotteryHighPriorityReactionTalk(FixtureController[] updateFixtures)
    {
        Mysekai.MysekaiAfterEditNPCUtility.LotteryReactionTalk(/* … */);
        if (x0 != 0) goto B78;
        _ = UnityEngine.Random.value;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B78;
        TailCall(Sekai.Mysekai.MysekaiAfterEditNPCUtility.LotteryReactionTalk);

    B78:
        return Result();
    }

    private static MasterMysekaiCharacterTalk LotteryReactionTalk(FixtureController[] updateFixtures, bool targetsReadTalks)
    {
        // Generated implementations: 2, 220 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        Mysekai.MysekaiAfterEditNPCUtility.GetMatchConditionTalkDataList(/* … */);
        Mysekai.MysekaiAfterEditNPCUtility.GetCenterPosition(/* … */);
        if (x21 == 0) goto B49;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B49;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B12;
        goto B46;

    B11:
        CallIndirect(x9);
        if (x0 == 0) goto B46;

    B12:
        goto B14;

    B13:
        if (x20 == 0) goto B46;

    B14:
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B20;

    B19:

    B20:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B36;
        if (x20 == 0) goto B47;
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        goto B28;

    B27:

    B28:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        Mysekai.MysekaiAfterEditNPCUtility.CanUpdateObjectiveInTutorial(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        Mysekai.MysekaiTalkUtility.LotteryTalkId(/* … */);
        if (x20 == 0) goto B48;
        if (w0 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B51;
        _ = Mysekai.MysekaiTalkData.MasterMysekaiCharacterTalk;
        if (x21 != 0) goto B37;
        goto B44;

    B36:
        if (x21 == 0) goto B44;

    B37:
        if (x9 == 0) goto B41;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        goto B43;

    B42:

    B43:
        CallIndirect(x8);

    B44:
        if (x19 != 0) goto B50;
        return Result();

    B46:
        UnresolvedCall();
        goto B52;

    B47:
        UnresolvedCall();
        goto B52;

    B48:
        UnresolvedCall();
        goto B52;

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();

    B52:
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;

    B63:
        // cmp w1, #1
        if (ArmCondition.NE) goto B66;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B37;
        goto B44;

    B66:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static UniTask OnEdit(UserMysekaiHousingEditLayoutResponse response, FixtureController[] updateFixtures, MysekaiSiteType editedSiteType, CancellationToken ct)
    {
        // Async MoveNext: 2080 bytes, 125 blocks, 49 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Sekai.Mysekai.MysekaiAfterEditNPCUtility.CanUpdateObjectiveInTutorial x1
        // Async call: Sekai.Mysekai.MysekaiAfterEditNPCUtility.ExecuteAfterEditNPCAction x1
        // Async call: Sekai.Mysekai.MysekaiTalkDataStore.UpdateForTutorialTalkList x1
        // Async call: Sekai.Mysekai.MysekaiTalkDataStore.UpdateTalkList x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ForceUpdateObjective x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 2200 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
