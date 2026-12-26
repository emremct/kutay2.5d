// After bloom: ordered dither, then every pixel becomes the nearest of the game's 56 colours.
Shader "Kutay/PostB"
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
            TEXTURE3D(_K_Pal); SAMPLER(sampler_K_Pal); float _K_Dither, _K_Hurt, _K_Slow, _K_Fade; float2 _K_PixOff;
            float bayer(float2 p){ p=floor(p); float2 a=fmod(p,2), b=fmod(floor(p/2),2), c=fmod(floor(p/4),2); return (fmod(a.x*2+a.y*3,4)*16+fmod(b.x*2+b.y*3,4)*4+fmod(c.x*2+c.y*3,4))/64; }
            half4 frag(Varyings i):SV_Target
            {
                float3 c=SAMPLE_TEXTURE2D_X_LOD(_BlitTexture,sampler_PointClamp,i.texcoord,0).rgb; c=LinearToSRGB(saturate(c));
                float2 q=i.texcoord-.5; float vg=dot(q,q); c*=1-vg*.55;
                float g=dot(c,float3(.3,.59,.11)); c=lerp(c,lerp(g.xxx,c,.45)*float3(.82,1.0,1.22),_K_Slow*.75);
                c=lerp(c,float3(.72,.05,.16),saturate(vg*2.6-.25)*_K_Hurt);
                float b=bayer(i.texcoord*_ScreenParams.xy+_K_PixOff); c*=1-_K_Fade; 
                c+=(b-.5)*_K_Dither; c=SAMPLE_TEXTURE3D_LOD(_K_Pal,sampler_K_Pal,saturate(c)*(31.0/32)+.5/32,0).rgb;
                return half4(SRGBToLinear(c),1);
            }
            ENDHLSL
        }
    }
}
