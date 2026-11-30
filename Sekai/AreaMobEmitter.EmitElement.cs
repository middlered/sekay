// Sekai.AreaMobEmitter.EmitElement
namespace Sekai;

class AreaMobEmitter.EmitElement
{
    public EmitElement()
    {
        TailCall(System.Object..ctor);
    }

    public float get_EmitTime()
    {
        return Result();
    }

    public PanoramaAreaWalkPathData get_PathData()
    {
        return Result();
    }

    public void set_EmitTime(float value)
    {
        return;
    }

    public void set_PathData(PanoramaAreaWalkPathData value)
    {
        TailCall(Unresolved);
    }

}
