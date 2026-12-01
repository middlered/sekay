// Sekai.VirtualLiveShopCell.CoordinateViewData
namespace Sekai;

class VirtualLiveShopCell.CoordinateViewData
{
    public CoordinateViewData(UserVirtualShopItem user, MasterVirtualShopItem master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B30:
        CallConstructor<VirtualLiveShopCell.ViewData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterAvatarCoordinate(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B27;
        if (w8 == 0) goto B26;
        UnresolvedCall();
        System.Int32.ToString(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B26;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B26;
        UnresolvedCall();
        if (x19 == 0) goto B27;
        System.Int32.ToString(/* … */);
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B26;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B26;
        UnresolvedCall();
        System.Int32.ToString(/* … */);
        // cmp w8, #5
        if (ArmCondition.LS) goto B26;
        UnresolvedCall();
        // cmp w8, #6
        if (ArmCondition.LS) goto B26;
        UnresolvedCall();
        System.String.Concat(/* … */);
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B16:
        if (w8 == 0) goto B24;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
    }

    public override string GetName()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public override string GetResourceType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public int get_CoordinateId()
    {
        return Result();
    }

    public MasterAvatarCoordinate get_MasterAvatarCoordinate()
    {
        return Result();
    }

    public void set_CoordinateId(int value)
    {
        return;
    }

    public void set_MasterAvatarCoordinate(MasterAvatarCoordinate value)
    {
        TailCall(Unresolved);
    }

}
