// Sekai.Mysekai.MysekaiTalkData
namespace Sekai.Mysekai;

class MysekaiTalkData
{
    public MysekaiTalkData(UserMysekaiCharacterTalkWithReadHistory talkData)
    {
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public MysekaiTalkData(int talkId)
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public void MarkAsRead()
    {
        return;
    }

    public void UpdateRead(bool state)
    {
        return;
    }

    public bool get_IsRead()
    {
        return Result();
    }

    public MasterMysekaiCharacterTalk get_MasterMysekaiCharacterTalk()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 != 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterMysekaiCharacterTalk(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;

    B5:
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiGameCharacterUnitGroup(/* … */);
        if (x0 == 0) goto B8;
        _ = ApiData.MasterMysekaiGameCharacterUnitGroup.None0GameCharacterUnitIds;
        if (x0 == 0) goto B8;
        return Result();

    B8:
        UnresolvedCall();
    }

    public int get_MysekaiMasterCharacterTalkId()
    {
        return Result();
    }

    private void set_IsRead(bool value)
    {
        return;
    }

}
