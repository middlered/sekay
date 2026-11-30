// Sekai.DeckCostumeCell.CellData
namespace Sekai;

class DeckCostumeCell.CellData
{
    public CellData()
    {
        TailCall(System.Object..ctor);
    }

    public bool ExistsCharacter()
    {
        // cmp x8, #0
        return Result();
    }

    public bool ExistsMvOnlyDeckCostumeLocalData()
    {
        if (x8 == 0) goto B3;
        if (w9 == 0) goto B3;
        // cmp w8, #0
        return Result();

    B3:
        return Result();
    }

    public void InvokeOnClick(CostumePartType costumePartType)
    {
        if (x9 == 0) goto B2;
        CallIndirect(x10);

    B2:
        return;
    }

    public bool IsCostumeAndCharacterValid()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B28;
        if (w9 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        MasterDataManager.GetMasterCostume3D(/* … */);
        if (x0 == 0) goto B10;
        if (x8 == 0) goto B28;
        // cmp w8, w9
        if (ArmCondition.NE) goto B11;

    B10:
        return Result();

    B11:
        if (x8 == 0) goto B28;

    B12:
        if (w9 == 0) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        MasterDataManager.GetMasterCostume3D(/* … */);
        if (x0 == 0) goto B10;
        if (x8 == 0) goto B28;
        // cmp w8, w9
        if (ArmCondition.NE) goto B19;
        return Result();

    B19:
        if (x8 == 0) goto B28;

    B20:
        if (w8 == 0) goto B27;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        MasterDataManager.GetMasterCostume3D(/* … */);
        if (x0 == 0) goto B10;
        if (x8 == 0) goto B28;
        // cmp w8, w9
        if (ArmCondition.NE) goto B27;
        return Result();

    B27:
        return Result();

    B28:
        UnresolvedCall();
    }

    public bool IsCostumeLock()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B22;
        if (w9 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        UserDataManager.GetCostume3DStatus(/* … */);
        if (x0 == 0) goto B22;
        _ = UserCostume3DStatus.Status;
        if (w0 == 0) goto B21;
        if (x8 == 0) goto B22;

    B9:
        if (w9 == 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        UserDataManager.GetCostume3DStatus(/* … */);
        if (x0 == 0) goto B22;
        _ = UserCostume3DStatus.Status;
        if (w0 == 0) goto B21;
        if (x8 == 0) goto B22;

    B15:
        if (w8 == 0) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        UserDataManager.GetCostume3DStatus(/* … */);
        if (x0 == 0) goto B22;
        _ = UserCostume3DStatus.Status;
        if (w0 == 0) goto B21;

    B20:
        return Result();

    B21:
        return Result();

    B22:
        UnresolvedCall();
    }

}
