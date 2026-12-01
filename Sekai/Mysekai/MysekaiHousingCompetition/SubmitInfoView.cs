// Sekai.Mysekai.MysekaiHousingCompetition.SubmitInfoView
namespace Sekai.Mysekai.MysekaiHousingCompetition;

class SubmitInfoView
{
    public SubmitInfoView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void Setup(SubmitInfoData submitInfoData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        if (x0 == 0) goto B13;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B13;
        UI.CustomTextMesh.SetText(/* … */);
        if (w9 == 0) goto B16;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;
        goto B11;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B9:
        if (x0 == 0) goto B13;
        UI.CustomTextMesh.SetText(/* … */);

    B11:
        if (x0 == 0) goto B13;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B13:
        UnresolvedCall();
    }

}
