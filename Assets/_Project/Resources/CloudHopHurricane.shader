Shader "CloudHop/Hurricane"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _Flow ("Time, strength", Vector) = (0,1,0,0)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "CanUseSpriteAtlas"="False" }
        Cull Off ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct Varyings { float4 position : SV_POSITION; float2 uv : TEXCOORD0; };
            float4 _Flow;

            Varyings vert(appdata_base v)
            {
                Varyings o;
                o.position = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord.xy;
                return o;
            }

            half4 frag(Varyings input) : SV_Target
            {
                // A little room around the trigger for the outer spray and the elliptical lip.
                float x = (input.uv.x - .5) * 2.6;
                float y = input.uv.y * 1.2 - .1;
                float time = _Flow.x;
                float strength = _Flow.y;
                float h = saturate(y / .95);
                float bend = (1 - h) * (.13 * sin(7*h - time*4) + .06 * sin(12*h + time*3));
                float radius = (.095 + .30 * h + .60 * h * h) * (1 + .035 * sin(10*h - time*6));
                float u = (x - bend) / radius;
                float depth = sqrt(saturate(1 - u*u));

                // Project rising helices onto the visible side of the funnel.
                float azimuth = asin(clamp(u, -.999, .999)) * .159155;
                float level = y + .065 * radius * depth;
                float turns = level * (6.2 - 2.1 * level) - azimuth - time * 1.23;
                float band = frac(turns);
                float filament = frac(turns * 3.0 + .42 * depth - .35 * time);
                float streak = sin(6.283185 * (turns * 2 + .23 * u + .52 * time));
                float edge = abs(u) - .052 * sin(6.283185 * turns) - .018 * streak;
                float body = (1 - smoothstep(.93, 1.07, edge)) * smoothstep(-.02, .085, y);
                body *= 1 - smoothstep(.94, .957, level);

                float light = smoothstep(.1, .88, band);
                float crest = smoothstep(.76, .94, band) * (1 - smoothstep(.94, 1, band));
                float glint = pow(saturate(streak), 8) * smoothstep(.2, .8, depth);
                half3 deep = half3(.005, .085, .44);
                half3 sky = half3(.02, .64, 1);
                half3 foam = half3(.94, 1, 1);
                half3 color = lerp(deep, sky, .08 + .60 * light + .21 * depth);
                color = lerp(color, foam, saturate(.20 * light + .87 * crest + .28 * glint));
                float wisp = (1 - smoothstep(.0, .10, abs(filament - .63))) * light;
                color = lerp(color, foam, wisp * .62);
                float alpha = body * (.61 + .19 * light + .24 * crest + .18 * glint);
                float mist = (1 - smoothstep(.88, 1.28, edge)) * smoothstep(.05, .33, y) * (1 - smoothstep(.83, .95, y));
                alpha = max(alpha, .24 * mist);

                // A recessed eye and bright rim at the top, rotating with the column.
                float2 eye = float2(x / (.985 + .03 * sin(10 - time*6)), (y - .939) / .076);
                float r = length(eye);
                float lip = 1 - smoothstep(.94, 1.05, r);
                float shine = .5 + .5 * (eye.x * cos(time*6) + eye.y * sin(time*6));
                half3 rim = lerp(deep, sky, smoothstep(.14, .85, r));
                rim = lerp(rim, foam, smoothstep(.63, .92, r) * (.52 + .48 * shine));
                color = lerp(color, rim, lip);
                alpha = lerp(alpha, .70 + .26 * saturate(r), lip);
                color = lerp(color, foam, saturate(strength - 1));
                return half4(color, saturate(alpha * strength));
            }
            ENDCG
        }
    }
}
