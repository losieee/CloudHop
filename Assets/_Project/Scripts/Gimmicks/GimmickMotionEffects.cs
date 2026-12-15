using UnityEngine;

namespace CloudHop
{
    // Visual-only geometry, created once and driven by the same clock as the hazard.
    [DefaultExecutionOrder(310)]
    public sealed class GimmickMotionEffects : MonoBehaviour
    {
        [SerializeField, Min(.1f)] private float windTravelSpeed = 1.1f;
        [SerializeField, Min(.01f)] private float windLineWidth = .12f;
        [SerializeField, Min(.01f)] private float boltCoreWidth = .045f;
        private WindZone wind;
        private LightningZone bolt;
        private StageMechanics clock;
        private BoxCollider2D area;
        private LineRenderer[] lines;
        private SpriteRenderer funnel;
        private Material hurricane;
        private Sprite canvas;
        private static readonly int Flow = Shader.PropertyToID("_Flow");
        private const int WindPoints = 18;
        private float strikeStarted;
        private bool wasStriking;
        private float previousTime;
        public int VisibleLineCount
        {
            get
            {
                int count=0;
                if(lines!=null)foreach(var line in lines)if(line.enabled)count++;
                return count;
            }
        }

        private void Awake()
        {
            wind=GetComponent<WindZone>();
            bolt=GetComponent<LightningZone>();
            clock=GetComponentInParent<StageMechanics>();
            area=GetComponent<BoxCollider2D>();
            var sprite=transform.Find("GimmickArt").GetComponent<SpriteRenderer>();
            lines=new LineRenderer[wind!=null?10:3];
            for(int i=0;i<lines.Length;i++)
            {
                var child=new GameObject(wind!=null?"Hurricane swirl "+i:"Lightning Stroke "+i);
                child.transform.SetParent(transform,false);
                var line=child.AddComponent<LineRenderer>();
                line.sharedMaterial=sprite.sharedMaterial;
                line.useWorldSpace=true;
                line.sortingOrder=4+i;
                line.numCapVertices=3;
                line.numCornerVertices=2;
                line.positionCount=wind!=null?WindPoints:13;
                if(wind!=null)
                {
                    line.sortingOrder=0;
                    line.numCornerVertices=0;
                    line.widthCurve=AnimationCurve.EaseInOut(0,0,1,1);
                }
                line.enabled=false;
                lines[i]=line;
            }
            if(wind!=null) CreateHurricane(sprite);
        }

        private void CreateHurricane(SpriteRenderer sprite)
        {
            funnel = sprite;
            hurricane = new Material(Resources.Load<Shader>("CloudHopHurricane"));
            var white = Texture2D.whiteTexture;
            canvas = Sprite.Create(white, new Rect(0, 0, white.width, white.height),
                Vector2.one * .5f, white.width, 0, SpriteMeshType.FullRect);
            funnel.sprite = canvas;
            funnel.sharedMaterial = hurricane;
            funnel.sortingOrder = -1;
            funnel.transform.localPosition = area.offset;
            funnel.transform.localRotation = Quaternion.identity;
            funnel.transform.localScale = new Vector3(area.size.x * 1.3f, area.size.y * 1.2f, 1);
        }

        private void UpdateHurricane(float time, bool visible)
        {
            // Leave a faint, stationary silhouette between gusts. Pause and retry follow the course clock.
            funnel.enabled = clock.Enabled && clock.Running;
            float speedTime = visible ? time * windTravelSpeed : 0f;
            float strength = !visible ? .12f : wind.IsPushing ? 1.32f : 1f;
            hurricane.SetVector(Flow, new Vector4(speedTime, strength, 0, 0));
            if (!visible) return;

            var bounds = area.bounds;
            for (int i = 0; i < lines.Length; i++)
            {
                var line = lines[i];
                float head = Mathf.Repeat(speedTime * .56f + i * .1f, 1f);
                float fade = Mathf.Sin(head * Mathf.PI);
                float angle = speedTime * 8f + i * 2.4f;
                bool spray = i % 3 == 0;
                line.widthMultiplier = windLineWidth * (spray ? .42f : .63f) * fade;
                line.startColor = new Color(.15f, .84f, 1, 0);
                line.endColor = new Color(.92f, 1, 1, fade);
                for (int p = 0; p < WindPoints; p++)
                {
                    float tail = 1f - (float)p / (WindPoints - 1);
                    float a = angle - tail * (spray ? .38f : 2.9f);
                    float h = Mathf.Max(0, head - tail * (spray ? .07f : .15f));
                    float radius = (.16f + .88f * h * h) * (spray ? 1.24f : 1f);
                    float x = radius * Mathf.Sin(a) + (1 - h) * .13f * Mathf.Sin(7*h - speedTime*4);
                    float y = h - .072f * radius * Mathf.Cos(a);
                    line.SetPosition(p, new Vector3(bounds.center.x + bounds.extents.x * x,
                        bounds.min.y + bounds.size.y * y, bounds.center.z));
                }
            }
        }

        private void OnDestroy()
        {
            if (hurricane) Destroy(hurricane);
            if (canvas) Destroy(canvas);
        }

        private void OnDisable()
        {
            if(lines!=null)foreach(var line in lines)line.enabled=false;
            if(funnel)funnel.enabled=false;
            wasStriking=false;
        }

        private void LateUpdate()
        {
            float time=clock.Elapsed;
            if(time<previousTime)wasStriking=false;
            previousTime=time;
            bool visible=clock.Enabled && clock.Running &&
                (wind!=null?wind.IsBlowing:bolt.Phase==HazardPhase.Active);
            foreach(var line in lines)line.enabled=visible;
            if(wind!=null)
            {
                UpdateHurricane(time,visible);
                return;
            }
            if(!visible){wasStriking=false;return;}
            Bounds bounds=area.bounds;
            if(!wasStriking){strikeStarted=time;wasStriking=true;}
            float age=time-strikeStarted;
            float reach=Mathf.Clamp01(age/.035f);
            float flash=Mathf.Exp(-age*18);
            int shape=Mathf.FloorToInt(age*24);
            for(int i=0;i<lines.Length;i++)
            {
                var line=lines[i];
                float width=i==0?.30f:i==1?.13f:boltCoreWidth;
                line.widthMultiplier=width*(1+flash*.7f);
                Color color=i==0?new Color(1,.55f,.05f,.3f+flash*.3f)
                    :i==1?new Color(1,.9f,.2f,1):Color.white;
                line.startColor=color;line.endColor=color;
                for(int p=0;p<13;p++)
                {
                    float t=p/12f;
                    float zig=p==0||p==12?0:Mathf.Sin(p*2.37f+shape*7.1f)*bounds.extents.x*.78f;
                    line.SetPosition(p,new Vector3(bounds.center.x+zig,
                        Mathf.Lerp(bounds.max.y,bounds.min.y,t*reach),0));
                }
            }
        }
    }
}
