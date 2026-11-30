// Sekai.Live.LightNode
namespace Sekai.Live;

class LightNode
{
    static LightNode()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        TailCall(Unresolved);
    }

    public LightNode()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(NodeBase..ctor);
    }

    public override void OnLoad(RuntimeMusicVideoData runtimeMvData, MusicVideoData mvData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x19 == 0) goto B7;
        if (x8 == 0) goto B7;
        Core.Setup3DUtility.SetupLightUtility.SetupAndBindLights(/* … */);
        CallIndirect(x9);
        // cmp w8, #0
        Scripts.Core.Common.Setup3D.SetupFlipBookProjectorUtility.SetupFlipBook(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public override string get_NodeName()
    {
        return Result();
    }

    protected override Dictionary<string, Object> get_TimelineBindingObject()
    {
        return Result();
    }

    protected override void set_TimelineBindingObject(Dictionary<string, Object> value)
    {
        TailCall(Unresolved);
    }

}
