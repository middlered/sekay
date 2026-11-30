// Sekai.NoteShowRateSettingPreview
namespace Sekai;

class NoteShowRateSettingPreview
{
    public NoteShowRateSettingPreview()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B10;
        TailJumpIndirect(x3);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void Setup(float noteShowRate)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Single.Equals(/* … */);
        if (w0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B25;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        LiveUtility.CalcNoteShowRatePosition(/* … */);
        if (x0 == 0) goto B26;
        _ = UnityEngine.UI.Graphic.canvas;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Canvas.pixelRect;
        if (x0 == 0) goto B26;
        _ = UnityEngine.UI.Graphic.canvas;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Canvas.scaleFactor;
        if (x0 == 0) goto B26;
        // fcmp s0, s1
        // fcmp s0, #0.0
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B26;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x20 == 0) goto B26;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (w8 == 0) goto B19;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B20;

    B17:
        if (x0 != 0) goto B21;
        goto B26;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B17;

    B20:
        UnityEngine.Shader.Find(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B26;

    B21:
        CallIndirect(x9);
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        if (x0 == 0) goto B26;
        UnityEngine.Material.SetFloat(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);

    B25:
        return;

    B26:
        UnresolvedCall();
    }

    public float get_ShowRate()
    {
        return Result();
    }

    private void set_ShowRate(float value)
    {
        return;
    }

}
