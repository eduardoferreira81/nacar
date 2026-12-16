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
            float2 uv=IN.worldPos.xz*.34;
            fixed3 mineral=tex2D(_MainTex,uv).rgb;
            fixed3 broad=tex2D(_MainTex,uv*.173+float2(.31,.67)).rgb;
            o.Albedo=mineral*_Color.rgb*lerp(.85,1.12,broad.r);
            o.Normal=UnpackScaleNormal(tex2D(_BumpMap,uv),.55);
            o.Metallic=.035;
            o.Smoothness=saturate(_Glossiness+(mineral.r-.6)*.28);
            o.Occlusion=1;
        }
        ENDCG
    }
    FallBack "Standard"
}
