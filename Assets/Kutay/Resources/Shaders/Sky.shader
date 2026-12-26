Shader "Kutay/Sky"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry+400" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" } ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            float4 _K_SkyLow,_K_SkyMid,_K_SkyTop; float _K_Flashy;
            struct A { float4 p:POSITION; float2 u:TEXCOORD0; };
            struct V { float4 p:SV_POSITION; float2 u:TEXCOORD0; };
            V vert(A i){ V o; float3 q=TransformWorldToView(TransformObjectToWorld(i.p.xyz)); o.p=TransformWViewToHClip(q); o.u=float2(0,q.y/-q.z*abs(UNITY_MATRIX_P._m11)*.5+.5); return o; }
            float h(float2 p){ float3 q=frac(p.xyx*.1031); q+=dot(q,q.yzx+33.33); return frac((q.x+q.y)*q.z); }
            float ns(float2 p){ float2 i=floor(p),f=frac(p); f=f*f*(3-2*f); return lerp(lerp(h(i),h(i+float2(1,0)),f.x),lerp(h(i+float2(0,1)),h(i+1),f.x),f.y); }
            half4 frag(V i):SV_Target
            {
                float2 s=i.p.xy; float y=i.u.y; float a=_ScreenParams.x/_ScreenParams.y; float2 uv=float2(s.x/_ScreenParams.y,y);
                float3 c = y<.76 ? lerp(_K_SkyLow.rgb,_K_SkyMid.rgb,smoothstep(.42,.76,y)) : lerp(_K_SkyMid.rgb,_K_SkyTop.rgb,smoothstep(.76,1.02,y));
                float st=h(floor(s)); float tw=.6+.4*sin(_Time.y*2+st*900); c+=step(.9982,st)*tw*smoothstep(.45,.9,y)*float3(.8,.9,1.2);
                float2 m=uv-float2(a*.77,.80); float r=length(m); float disc=step(r,.085); float crat=step(.62,ns(m*42+5))*.22+step(.7,ns(m*21+9))*.18;
                c=lerp(c,float3(1.25,1.12,1.0)*(1-crat)*(.82+.18*smoothstep(-.08,.08,m.y+m.x)),disc); c+=float3(.35,.22,.5)*exp(-max(r-.085,0)*9)*(1-disc)*.55;
                float cl=ns(float2(uv.x*2.2+_Time.y*.012,y*7))*.6+ns(float2(uv.x*5+_Time.y*.02,y*15))*.4; float band=smoothstep(.52,.72,cl)*smoothstep(.25,.5,y)*smoothstep(1.05,.7,y);
                c=lerp(c,_K_SkyLow.rgb*.75+float3(.05,.03,.1),band*.55);
                c+=_K_Flashy*float3(.5,.55,.9)*(.3+band);
                return half4(c,1);
            }
            ENDHLSL
        }
    }
}
