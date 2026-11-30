// Sekai.Core.SekaiCharacterAmbientLight
namespace Sekai.Core;

class SekaiCharacterAmbientLight
{
    static SekaiCharacterAmbientLight()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public SekaiCharacterAmbientLight()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Reset()
    {
        return;
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x1 != 0) goto B6;
        goto B18;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x1 == 0) goto B18;

    B6:
        // cmp w8, w10
        if (ArmCondition.HS) goto B19;
        if (x10 == 0) goto B18;
        // cmp w8, w11
        if (ArmCondition.HS) goto B19;
        if (x10 == 0) goto B18;
        // cmp w8, w11
        if (ArmCondition.HS) goto B19;
        if (x10 == 0) goto B18;
        // cmp w8, w11
        if (ArmCondition.HS) goto B19;
        if (x9 == 0) goto B18;
        // cmp w8, w10
        if (ArmCondition.HS) goto B19;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Shader.SetGlobalFloatArray(/* … */);
        UnityEngine.Shader.SetGlobalVectorArray(/* … */);
        UnityEngine.Shader.SetGlobalVectorArray(/* … */);
        UnityEngine.Shader.SetGlobalVectorArray(/* … */);
        TailCall(UnityEngine.Shader.SetGlobalFloatArray);

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
    }

    public Color get_Color()
    {
        return Result();
    }

    public int get_FormationId()
    {
        return Result();
    }

    public float get_Intensity()
    {
        return Result();
    }

    public void set_Color(Color value)
    {
        return;
    }

    public void set_FormationId(int value)
    {
        return;
    }

    public void set_Intensity(float value)
    {
        return;
    }

}
