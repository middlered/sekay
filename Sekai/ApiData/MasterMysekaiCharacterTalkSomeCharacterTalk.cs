// Sekai.ApiData.MasterMysekaiCharacterTalkSomeCharacterTalk
namespace Sekai.ApiData;

class MasterMysekaiCharacterTalkSomeCharacterTalk
{
    public MasterMysekaiCharacterTalkSomeCharacterTalk()
    {
        TailCall(System.Object..ctor);
    }

    public MasterMysekaiCharacterTalk GetMasterMysekaiCharacterTalk()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MasterDataManager.GetMasterMysekaiCharacterTalk);

    B4:
        UnresolvedCall();
    }

    public MasterMysekaiCharacterTalkCondition GetMysekaiCharacterTalkCondition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MasterDataManager.GetMysekaiCharacterTalkCondition);

    B4:
        UnresolvedCall();
    }

    public void OnAfterDeserialize()
    {
        return;
    }

    public void OnBeforeSerialize()
    {
        return;
    }

}
