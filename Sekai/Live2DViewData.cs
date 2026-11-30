// Sekai.Live2DViewData
namespace Sekai;

class Live2DViewData
{
    public Live2DViewData()
    {
        TailCall(System.Object..ctor);
    }

    public Live2DViewData(MasterBondLive2d item)
    {
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B2:
        UnresolvedCall();
    }

    public Live2DViewData(MasterBondRankUpLive2d item)
    {
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B2:
        UnresolvedCall();
    }

    public Live2DViewData(MasterLoginBonusLive2D item)
    {
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public Live2DViewData(MasterLoginBonusLive2DModel item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B9;
        if (x8 == 0) goto B9;
        UnresolvedCall();
        if (x8 == 0) goto B9;
        UnresolvedCall();
        if (x8 == 0) goto B9;
        UnresolvedCall();
        if (x8 == 0) goto B9;
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B9;
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    public Live2DViewData(MasterSystemLive2D item)
    {
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public Live2DViewData(MasterSystemLive2DModel item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B9;
        if (x8 == 0) goto B9;
        UnresolvedCall();
        if (x8 == 0) goto B9;
        UnresolvedCall();
        if (x8 == 0) goto B9;
        UnresolvedCall();
        if (x8 == 0) goto B9;
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B9;
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    public UnitType get_UnitType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
