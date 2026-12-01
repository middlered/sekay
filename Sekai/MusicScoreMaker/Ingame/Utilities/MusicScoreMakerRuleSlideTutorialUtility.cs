// Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerRuleSlideTutorialUtility
namespace Sekai.MusicScoreMaker.Ingame.Utilities;

class MusicScoreMakerRuleSlideTutorialUtility
{
    public static string GetRuleSlideType(string topicKey)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        return Result();

    B6:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return Result();

    B8:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        return Result();

    B10:
        System.String.op_Equality(/* … */);
        // cmp w0, #0
        return Result();
    }

    public static bool TryShowTutorialSlideIfFirstTime(string topicKey)
    {
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerRuleSlideTutorialUtility.GetRuleSlideType(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        TailCall(Sekai.TutorialUtility.ShowTutorialSlideByType);
    }

}
