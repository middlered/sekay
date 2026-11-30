// Sekai.NoteShowRateView
namespace Sekai;

class NoteShowRateView
{
    public NoteShowRateView()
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
        TailCall(UnityEngine.Renderer.set_material);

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

    public void Setup(LiveSettingData liveSetting)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B23;
        _ = LiveSettingData.NoteShowRate;
        System.Single.Equals(/* … */);
        if (w0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        goto B29;

    B26:
        _ = LiveSettingData.NoteShowRate;
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        LiveUtility.CalcNoteShowRatePosition(/* … */);
        LiveUtility.CalcNoteShowRate(/* … */);
        _ = LiveSettingData.NoteShowRate;
        if (x21 == 0) goto B23;
        // fcmp s0, s2
        // fcmp s0, #0.0
        UnityEngine.SpriteRenderer.set_size(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B23;
        _ = UnityEngine.SpriteRenderer.size;
        if (x20 == 0) goto B23;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B17;

    B14:
        if (x0 != 0) goto B18;
        goto B23;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B17:
        UnityEngine.Shader.Find(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B23;

    B18:
        UnityEngine.Renderer.set_material(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.Renderer.material;
        if (x0 == 0) goto B23;
        UnityEngine.Material.SetFloat(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;

    B29:
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B23:
        UnresolvedCall();
    }

}
