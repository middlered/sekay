// Sekai.MasterMysekaiCharacterTalkTweetModel
namespace Sekai;

class MasterMysekaiCharacterTalkTweetModel
{
    public MasterMysekaiCharacterTalkTweetModel(MasterMysekaiCharacterTalkTweet master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (x8 == 0) goto B19;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.Text.RegularExpressions.Regex.Replace(/* … */);
        TailCall(Unresolved);

    B7:
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B9:
        if (w8 == 0) goto B17;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(CP.LogUtility.LogError);

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B19:
        UnresolvedCall();
    }

    public string get_EmoticonName()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public string get_ExpressionEyeName()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public string get_ExpressionMouthName()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public int get_Id()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public string get_MotionName()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public string get_NoneNewLineText()
    {
        return Result();
    }

    public string get_Text()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

}
