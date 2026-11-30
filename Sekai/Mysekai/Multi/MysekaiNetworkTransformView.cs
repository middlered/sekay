// Sekai.Mysekai.Multi.MysekaiNetworkTransformView
namespace Sekai.Mysekai.Multi;

class MysekaiNetworkTransformView
{
    public MysekaiNetworkTransformView()
    {
        TailCall(CP.Realtime.NetworkTransformView..ctor);
    }

    protected override uint GetSyncTransformCommand()
    {
        return Result();
    }

}
