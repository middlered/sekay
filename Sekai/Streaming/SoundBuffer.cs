// Sekai.Streaming.SoundBuffer
namespace Sekai.Streaming;

class SoundBuffer
{
    public SoundBuffer()
    {
        TailCall(BufferMessage..ctor);
    }

    public float[] get_samplingDatas()
    {
        return Result();
    }

    public void set_samplingDatas(float[] value)
    {
        TailCall(Unresolved);
    }

}
