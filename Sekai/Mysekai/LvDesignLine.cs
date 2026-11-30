// Sekai.Mysekai.LvDesignLine
namespace Sekai.Mysekai;

class LvDesignLine
{
    public LvDesignLine()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnDrawGizmos()
    {
    B1:
        // cmp w8, #0
        UnityEngine.Gizmos.set_color(/* … */);
        UnityEngine.Gizmos.DrawLine(/* … */);
        UnityEngine.Gizmos.DrawLine(/* … */);
        // cmp w19, #0x1f
        if (ArmCondition.NE) goto B1;
        return;
    }

}
