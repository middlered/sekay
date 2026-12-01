// Sekai.Multiplay.VirtualLiveLobbyFieldView
namespace Sekai.Multiplay;

class VirtualLiveLobbyFieldView
{
    public VirtualLiveLobbyFieldView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void LoadRingTexture()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Resources.Load<object>(/* … */);
        if (x0 == 0) goto B5;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        if (x0 == 0) goto B5;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public override void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.AI.NavMesh.AddNavMeshData(/* … */);
        Multiplay.VirtualLiveLobbyFieldView.LoadRingTexture(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        UnityEngine.Renderer.GetPropertyBlock(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 == 0) goto B8;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Renderer.SetPropertyBlock);

    B8:
        UnresolvedCall();
    }

    private void UpdateRingDisplay(LiveScheduleStatus status)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w20, #4
        if (ArmCondition.EQ) goto B4;
        // cmp w20, #1
        if (ArmCondition.NE) goto B8;

    B4:
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        Multiplay.VirtualLiveLobbyFieldView.UpdateRingTexture(/* … */);
        return;

    B8:
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.GameObject.SetActive);

    B11:
        UnresolvedCall();
    }

    private void UpdateRingTexture(Texture2D texture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        UnityEngine.Renderer.GetPropertyBlock(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 == 0) goto B8;
        UnityEngine.MaterialPropertyBlock.SetTexture(/* … */);
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Renderer.SetPropertyBlock);

    B8:
        UnresolvedCall();
    }

    public override void UpdateStatus(LiveScheduleStatus status)
    {
        Multiplay.VirtualLiveLobbyFieldViewBase.UpdateStatus(/* … */);
        Multiplay.VirtualLiveLobbyFieldView.UpdateRingDisplay(/* … */);
        // cmp w20, #1
        if (ArmCondition.LE) goto B22;
        // cmp w20, #2
        if (ArmCondition.EQ) goto B11;
        // cmp w20, #3
        if (ArmCondition.EQ) goto B11;
        // cmp w20, #4
        if (ArmCondition.EQ) goto B9;
        goto B25;

    B22:
        if (w20 == 0) goto B9;
        // cmp w20, #1
        if (ArmCondition.NE) goto B25;

    B9:
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.ParticleSystem.Stop);

    B11:
        if (x0 == 0) goto B16;
        _ = UnityEngine.ParticleSystem.isPlaying;
        if ((w0 & (1UL << 0)) == 0) goto B14;

    B25:
        return;

    B14:
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.ParticleSystem.Play);

    B16:
        UnresolvedCall();
    }

}
