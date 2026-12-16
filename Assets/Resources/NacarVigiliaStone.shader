Shader "Nacar/VigiliaStone"
{
    Properties
    {
        _MainTex ("Mineral", 2D) = "white" {}
        _BumpMap ("Relief", 2D) = "bump" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _Glossiness ("Smoothness", Range(0,1)) = .38
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 250
        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows
        #pragma target 3.0
        sampler2D _MainTex;
        sampler2D _BumpMap;
        fixed4 _Color;
        half _Glossiness;
        struct Input { float3 worldPos; };
        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            float2 uv=IN.worldPos.xz*.42;
            fixed3 mineral=tex2D(_MainTex,uv).rgb;
            fixed3 broad=tex2D(_MainTex,uv*.173+float2(.31,.67)).rgb;
            o.Albedo=mineral*_Color.rgb*lerp(.72,1.19,broad.r);
            o.Normal=UnpackScaleNormal(tex2D(_BumpMap,uv),.8);
            o.Metallic=.08;
            o.Smoothness=_Glossiness;
            o.Occlusion=1;
        }
        ENDCG
    }
    FallBack "Standard"
}
