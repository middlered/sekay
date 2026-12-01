// Sekai.Mysekai.TreeFixtureDitherCalculation.RayOBBJob
namespace Sekai.Mysekai;

class TreeFixtureDitherCalculation.RayOBBJob
{
    public void Execute(int index)
    {
        Mysekai.TreeFixtureDitherCalculation.RayOBBJob.IntersectRayOBB(/* … */);
        return;
    }

    private bool IntersectRayOBB(TreeFixtureDitherCalculation.RayData ray, TreeFixtureDitherCalculation.OBB obb)
    {
        // fcmp s6, #0.0
        // fcmp s18, s0
        // cmp w8, w11
        // cmp w8, #0
        // cmp w9, #0
        // cmp w10, w11
        // fcmp s3, s5
        // ccmp w8, w11, #2, le
        // cmp w8, w11
        // fcmp s2, s0
        // ccmp w8, w11, #2, pl
        // fcmp s0, s1
        return Result();
    }

}
