Shader "Custom/Water"
{
    Properties
    {
        _MainTex("Water Texture", 2D) = "white" {}
        _NormalMap("Normal Map", 2D) = "bump" {}
        _WaveSpeed("Wave Speed", Float) = 1.0
        _WaveHeight("Wave Height", Float) = 0.1
        _WaveFrequency("Wave Frequency", Float) = 1.0
        _DistortionStrength("Distortion Strength", Range(0,0.1)) = 0.05
        _Alpha("Alpha", Range(0,1)) = 0.5
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType"="Transparent" }
        GrabPass{ }

        CGPROGRAM
        #pragma surface surf Standard vertex:vert alpha:fade

        sampler2D _MainTex;
        sampler2D _NormalMap;
        sampler2D _GrabTexture;
        float _WaveSpeed;
        float _WaveHeight;
        float _WaveFrequency;
        float _DistortionStrength;
        float _Alpha;

        struct Input
        {
            float2 uv_MainTex;
            float2 uv_NormalMap;
            float4 screenPos;
        };

        void vert(inout appdata_full v)
        {
            float wave = sin(_Time.y * _WaveSpeed + v.vertex.x * _WaveFrequency) * _WaveHeight;
            v.vertex.y += wave;
        }

        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            float2 grabUV = IN.screenPos.xy / IN.screenPos.w;
            grabUV.y = 1.0 - grabUV.y;

            float3 normal = UnpackNormal(tex2D(_NormalMap, IN.uv_NormalMap));
            grabUV += normal.xy * _DistortionStrength;
            // grabUV += sin(grabUV * 20.0 + _Time.y) * _DistortionStrength;

            fixed4 waterColor = tex2D(_MainTex, IN.uv_MainTex);
            fixed4 background = tex2D(_GrabTexture, grabUV);
            
            o.Albedo = lerp(waterColor.rgb, background.rgb, 0.5);
            o.Alpha = _Alpha;
        }
        ENDCG
    }
    FallBack "Transparent/Diffuse"
}
