// Sekai.Mysekai.MysekaiGateSkinModel
namespace Sekai.Mysekai;

class MysekaiGateSkinModel
{
    public MysekaiGateSkinModel(MasterMysekaiGate masterMysekaiGate)
    {
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B2:
        UnresolvedCall();
    }

    public MysekaiGateSkinModel(int mysekaiGateSkinId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        MasterDataManager.GetMysekaiGateSkin(/* … */);
        if (x0 == 0) goto B30;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B8;
        if (w8 != 0) goto B31;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        MasterDataManager.GetMysekaiGateCommonSkin(/* … */);
        goto B10;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        MasterDataManager.GetMysekaiGateUnitSkin(/* … */);

    B10:
        if (x0 == 0) goto B30;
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
        UnresolvedCall();
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        goto B23;

    B22:

    B23:
        CallIndirect(x8);
        if (x9 == 0) goto B27;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B25;

    B27:
        UnresolvedCall();
        goto B29;

    B28:

    B29:
        CallIndirect(x8);
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiGateSkinModel.SetupUserData);

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetupUserData()
    {
        // Generated implementations: 2, 132 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMysekaiGateSkin(/* … */);
        if (x0 == 0) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterMysekaiGateMaterialGroups(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x21 != 0) goto B11;
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        goto B24;

    B16:
        if (w8 == 0) goto B19;
        if (x21 != 0) goto B23;
        goto B20;

    B19:
        UnresolvedCall();
        if (x21 != 0) goto B23;

    B20:
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B23:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);

    B24:

    B25:
        return;

    B26:
        UnresolvedCall();
    }

    public string get_AssetBundleName()
    {
        return Result();
    }

    public string get_GateSkinName()
    {
        return Result();
    }

    public bool get_IsAbleToRelease()
    {
        return Result();
    }

    public bool get_IsReleased()
    {
        return Result();
    }

    public MysekaiGateMaterialGroupModel[] get_MaterialGroupModels()
    {
        return Result();
    }

    public int get_MysekaiGateSkinId()
    {
        return Result();
    }

    public UnitType get_UnitType()
    {
        return Result();
    }

    private void set_IsAbleToRelease(bool value)
    {
        return;
    }

    private void set_IsReleased(bool value)
    {
        return;
    }

    private void set_MaterialGroupModels(MysekaiGateMaterialGroupModel[] value)
    {
        TailCall(Unresolved);
    }

}
