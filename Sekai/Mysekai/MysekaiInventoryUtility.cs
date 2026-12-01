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
        if (x19 == 0) goto B8;
        // cmp w9, w11
        if (ArmCondition.LO) goto B5;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B9;

    B5:
        // cmp w9, w11
        if (ArmCondition.LO) goto B8;
        // cmp x8, x10
        if (ArmCondition.EQ) goto B13;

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
        goto B36;

    B13:
        _ = UserResource.ResourceType;
        // cmp w0, #0x29
        if (ArmCondition.NE) goto B34;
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
        goto B35;

    B34:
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

    B35:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();

    B36:
        return Result();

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
        if (x22 == 0) goto B62;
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
        if (x9 == 0) goto B13;
        // cmp w11, w10
        if (ArmCondition.LO) goto B13;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B71;

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x9 == 0) goto B73;
        // cmp w11, w10
        if (ArmCondition.LO) goto B73;
        // cmp x9, x8
        if (ArmCondition.NE) goto B73;
        goto B72;

    B19:
        UnresolvedCall();
        if (x24 != 0) goto B23;
        goto B48;

    B71:

    B72:

    B73:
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

    B48:
        if (x8 == 0) goto B81;
        if ((w8 & (1UL << 0)) == 0) goto B82;

    B75:
        if (w8 == 0) goto B83;

    B76:
        if ((w8 & (1UL << 0)) != 0) goto B78;

    B77:
        UnresolvedCall();

    B78:
        if (w8 != 0) goto B80;
        UnresolvedCall();

    B80:
        CP.LogUtility.LogError(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B52;

    B57:
        return;

    B81:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B75;

    B82:
        UnresolvedCall();
        if (w8 != 0) goto B76;

    B83:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B77;
        goto B78;

    B27:
        if (x8 == 0) goto B62;
        if (x8 == 0) goto B62;
        System.Int32.ToString(/* … */);
        if (x8 == 0) goto B62;
        if (x8 == 0) goto B62;
        System.String.Concat(/* … */);
        if (x8 == 0) goto B58;
        if ((w8 & (1UL << 0)) == 0) goto B59;

    B33:
        if (w8 == 0) goto B60;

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
        if (w8 != 0) goto B85;
        UnresolvedCall();

    B85:
        UIUtility.ShowRewardDialog(/* … */);
        // cmp x9, x8
        if (ArmCondition.EQ) goto B57;

    B52:
        UnresolvedCall();

    B58:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B33;

    B59:
        UnresolvedCall();
        if (w8 != 0) goto B34;

    B60:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B35;
        goto B36;

    B62:
        UnresolvedCall();
    }

    public static UniTask SendDisassembleApi(object selectedObj, ContentListType contentListType, Action onCallback)
    {
        // Async MoveNext: 992 bytes, 58 blocks, 24 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiInventoryService..ctor x1
        // Async call: Sekai.Mysekai.MysekaiInventoryService.SendDisassembleApi x1
        // Generated implementations: 2, 1004 bytes total.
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

    public static void SetSelectedNum(int num)
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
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
