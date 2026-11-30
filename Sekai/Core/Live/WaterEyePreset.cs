// Sekai.Core.Live.WaterEyePreset
namespace Sekai.Core.Live;

class WaterEyePreset
{
    public WaterEyePreset()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.ScriptableObject..ctor);
    }

    public void CopyFrom(Material baseMaterial, Material highlightMaterial)
    {
        if (x0 == 0) goto B3;
        Core.Live.WaterEyePreset.BaseEyeMaterialData.CopyFrom(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Core.Live.WaterEyePreset.HighlightEyeMaterialData.CopyFrom);

    B3:
        UnresolvedCall();
    }

    public WaterEyePreset.BaseEyeMaterialData get_BaseEyeMaterial()
    {
        return Result();
    }

    public WaterEyePreset.HighlightEyeMaterialData get_HighlightEyeMaterial()
    {
        return Result();
    }

    public bool get_IsReadOnly()
    {
        return Result();
    }

}
