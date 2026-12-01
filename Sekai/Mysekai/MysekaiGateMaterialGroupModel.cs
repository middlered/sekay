// Sekai.Mysekai.MysekaiGateMaterialGroupModel
namespace Sekai.Mysekai;

class MysekaiGateMaterialGroupModel
{
    public MysekaiGateMaterialGroupModel(int id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterMysekaiGateMaterialGroup(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiMaterialModel>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x9 == 0) goto B8;
        // cmp w8, w9
        return Result();

    B8:
        UnresolvedCall();
    }

    public bool get_IsMeetRequiredCount()
    {
        return Result();
    }

    private MasterMysekaiGateMaterialGroup get_MasterMysekaiGateMaterialGroup()
    {
        return Result();
    }

    private MysekaiMaterialModel get_MysekaiMaterialModel()
    {
        return Result();
    }

    public int get_ResourceQuantity()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public UserResource get_UserResource()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

}
