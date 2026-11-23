using UnityEngine;
using UnityEngine.UI;
namespace CloudHop
{
    // Vector UI shape, independent of decorative sprite textures.
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class RoundedPanel : MaskableGraphic
    {
        public float Radius = 24;
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var rect = GetPixelAdjustedRect();
            float radius = Mathf.Min(Radius, Mathf.Min(rect.width, rect.height) * .5f);
            mesh.AddVert(rect.center, color, Vector2.zero);
            const int steps = 12;
            for (int corner=0;corner<4;corner++)
            {
                var center = new Vector2(corner==0 || corner==3 ? rect.xMax-radius : rect.xMin+radius,
                    corner<2 ? rect.yMax-radius : rect.yMin+radius);
                for (int step=0;step<=steps;step++)
                {
                    float angle=(corner*90f+step*90f/steps)*Mathf.Deg2Rad;
                    mesh.AddVert(center+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*radius,color,Vector2.zero);
                }
            }
            int count=4*(steps+1);
            for(int i=1;i<=count;i++)mesh.AddTriangle(0,i,i==count?1:i+1);
        }
    }
}
