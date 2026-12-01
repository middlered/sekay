// Sekai.LivePerformance.CharacterMonitorTrack.MeshInfo
namespace Sekai.LivePerformance;

class CharacterMonitorTrack.MeshInfo
{
    public MeshInfo(Material sourceMaterial, bool isCopy = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (w21 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);

    B4:
        TailCall(Unresolved);
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Object.DestroyImmediate(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B9:
        return;
    }

}
