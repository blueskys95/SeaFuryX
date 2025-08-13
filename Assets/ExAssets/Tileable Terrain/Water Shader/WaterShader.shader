Shader "Custom/WaterShader"
{
    Properties
    {
        _Color ("Color", Color) = (1,1,1,1)
        _MainTex ("Albedo (RGB)", 2D) = "white" {}
        _NormalMap ("Normal Map", 2D) = "bump" {}
        _NormalSpeed ("Normal Speed", Range(0,1)) = 0.5
        _Glossiness ("Smoothness", Range(0,1)) = 0.5
        _Metallic ("Metallic", Range(0,1)) = 0.0
        _Transparency ("Transparency", Range(0,1)) = 0.5
        _Depth ("Depth", Range(0,1)) = 0.5
        _ShallowColor ("Shallow Color", Color) = (0,1,0,1)
        _DeepColor ("Deep Color", Color) = (0,0,1,1)
        _WaveSpeed ("Wave Speed", Range(0,10)) = 0.5
        _WaveScale ("Wave Scale", Range(0,1)) = 0.1
        _AlbedoSpeed ("Albedo Speed", Range(0,1)) = 0.5
        _ShadowStart ("Shadow Start Distance", Range(0, 50)) = 10
        _ShadowEnd ("Shadow End Distance", Range(0, 50)) = 20
        _EdgeColor ("Edge Color", Color) = (1,0,0,1)
        _EdgeStrength ("Edge Strength", Range(0,1)) = 0.5
        _EdgeToggle ("Edge Toggle", Range(0,1)) = 1
        _CausticTex ("Caustic Texture", 2D) = "white" {}
        _CausticSpeed ("Caustic Speed", Range(0,1)) = 0.5
        _CausticOscillationSpeed ("Caustic Oscillation Speed", Range(0,10)) = 2.0
        _CausticOscillationStrength ("Caustic Oscillation Strength", Range(0,1)) = 0.5

    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent"}
        LOD 200

        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off

        CGPROGRAM
        #pragma surface surf Standard specular alpha vertex:vert
        #pragma target 3.0

        sampler2D _MainTex;
        sampler2D _NormalMap;
        sampler2D _CameraDepthTexture;
        sampler2D _CausticTex;

        struct Input
        {
            float2 uv_MainTex;
            float2 uv_NormalMap;
            float4 screenPos;
            float3 worldPos;
            float3 viewDir;
        };

        half _Glossiness;
        half _Metallic;
        fixed4 _Color;
        half _Transparency;
        half _Depth;
        fixed4 _ShallowColor;
        fixed4 _DeepColor;
        half _WaveSpeed;
        half _WaveScale;
        half _NormalSpeed;
        half _AlbedoSpeed;
        float _ShadowStart;
        float _ShadowEnd;
        fixed4 _EdgeColor;
        half _EdgeStrength;
        half _EdgeToggle;
        half _CausticSpeed;
        half _CausticOscillationSpeed;
        half _CausticOscillationStrength;


        void vert (inout appdata_full v, out Input o)
        {
            v.vertex.y += sin(_Time.y * _WaveSpeed + v.vertex.x + v.vertex.z) * _WaveScale;
            o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
            o.uv_MainTex = v.texcoord.xy;
            o.uv_NormalMap = v.texcoord.xy;
            o.screenPos = ComputeScreenPos(v.vertex);
            o.viewDir = normalize(_WorldSpaceCameraPos - o.worldPos);
        }

        half smootherstep(half edge0, half edge1, half x)
        {
            x = saturate((x - edge0) / (edge1 - edge0));
            return x * x * (3 - 2 * x);
        }


        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            float2 uv = IN.uv_MainTex;
            uv.x += _Time.y * _AlbedoSpeed;
            uv.y += sin(_Time.y * _AlbedoSpeed) * _WaveScale;

            fixed4 c = tex2D (_MainTex, uv) * _Color;
            o.Albedo = c.rgb;
            o.Metallic = _Metallic;
            o.Smoothness = _Glossiness;
            o.Alpha = c.a * _Transparency * (1 - _Depth);

            float2 uvNormal = IN.uv_NormalMap;
            uvNormal.x += _Time.y * _NormalSpeed;
            fixed4 normalColor = tex2D(_NormalMap, uvNormal);
            o.Normal = UnpackNormal(normalColor);

            float distance = length(_WorldSpaceCameraPos - IN.worldPos);
            float shadowStrength = saturate((distance - _ShadowStart) / (_ShadowEnd - _ShadowStart));
            o.Albedo = lerp(o.Albedo, float3(0, 0, 0), shadowStrength);

            // Calculate the depth of the pixel in the water.
            float depth = LinearEyeDepth(IN.screenPos.z) / _Depth;

            // Interpolate between the shallow and deep colors based on the depth.
            fixed4 depthColor = lerp(_ShallowColor, _DeepColor, depth);

            // Multiply the albedo by the depth color.
            o.Albedo *= depthColor.rgb;

            if (_EdgeToggle > 0.5)
            {
                float fresnel = pow(1.0 - max(dot(IN.viewDir, o.Normal), 0.0), 2.0);
                o.Emission = _EdgeColor.rgb * fresnel * _EdgeStrength;
            }

            float2 uvCaustic = IN.uv_MainTex;
            half t = smootherstep(0, 1, cos(_Time.y * _CausticSpeed * _CausticOscillationSpeed) * 0.5 + 0.5);
            uvCaustic.x += t * _CausticOscillationStrength;
            uvCaustic.y += (1 - t) * _CausticOscillationStrength;

            fixed4 causticColor = tex2D(_CausticTex, uvCaustic);

            o.Albedo += causticColor.rgb;
        }

        ENDCG
    }
    FallBack "Diffuse"
}
