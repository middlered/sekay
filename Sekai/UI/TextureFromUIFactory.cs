// Sekai.UI.TextureFromUIFactory
namespace Sekai.UI;

class TextureFromUIFactory
{
    public TextureFromUIFactory()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void ChangeLayer(Transform root, int layerId)
    {
        if (x1 == 0) goto B6;
        _ = UnityEngine.Transform.childCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B4;

    B3:
        UnityEngine.Transform.GetChild(/* … */);
        UI.TextureFromUIFactory.ChangeLayer(/* … */);
        _ = UnityEngine.Transform.childCount;
        // cmp w22, w0
        if (ArmCondition.LT) goto B3;

    B4:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.GameObject.set_layer);

    B6:
        UnresolvedCall();
    }

    public void CreateAsync(ICreateTextureTarget target, Action<Texture2D> onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B20;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B10;
        goto B20;

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B20;

    B10:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        _ = UnityEngine.GameObject.layer;
        UI.TextureFromUIFactory.ChangeLayer(/* … */);
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B20:
        UnresolvedCall();
    }

    private IEnumerator OnCreateCoroutine(Action<Texture2D> onFinished)
    {
        // Generated implementations: 6, 628 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Release()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Camera.targetTexture;
        if (x0 == 0) goto B3;
        UnityEngine.Camera.set_targetTexture(/* … */);
        TailCall(UnityEngine.RenderTexture.ReleaseTemporary);

    B3:
        UnresolvedCall();
    }

    public void Setup(Vector2Int size, float userNameContentViewScale)
    {
        UnityEngine.RenderTexture.GetTemporary(/* … */);
        if (x19 == 0) goto B2;
        TailCall(UnityEngine.Camera.set_targetTexture);

    B2:
        UnresolvedCall();
    }

    public Vector2 get_RenderTextureSize()
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.Camera.targetTexture;
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (x0 == 0) goto B5;
        _ = UnityEngine.Camera.targetTexture;
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        return Result();

    B5:
        UnresolvedCall();
    }

    public RectTransform get_Root()
    {
        return Result();
    }

}
