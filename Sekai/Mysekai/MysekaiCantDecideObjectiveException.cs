// Sekai.Mysekai.MysekaiCantDecideObjectiveException
namespace Sekai.Mysekai;

class MysekaiCantDecideObjectiveException
{
    public MysekaiCantDecideObjectiveException(int characterUnitId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<System.Exception>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (x0 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B9;
        _ = MasterGameCharacter.FullName;
        System.String.Concat(/* … */);
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    public override string get_Message()
    {
        return Result();
    }

}
