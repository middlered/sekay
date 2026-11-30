// Sekai.Mysekai.MysekaiHousingCompetition.SubmitRequestData
namespace Sekai.Mysekai.MysekaiHousingCompetition;

class SubmitRequestData
{
    public SubmitRequestData(int mysekaiHousingCompetitionId, Texture2D screenShotTexture, string name, string comment, MysekaiHousingCompetitionSubmissionScope scope)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        return Result();
    }

    public static SubmitRequestData CreateEmpty(int mysekaiHousingCompetitionId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiHousingCompetition.SubmitRequestData>(/* … */);
        return Result();
    }

    public bool get_IsValid()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        System.String.IsNullOrEmpty(/* … */);
        return Result();
    }

}
