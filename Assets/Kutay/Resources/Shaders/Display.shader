// Puts the small picture on the screen: sharp pixel edges at any window size, moved by less than a pixel so scrolling stays smooth.
Shader "Kutay/Display"
{
    Properties { _MainTex ("t", 2D) = "black" {} }
    SubShader
    {
        Tags { "Queue"="Transparent" } ZWrite Off ZTest Always Cull Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex v
            #pragma fragment f
            #pragma target 3.0
            #include "UnityCG.cginc"
            sampler2D _MainTex; float4 _MainTex_TexelSize; 
            struct A{ float4 p:POSITION; float2 u:TEXCOORD0; }; struct V{ float4 p:SV_POSITION; float2 u:TEXCOORD0; };
            V v(A i){ V o; o.p=UnityObjectToClipPos(i.p); o.u=i.u; return o; }
            half4 f(V i):SV_Target { float2 x=i.u*_MainTex_TexelSize.zw, s=floor(x-.5)+.5, w=max(fwidth(x),1e-4), d=x-s; d=saturate((d-.5)/w+.5); return half4(tex2D(_MainTex,(s+d)*_MainTex_TexelSize.xy).rgb,1); }
            ENDHLSL
        }
    }
}
