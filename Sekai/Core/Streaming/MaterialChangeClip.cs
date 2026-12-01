// Sekai.Core.Streaming.MaterialChangeClip
namespace Sekai.Core.Streaming;

class MaterialChangeClip
{
    public MaterialChangeClip()
    {
        TailCall(UnityEngine.Playables.PlayableAsset..ctor);
    }

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.Playables.Playable.Create);
    }

    public void SetMaterialChangeController(MaterialChangeController materialChangeController)
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();

    B14:
        UnresolvedCall();
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B7;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B6:
        if (x8 == 0) goto B8;

    B7:
        return;

    B8:
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        UnresolvedCall();
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
    }

    public void SetMaterialChangeData(MaterialChangeData materialChangeData)
    {
        TailCall(Unresolved);
    }

    public void SetMaterialIndexes(int[] materialIndexes)
    {
        TailCall(Unresolved);
    }

    public MaterialChangeController get_MaterialChangeController()
    {
        return Result();
    }

    public MaterialChangeData get_MaterialChangeData()
    {
        return Result();
    }

    public int[] get_MaterialIndexes()
    {
        return Result();
    }

    public MaterialChangeClip.SelectMode get_Mode()
    {
        return Result();
    }

    public ClipCaps get_clipCaps()
    {
        return Result();
    }

}
