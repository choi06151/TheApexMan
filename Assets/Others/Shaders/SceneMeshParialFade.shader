Shader "URP/SceneMesh_Masked"
{
    Properties
    {
        _CutterCenter("Cutter Center", Vector) = (0, 0, 0, 0)
        _CutterSize("Cutter Size", Vector) = (1, 1, 1, 0)
        _FadeSmooth("Fade Smoothness", Float) = 0.2
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" }
        LOD 200

        Pass
        {
            Name "UniversalForward"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 worldPos : TEXCOORD0;
            };

            float3 _CutterCenter;
            float3 _CutterSize;
            float _FadeSmooth;

            Varyings vert(Attributes v)
            {
                Varyings o;
                float3 world = TransformObjectToWorld(v.positionOS.xyz);
                o.worldPos = world;
                o.positionHCS = TransformWorldToHClip(world);
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                float3 halfSize = _CutterSize * 0.5;
                float3 local = abs(i.worldPos - _CutterCenter);

                float fadeX = smoothstep(halfSize.x, halfSize.x - _FadeSmooth, local.x);
                float fadeY = smoothstep(halfSize.y, halfSize.y - _FadeSmooth, local.y);
                float fadeZ = smoothstep(halfSize.z, halfSize.z - _FadeSmooth, local.z);

                float fade = max(fadeX, max(fadeY, fadeZ));
                if (fade <= 0.01)
                    discard;

                return float4(0, 0, 0, fade);
            }
            ENDHLSL
        }
    }
}