Shader "Nacar/RegionalSky"
{
    Properties
    {
        _MainTex ("Panorama", 2D) = "gray" {}
        _Yaw ("Yaw in degrees", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float _Yaw;
            struct appdata { float4 vertex : POSITION; };
            struct v2f { float4 position : SV_POSITION; float3 direction : TEXCOORD0; };
            v2f vert(appdata v)
            {
                v2f o;
                o.position = UnityObjectToClipPos(v.vertex);
                o.direction = v.vertex.xyz;
                return o;
            }
            fixed4 frag(v2f i) : SV_Target
            {
                float3 d = normalize(i.direction);
                float u = atan2(d.x, d.z) * 0.159154943 + 0.5 + _Yaw * 0.002777778;
                float v = asin(clamp(d.y, -1.0, 1.0)) * 0.318309886 + 0.5;
                return fixed4(tex2D(_MainTex, float2(u, v)).rgb, 1);
            }
            ENDCG
        }
    }
    Fallback Off
}
