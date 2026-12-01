// Sekai.Mysekai.MysekaiRoomKickoutService
namespace Sekai.Mysekai;

class MysekaiRoomKickoutService
{
    public MysekaiRoomKickoutService()
    {
        TailCall(System.Object..ctor);
    }

    public void ExecuteKickout(string otherUserId)
    {
        // Generated implementations: 2, 80 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B9;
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

    B9:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiRoomKickoutService.<>c__DisplayClass1_0>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Enum.ToString(/* … */);
        if (x19 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        ScreenManager.ShowMultiButtonDialog<object>(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    private void ExecutePostUserMysekaiRoomKickoutApi(bool withBlock, string otherUserId)
    {
        // Generated implementations: 1, 300 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiRoomKickoutService.<>c__DisplayClass2_0>(/* … */);
        if (x19 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<ApiData.UserMysekaiRoomKickoutRequest>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B24;
        if (x9 == 0) goto B27;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B7;

    B27:
        UnresolvedCall();
        CallIndirect(x9);
        if (x20 != 0) goto B12;
        goto B24;

    B28:
        CallIndirect(x9);
        if (x20 == 0) goto B24;

    B12:
        UnresolvedCall();
        CP.TextUtility.StringToLong(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B24;
        if (x9 == 0) goto B30;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B30:
        UnresolvedCall();
        goto B31;

    B19:

    B31:
        CallIndirect(x9);
        CP.TextUtility.StringToLong(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        if (x8 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<Api.PostUserMysekaiRoomKickoutApi>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B24;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B24:
        UnresolvedCall();
    }

}
