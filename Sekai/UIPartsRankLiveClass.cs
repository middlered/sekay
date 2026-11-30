// Sekai.UIPartsRankLiveClass
namespace Sekai;

class UIPartsRankLiveClass
{
    public UIPartsRankLiveClass()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetData(string className, int point)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (x0 == 0) goto B13;
        UI.CustomTextMesh.SetText(/* … */);

    B8:
        if (x8 == 0) goto B13;

    B10:
        // cmp w21, w9
        if (ArmCondition.GE) goto B14;
        if (x0 == 0) goto B13;
        // cmp w21, w19
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B10;

    B13:
        UnresolvedCall();

    B14:
        return;
    }

}
