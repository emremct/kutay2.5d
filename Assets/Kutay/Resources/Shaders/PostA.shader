// Before bloom: wet surfaces mirror the picture itself, and every shape gets a one pixel outline.
Shader "Kutay/PostA"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" } ZWrite Off ZTest Always Cull Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment frag
            #pragma target 3.5
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            TEXTURE2D_X(_CameraNormalsTexture);
            float4 _K_SkyLow; float _K_Outline;
            float raw(float2 u){ return SampleSceneDepth(u); }
            float lin(float2 u){ return LinearEyeDepth(raw(u),_ZBufferParams); }
            float4 nrm(float2 u){ return SAMPLE_TEXTURE2D_X_LOD(_CameraNormalsTexture,sampler_PointClamp,u,0); }
            float3 scene(float2 u){ return SAMPLE_TEXTURE2D_X_LOD(_BlitTexture,sampler_PointClamp,u,0).rgb; }
            float hh(float2 p){ float3 q=frac(p.xyx*.1031); q+=dot(q,q.yzx+33.33); return frac((q.x+q.y)*q.z); }
            float3 worldAt(float2 u,float d){ 
                #if !UNITY_REVERSED_Z
                d=lerp(UNITY_NEAR_CLIP_VALUE,1,d);
                #endif
                return ComputeWorldSpacePosition(u,d,UNITY_MATRIX_I_VP); }
            half4 frag(Varyings i):SV_Target
            {
                float2 u=i.texcoord, px=1/_ScreenParams.xy; float3 c=scene(u); float d0=raw(u), d=LinearEyeDepth(d0,_ZBufferParams); float4 n=nrm(u);
                if(d>400) return half4(c,1);
                if(n.a>.05 && n.y>.6)
                {
                    float3 P=worldAt(u,d0), Vd=normalize(P-GetCameraPositionWS());
                    float2 cell=floor(P.xz*float2(9,5)); float rip=sin(P.x*3.1+_Time.y*1.7)*.5+sin(P.z*4.3-_Time.y*2.3+P.x)*.5;
                    float drop=hh(cell+floor(_Time.y*7+hh(cell)*7)*17)>.97?1:0;
                    float3 N=normalize(n.xyz+float3(rip*.012+(hh(cell*1.7)-.5)*.02,0,drop*.07)); float3 R=reflect(Vd,N); R.y=abs(R.y);
                    float3 hit=_K_SkyLow.rgb*.55; float got=0, st=.16; float3 q=P+R*.05;
                    for(int k=0;k<26;k++){ q+=R*st; st*=1.19; float4 h=mul(UNITY_MATRIX_VP,float4(q,1)); float2 v=h.xy/h.w*.5+.5;
                        #if UNITY_UV_STARTS_AT_TOP
                        v.y=1-v.y;
                        #endif
                        if(v.x<0||v.x>1||v.y<0||v.y>1) break; float sd=lin(v), rd=h.w; if(sd<rd-.02 && rd-sd<st*1.6+.35){ hit=scene(v); got=1; break; } if(k==25){ hit=scene(v)*.8; } }
                    float fr=pow(1-saturate(-dot(Vd,N)),3); float w=n.a*saturate(.25+fr*.95); float pud=smoothstep(.35,.6,hh(floor(P.xz*.0)+3)*.0+.5+.5*sin(P.x*.9+sin(P.z*1.3)*1.7)); w*=lerp(.55,1,pud);
                    c=lerp(c,min(hit,3.5)*.85+c*.25,w);
                }
                float2 o[4]={float2(px.x,0),float2(-px.x,0),float2(0,px.y),float2(0,-px.y)}; float de=0, ne=0;
                for(int k=0;k<4;k++){ float dn=lin(u+o[k]); float4 nn=nrm(u+o[k]); de=max(de,(min(dn,400)-d)); if(abs(dn-d)<.35) ne=max(ne,saturate(1-dot(nn.xyz,n.xyz)-.25)*step(nn.y+nn.x*.3-nn.z*.2,n.y+n.x*.3-n.z*.2)); }
                float glow=n.a<-.5?1:0; float edge=smoothstep(.12,.3,de)*(1-glow)*_K_Outline; 
                c*=lerp(1,.22,edge); c*=1+ne*.7*(1-edge)*(1-glow);
                return half4(c,1);
            }
            ENDHLSL
        }
    }
}
