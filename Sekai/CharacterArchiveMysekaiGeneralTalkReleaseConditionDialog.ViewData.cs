// Sekai.CharacterArchiveMysekaiGeneralTalkReleaseConditionDialog.ViewData
namespace Sekai;

class CharacterArchiveMysekaiGeneralTalkReleaseConditionDialog.ViewData
{
    public ViewData(MasterMysekaiCharacterTalk masterMysekaiCharacterTalk)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B10;
        ApiData.MasterMysekaiCharacterTalk.GetMasterMysekaiCharacterTalkTweet(/* … */);
        if (x0 == 0) goto B5;
        goto B6;

    B5:

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.Get(/* … */);
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiTalkReleaseConditionBuilder>(/* … */);
        if (x21 == 0) goto B10;
        Mysekai.MysekaiTalkReleaseConditionBuilder.CreateReleaseConditionText(/* … */);
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

}
