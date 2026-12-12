using System.Collections.Generic;
using UnityEngine;

namespace CloudHop
{
    // Dimensions match the inner arch of CastleGate.png at six world units wide.
    public sealed class CastleDoors : MonoBehaviour
    {
        const float Half = .96f, Sill = .265f, Height = 2.34f;
        Material paint, gallery;
        Mesh doors, hall, trim, shadow;
        Transform contact;
        Vector3[] closed, swung;

        void Awake()
        {
            var shader = Shader.Find("Sprites/Default");
            paint = new Material(shader) { mainTexture = Texture2D.whiteTexture };
            gallery = new Material(shader) { mainTexture = Resources.Load<Texture2D>("CastleGallery") };
            var wall = new Shapes();
            wall.Quad(-Half, Sill, Half, Sill + Height, new Color32(205,192,212,255));
            hall = wall.Build();
            hall.uv = new[] { new Vector2(.34f,.16f), new Vector2(.66f,.16f),
                new Vector2(.66f,.89f), new Vector2(.34f,.89f) };
            Attach("Gallery beyond gate", hall, gallery, -14);

            var frame = new Shapes();
            var brass = new Color32(218,146,76,255);
            var light = new Color32(255,224,142,255);
            var dark = new Color32(68,40,69,255);
            var plum = new Color32(114,48,77,255);
            var wine = new Color32(163,62,83,255);
            frame.Quad(-Half,Sill,Half,1.22f,new Color32(88,71,104,255));
            frame.Trapezoid(.85f,.34f,Sill,1.22f,brass);
            frame.Trapezoid(.79f,.31f,Sill,1.22f,plum);
            frame.Trapezoid(.68f,.26f,Sill,1.22f,wine);
            for (int i = 1; i < 5; i++)
            {
                float y = 1.22f - .96f * Mathf.Pow(i / 5f, 1.5f);
                frame.Diamond(0,y,.04f,.028f,brass);
            }

            // Stained glass fanlight above the hinges.
            float top = Sill + Height;
            for (int i=0; i<12; i++)
            {
                float a = Mathf.PI * i / 12;
                float b = Mathf.PI * (i+1) / 12;
                Vector3 Ray(float angle) => new Vector3(Mathf.Cos(angle)*Half, Mathf.Sin(angle)*Half);
                Vector3 center = Vector3.up * top;
                frame.Triangle(center,center+Ray(a),center+Ray(b),brass);
                frame.Triangle(center,center+Ray(a+.022f)*.94f,center+Ray(b-.022f)*.94f,
                    i%2 == 0 ? new Color32(101,82,153,255) : new Color32(147,117,185,255));
            }
            frame.Quad(-Half,top,Half,top+.045f,light);
            frame.Diamond(0,top+.21f,.115f,.21f,light);
            trim = frame.Build();
            Attach("Carpet and fanlight",trim,paint,-13);

            var oval = new Shapes();
            Vector3 Edge(int i) => new Vector3(.32f*Mathf.Cos(i*Mathf.PI/12),.045f*Mathf.Sin(i*Mathf.PI/12));
            for (int i=0;i<24;i++)
                oval.Triangle(Vector3.zero,Edge(i),Edge(i+1),new Color32(38,22,60,105));
            shadow = oval.Build();
            contact = Attach("Foot shadow",shadow,paint,38);
            contact.gameObject.SetActive(false);

            var leaf = new Shapes();
            leaf.Quad(0,0,Half,Height,dark);
            leaf.Quad(.022f,.02f,Half-.022f,Height-.02f,brass);
            leaf.Quad(.051f,.06f,Half-.05f,Height-.06f,plum);
            for (int i=0;i<4;i++)
                leaf.Quad(.08f+i*.2f,.1f,.26f+i*.2f,Height-.1f,wine);
            foreach (float y in new[]{ .32f,1.94f })
            {
                leaf.Quad(0,y,.77f,y+.09f,dark);
                leaf.Quad(0,y+.06f,.77f,y+.09f,brass);
                for (int j=0;j<3;j++) leaf.Diamond(.12f+.25f*j,y+.046f,.03f,.03f,light);
            }
            leaf.Diamond(.76f,1.1f,.13f,.23f,dark);
            leaf.Diamond(.76f,1.12f,.11f,.2f,brass);
            leaf.Diamond(.76f,1.14f,.074f,.135f,light);
            leaf.Diamond(.76f,1.14f,.045f,.082f,plum);
            doors = leaf.Build();
            closed = doors.vertices;
            swung = new Vector3[closed.Length];
            foreach (int side in new[]{ -1,1 })
            {
                var hinge = Attach(side < 0 ? "Left door" : "Right door",doors,paint,-10);
                hinge.localPosition = new Vector3(side*Half,Sill,0);
                hinge.localScale = new Vector3(-side,1,1);
            }
        }

        public void SetShadow(Vector3 feet, float size, bool inside)
        {
            contact.gameObject.SetActive(size > 0);
            contact.position = feet;
            contact.localScale = Vector3.one * size;
            contact.GetComponent<MeshRenderer>().sortingOrder = inside ? -12 : 38;
        }

        public void SetOpen(float amount)
        {
            // Project each vertical panel towards the vanishing point as it pivots inward.
            float angle = Mathf.Clamp01(amount) * 1.52f;
            float cos = Mathf.Cos(angle), sin = Mathf.Sin(angle);
            for (int i=0;i<closed.Length;i++)
            {
                var v = closed[i];
                float scale = 1f / (1f + .22f*v.x*sin);
                swung[i] = new Vector3(Half + (v.x*cos-Half)*scale, 1.1f+(v.y-1.1f)*scale,0);
            }
            doors.vertices = swung;
        }

        Transform Attach(string label, Mesh mesh, Material material, int order)
        {
            var part = new GameObject(label);
            part.transform.SetParent(transform,false);
            part.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = part.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.sortingOrder = order;
            return part.transform;
        }

        void OnDestroy()
        {
            Destroy(doors); Destroy(hall); Destroy(trim); Destroy(shadow);
            Destroy(paint); Destroy(gallery);
        }

        sealed class Shapes
        {
            readonly List<Vector3> points = new();
            readonly List<Color32> colors = new();
            readonly List<int> indices = new();
            public void Triangle(Vector3 a,Vector3 b,Vector3 c,Color32 tint)
            {
                int i = points.Count;
                points.Add(a); points.Add(b); points.Add(c);
                colors.Add(tint); colors.Add(tint); colors.Add(tint);
                indices.Add(i); indices.Add(i+1); indices.Add(i+2);
            }
            void Face(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color32 tint)
            {
                int i = points.Count;
                Triangle(a,b,c,tint);
                points.Add(d); colors.Add(tint);
                indices.Add(i); indices.Add(i+2); indices.Add(i+3);
            }
            public void Quad(float l,float b,float r,float t,Color32 color) =>
                Face(new(l,b),new(r,b),new(r,t),new(l,t),color);
            public void Trapezoid(float bottom,float top,float b,float t,Color32 color) =>
                Face(new(-bottom,b),new(bottom,b),new(top,t),new(-top,t),color);
            public void Diamond(float x,float y,float w,float h,Color32 color) =>
                Face(new(x-w,y),new(x,y-h),new(x+w,y),new(x,y+h),color);
            public Mesh Build()
            {
                var mesh = new Mesh();
                mesh.SetVertices(points);
                if (QualitySettings.activeColorSpace == ColorSpace.Linear)
                    for (int i=0;i<colors.Count;i++) colors[i] = ((Color)colors[i]).linear;
                mesh.SetColors(colors);
                mesh.SetTriangles(indices,0);
                return mesh;
            }
        }
    }
}
