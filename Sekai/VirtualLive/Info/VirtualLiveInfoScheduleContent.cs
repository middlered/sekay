// Sekai.VirtualLive.Info.VirtualLiveInfoScheduleContent
namespace Sekai.VirtualLive.Info;

class VirtualLiveInfoScheduleContent
{
    public VirtualLiveInfoScheduleContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public override void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B40;
        UnityEngine.Transform.GetEnumerator(/* … */);
        goto B5;

    B4:
        UnityEngine.Object.Destroy(/* … */);

    B5:
        if (x20 == 0) goto B36;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B12;

    B11:

    B12:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if (x20 == 0) goto B37;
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
        if (x0 == 0) goto B38;
        // cmp w10, w9
        if (ArmCondition.LO) goto B35;
        // cmp x8, x1
        if (ArmCondition.NE) goto B35;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B4;
        UnresolvedCall();
        goto B4;

    B25:
        UnresolvedCall();
        if (x0 == 0) goto B33;

    B51:
        if (x9 == 0) goto B52;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B52:
        UnresolvedCall();
        goto B53;

    B31:

    B53:
        CallIndirect(x9);

    B33:
        if (x20 != 0) goto B41;
        return;

    B35:
        UnresolvedCall();
        goto B39;

    B36:
        UnresolvedCall();
        goto B39;

    B37:
        UnresolvedCall();
        goto B39;

    B38:
        UnresolvedCall();

    B39:

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;

    B54:
        // cmp w1, #1
        if (ArmCondition.NE) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B51;
        goto B33;

    B56:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public override UniTask Setup(MasterVirtualLive master)
    {
        // Async MoveNext: 3432 bytes, 200 blocks, 77 conditional branches.
        // Async call: CP.GameObjectUtility.Instantiate<object> x4
        // Async call: ImprovedLinq.Any<__Il2CppFullySharedGenericType> x2
        // Async call: Sekai.MasterVirtualLive.get_HasAfterEvent x2
        // Async call: Sekai.VirtualLive.Info.Cell.VirtualLiveScheduleBaseCell.Setup x1
        // Async call: Sekai.VirtualLive.Info.Cell.VirtualLiveScheduleBaseCell.SetupForHasAfterLive x2
        // Async call: Sekai.VirtualLive.Info.Data.VirtualLiveInfoScheduleData.Create x1
        // Async call: Sekai.WordingManager.Get x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x3
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x3
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x3
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x6
        // Async call: System.Linq.Enumerable.GroupBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x2
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x2
        // Generated implementations: 9, 4072 bytes total.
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

}
