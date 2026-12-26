// One shader for almost everything. Vertex colour = paint, uv0.x = how much it glows, uv0.y = how wet it is.
Shader "Kutay/PixelLit"
{
    Properties
    {
        _Glow ("Glow", Float) = 1
        _Rim ("Rim light", Float) = 0.15
        _Flash ("Hit flash", Range(0,1)) = 0
        _FlashColor ("Flash colour", Color) = (1,1,1,1)
        _Lift ("Ambient lift", Float) = 1
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float _Glow, _Rim, _Flash, _Lift; float4 _FlashColor;
        CBUFFER_END
        #define MAXL 32
        float4 _KL_Pos[MAXL]; float4 _KL_Col[MAXL]; float _KL_Count;
        float4 _K_AmbTop, _K_AmbMid, _K_AmbLow, _K_Fog; float4 _K_FogParams; // near, far, max
        struct A { float4 p:POSITION; float3 n:NORMAL; float4 c:COLOR; float2 u:TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
        struct V { float4 p:SV_POSITION; float3 w:TEXCOORD0; float3 n:TEXCOORD1; float4 c:COLOR; float2 u:TEXCOORD2; };
        V vert(A i){ V o; UNITY_SETUP_INSTANCE_ID(i); o.w=TransformObjectToWorld(i.p.xyz); o.p=TransformWorldToHClip(o.w); o.n=TransformObjectToWorldNormal(i.n); o.c=float4(pow(abs(i.c.rgb),2.2),i.c.a); o.u=i.u; return o; }
        ENDHLSL
        Pass
        {
            Name "Lit" Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            half4 frag(V i):SV_Target
            {
                float3 N=normalize(i.n), Vd=normalize(GetCameraPositionWS()-i.w), alb=i.c.rgb;
                float3 amb = N.y>0 ? lerp(_K_AmbMid.rgb,_K_AmbTop.rgb,N.y) : lerp(_K_AmbMid.rgb,_K_AmbLow.rgb,-N.y);
                float3 lit = amb*_Lift;
                Light m = GetMainLight(TransformWorldToShadowCoord(i.w));
                lit += m.color*saturate(dot(N,m.direction))*m.shadowAttenuation;
                int cnt=(int)_KL_Count;
                for(int k=0;k<MAXL;k++){ if(k>=cnt) break; float3 d=_KL_Pos[k].xyz-i.w; float q=dot(d,d)*_KL_Pos[k].w; if(q<1){ float a=(1-q); a*=a; float3 L=d*rsqrt(max(dot(d,d),1e-4)); lit+=_KL_Col[k].rgb*a*saturate(dot(N,L)*0.65+0.35); } }
                float rim = pow(1-saturate(dot(N,Vd)),3)*_Rim*(0.35+0.65*saturate(N.y*0.5+0.6));
                float3 col = alb*lit + rim*(_K_AmbTop.rgb*3+alb*0.6);
                col += alb*i.u.x*_Glow;
                float z=saturate((i.w.z-_K_FogParams.x)/(_K_FogParams.y-_K_FogParams.x))*_K_FogParams.z;
                z=max(z, saturate((_K_FogParams.w-i.w.y)*0.11)*0.8*(1-saturate(i.u.x)));
                col=lerp(col,_K_Fog.rgb,z);
                col=lerp(col,_FlashColor.rgb*2,_Flash);
                return half4(col,1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster" Tags { "LightMode"="ShadowCaster" } ColorMask 0
            HLSLPROGRAM
            #pragma vertex sv
            #pragma fragment sf
            #pragma target 3.5
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection;
            float4 sv(A i):SV_POSITION { float3 w=TransformObjectToWorld(i.p.xyz), n=TransformObjectToWorldNormal(i.n); float4 p=TransformWorldToHClip(ApplyShadowBias(w,n,_LightDirection)); return ApplyShadowClamping(p); }
            half4 sf():SV_Target { return 0; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly" Tags { "LightMode"="DepthOnly" } ColorMask R
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment f
            #pragma target 3.5
            half4 f(V i):SV_Target { return 0; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthNormals" Tags { "LightMode"="DepthNormals" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment f
            #pragma target 3.5
            half4 f(V i):SV_Target { return half4(normalize(i.n), i.u.x>0.4 ? -1 : i.u.y); }
            ENDHLSL
        }
    }
}
