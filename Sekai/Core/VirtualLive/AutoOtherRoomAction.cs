// Sekai.Core.VirtualLive.AutoOtherRoomAction
namespace Sekai.Core.VirtualLive;

class AutoOtherRoomAction
{
    public AutoOtherRoomAction()
    {
        TailCall(System.Object..ctor);
    }

    private void PlayItem()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B6;
        if (w8 == 0) goto B7;
        // fcmp s8, s0
        if (ArmCondition.GE) goto B8;
        goto B16;

    B6:
        goto B17;

    B7:
        UnresolvedCall();
        // fcmp s8, s0
        if (ArmCondition.LT) goto B16;

    B8:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        if (x20 == 0) goto B18;
        UnityEngine.Random.Range(/* … */);
        // cmp w0, w8
        if (ArmCondition.HS) goto B19;
        if (x8 == 0) goto B18;
        CallConstructor<Multiplay.ActionParam>(/* … */);
        if (x20 == 0) goto B18;
        Core.VirtualLive.FarAvatarGroup.PlayAction(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:

    B16:
        _ = UnityEngine.Time.deltaTime;

    B17:
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
    }

    private void PlayStamp()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B6;
        if (w8 == 0) goto B7;
        // fcmp s8, s0
        if (ArmCondition.GE) goto B8;
        goto B16;

    B6:
        goto B17;

    B7:
        UnresolvedCall();
        // fcmp s8, s0
        if (ArmCondition.LT) goto B16;

    B8:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        if (x20 == 0) goto B18;
        UnityEngine.Random.Range(/* … */);
        // cmp w0, w8
        if (ArmCondition.HS) goto B19;
        if (x8 == 0) goto B18;
        CallConstructor<Multiplay.ActionParam>(/* … */);
        if (x20 == 0) goto B18;
        Core.VirtualLive.FarAvatarGroup.PlayAction(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:

    B16:
        _ = UnityEngine.Time.deltaTime;

    B17:
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
    }

    public void SetPlay(bool stamp, bool item)
    {
        return;
    }

    public void Setup(FarAvatarGroup farAvatarGroup, VirtualLiveController controller)
    {
        // Generated implementations: 2, 148 bytes total.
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

    B2:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        UserDataManager.GetStamps(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x22 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B13;
        goto B14;

    B13:

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x21 != 0) goto B20;
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B20:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B21:
        UnresolvedCall();
    }

    public void Update()
    {
        Core.VirtualLive.AutoOtherRoomAction.PlayStamp(/* … */);
        TailCall(Sekai.Core.VirtualLive.AutoOtherRoomAction.PlayItem);
    }

}
