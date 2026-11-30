// Sekai.Mysekai.MysekaiMaterialModel
namespace Sekai.Mysekai;

class MysekaiMaterialModel
{
    public MysekaiMaterialModel(int resoruceId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        MasterDataManager.GetMasterMysekaiMaterial(/* … */);
        UnresolvedCall();
        MysekaiUserDataUtility.GetMaterialCount(/* … */);
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    private MasterMysekaiMaterial get_MasterMysekaiMaterial()
    {
        return Result();
    }

    public UserResource get_UserResource()
    {
        return Result();
    }

}
