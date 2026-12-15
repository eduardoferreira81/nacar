Shader "Hidden/Nacar/BattleGrade"
{
    Properties { _MainTex ("Source", 2D) = "white" {} }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
            float4 _MainTex_TexelSize;
            float _Strength;
            float _Warmth;
            float _FocusDistance;
            float _FocusStrength;
            float luminance(float3 c) { return dot(c, float3(.299,.587,.114)); }
            fixed4 frag(v2f_img i) : SV_Target
            {
                float2 uv=i.uv;
                float3 c=tex2D(_MainTex,uv).rgb;
                // Only the world camera is processed. Keep the focal plane sharp.
                if(_FocusStrength>0.001)
                {
                    float2 depthUV=uv;
                    #if UNITY_UV_STARTS_AT_TOP
                    if(_MainTex_TexelSize.y<0) depthUV.y=1-depthUV.y;
                    #endif
                    float depth=LinearEyeDepth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture,depthUV));
                    float blur=saturate((abs(depth-_FocusDistance)-1.8)/7.0)*_FocusStrength;
                    float2 radius=abs(_MainTex_TexelSize.xy)*3.5*blur;
                    float3 soft=tex2D(_MainTex,uv+radius).rgb+tex2D(_MainTex,uv-radius).rgb+
                        tex2D(_MainTex,uv+float2(radius.x,-radius.y)).rgb+
                        tex2D(_MainTex,uv+float2(-radius.x,radius.y)).rgb;
                    c=lerp(c,soft*.25,blur*.7);
                }
                // Limit edge smoothing to high-contrast boundaries.
                float2 px=abs(_MainTex_TexelSize.xy);
                float3 n=tex2D(_MainTex,uv+float2(0,px.y)).rgb;
                float3 s=tex2D(_MainTex,uv-float2(0,px.y)).rgb;
                float3 e=tex2D(_MainTex,uv+float2(px.x,0)).rgb;
                float3 w=tex2D(_MainTex,uv-float2(px.x,0)).rgb;
                float edge=max(max(luminance(n),luminance(s)),max(luminance(e),luminance(w))) -
                           min(min(luminance(n),luminance(s)),min(luminance(e),luminance(w)));
                c=lerp(c,(n+s+e+w)*.25,smoothstep(.18,.65,edge)*.22*_Strength);
                float l=luminance(c);
                float3 graded=lerp(l.xxx,c,1.065);
                graded*=lerp(float3(.97,1.005,1.035),float3(1.035,1.01,.97),saturate(l)*_Warmth);
                graded=lerp(graded,graded*graded*(3-2*graded),.13);
                float2 d=uv*2-1;
                graded*=1-.105*smoothstep(.32,1.65,dot(d,d));
                return fixed4(lerp(c,saturate(graded),_Strength),1);
            }
            ENDCG
        }
    }
    Fallback Off
}
