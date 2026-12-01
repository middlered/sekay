// Sekai.Streaming.StageCharacterSpotlight
namespace Sekai.Streaming;

class StageCharacterSpotlight
{
    public StageCharacterSpotlight()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public static StageCharacterSpotlight Create(Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Resources.Load<object>(/* … */);
        TailCall(CP.GameObjectUtility.Instantiate<object>);
    }

    public void Setup(RenderLightingInterface lightingInterface)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Streaming.StageCharacterSpotlight.UpdateProperty);
    }

    public void UpdateLightPosition(Vector3 targetPosition)
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.set_position);

    B2:
        UnresolvedCall();
    }

    public void UpdateParameter(int index, float intensity)
    {
        if (x8 == 0) goto B7;
        if (x9 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B4:
        if (x10 == 0) goto B7;
        // cmp w11, w1
        if (ArmCondition.NE) goto B4;

    B6:
        TailCall(Sekai.Streaming.StageCharacterSpotlight.UpdateProperty);

    B7:
        UnresolvedCall();
    }

    private void UpdateProperty(Color color, float intensity)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        UnityEngine.Renderer.GetPropertyBlock(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 == 0) goto B8;
        UnityEngine.MaterialPropertyBlock.SetColor(/* … */);
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Renderer.SetPropertyBlock);

    B8:
        UnresolvedCall();
    }

    public int get_CharacterIndex()
    {
        return Result();
    }

    public float get_Intensity()
    {
        return Result();
    }

    private void set_CharacterIndex(int value)
    {
        return;
    }

    private void set_Intensity(float value)
    {
        return;
    }

}
