// Far buildings: a box whose windows are decided by a hash. Vertex colour = wall, uv0 = (seed, share of lit windows).
Shader "Kutay/City"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry+100" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            float4 _K_Fog; float4 _K_FogParams; float4 _K_SkyLow;
            struct A { float4 p:POSITION; float3 n:NORMAL; float4 c:COLOR; float2 u:TEXCOORD0; };
            struct V { float4 p:SV_POSITION; float3 w:TEXCOORD0; float3 n:TEXCOORD1; float4 c:COLOR; float2 u:TEXCOORD2; };
            V vert(A i){ V o; o.w=TransformObjectToWorld(i.p.xyz); o.p=TransformWorldToHClip(o.w); o.n=TransformObjectToWorldNormal(i.n); o.c=float4(pow(abs(i.c.rgb),2.2),i.c.a); o.u=i.u; return o; }
            float h(float3 p){ p=frac(p*float3(.1031,.1030,.0973)); p+=dot(p,p.yxz+33.33); return frac((p.x+p.y)*p.z); }
            half4 frag(V i):SV_Target
            {
                float seed=i.u.x, d=saturate((i.w.z-20)/190);
                float2 q = abs(i.n.x)>.5 ? float2(i.w.z,i.w.y) : float2(i.w.x,i.w.y);
                float2 g=float2(1.7,2.3)*(1+d*1.1); float2 cell=floor(q/g+seed*7), f=frac(q/g+seed*7);
                float3 col=i.c.rgb*(abs(i.n.x)>.5?0.55:1)*(i.n.y>.5?1.5:1);
                float r=h(float3(cell,seed*91)), floorOn=h(float3(cell.y,seed*13,5));
                float win=step(.3,f.x)*step(f.x,.72)*step(.3,f.y)*step(f.y,.7)*step(abs(i.n.y),.5);
                float on=step(r,i.u.y*(floorOn>.75?2.2:1));
                float t=h(float3(cell.yx,seed*37)); float tw=step(.985,h(float3(cell,floor(_Time.y*1.3+r*20))))*.9;
                float3 wc = t<.55?float3(1.6,.95,.4): t<.75?float3(.45,1.2,1.7): t<.9?float3(1.7,.35,1.0):float3(1.5,1.5,1.3);
                col=lerp(col,col*.45,win); col+=win*on*(1-tw)*wc*(.2+.26*frac(r*57))*lerp(1,.8,d);
                float fog=saturate(.42+d*.75); float low=saturate((6-i.w.y)*.035);
                col=lerp(col,lerp(_K_Fog.rgb,_K_SkyLow.rgb,d*.8),saturate(fog*.72+low*.55));
                return half4(col,1);
            }
            ENDHLSL
        }
    }
}
