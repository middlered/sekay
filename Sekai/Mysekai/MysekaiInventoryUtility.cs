// Sekai.Mysekai.MysekaiInventoryUtility
namespace Sekai.Mysekai;

class MysekaiInventoryUtility
{
    public static MysekaiInventoryUtility.ViewData GetViewData(object selectedObj)
    {
        // Generated implementations: 2, 96 bytes total.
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
        if (x19 == 0) goto B7;
        // cmp w9, w11
        if (ArmCondition.LO) goto B5;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B9;

    B5:
        // cmp w9, w11
        if (ArmCondition.LO) goto B7;
        // cmp x8, x10
        if (ArmCondition.EQ) goto B13;

    B7:

    B8:
        return Result();

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        goto B28;

    B13:
        _ = UserResource.ResourceType;
        // cmp w0, #0x29
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        MasterDataManager.GetMasterMysekaiMaterial(/* … */);
        if (x20 == 0) goto B29;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B30;
        if (x9 == 0) goto B29;
        goto B27;

    B20:
        _ = UserResource.ResourceType;
        // cmp w0, #0x2b
        if (ArmCondition.NE) goto B8;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        MasterDataManager.GetMysekaiTool(/* … */);
        if (x20 == 0) goto B29;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B31;
        if (x9 == 0) goto B29;

    B27:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();

    B28:
        goto B8;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B32;

    B31:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B32:
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiInventoryUserDataNullException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void OnCloseCreateResponseDialog(SuiteUser suiteUser)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        TailJumpIndirect(x3);

    B4:
        return;
    }

    public static void OpenCreateResponseDialog<TRequest, TResponse>(APICore<TRequest, TResponse> apiCore, Action onCallback)
    {
        if (x8 != 0) goto B3;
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
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiInventoryUtility.<>c__DisplayClass7_0<object, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B62;
        UnresolvedCall();
        if (x21 == 0) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B10;
        // cmp w11, w10
        if (ArmCondition.LO) goto B10;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B19;

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B48;
        // cmp w11, w10
        if (ArmCondition.LO) goto B48;
        // cmp x9, x8
        if (ArmCondition.NE) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        if (x9 == 0) goto B16;
        // cmp w11, w10
        if (ArmCondition.LO) goto B16;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B47;

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B22;
        // cmp w12, w11
        if (ArmCondition.HS) goto B21;
        goto B22;

    B19:
        UnresolvedCall();
        if (x24 != 0) goto B23;
        goto B48;

    B21:
        // cmp x10, x9

    B22:
        // cmp x8, #0
        UnresolvedCall();
        if (x24 == 0) goto B48;

    B23:
        if (x8 == 0) goto B48;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B27;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B62;
        UserDataManager.UpdateAll(/* … */);
        goto B39;

    B27:
        if (x8 == 0) goto B62;
        if (x8 == 0) goto B62;
        System.Int32.ToString(/* … */);
        if (x8 == 0) goto B62;
        if (x8 == 0) goto B62;
        System.String.Concat(/* … */);
        if (x8 == 0) goto B43;
        if ((w8 & (1UL << 0)) == 0) goto B44;

    B33:
        if (w8 == 0) goto B45;

    B34:
        if ((w8 & (1UL << 0)) != 0) goto B36;

    B35:
        UnresolvedCall();

    B36:
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        CP.LogUtility.LogError(/* … */);

    B39:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B62;
        UserDataManager.GetUnreadTopics(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        UIUtility.ShowRewardDialog(/* … */);
        goto B56;

    B43:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B33;

    B44:
        UnresolvedCall();
        if (w8 != 0) goto B34;

    B45:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B35;
        goto B36;

    B47:
        UnresolvedCall();
        if (x24 != 0) goto B23;

    B48:
        if (x8 == 0) goto B58;
        if ((w8 & (1UL << 0)) == 0) goto B59;

    B50:
        if (w8 == 0) goto B60;

    B51:
        if ((w8 & (1UL << 0)) != 0) goto B53;

    B52:
        UnresolvedCall();

    B53:
        if (w8 != 0) goto B55;
        UnresolvedCall();

    B55:
        CP.LogUtility.LogError(/* … */);

    B56:
        // cmp x9, x8
        if (ArmCondition.NE) goto B63;
        return;

    B58:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B50;

    B59:
        UnresolvedCall();
        if (w8 != 0) goto B51;

    B60:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B52;
        goto B53;

    B62:
        UnresolvedCall();

    B63:
        UnresolvedCall();
    }

    public static UniTask SendDisassembleApi(object selectedObj, ContentListType contentListType, Action onCallback)
    {
        // Async MoveNext: 1036 bytes, 61 blocks, 27 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiInventoryService..ctor x1
        // Async call: Sekai.Mysekai.MysekaiInventoryService.SendDisassembleApi x1
        // Generated implementations: 2, 1048 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static void SetSelectedNum(int num)
    {
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        return;
    }

    public static int get_SelectedNum()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    private static void set_SelectedNum(int value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return;
    }

    // Generated implementations without a unique parent method: 1.
}
