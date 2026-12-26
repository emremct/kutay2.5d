Shader "Kutay/Smoke"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent-10" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" } ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct A { float4 p:POSITION; float4 c:COLOR; float2 u:TEXCOORD0; }; struct V { float4 p:SV_POSITION; float4 c:COLOR; float2 u:TEXCOORD0; };
            V vert(A i){ V o; o.p=TransformObjectToHClip(i.p.xyz); o.c=i.c; o.u=i.u; return o; }
            half4 frag(V i):SV_Target { float2 q=i.u*2-1; float r=dot(q,q); clip(1-r); return half4(pow(abs(i.c.rgb),2.2)*(1+.35*q.y),i.c.a*(1-r*.5)); }
            ENDHLSL
        }
    }
}
