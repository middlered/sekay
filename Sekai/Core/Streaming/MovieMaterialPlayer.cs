// Sekai.Core.Streaming.MovieMaterialPlayer
namespace Sekai.Core.Streaming;

class MovieMaterialPlayer
{
    public MovieMaterialPlayer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<Core.Streaming.MovieMaterialPlayer.MovieMaterialContainer>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Core.Streaming.MovieMaterialPlayer.MovieMaterialContainer>(/* … */);
        UnresolvedCall();
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Release()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B19;
        goto B5;

    B4:
        UnityEngine.Object.Destroy(/* … */);
        if (x8 == 0) goto B19;

    B5:
        if (x8 == 0) goto B19;
        // cmp w22, w9
        if (ArmCondition.GE) goto B10;
        if (x8 == 0) goto B19;
        if (w8 != 0) goto B4;
        UnresolvedCall();
        goto B4;

    B10:
        if (x8 == 0) goto B19;
        goto B13;

    B12:
        UnityEngine.Object.Destroy(/* … */);
        if (x8 == 0) goto B19;

    B13:
        if (x8 == 0) goto B19;
        // cmp w22, w9
        if (ArmCondition.GE) goto B18;
        if (x8 == 0) goto B19;
        if (w8 != 0) goto B12;
        UnresolvedCall();
        goto B12;

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    public void Setup(Shader shader)
    {
        _ = UnityEngine.Component.transform;
        if (x21 == 0) goto B3;
        Core.Streaming.MovieMaterialPlayer.MovieMaterialContainer.Setup(/* … */);
        _ = UnityEngine.Component.transform;
        if (x21 == 0) goto B3;
        TailCall(Sekai.Core.Streaming.MovieMaterialPlayer.MovieMaterialContainer.Setup);

    B3:
        UnresolvedCall();
    }

    public void Stop()
    {
        if (x8 == 0) goto B13;

    B2:
        if (x8 == 0) goto B13;
        // cmp w20, w9
        if (ArmCondition.GE) goto B7;
        if (x0 == 0) goto B13;
        CriWare.CriManaMovieMaterialBase.Stop(/* … */);
        if (x8 != 0) goto B2;
        goto B13;

    B7:
        if (x8 == 0) goto B13;

    B9:
        if (x8 == 0) goto B13;
        // cmp w20, w9
        if (ArmCondition.GE) goto B14;
        if (x0 == 0) goto B13;
        CriWare.CriManaMovieMaterialBase.Stop(/* … */);
        if (x8 != 0) goto B9;

    B13:
        UnresolvedCall();

    B14:
        return;
    }

    public void SwapManaMovieMaterial()
    {
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B2;
        TailCall(Sekai.Core.Streaming.MovieMaterialPlayer.MovieMaterialContainer.Reset);

    B2:
        UnresolvedCall();
    }

    public void UpdateMaterial()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B34;
        if (x20 == 0) goto B34;
        if (x8 == 0) goto B30;
        if (w8 == 0) goto B35;
        if (w9 == 0) goto B39;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B30;

    B39:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B30;

    B10:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B35;
        if (w9 == 0) goto B42;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        goto B30;

    B42:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B30;

    B15:
        if (w9 == 0) goto B35;
        if (x8 == 0) goto B34;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B35;
        if (x9 == 0) goto B34;
        if (x10 == 0) goto B34;
        if (x10 == 0) goto B34;
        // tst w11, #0xfffffffe
        if (ArmCondition.EQ) goto B35;
        if (w8 == 0) goto B25;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        goto B30;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B30;

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B30;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;

    B30:
        return;

    B31:
        if (x21 == 0) goto B34;
        UnityEngine.Material.GetTexture(/* … */);
        UnityEngine.Material.GetTexture(/* … */);
        UnityEngine.Material.GetTexture(/* … */);
        if (x20 == 0) goto B34;
        UnityEngine.Material.SetTexture(/* … */);
        UnityEngine.Material.SetTexture(/* … */);
        UnityEngine.Material.SetTexture(/* … */);
        TailCall(UnityEngine.Material.SetFloat);

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
    }

    public float get_MovieFade()
    {
        return Result();
    }

    public void set_MovieFade(float value)
    {
        return;
    }

}
