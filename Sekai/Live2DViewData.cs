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
        _ = MasterLoginBonusLive2DModel.CharacterId;
        _ = MasterLoginBonusLive2DModel.Id;
        _ = MasterLoginBonusLive2DModel.Weight;
        _ = MasterLoginBonusLive2DModel.AssetBundleName;
        UnresolvedCall();
        _ = MasterLoginBonusLive2DModel.ClosedAt;
        _ = MasterLoginBonusLive2DModel.Expression;
        UnresolvedCall();
        _ = MasterLoginBonusLive2DModel.Motion;
        UnresolvedCall();
        _ = MasterLoginBonusLive2DModel.PublishedAt;
        _ = MasterLoginBonusLive2DModel.Serif;
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        _ = MasterLoginBonusLive2DModel.VoiceCueName;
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
        _ = MasterSystemLive2DModel.CharacterId;
        _ = MasterSystemLive2DModel.Id;
        _ = MasterSystemLive2DModel.Weight;
        _ = MasterSystemLive2DModel.AssetBundleName;
        UnresolvedCall();
        _ = MasterSystemLive2DModel.ClosedAt;
        _ = MasterSystemLive2DModel.Expression;
        UnresolvedCall();
        _ = MasterSystemLive2DModel.Motion;
        UnresolvedCall();
        _ = MasterSystemLive2DModel.PublishedAt;
        _ = MasterSystemLive2DModel.Serif;
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        _ = MasterSystemLive2DModel.VoiceCueName;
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
