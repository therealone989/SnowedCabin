Shader "Custom/GradientSkybox"
{
    Properties
    {
        _SkyTint ("Sky Color", Color) = (0.2, 0.3, 0.5, 1)
        _HorizonColor ("Horizon Color", Color) = (0.1, 0.15, 0.2, 1)
        _GroundColor ("Ground Color", Color) = (0.05, 0.08, 0.1, 1)
        _Exposure ("Exposure", Float) = 1
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Background"
            "RenderType" = "Background"
            "PreviewType" = "Skybox"
        }

        Cull Off
        ZWrite Off

        Pass
        {
            CGPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            float4 _SkyTint;
            float4 _HorizonColor;
            float4 _GroundColor;
            float _Exposure;

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float3 direction : TEXCOORD0;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.direction = v.vertex.xyz;
                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                float height = normalize(i.direction).y;

                float3 skyColor = lerp(
                    _HorizonColor.rgb,
                    _SkyTint.rgb * _Exposure,
                    saturate(height)
                );

                float3 groundColor = lerp(
                    _HorizonColor.rgb,
                    _GroundColor.rgb,
                    saturate(-height)
                );

                float3 finalColor = height >= 0
                    ? skyColor
                    : groundColor;

                return float4(finalColor, 1);
            }

            ENDCG
        }
    }

    Fallback Off
}