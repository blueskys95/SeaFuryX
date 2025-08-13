Shader "Custom/SimpleWaterShader"
{
    Properties
    {
        _Color ("Color", Color) = (1,1,1,1)
        _MainTex ("Albedo (RGB)", 2D) = "white" {}
        _NormalMap ("Normal Map", 2D) = "bump" {}
        _Glossiness ("Smoothness", Range(0,1)) = 0.5
        _Metallic ("Metallic", Range(0,1)) = 0.0
        _Transparency ("Transparency", Range(0,1)) = 0.5
        _NormalOscillationSpeed ("Normal Oscillation Speed", Range(0,1)) = 0.5
        _NormalOscillationStrength ("Normal Oscillation Strength", Range(0,1)) = 0.5
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent"}
        LOD 100

        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off

        CGPROGRAM
        #pragma surface surf Standard specular alpha
        #pragma target 2.0

        sampler2D _MainTex;
        sampler2D _NormalMap;

        struct Input
        {
            float2 uv_MainTex;
            float2 uv_NormalMap;
        };

        half _Glossiness;
        half _Metallic;
        fixed4 _Color;
        half _Transparency;
        half _NormalOscillationSpeed;
        half _NormalOscillationStrength;

        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            fixed4 c = tex2D (_MainTex, IN.uv_MainTex) * _Color;
            o.Albedo = c.rgb;
            o.Metallic = _Metallic;
            o.Smoothness = _Glossiness;
            o.Alpha = c.a * _Transparency;

            float2 uvNormal = IN.uv_NormalMap;
            uvNormal.x += sin(_Time.y * _NormalOscillationSpeed) * _NormalOscillationStrength;
            fixed4 normalColor = tex2D(_NormalMap, uvNormal);
            o.Normal = UnpackNormal(normalColor);
        }


        ENDCG
    }
    FallBack "Diffuse"
}
