/// NOTE: This shader is designed to work with Premultiplied Alpha enabled.
/// Set OVRManager.eyeFovPremultipliedAlphaModeEnabled = true.

Shader "Oculus/SelectivePassthrough_Inverted"
{
    Properties
    {
        _MainTex("Mask Texture", 2D) = "white" {}
        _Inflation("Inflation", float) = 0
        _InvertedAlpha("Inverted Alpha", float) = 1

        [Header(DepthTest)]
        [Enum(UnityEngine.Rendering.CompareFunction)] _ZTest("ZTest", Float) = 4 // LessEqual
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" }
        LOD 100

        Pass
        {
            ZWrite Off
            ZTest[_ZTest]
            BlendOp Add
            Blend Zero SrcAlpha

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float3 normal : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float _Inflation;
            float _InvertedAlpha;

            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_OUTPUT(v2f, o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);

                o.vertex = UnityObjectToClipPos(v.vertex + v.normal * _Inflation);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv);
                
                // ⛔ 반전: 밝은 부분이 가상 → 어두운 부분이 현실
                float alpha = lerp(1 - col.r, col.r, _InvertedAlpha);

                // 가상 공간이 보이는 부분만 alpha 유지
                return float4(0, 0, 0, alpha); // RGB는 필요 없고, alpha만 사용
            }
            ENDCG
        }
    }
}
