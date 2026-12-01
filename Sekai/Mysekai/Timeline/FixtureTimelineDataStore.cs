// Sekai.Mysekai.Timeline.FixtureTimelineDataStore
namespace Sekai.Mysekai.Timeline;

class FixtureTimelineDataStore
{
    public FixtureTimelineDataStore()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiSingletonMonoBehaviour<object>..ctor);
    }

    public void Add(NPCAvatarPresenter character, ICollection<NPCAvatarPresenter> presenters, NPCFixtureTimelineController controller)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B6;
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    public void Clear()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        TailCall(System.Array.Clear);

    B6:

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void ClearNpcFixtureTimelineAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B39;
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x0 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;
        goto B35;

    B34:
        // cmp x21, w8, sxtw
        if (ArmCondition.GE) goto B15;

    B35:
        if (x9 == 0) goto B34;
        if (x0 == 0) goto B34;
        Mysekai.Timeline.NPCFixtureTimelineController.Dispose(/* … */);
        goto B34;

    B15:
        if (x19 == 0) goto B10;
        UnresolvedCall();
        if (w0 == 0) goto B38;
        // cmp w2, #1
        if (ArmCondition.LT) goto B39;
        TailCall(System.Array.Clear);

    B38:

    B39:
        return;

    B10:
        UnresolvedCall();
    }

    public void Remove(NPCFixtureTimelineController controller)
    {
        // Generated implementations: 1, 156 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B6;
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public bool TryGetNPCFixtureTimelineData(int characterUnitId, out FixtureTimelineData data)
    {
        // Generated implementations: 2, 244 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B5;
        goto B6;

    B5:

    B6:
        UnresolvedCall();
        // cmp x20, #0
        return Result();

    B7:
        UnresolvedCall();
    }

    public IReadOnlyList<FixtureTimelineData> get_NpcFixtureTimelineDataList()
    {
        return Result();
    }

}
