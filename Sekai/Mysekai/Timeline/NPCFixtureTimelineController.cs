// Sekai.Mysekai.Timeline.NPCFixtureTimelineController
namespace Sekai.Mysekai.Timeline;

class NPCFixtureTimelineController
{
    public NPCFixtureTimelineController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    private void BindNPCList(NPCAvatarPresenter[] characters, bool isCommonTimeline)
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
        if ((w21 & (1UL << 0)) == 0) goto B7;
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B20;
        if (x0 == 0) goto B20;
        Mysekai.Timeline.NPCFixtureTimelineView.BindCharacterAnimator(/* … */);
        if (x0 == 0) goto B20;
        Mysekai.Timeline.NPCFixtureTimelineView.BindCharacter(/* … */);
        goto B19;

    B7:
        if (x20 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;

    B10:
        if (x23 == 0) goto B20;
        if (x0 == 0) goto B20;
        Mysekai.Timeline.NPCFixtureTimelineView.BindAnimatorByUnitID(/* … */);
        if (x0 == 0) goto B20;
        Mysekai.Timeline.NPCFixtureTimelineView.BindCharacterByCharacterUnitId<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B20;
        Mysekai.Timeline.NPCFixtureTimelineView.BindCharacterByCharacterUnitId<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B20;
        Mysekai.Timeline.NPCFixtureTimelineView.BindCharacterByCharacterUnitId<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B20;
        Mysekai.Timeline.NPCFixtureTimelineView.BindCharacterByCharacterUnitId<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B20;
        Mysekai.Timeline.NPCFixtureTimelineView.BindCharacterByCharacterUnitId<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B20;
        Mysekai.Timeline.NPCFixtureTimelineView.BindCharacterByCharacterUnitId<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B10;

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    private Vector3 CalcCenterPos(List<NPCAvatarPresenter> npcs)
    {
        if ((w8 & (1UL << 0)) == 0) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B2:
        if (x19 == 0) goto B17;

    B3:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B30:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B18;
        _ = Mysekai.NPCAvatarPresenter.HipTransform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.position;
        goto B4;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        return Result();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B16:
        UnresolvedCall();
        if (x19 != 0) goto B3;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        goto B20;

    B19:
        UnresolvedCall();

    B20:
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool CanPlayFixtureTimeline(ICollection<NPCAvatarPresenter> npcAvatarPresenters, FixtureController fixtureController)
    {
        if ((w8 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B57:
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 == 0) goto B39;
        if (x20 == 0) goto B45;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B11;

    B39:
        return Result();

    B10:

    B11:
        CallIndirect(x8);

    B12:
        if (x20 == 0) goto B40;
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
        if ((w0 & (1UL << 0)) == 0) goto B58;
        if (x21 == 0) goto B42;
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
        if (x0 == 0) goto B43;
        if (x19 == 0) goto B41;
        Mysekai.FixtureController.IsBookCharacter(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B58:
        if (x20 == 0) goto B38;

    B31:
        if (x9 == 0) goto B59;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B60;
        if (ArmCondition.NE) goto B33;

    B59:
        UnresolvedCall();
        goto B61;

    B60:

    B61:
        CallIndirect(x8);

    B38:
        if (x19 != 0) goto B46;
        return Result();

    B40:
        UnresolvedCall();
        goto B44;

    B41:
        UnresolvedCall();
        goto B44;

    B42:
        UnresolvedCall();
        goto B44;

    B43:
        UnresolvedCall();

    B44:

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;

    B52:
        // cmp w1, #1
        if (ArmCondition.NE) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B31;
        goto B38;

    B56:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ChangeLoopFlag(bool state)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.Timeline.NPCFixtureTimelineView.ChangeLoopFlag);

    B5:
        UnresolvedCall();
    }

    private void ChangeStateNPCs(ICollection<NPCAvatarPresenter> actionCharacters, NPCActionStateType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B51:
        if (x20 == 0) goto B36;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);

    B10:
        if (x20 == 0) goto B37;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        if (x20 == 0) goto B38;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if (x0 == 0) goto B39;
        Mysekai.NPCAvatarPresenter.ChangeState(/* … */);
        goto B10;

    B27:
        if (x20 == 0) goto B35;

    B28:
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x8);

    B35:
        if (x19 != 0) goto B41;

    B36:
        return;

    B37:
        UnresolvedCall();
        goto B40;

    B38:
        UnresolvedCall();
        goto B40;

    B39:
        UnresolvedCall();

    B40:

    B41:
        UnresolvedCall();
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;

    B52:
        // cmp w1, #1
        if (ArmCondition.NE) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B28;
        goto B35;

    B54:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void DetectTeleportWarningLog(FixtureController targetFixture, NPCAvatarPresenter character, FixtureAttachPoint targetPoint)
    {
        if (x1 == 0) goto B10;
        _ = Mysekai.NPCAvatarPresenter.HipTransform;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Transform.position;
        if (x19 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (w8 == 0) goto B9;
        return;

    B9:
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        Mysekai.Timeline.NPCFixtureTimelineController.DisposeTweet(/* … */);
        Mysekai.Timeline.NPCFixtureTimelineController.SetCharacterEnableTalk(/* … */);
        Mysekai.Timeline.NPCFixtureTimelineController.SetParentBefore(/* … */);
        Mysekai.Timeline.NPCFixtureTimelineController.SetEnableNavMeshAgent(/* … */);
        Mysekai.Timeline.NPCFixtureTimelineController.DisposeSound(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x8 == 0) goto B25;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        AssetBundleUtility.UnloadAssetBundle(/* … */);
        UnresolvedCall();

    B25:
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        UnresolvedCall();
        if (x20 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Mysekai.FixtureController.remove_FixtureTimelineDispose(/* … */);

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        Mysekai.Timeline.FixtureTimelineDataStore.Remove(/* … */);
        Mysekai.Timeline.NPCFixtureTimelineController.SetIsInFixtureTimeline(/* … */);
        Mysekai.Timeline.NPCFixtureTimelineController.ChangeStateNPCs(/* … */);
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B9:
        if (x20 == 0) goto B17;
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(Unresolved);

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    private void DisposeSound()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        SoundManager.UnloadSoundBundleRefCount(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        if (x19 == 0) goto B20;
        UnresolvedCall();
        if (w0 == 0) goto B17;
        // cmp w2, #1
        if (ArmCondition.LT) goto B18;
        System.Array.Clear(/* … */);
        goto B18;

    B17:

    B18:
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        goto B24;
        goto B24;
        goto B24;
        goto B24;

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void DisposeTweet()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B16;
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B27:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = Mysekai.NPCAvatarPresenter.CurrentSiteType;
        UnresolvedCall();
        CallConstructor<Mysekai.TweetHUDEvent>(/* … */);
        if (x19 == 0) goto B17;
        Mysekai.EventDispatcher.Publish(/* … */);
        goto B6;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        goto B23;
        goto B23;
        goto B23;
        goto B23;
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B16;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ForceUpdateObjectiveCharacters(List<NPCAvatarPresenter> npcAvatarPresenters)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B20:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        Mysekai.NPCAvatarPresenter.ForceUpdateObjective(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
        goto B16;
        goto B16;

    B16:
        // cmp w1, #1
        if (ArmCondition.NE) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool IsUsingActionSlot(FixtureController fixtureController, List<NPCAvatarPresenter> actionCharacters, List<FixtureNpcActionLocateData> fixtureNpcActionLocateDataList)
    {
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
        if (x0 == 0) goto B37;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B62:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B31;
        UnresolvedCall();
        if (x20 == 0) goto B32;
        _ = Mysekai.FixtureController.ActionPoints;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B4;
        if (x9 == 0) goto B33;
        if (w8 == 0) goto B4;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B4;
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 == 0) goto B37;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B63:
        if ((w9 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        Mysekai.FixtureController.IsUsingActionSlotFromLocateIndex(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;

    B27:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B30;

    B28:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B29:

    B30:
        return Result();

    B31:
        UnresolvedCall();
        goto B36;

    B32:
        UnresolvedCall();
        goto B36;

    B33:
        UnresolvedCall();
        goto B36;

    B34:
        UnresolvedCall();
        goto B36;

    B35:
        UnresolvedCall();

    B36:

    B37:
        UnresolvedCall();
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B64;

    B45:
        // cmp w1, #1
        if (ArmCondition.NE) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        goto B58;

    B48:
        UnresolvedCall();
        goto B61;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;

    B64:
        // cmp w1, #1
        if (ArmCondition.NE) goto B59;
        UnresolvedCall();
        UnresolvedCall();

    B58:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B29;
        UnresolvedCall();

    B59:
        UnresolvedCall();

    B61:
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool IsUsingActionSlot(FixtureController fixtureController, int locateIndex)
    {
        if (x1 == 0) goto B2;
        TailCall(Sekai.Mysekai.FixtureController.IsUsingActionSlotFromLocateIndex);

    B2:
        UnresolvedCall();
    }

    private void LoadSound()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B22:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        SoundManager.LoadSoundBundleRefCount(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
        goto B18;
        goto B18;
        goto B18;
        goto B18;

    B18:
        // cmp w1, #1
        if (ArmCondition.NE) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public UniTask MoveAndPlayTimelineAsync(float timeoutTime, bool startedFixtureTimelineOccured, CancellationToken ct)
    {
        // Async MoveNext: 3028 bytes, 185 blocks, 67 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: ImprovedLinq.First<__Il2CppFullySharedGenericType> x3
        // Async call: Sekai.Mysekai.FixtureController.IsOtherCharacterUsing x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x1
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController.ChangeStateNPCs x1
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController.Dispose x3
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController.ForceUpdateObjectiveCharacters x3
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController.IsUsingActionSlot x1
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController.ReleaseActionSlot x3
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController.SendFixtureTimelineCancel x2
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController.SetActionCharacterIKEnable x1
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController.SetActionCharactersNormalIdleMotion x1
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController.SetActionSlot x1
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController.SetEnableNavMeshAgent x2
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController.SetEndLocPosition x1
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController.SetParentBefore x1
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController.SetStartLocPosition x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 3, 3064 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask MoveToBeforePositionAsync(CancellationToken ct)
    {
        // Async MoveNext: 3904 bytes, 230 blocks, 77 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiCharacterTalkMotion x1
        // Async call: Sekai.Mysekai.FixtureController.get_ActionPoints x1
        // Async call: Sekai.Mysekai.NPCAvatarMoveExecutor.NoUseNavmeshMoveAsync x2
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.GetViewTransform x4
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Object..ctor x1
        // Async call: System.Predicate<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.String.Format x1
        // Async call: UnityEngine.AI.NavMesh.SamplePosition x1
        // Async call: UnityEngine.AI.NavMeshHit.get_position x4
        // Async call: UnityEngine.GameObject.get_transform x4
        // Async call: UnityEngine.Quaternion.Internal_FromEulerRad x1
        // Async call: UnityEngine.Quaternion.Internal_MakePositive x1
        // Async call: UnityEngine.Quaternion.Internal_ToEulerRad x1
        // Async call: UnityEngine.Quaternion.LookRotation x1
        // Async call: UnityEngine.Transform.get_forward x1
        // Async call: UnityEngine.Transform.get_position x5
        // Async call: UnityEngine.Transform.get_rotation x2
        // Generated implementations: 3, 3952 bytes total.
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

    private void OnEndLoopBehaviour()
    {
        TailCall(Sekai.Mysekai.Timeline.NPCFixtureTimelineController.DisposeTweet);
    }

    private void OnErrorSetUp(ICollection<NPCAvatarPresenter> characters)
    {
        TailCall(Sekai.Mysekai.Timeline.NPCFixtureTimelineController.Dispose);
    }

    private void OnPlayLoopBehaviour()
    {
        // Generated implementations: 1, 44 bytes total.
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

    B2:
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
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        if (x20 == 0) goto B22;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B21;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B22;
        if (x8 == 0) goto B22;
        if (x21 == 0) goto B22;
        MasterDataManager.GetMasterMysekaiCharacterTalkPreActionByTalkId(/* … */);
        if (x0 == 0) goto B21;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterMysekaiCharacterTalkTweet(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x22 == 0) goto B22;
        _ = UnityEngine.GameObject.transform;
        Mysekai.Timeline.NPCFixtureTimelineController.CalcCenterPos(/* … */);
        if (x23 == 0) goto B22;
        UnityEngine.Transform.set_position(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B22;
        _ = UnityEngine.GameObject.transform;
        _ = Mysekai.NPCAvatarPresenter.CurrentSiteType;
        UnresolvedCall();
        CallConstructor<Mysekai.TweetHUDEvent>(/* … */);
        if (x19 == 0) goto B22;
        Mysekai.EventDispatcher.Publish(/* … */);

    B21:
        return;

    B22:
        UnresolvedCall();
    }

    private UniTask PlayTimelineAsync(float timeoutTime, CancellationToken ct, bool startedFixtureTimelineOccured = false)
    {
        // Async MoveNext: 1252 bytes, 78 blocks, 33 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineView.PlayAsyncForNPC x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1264 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ReleaseActionSlot()
    {
        // Generated implementations: 1, 36 bytes total.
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

    B2:
        if (x0 == 0) goto B35;
        _ = Mysekai.FixtureController.ViewObject;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;
        Mysekai.Timeline.NPCFixtureTimelineController.SetActionSlot(/* … */);
        if (x0 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B55:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B27;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B6;
        if (x0 == 0) goto B29;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B28;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B31;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B30;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B33;
        Mysekai.FixtureController.SetActionPointUsingState(/* … */);
        goto B6;

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B25:
        return;

    B26:
        UnresolvedCall();
        goto B34;

    B27:
        UnresolvedCall();
        goto B34;

    B28:
        UnresolvedCall();
        goto B34;

    B29:
        UnresolvedCall();
        goto B34;

    B30:
        UnresolvedCall();
        goto B34;

    B31:
        UnresolvedCall();
        goto B34;

    B32:
        UnresolvedCall();
        goto B34;

    B33:
        UnresolvedCall();

    B34:

    B35:
        UnresolvedCall();
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;

    B56:
        // cmp w1, #1
        if (ArmCondition.NE) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B25;
        UnresolvedCall();

    B59:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void RotateTarget(Vector3 position, List<NPCAvatarPresenter> actionCharacter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B22:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        Mysekai.NPCAvatarPresenter.LookAt(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        goto B23;
        goto B23;
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTask RotateTargetAsync(Vector3 position, List<NPCAvatarPresenter> actionCharacters)
    {
        // Async MoveNext: 1536 bytes, 85 blocks, 36 conditional branches.
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.DoLookAtAsync x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Generated implementations: 2, 1548 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SendFixtureTimelineCancel(int characterUnitId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B11;
        if (x9 == 0) goto B13;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B6;

    B13:
        UnresolvedCall();
        TailJumpIndirect(x3);

    B14:
        TailJumpIndirect(x3);

    B11:
        UnresolvedCall();
    }

    private void SetActionCharacterIKEnable(bool enable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B22:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        Mysekai.NPCAvatarPresenter.SetIKEnabled(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        goto B23;
        goto B23;
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetActionCharactersNormalIdleMotion()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        Mysekai.NPCAvatarPresenter.ChangeAnimation(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        goto B19;
        goto B19;
        goto B19;
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetActionSlot(FixtureController fixtureController, List<NPCAvatarPresenter> actionCharacters, List<FixtureNpcActionLocateData> fixtureNpcActionLocateDataList, bool flag)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B32:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x21 == 0) goto B16;
        Mysekai.FixtureController.SetActionSlotFromLocateIndex(/* … */);
        goto B4;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();
        goto B19;

    B17:
        UnresolvedCall();
        goto B19;

    B18:
        UnresolvedCall();

    B19:

    B20:
        UnresolvedCall();
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;

    B33:
        // cmp w1, #1
        if (ArmCondition.NE) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B15;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetActionSlot(FixtureController fixtureController, int locateIndex, bool flag)
    {
        if (x1 == 0) goto B2;
        TailCall(Sekai.Mysekai.FixtureController.SetActionSlotFromLocateIndex);

    B2:
        UnresolvedCall();
    }

    public UniTask SetAndPlayTimelineAsync(float timeoutTime, CancellationToken ct)
    {
        // Async MoveNext: 2056 bytes, 137 blocks, 48 conditional branches.
        // Async call: Sekai.Mysekai.FixtureController.get_ViewObject x1
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController.ChangeStateNPCs x1
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController.RotateTarget x1
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController.SetActionSlot x1
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController.SetEnableNavMeshAgent x2
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController.SetEndLocPosition x1
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController.SetParentBefore x1
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController.SetStartLocPosition x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach x1
        // Async call: UnityEngine.GameObject.get_transform x1
        // Async call: UnityEngine.Transform.get_position x1
        // Generated implementations: 3, 2096 bytes total.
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

    public UniTask SetAndPlayTimelineWithoutNPCAsync(float timeoutTime, CancellationToken ct)
    {
        // Async MoveNext: 1420 bytes, 80 blocks, 33 conditional branches.
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController.Dispose x1
        // Generated implementations: 2, 1432 bytes total.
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

    private void SetCharacterEnableTalk(ICollection<NPCAvatarPresenter> actionCharacters, bool enable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B51:
        if (x20 == 0) goto B36;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);

    B10:
        if (x20 == 0) goto B37;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        if (x20 == 0) goto B38;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if (x0 == 0) goto B39;
        Mysekai.NPCAvatarPresenter.SetTalkEnabled(/* … */);
        goto B10;

    B27:
        if (x20 == 0) goto B35;

    B28:
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x8);

    B35:
        if (x19 != 0) goto B41;

    B36:
        return;

    B37:
        UnresolvedCall();
        goto B40;

    B38:
        UnresolvedCall();
        goto B40;

    B39:
        UnresolvedCall();

    B40:

    B41:
        UnresolvedCall();
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;

    B52:
        // cmp w1, #1
        if (ArmCondition.NE) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B28;
        goto B35;

    B54:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetEnableNavMeshAgent(bool state, ICollection<NPCAvatarPresenter> actionCharacters)
    {
        if ((w8 & (1UL << 0)) != 0) goto B61;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B61:
        if (x20 == 0) goto B41;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B42;
        goto B12;

    B11:
        if (x20 == 0) goto B42;

    B12:
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        if (x20 == 0) goto B44;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if (x0 == 0) goto B43;
        _ = Mysekai.NPCAvatarPresenter.NavMeshAgent;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x20 == 0) goto B45;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B11;

    B32:
        if (x20 == 0) goto B40;

    B33:
        if (x9 == 0) goto B37;

    B35:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B35;

    B37:
        UnresolvedCall();
        goto B39;

    B38:

    B39:
        CallIndirect(x8);

    B40:
        if (x19 != 0) goto B47;

    B41:
        return;

    B42:
        UnresolvedCall();
        goto B46;

    B43:
        UnresolvedCall();
        goto B46;

    B44:
        UnresolvedCall();
        goto B46;

    B45:
        UnresolvedCall();

    B46:

    B47:
        UnresolvedCall();
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;

    B62:
        // cmp w1, #1
        if (ArmCondition.NE) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B33;
        goto B40;

    B64:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetEndLocPosition(FixtureController targetFixture, List<NPCAvatarPresenter> actionCharacters, List<FixtureNpcActionLocateData> fixtureNpcActionLocateDataList)
    {
        // Generated implementations: 1, 36 bytes total.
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

    B2:
        if (x21 == 0) goto B44;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B74;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B74:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x20 == 0) goto B32;
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B33;
        if (x9 == 0) goto B76;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B76:
        UnresolvedCall();
        goto B77;

    B19:

    B77:
        CallIndirect(x9);
        if (x0 == 0) goto B31;
        if (x0 == 0) goto B41;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B39;
        _ = UnityEngine.Transform.position;
        if (x23 == 0) goto B38;
        Mysekai.NPCAvatarPresenter.ForceSetPosition(/* … */);
        Mysekai.Timeline.NPCFixtureTimelineController.DetectTeleportWarningLog(/* … */);
        if (x0 == 0) goto B40;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B42;
        _ = UnityEngine.Transform.rotation;
        if (x22 == 0) goto B37;
        Mysekai.NPCAvatarPresenter.SetLocalRotation(/* … */);
        if (x0 == 0) goto B36;
        Mysekai.NPCAvatarPresenter.ResetMagicaBoneCloth(/* … */);
        goto B4;

    B29:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B30:
        return;

    B31:
        UnresolvedCall();
        goto B43;

    B32:
        UnresolvedCall();
        goto B43;

    B33:
        UnresolvedCall();
        goto B43;

    B34:
        UnresolvedCall();
        goto B43;

    B35:
        UnresolvedCall();
        goto B43;

    B36:
        UnresolvedCall();
        goto B43;

    B37:
        UnresolvedCall();
        goto B43;

    B38:
        UnresolvedCall();
        goto B43;

    B39:
        UnresolvedCall();
        goto B43;

    B40:
        UnresolvedCall();
        goto B43;

    B41:
        UnresolvedCall();
        goto B43;

    B42:
        UnresolvedCall();

    B43:

    B44:
        UnresolvedCall();
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;

    B78:
        // cmp w1, #1
        if (ArmCondition.NE) goto B81;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B30;
        UnresolvedCall();

    B81:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetIsInFixtureTimeline(bool value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        Mysekai.NPCAvatarPresenter.set_IsInFixtureTimeline(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
        goto B17;
        goto B17;
        goto B17;

    B17:
        // cmp w1, #1
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetOnEnterLoopProcess()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.Mysekai.Timeline.NPCFixtureTimelineView.SetOnEnterLoopProcess);

    B4:
        UnresolvedCall();
    }

    private void SetParentBefore(ICollection<NPCAvatarPresenter> actionCharacters, Transform beforeParent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B78;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B78:
        if (x20 == 0) goto B53;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B54;
        goto B14;

    B11:
        if (w8 == 0) goto B43;

    B12:
        CP.LogUtility.LogError(/* … */);

    B13:
        if (x20 == 0) goto B54;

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
        if ((w0 & (1UL << 0)) == 0) goto B44;
        if (x20 == 0) goto B56;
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
        if (x0 == 0) goto B55;
        Mysekai.NPCAvatarPresenter.GetViewTransform(/* … */);
        Mysekai.NPCAvatarPresenter.SetParent(/* … */);
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B37;
        if ((w8 & (1UL << 0)) == 0) goto B38;
        goto B39;

    B35:
        if (x21 == 0) goto B57;
        _ = UnityEngine.Transform.position;
        Mysekai.NPCAvatarPresenter.ForceSetPosition(/* … */);
        goto B13;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B39;

    B38:
        UnresolvedCall();

    B39:
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        goto B11;

    B43:
        UnresolvedCall();
        goto B12;

    B44:
        if (x20 == 0) goto B52;

    B45:
        if (x9 == 0) goto B49;

    B47:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B47;

    B49:
        UnresolvedCall();
        goto B51;

    B50:

    B51:
        CallIndirect(x8);

    B52:
        if (x19 != 0) goto B59;

    B53:
        return;

    B54:
        UnresolvedCall();
        goto B58;

    B55:
        UnresolvedCall();
        goto B58;

    B56:
        UnresolvedCall();
        goto B58;

    B57:
        UnresolvedCall();

    B58:

    B59:
        UnresolvedCall();
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;

    B79:
        // cmp w1, #1
        if (ArmCondition.NE) goto B81;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B45;
        goto B52;

    B81:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetStartLocPosition(FixtureController fixtureController, List<NPCAvatarPresenter> actionCharacters, List<FixtureNpcActionLocateData> fixtureNpcActionLocateDataList)
    {
        // Generated implementations: 1, 136 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B44;
        UnresolvedCall();
        if (x8 == 0) goto B44;
        if (x19 == 0) goto B45;
        if (x21 == 0) goto B48;

    B7:
        // cmp w9, w8
        if (ArmCondition.GE) goto B49;
        if (x24 != 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B44;
        if (x9 == 0) goto B57;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B58;
        if (ArmCondition.NE) goto B13;

    B57:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B18;
        goto B44;

    B58:
        CallIndirect(x9);
        if (x0 == 0) goto B44;

    B18:
        if (x0 == 0) goto B44;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B44;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B44;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B44;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B44;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B44;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B44;
        _ = Mysekai.NPCAvatarPresenter.Position;
        if (x25 == 0) goto B44;
        UnityEngine.Transform.set_position(/* … */);
        if (x0 == 0) goto B44;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B44;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B44;
        _ = Mysekai.NPCAvatarPresenter.Position;
        if (x25 == 0) goto B44;
        UnityEngine.Transform.set_position(/* … */);
        if (x0 == 0) goto B44;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B44;
        Mysekai.NPCAvatarPresenter.GetViewTransform(/* … */);
        if (x0 == 0) goto B44;
        _ = UnityEngine.Transform.rotation;
        if (x0 == 0) goto B44;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B44;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();

    B62:
        if (x24 == 0) goto B44;
        Mysekai.NPCAvatarPresenter.SetParent(/* … */);
        if (x0 == 0) goto B44;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B44;
        Mysekai.NPCAvatarPresenter.GetViewTransform(/* … */);
        if (x0 == 0) goto B44;
        UnityEngine.Transform.set_rotation(/* … */);
        if (x0 == 0) goto B44;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B44;
        Mysekai.NPCAvatarPresenter.ResetMagicaBoneCloth(/* … */);
        if (x8 != 0) goto B7;

    B44:
        UnresolvedCall();

    B45:
        // cmp w8, #1
        if (ArmCondition.LT) goto B49;
        if (x8 != 0) goto B44;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B48:
        // cmp w8, #1
        if (ArmCondition.GE) goto B50;

    B49:
        return;

    B50:
        if (x21 != 0) goto B52;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B52:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        UnresolvedCall();
    }

    private void SetUpView(GameObject obj, FixtureController fixture, bool isCommonTimeline)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        _ = Mysekai.FixtureController.ViewObject;
        if (x0 == 0) goto B16;
        _ = UnityEngine.GameObject.transform;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x21 == 0) goto B16;
        if (x0 == 0) goto B16;
        Mysekai.Timeline.NPCFixtureTimelineView.BindFixture(/* … */);
        if (x0 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        Mysekai.Timeline.NPCFixtureTimelineController.BindNPCList(/* … */);
        if (x0 == 0) goto B14;

    B12:
        // cmp w8, #1
        if (ArmCondition.LE) goto B14;
        Mysekai.Timeline.NPCFixtureTimelineController.SetOnEnterLoopProcess(/* … */);

    B14:
        if (x0 == 0) goto B16;
        Mysekai.Timeline.NPCFixtureTimelineView.CollectSeBundle(/* … */);
        UnresolvedCall();
        Mysekai.Timeline.NPCFixtureTimelineController.LoadSound(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    public UniTask SetupAsync(string timelineAssetBundleName, string timelineFileName, FixtureController fixture, ICollection<NPCAvatarPresenter> characters, NPCAvatarPresenter mainCharacter, List<FixtureNpcActionLocateData> fixtureNpcActionLocateDataList, Action onEndCallback, CancellationToken ct)
    {
        // Async MoveNext: 3100 bytes, 175 blocks, 62 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.AssetBundleUtility.LoadOrDownloadAsync x1
        // Async call: Sekai.AssetBundleUtility.UnloadAssetBundle x1
        // Async call: Sekai.Mysekai.FixtureController.add_FixtureTimelineDispose x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetIKEnabled x1
        // Async call: Sekai.Mysekai.Timeline.FixtureTimelineDataStore.Add x1
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController.CanPlayFixtureTimeline x1
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController.Dispose x3
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController.SetCharacterEnableTalk x1
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController.SetIsInFixtureTimeline x2
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController.SetUpView x1
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController.UnloadExistingAssetBundle x1
        // Async call: System.Action..ctor x1
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x2
        // Async call: System.String.Concat x2
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 3112 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask SetupWithoutNPCAsync(string timelineAssetBundleName, string timelineFileName, FixtureController fixture, Action onEndCallback, CancellationToken ct)
    {
        // Async MoveNext: 1872 bytes, 92 blocks, 31 conditional branches.
        // Async call: Sekai.AssetBundleUtility.LoadOrDownloadAsync x1
        // Async call: Sekai.AssetBundleUtility.UnloadAssetBundle x1
        // Async call: Sekai.Mysekai.FixtureController.add_FixtureTimelineDispose x1
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController.SetUpView x1
        // Async call: Sekai.Mysekai.Timeline.NPCFixtureTimelineController.UnloadExistingAssetBundle x1
        // Async call: System.Action..ctor x1
        // Async call: System.String.Concat x2
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1884 bytes total.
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
        return Result();
    }

    public void StopTimeline()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.Timeline.NPCFixtureTimelineView.Stop);

    B8:
        UnresolvedCall();
    }

    private void UnloadExistingAssetBundle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleUtility.UnloadAssetBundle(/* … */);
        TailCall(Unresolved);

    B6:
        return;
    }

    public MysekaiUniqueID get_FixtureUID()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.FixtureController.get_UId);

    B5:
        UnresolvedCall();
    }

    public bool get_IsPlaying()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        _ = UnityEngine.Playables.PlayableDirector.state;
        // cmp w0, #1
        return Result();

    B3:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 3.
}
