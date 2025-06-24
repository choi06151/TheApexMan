Shader "Hologram_Advanced"
{
	Properties
	{
		[NoScaleOffset]_Texture_Map_1("Texture Map 1", 2D) = "white" {}
		_Texture_Map_Color_1("Texture Map Color 1", Color) = (1, 0, 0, 0)
		_Texture_Map_1_Tiling("Texture Map 1 Tiling", Vector) = (1, 1, 0, 0)
		[NoScaleOffset]_Texture_Map_2("Texture Map 2", 2D) = "black" {}
		_Texture_Map_2_Color("Texture Map 2 Color", Color) = (0, 0, 0, 0)
		_Texture_Map_2_Tiling("Texture Map 2 Tiling", Vector) = (1, 1, 0, 0)
		_Fresnel_Power("Fresnel Power", Float) = 1
		_Fresnel_Edge_1("Fresnel Edge 1", Float) = 0.3
		_Fresnel_Edge_2("Fresnel Edge 2", Float) = 1
		_Transparency("Transparency", Range(0, 1)) = 0.1
		_Wipe_Dissolve("Wipe/Dissolve", Float) = 100
		[NoScaleOffset]_Noise_Map_1("Noise Map 1", 2D) = "white" {}
		_N_Map_1_Tiling("N Map 1 Tiling", Float) = 10
		_N_Map_1_Scroll_Speed("N Map 1 Scroll Speed", Float) = 1
		[NoScaleOffset]_Noise_Map_2("Noise Map 2", 2D) = "white" {}
		_N_Map_2_Tiling("N Map 2 Tiling", Float) = 10
		_N_Map_2_Scroll_Speed("N Map 2 Scroll Speed", Float) = 1
		_Noise_Maps_Brightness("Noise Maps  Brightness", Range(-0.5, 1)) = 0.25
		_Grain_Amount("Grain Amount", Float) = 500
		_Grain_On_Off("Grain On/Off", Range(0, 1)) = 0
		_Flicker_Amount("Flicker Amount", Range(0, 1)) = 0
		_Wobble_Amplitude("Wobble Amplitude", Float) = 0.5
		_Wobble_Frequency("Wobble Frequency", Range(0, 1)) = 0.5
		_Wobble_Band_Scale("Wobble Band Scale", Range(0.01, 2)) = 0.1
		_Wobble_Scroll_Speed("Wobble Scroll Speed", Range(-1, 1)) = 0.1
		[ToggleUI]_Wobble_Visualize_On_Off("Wobble Visualize On/Off", Float) = 0
		_Seed("Seed", Float) = 0
		[HideInInspector]_QueueOffset("_QueueOffset", Float) = 0
		[HideInInspector]_QueueControl("_QueueControl", Float) = -1
		[HideInInspector][NoScaleOffset]unity_Lightmaps("unity_Lightmaps", 2DArray) = "" {}
		[HideInInspector][NoScaleOffset]unity_LightmapsInd("unity_LightmapsInd", 2DArray) = "" {}
		[HideInInspector][NoScaleOffset]unity_ShadowMasks("unity_ShadowMasks", 2DArray) = "" {}
	}
		SubShader
	{
		Tags
		{
			"RenderPipeline" = "UniversalPipeline"
			"RenderType" = "Transparent"
			"UniversalMaterialType" = "Lit"
			"Queue" = "Transparent"
			"DisableBatching" = "False"
			"ShaderGraphShader" = "true"
			"ShaderGraphTargetId" = "UniversalLitSubTarget"
		}
		Pass
		{
			Name "Universal Forward"
			Tags
			{
				"LightMode" = "UniversalForward"
			}

		// Render State
		Cull Back
		Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
		ZTest LEqual
		ZWrite Off

		// Debug
		// <None>

		// --------------------------------------------------
		// Pass

		HLSLPROGRAM

		// Pragmas
		#pragma target 2.0
		#pragma multi_compile_instancing
		#pragma multi_compile_fog
		#pragma instancing_options renderinglayer
		#pragma vertex vert
		#pragma fragment frag

		// Keywords
		#pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
		#pragma multi_compile _ LIGHTMAP_ON
		#pragma multi_compile _ DYNAMICLIGHTMAP_ON
		#pragma multi_compile _ DIRLIGHTMAP_COMBINED
		#pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
		#pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
		#pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
		#pragma multi_compile_fragment _ _REFLECTION_PROBE_BLENDING
		#pragma multi_compile_fragment _ _REFLECTION_PROBE_BOX_PROJECTION
		#pragma multi_compile_fragment _ _SHADOWS_SOFT
		#pragma multi_compile_fragment _ _SHADOWS_SOFT_LOW
		#pragma multi_compile_fragment _ _SHADOWS_SOFT_MEDIUM
		#pragma multi_compile_fragment _ _SHADOWS_SOFT_HIGH
		#pragma multi_compile _ LIGHTMAP_SHADOW_MIXING
		#pragma multi_compile _ SHADOWS_SHADOWMASK
		#pragma multi_compile_fragment _ _DBUFFER_MRT1 _DBUFFER_MRT2 _DBUFFER_MRT3
		#pragma multi_compile_fragment _ _LIGHT_LAYERS
		#pragma multi_compile_fragment _ DEBUG_DISPLAY
		#pragma multi_compile_fragment _ _LIGHT_COOKIES
		#pragma multi_compile _ _FORWARD_PLUS
		// GraphKeywords: <None>

		// Defines

		#define _NORMALMAP 1
		#define _NORMAL_DROPOFF_TS 1
		#define ATTRIBUTES_NEED_NORMAL
		#define ATTRIBUTES_NEED_TANGENT
		#define ATTRIBUTES_NEED_TEXCOORD0
		#define ATTRIBUTES_NEED_TEXCOORD1
		#define ATTRIBUTES_NEED_TEXCOORD2
		#define VARYINGS_NEED_POSITION_WS
		#define VARYINGS_NEED_NORMAL_WS
		#define VARYINGS_NEED_TANGENT_WS
		#define VARYINGS_NEED_TEXCOORD0
		#define VARYINGS_NEED_FOG_AND_VERTEX_LIGHT
		#define VARYINGS_NEED_SHADOW_COORD
		#define FEATURES_GRAPH_VERTEX
		/* WARNING: $splice Could not find named fragment 'PassInstancing' */
		#define SHADERPASS SHADERPASS_FORWARD
		#define _FOG_FRAGMENT 1
		#define _SURFACE_TYPE_TRANSPARENT 1
		#define _ALPHATEST_ON 1
		#define _RECEIVE_SHADOWS_OFF 1


		// custom interpolator pre-include
		/* WARNING: $splice Could not find named fragment 'sgci_CustomInterpolatorPreInclude' */

		// Includes
		#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"
		#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RenderingLayers.hlsl"
		#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
		#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Texture.hlsl"
		#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
		#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
		#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Input.hlsl"
		#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/TextureStack.hlsl"
		#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
		#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ShaderGraphFunctions.hlsl"
		#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DBuffer.hlsl"
		#include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/ShaderPass.hlsl"

		// --------------------------------------------------
		// Structs and Packing

		// custom interpolators pre packing
		/* WARNING: $splice Could not find named fragment 'CustomInterpolatorPrePacking' */

		struct Attributes
		{
			 float3 positionOS : POSITION;
			 float3 normalOS : NORMAL;
			 float4 tangentOS : TANGENT;
			 float4 uv0 : TEXCOORD0;
			 float4 uv1 : TEXCOORD1;
			 float4 uv2 : TEXCOORD2;
			#if UNITY_ANY_INSTANCING_ENABLED
			 uint instanceID : INSTANCEID_SEMANTIC;
			#endif
		};
		struct Varyings
		{
			 float4 positionCS : SV_POSITION;
			 float3 positionWS;
			 float3 normalWS;
			 float4 tangentWS;
			 float4 texCoord0;
			#if defined(LIGHTMAP_ON)
			 float2 staticLightmapUV;
			#endif
			#if defined(DYNAMICLIGHTMAP_ON)
			 float2 dynamicLightmapUV;
			#endif
			#if !defined(LIGHTMAP_ON)
			 float3 sh;
			#endif
			 float4 fogFactorAndVertexLight;
			#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
			 float4 shadowCoord;
			#endif
			#if UNITY_ANY_INSTANCING_ENABLED
			 uint instanceID : CUSTOM_INSTANCE_ID;
			#endif
			#if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
			 uint stereoTargetEyeIndexAsBlendIdx0 : BLENDINDICES0;
			#endif
			#if (defined(UNITY_STEREO_INSTANCING_ENABLED))
			 uint stereoTargetEyeIndexAsRTArrayIdx : SV_RenderTargetArrayIndex;
			#endif
			#if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
			 FRONT_FACE_TYPE cullFace : FRONT_FACE_SEMANTIC;
			#endif
		};
		struct SurfaceDescriptionInputs
		{
			 float3 WorldSpaceNormal;
			 float3 TangentSpaceNormal;
			 float3 WorldSpaceViewDirection;
			 float3 ObjectSpacePosition;
			 float3 WorldSpacePosition;
			 float4 uv0;
			 float3 TimeParameters;
		};
		struct VertexDescriptionInputs
		{
			 float3 ObjectSpaceNormal;
			 float3 ObjectSpaceTangent;
			 float3 ObjectSpacePosition;
			 float3 WorldSpacePosition;
			 float3 TimeParameters;
		};
		struct PackedVaryings
		{
			 float4 positionCS : SV_POSITION;
			#if defined(LIGHTMAP_ON)
			 float2 staticLightmapUV : INTERP0;
			#endif
			#if defined(DYNAMICLIGHTMAP_ON)
			 float2 dynamicLightmapUV : INTERP1;
			#endif
			#if !defined(LIGHTMAP_ON)
			 float3 sh : INTERP2;
			#endif
			#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
			 float4 shadowCoord : INTERP3;
			#endif
			 float4 tangentWS : INTERP4;
			 float4 texCoord0 : INTERP5;
			 float4 fogFactorAndVertexLight : INTERP6;
			 float3 positionWS : INTERP7;
			 float3 normalWS : INTERP8;
			#if UNITY_ANY_INSTANCING_ENABLED
			 uint instanceID : CUSTOM_INSTANCE_ID;
			#endif
			#if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
			 uint stereoTargetEyeIndexAsBlendIdx0 : BLENDINDICES0;
			#endif
			#if (defined(UNITY_STEREO_INSTANCING_ENABLED))
			 uint stereoTargetEyeIndexAsRTArrayIdx : SV_RenderTargetArrayIndex;
			#endif
			#if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
			 FRONT_FACE_TYPE cullFace : FRONT_FACE_SEMANTIC;
			#endif
		};

		PackedVaryings PackVaryings(Varyings input)
		{
			PackedVaryings output;
			ZERO_INITIALIZE(PackedVaryings, output);
			output.positionCS = input.positionCS;
			#if defined(LIGHTMAP_ON)
			output.staticLightmapUV = input.staticLightmapUV;
			#endif
			#if defined(DYNAMICLIGHTMAP_ON)
			output.dynamicLightmapUV = input.dynamicLightmapUV;
			#endif
			#if !defined(LIGHTMAP_ON)
			output.sh = input.sh;
			#endif
			#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
			output.shadowCoord = input.shadowCoord;
			#endif
			output.tangentWS.xyzw = input.tangentWS;
			output.texCoord0.xyzw = input.texCoord0;
			output.fogFactorAndVertexLight.xyzw = input.fogFactorAndVertexLight;
			output.positionWS.xyz = input.positionWS;
			output.normalWS.xyz = input.normalWS;
			#if UNITY_ANY_INSTANCING_ENABLED
			output.instanceID = input.instanceID;
			#endif
			#if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
			output.stereoTargetEyeIndexAsBlendIdx0 = input.stereoTargetEyeIndexAsBlendIdx0;
			#endif
			#if (defined(UNITY_STEREO_INSTANCING_ENABLED))
			output.stereoTargetEyeIndexAsRTArrayIdx = input.stereoTargetEyeIndexAsRTArrayIdx;
			#endif
			#if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
			output.cullFace = input.cullFace;
			#endif
			return output;
		}

		Varyings UnpackVaryings(PackedVaryings input)
		{
			Varyings output;
			output.positionCS = input.positionCS;
			#if defined(LIGHTMAP_ON)
			output.staticLightmapUV = input.staticLightmapUV;
			#endif
			#if defined(DYNAMICLIGHTMAP_ON)
			output.dynamicLightmapUV = input.dynamicLightmapUV;
			#endif
			#if !defined(LIGHTMAP_ON)
			output.sh = input.sh;
			#endif
			#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
			output.shadowCoord = input.shadowCoord;
			#endif
			output.tangentWS = input.tangentWS.xyzw;
			output.texCoord0 = input.texCoord0.xyzw;
			output.fogFactorAndVertexLight = input.fogFactorAndVertexLight.xyzw;
			output.positionWS = input.positionWS.xyz;
			output.normalWS = input.normalWS.xyz;
			#if UNITY_ANY_INSTANCING_ENABLED
			output.instanceID = input.instanceID;
			#endif
			#if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
			output.stereoTargetEyeIndexAsBlendIdx0 = input.stereoTargetEyeIndexAsBlendIdx0;
			#endif
			#if (defined(UNITY_STEREO_INSTANCING_ENABLED))
			output.stereoTargetEyeIndexAsRTArrayIdx = input.stereoTargetEyeIndexAsRTArrayIdx;
			#endif
			#if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
			output.cullFace = input.cullFace;
			#endif
			return output;
		}


		// --------------------------------------------------
		// Graph

		// Graph Properties
		CBUFFER_START(UnityPerMaterial)
		float4 _Texture_Map_Color_1;
		float _Fresnel_Power;
		float _Fresnel_Edge_2;
		float _Fresnel_Edge_1;
		float2 _Texture_Map_1_Tiling;
		float _Transparency;
		float _N_Map_2_Scroll_Speed;
		float _N_Map_1_Scroll_Speed;
		float _N_Map_2_Tiling;
		float _N_Map_1_Tiling;
		float _Noise_Maps_Brightness;
		float _Seed;
		float4 _Noise_Map_1_TexelSize;
		float4 _Noise_Map_2_TexelSize;
		float4 _Texture_Map_1_TexelSize;
		float _Grain_Amount;
		float _Grain_On_Off;
		float _Wobble_Amplitude;
		float _Wobble_Frequency;
		float _Wobble_Band_Scale;
		float _Wobble_Scroll_Speed;
		float _Flicker_Amount;
		float _Wobble_Visualize_On_Off;
		float _Wipe_Dissolve;
		float4 _Texture_Map_2_TexelSize;
		float4 _Texture_Map_2_Color;
		float2 _Texture_Map_2_Tiling;
		CBUFFER_END


			// Object and Global properties
			SAMPLER(SamplerState_Linear_Repeat);
			TEXTURE2D(_Noise_Map_1);
			SAMPLER(sampler_Noise_Map_1);
			TEXTURE2D(_Noise_Map_2);
			SAMPLER(sampler_Noise_Map_2);
			TEXTURE2D(_Texture_Map_1);
			SAMPLER(sampler_Texture_Map_1);
			TEXTURE2D(_Texture_Map_2);
			SAMPLER(sampler_Texture_Map_2);

			// Graph Includes
			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Hashes.hlsl"

			// -- Property used by ScenePickingPass
			#ifdef SCENEPICKINGPASS
			float4 _SelectionID;
			#endif

			// -- Properties used by SceneSelectionPass
			#ifdef SCENESELECTIONPASS
			int _ObjectId;
			int _PassValue;
			#endif

			// Graph Functions

			void Unity_Multiply_float_float(float A, float B, out float Out)
			{
				Out = A * B;
			}

			void Unity_TilingAndOffset_float(float2 UV, float2 Tiling, float2 Offset, out float2 Out)
			{
				Out = UV * Tiling + Offset;
			}

			float Unity_SimpleNoise_ValueNoise_Deterministic_float(float2 uv)
			{
				float2 i = floor(uv);
				float2 f = frac(uv);
				f = f * f * (3.0 - 2.0 * f);
				uv = abs(frac(uv) - 0.5);
				float2 c0 = i + float2(0.0, 0.0);
				float2 c1 = i + float2(1.0, 0.0);
				float2 c2 = i + float2(0.0, 1.0);
				float2 c3 = i + float2(1.0, 1.0);
				float r0; Hash_Tchou_2_1_float(c0, r0);
				float r1; Hash_Tchou_2_1_float(c1, r1);
				float r2; Hash_Tchou_2_1_float(c2, r2);
				float r3; Hash_Tchou_2_1_float(c3, r3);
				float bottomOfGrid = lerp(r0, r1, f.x);
				float topOfGrid = lerp(r2, r3, f.x);
				float t = lerp(bottomOfGrid, topOfGrid, f.y);
				return t;
			}

			void Unity_SimpleNoise_Deterministic_float(float2 UV, float Scale, out float Out)
			{
				float freq, amp;
				Out = 0.0f;
				freq = pow(2.0, float(0));
				amp = pow(0.5, float(3 - 0));
				Out += Unity_SimpleNoise_ValueNoise_Deterministic_float(float2(UV.xy*(Scale / freq)))*amp;
				freq = pow(2.0, float(1));
				amp = pow(0.5, float(3 - 1));
				Out += Unity_SimpleNoise_ValueNoise_Deterministic_float(float2(UV.xy*(Scale / freq)))*amp;
				freq = pow(2.0, float(2));
				amp = pow(0.5, float(3 - 2));
				Out += Unity_SimpleNoise_ValueNoise_Deterministic_float(float2(UV.xy*(Scale / freq)))*amp;
			}

			void Unity_OneMinus_float(float In, out float Out)
			{
				Out = 1 - In;
			}

			void Unity_Round_float(float In, out float Out)
			{
				Out = round(In);
			}

			void Unity_Add_float(float A, float B, out float Out)
			{
				Out = A + B;
			}

			void Unity_RandomRange_float(float2 Seed, float Min, float Max, out float Out)
			{
				 float randomno = frac(sin(dot(Seed, float2(12.9898, 78.233)))*43758.5453);
				 Out = lerp(Min, Max, randomno);
			}

			void Unity_Step_float(float Edge, float In, out float Out)
			{
				Out = step(Edge, In);
			}

			void Unity_Smoothstep_float(float Edge1, float Edge2, float In, out float Out)
			{
				Out = smoothstep(Edge1, Edge2, In);
			}

			void Unity_Add_float3(float3 A, float3 B, out float3 Out)
			{
				Out = A + B;
			}

			void Unity_Divide_float(float A, float B, out float Out)
			{
				Out = A / B;
			}

			float2 Unity_GradientNoise_Deterministic_Dir_float(float2 p)
			{
				float x; Hash_Tchou_2_1_float(p, x);
				return normalize(float2(x - floor(x + 0.5), abs(x) - 0.5));
			}

			void Unity_GradientNoise_Deterministic_float(float2 UV, float3 Scale, out float Out)
			{
				float2 p = UV * Scale.xy;
				float2 ip = floor(p);
				float2 fp = frac(p);
				float d00 = dot(Unity_GradientNoise_Deterministic_Dir_float(ip), fp);
				float d01 = dot(Unity_GradientNoise_Deterministic_Dir_float(ip + float2(0, 1)), fp - float2(0, 1));
				float d10 = dot(Unity_GradientNoise_Deterministic_Dir_float(ip + float2(1, 0)), fp - float2(1, 0));
				float d11 = dot(Unity_GradientNoise_Deterministic_Dir_float(ip + float2(1, 1)), fp - float2(1, 1));
				fp = fp * fp * fp * (fp * (fp * 6 - 15) + 10);
				Out = lerp(lerp(d00, d01, fp.y), lerp(d10, d11, fp.y), fp.x) + 0.5;
			}

			void Unity_Lerp_float(float A, float B, float T, out float Out)
			{
				Out = lerp(A, B, T);
			}

			void Unity_FresnelEffect_float(float3 Normal, float3 ViewDir, float Power, out float Out)
			{
				Out = pow((1.0 - saturate(dot(normalize(Normal), normalize(ViewDir)))), Power);
			}

			void Unity_Multiply_float4_float4(float4 A, float4 B, out float4 Out)
			{
				Out = A * B;
			}

			void Unity_Add_float4(float4 A, float4 B, out float4 Out)
			{
				Out = A + B;
			}

			void Unity_Branch_float4(float Predicate, float4 True, float4 False, out float4 Out)
			{
				Out = Predicate ? True : False;
			}

			void Unity_Branch_float(float Predicate, float True, float False, out float Out)
			{
				Out = Predicate ? True : False;
			}

			void Unity_Subtract_float(float A, float B, out float Out)
			{
				Out = A - B;
			}

			float2 Unity_GradientNoise_LegacyMod_Dir_float(float2 p)
			{
				float x; Hash_LegacyMod_2_1_float(p, x);
				return normalize(float2(x - floor(x + 0.5), abs(x) - 0.5));
			}

			void Unity_GradientNoise_LegacyMod_float(float2 UV, float3 Scale, out float Out)
			{
				float2 p = UV * Scale.xy;
				float2 ip = floor(p);
				float2 fp = frac(p);
				float d00 = dot(Unity_GradientNoise_LegacyMod_Dir_float(ip), fp);
				float d01 = dot(Unity_GradientNoise_LegacyMod_Dir_float(ip + float2(0, 1)), fp - float2(0, 1));
				float d10 = dot(Unity_GradientNoise_LegacyMod_Dir_float(ip + float2(1, 0)), fp - float2(1, 0));
				float d11 = dot(Unity_GradientNoise_LegacyMod_Dir_float(ip + float2(1, 1)), fp - float2(1, 1));
				fp = fp * fp * fp * (fp * (fp * 6 - 15) + 10);
				Out = lerp(lerp(d00, d01, fp.y), lerp(d10, d11, fp.y), fp.x) + 0.5;
			}

			float2 Unity_Voronoi_RandomVector_LegacySine_float(float2 UV, float offset)
			{
				Hash_LegacySine_2_2_float(UV, UV);
				return float2(sin(UV.y * offset), cos(UV.x * offset)) * 0.5 + 0.5;
			}

			void Unity_Voronoi_LegacySine_float(float2 UV, float AngleOffset, float CellDensity, out float Out, out float Cells)
			{
				float2 g = floor(UV * CellDensity);
				float2 f = frac(UV * CellDensity);
				float t = 8.0;
				float3 res = float3(8.0, 0.0, 0.0);
				for (int y = -1; y <= 1; y++)
				{
					for (int x = -1; x <= 1; x++)
					{
						float2 lattice = float2(x, y);
						float2 offset = Unity_Voronoi_RandomVector_LegacySine_float(lattice + g, AngleOffset);
						float d = distance(lattice + offset, f);
						if (d < res.x)
						{
							res = float3(d, offset.x, offset.y);
							Out = res.x;
							Cells = res.y;
						}
					}
				}
			}

			// Custom interpolators pre vertex
			/* WARNING: $splice Could not find named fragment 'CustomInterpolatorPreVertex' */

			// Graph Vertex
			struct VertexDescription
			{
				float3 Position;
				float3 Normal;
				float3 Tangent;
			};

			VertexDescription VertexDescriptionFunction(VertexDescriptionInputs IN)
			{
				VertexDescription description = (VertexDescription)0;
				float3 _Transform_97a7a47d62834f51bce7bb57e4568bcd_Out_1_Vector3;
				_Transform_97a7a47d62834f51bce7bb57e4568bcd_Out_1_Vector3 = TransformObjectToWorld(IN.ObjectSpacePosition.xyz);
				float _Split_ab64d63b462d45ff9ba8e21e2bfed801_R_1_Float = IN.WorldSpacePosition[0];
				float _Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float = IN.WorldSpacePosition[1];
				float _Split_ab64d63b462d45ff9ba8e21e2bfed801_B_3_Float = IN.WorldSpacePosition[2];
				float _Split_ab64d63b462d45ff9ba8e21e2bfed801_A_4_Float = 0;
				float _Property_4196d712f0d84401a2a222fbaf2816be_Out_0_Float = _Wobble_Scroll_Speed;
				float _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float;
				Unity_Multiply_float_float(_Property_4196d712f0d84401a2a222fbaf2816be_Out_0_Float, IN.TimeParameters.x, _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float);
				float2 _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2 = float2(0, _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float);
				float2 _TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2;
				Unity_TilingAndOffset_float((_Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float.xx), float2 (1, 1), _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2, _TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2);
				float _SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float;
				Unity_SimpleNoise_Deterministic_float(_TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2, 20.9, _SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float);
				float _Property_93609b34044b44a39a99f8ef79624113_Out_0_Float = _Wobble_Frequency;
				float _OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float;
				Unity_OneMinus_float(_Property_93609b34044b44a39a99f8ef79624113_Out_0_Float, _OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float);
				float _Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float;
				Unity_Multiply_float_float(IN.TimeParameters.x, 1, _Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float);
				float _Round_8fbf770481d44249b358d82b72722eea_Out_1_Float;
				Unity_Round_float(_Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float, _Round_8fbf770481d44249b358d82b72722eea_Out_1_Float);
				float _Property_a92e3287f75149d38c13f1507fa9ff78_Out_0_Float = _Seed;
				float _Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float;
				Unity_Add_float(_Round_8fbf770481d44249b358d82b72722eea_Out_1_Float, _Property_a92e3287f75149d38c13f1507fa9ff78_Out_0_Float, _Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float);
				float _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float;
				Unity_RandomRange_float((_Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float.xx), 0, 1, _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float);
				float _Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float;
				Unity_Step_float(_OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float, _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float, _Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float);
				float _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float;
				Unity_RandomRange_float((_Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float.xx), 1, 2, _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float);
				float _Property_7e300af1ea7e4f24893ad39051b75a7a_Out_0_Float = _Wobble_Band_Scale;
				float2 _Vector2_1d52929f671a482d92631710dd020ac4_Out_0_Vector2 = float2(0.01, _Property_7e300af1ea7e4f24893ad39051b75a7a_Out_0_Float);
				float2 _TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2;
				Unity_TilingAndOffset_float((_Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float.xx), _Vector2_1d52929f671a482d92631710dd020ac4_Out_0_Vector2, _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2, _TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2);
				float _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float;
				Unity_SimpleNoise_Deterministic_float(_TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2, 50, _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float);
				float _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float;
				Unity_Smoothstep_float(0.5, _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float, _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float, _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float);
				float _Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float;
				Unity_Multiply_float_float(_Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float, _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float, _Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float);
				float _Property_07b525a3b50c454e80e6b9e346b83007_Out_0_Float = _Wobble_Amplitude;
				float _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float;
				Unity_Multiply_float_float(_Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float, _Property_07b525a3b50c454e80e6b9e346b83007_Out_0_Float, _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float);
				float _Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float;
				Unity_Multiply_float_float(_SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float, _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float, _Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float);
				float3 _Vector3_62608343b31842c7a84766a9cd193ee4_Out_0_Vector3 = float3(_Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float, 0, 0);
				float3 _Add_c05962f78b564cbc92db709209da5698_Out_2_Vector3;
				Unity_Add_float3(_Transform_97a7a47d62834f51bce7bb57e4568bcd_Out_1_Vector3, _Vector3_62608343b31842c7a84766a9cd193ee4_Out_0_Vector3, _Add_c05962f78b564cbc92db709209da5698_Out_2_Vector3);
				float3 _Transform_2c4386bf724944b4a6e78d142f57478d_Out_1_Vector3;
				_Transform_2c4386bf724944b4a6e78d142f57478d_Out_1_Vector3 = TransformWorldToObject(_Add_c05962f78b564cbc92db709209da5698_Out_2_Vector3.xyz);
				description.Position = _Transform_2c4386bf724944b4a6e78d142f57478d_Out_1_Vector3;
				description.Normal = IN.ObjectSpaceNormal;
				description.Tangent = IN.ObjectSpaceTangent;
				return description;
			}

			// Custom interpolators, pre surface
			#ifdef FEATURES_GRAPH_VERTEX
			Varyings CustomInterpolatorPassThroughFunc(inout Varyings output, VertexDescription input)
			{
			return output;
			}
			#define CUSTOMINTERPOLATOR_VARYPASSTHROUGH_FUNC
			#endif

			// Graph Pixel
			struct SurfaceDescription
			{
				float3 BaseColor;
				float3 NormalTS;
				float3 Emission;
				float Metallic;
				float Smoothness;
				float Occlusion;
				float Alpha;
				float AlphaClipThreshold;
			};

			SurfaceDescription SurfaceDescriptionFunction(SurfaceDescriptionInputs IN)
			{
				SurfaceDescription surface = (SurfaceDescription)0;
				float _Property_1fba972cb5a841a0a2d65ae292208962_Out_0_Boolean = _Wobble_Visualize_On_Off;
				float _Split_ab64d63b462d45ff9ba8e21e2bfed801_R_1_Float = IN.WorldSpacePosition[0];
				float _Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float = IN.WorldSpacePosition[1];
				float _Split_ab64d63b462d45ff9ba8e21e2bfed801_B_3_Float = IN.WorldSpacePosition[2];
				float _Split_ab64d63b462d45ff9ba8e21e2bfed801_A_4_Float = 0;
				float _Property_4196d712f0d84401a2a222fbaf2816be_Out_0_Float = _Wobble_Scroll_Speed;
				float _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float;
				Unity_Multiply_float_float(_Property_4196d712f0d84401a2a222fbaf2816be_Out_0_Float, IN.TimeParameters.x, _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float);
				float2 _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2 = float2(0, _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float);
				float2 _TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2;
				Unity_TilingAndOffset_float((_Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float.xx), float2 (1, 1), _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2, _TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2);
				float _SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float;
				Unity_SimpleNoise_Deterministic_float(_TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2, 20.9, _SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float);
				float _Property_93609b34044b44a39a99f8ef79624113_Out_0_Float = _Wobble_Frequency;
				float _OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float;
				Unity_OneMinus_float(_Property_93609b34044b44a39a99f8ef79624113_Out_0_Float, _OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float);
				float _Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float;
				Unity_Multiply_float_float(IN.TimeParameters.x, 1, _Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float);
				float _Round_8fbf770481d44249b358d82b72722eea_Out_1_Float;
				Unity_Round_float(_Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float, _Round_8fbf770481d44249b358d82b72722eea_Out_1_Float);
				float _Property_a92e3287f75149d38c13f1507fa9ff78_Out_0_Float = _Seed;
				float _Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float;
				Unity_Add_float(_Round_8fbf770481d44249b358d82b72722eea_Out_1_Float, _Property_a92e3287f75149d38c13f1507fa9ff78_Out_0_Float, _Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float);
				float _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float;
				Unity_RandomRange_float((_Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float.xx), 0, 1, _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float);
				float _Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float;
				Unity_Step_float(_OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float, _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float, _Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float);
				float _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float;
				Unity_RandomRange_float((_Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float.xx), 1, 2, _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float);
				float _Property_7e300af1ea7e4f24893ad39051b75a7a_Out_0_Float = _Wobble_Band_Scale;
				float2 _Vector2_1d52929f671a482d92631710dd020ac4_Out_0_Vector2 = float2(0.01, _Property_7e300af1ea7e4f24893ad39051b75a7a_Out_0_Float);
				float2 _TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2;
				Unity_TilingAndOffset_float((_Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float.xx), _Vector2_1d52929f671a482d92631710dd020ac4_Out_0_Vector2, _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2, _TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2);
				float _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float;
				Unity_SimpleNoise_Deterministic_float(_TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2, 50, _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float);
				float _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float;
				Unity_Smoothstep_float(0.5, _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float, _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float, _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float);
				float _Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float;
				Unity_Multiply_float_float(_Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float, _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float, _Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float);
				float _Property_07b525a3b50c454e80e6b9e346b83007_Out_0_Float = _Wobble_Amplitude;
				float _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float;
				Unity_Multiply_float_float(_Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float, _Property_07b525a3b50c454e80e6b9e346b83007_Out_0_Float, _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float);
				float _Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float;
				Unity_Multiply_float_float(_SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float, _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float, _Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float);
				float _Divide_46754b0f158442d69da1f787c87766eb_Out_2_Float;
				Unity_Divide_float(IN.TimeParameters.x, 20, _Divide_46754b0f158442d69da1f787c87766eb_Out_2_Float);
				float _RandomRange_edc3d7d9b1fc49ea9d96a076eab5db9f_Out_3_Float;
				Unity_RandomRange_float((_Divide_46754b0f158442d69da1f787c87766eb_Out_2_Float.xx), 0, 1, _RandomRange_edc3d7d9b1fc49ea9d96a076eab5db9f_Out_3_Float);
				float2 _TilingAndOffset_995637a3263f49a6af6e8b43c6716e6e_Out_3_Vector2;
				Unity_TilingAndOffset_float(IN.uv0.xy, float2 (1, 1), (_RandomRange_edc3d7d9b1fc49ea9d96a076eab5db9f_Out_3_Float.xx), _TilingAndOffset_995637a3263f49a6af6e8b43c6716e6e_Out_3_Vector2);
				float _Property_bebc2a69cafa4823bfe9d7d64d865043_Out_0_Float = _Grain_Amount;
				float _GradientNoise_84b66d9cb0524d6dae64fb4725dd60a6_Out_2_Float;
				Unity_GradientNoise_Deterministic_float(_TilingAndOffset_995637a3263f49a6af6e8b43c6716e6e_Out_3_Vector2, _Property_bebc2a69cafa4823bfe9d7d64d865043_Out_0_Float, _GradientNoise_84b66d9cb0524d6dae64fb4725dd60a6_Out_2_Float);
				float _Property_c8ad99d0e9874cd69bc8c4f5cab278b7_Out_0_Float = _Grain_On_Off;
				float _Lerp_32d644816434427c93e41fef31af4756_Out_3_Float;
				Unity_Lerp_float(_GradientNoise_84b66d9cb0524d6dae64fb4725dd60a6_Out_2_Float, 1, _Property_c8ad99d0e9874cd69bc8c4f5cab278b7_Out_0_Float, _Lerp_32d644816434427c93e41fef31af4756_Out_3_Float);
				float _FresnelEffect_805b79e06dfc4eb496916ac312fc2981_Out_3_Float;
				Unity_FresnelEffect_float(IN.WorldSpaceNormal, IN.WorldSpaceViewDirection, 0.64, _FresnelEffect_805b79e06dfc4eb496916ac312fc2981_Out_3_Float);
				float _Lerp_7f46c6288e1b4440a81a62cbefb195df_Out_3_Float;
				Unity_Lerp_float(0, _Lerp_32d644816434427c93e41fef31af4756_Out_3_Float, _FresnelEffect_805b79e06dfc4eb496916ac312fc2981_Out_3_Float, _Lerp_7f46c6288e1b4440a81a62cbefb195df_Out_3_Float);
				UnityTexture2D _Property_ba2b111da71a464196ee946fc1f1369a_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_Noise_Map_2);
				float _Split_9b2738c5021240b1bc4939d3a1c41ad6_R_1_Float = IN.WorldSpacePosition[0];
				float _Split_9b2738c5021240b1bc4939d3a1c41ad6_G_2_Float = IN.WorldSpacePosition[1];
				float _Split_9b2738c5021240b1bc4939d3a1c41ad6_B_3_Float = IN.WorldSpacePosition[2];
				float _Split_9b2738c5021240b1bc4939d3a1c41ad6_A_4_Float = 0;
				float _Property_fa403a3b9b764e7aa67cf52873e23808_Out_0_Float = _N_Map_2_Tiling;
				float2 _Vector2_e9b74cc150794387ab839f69a68e955d_Out_0_Vector2 = float2(0, _Property_fa403a3b9b764e7aa67cf52873e23808_Out_0_Float);
				float _Property_27f86a2cfec14c77814eb86a30b18968_Out_0_Float = _N_Map_2_Scroll_Speed;
				float _Multiply_59c5cf5a56584ebe86dc6e7fd88772ea_Out_2_Float;
				Unity_Multiply_float_float(_Property_27f86a2cfec14c77814eb86a30b18968_Out_0_Float, IN.TimeParameters.x, _Multiply_59c5cf5a56584ebe86dc6e7fd88772ea_Out_2_Float);
				float2 _Vector2_7b881a01793f4787a6a3e78254857d4a_Out_0_Vector2 = float2(0, _Multiply_59c5cf5a56584ebe86dc6e7fd88772ea_Out_2_Float);
				float2 _TilingAndOffset_5296f7f66b7e45aeaeaf32fa98788c95_Out_3_Vector2;
				Unity_TilingAndOffset_float((_Split_9b2738c5021240b1bc4939d3a1c41ad6_G_2_Float.xx), _Vector2_e9b74cc150794387ab839f69a68e955d_Out_0_Vector2, _Vector2_7b881a01793f4787a6a3e78254857d4a_Out_0_Vector2, _TilingAndOffset_5296f7f66b7e45aeaeaf32fa98788c95_Out_3_Vector2);
				float4 _SampleTexture2D_3652bcb92343445e9adcecc8465cc5f6_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_ba2b111da71a464196ee946fc1f1369a_Out_0_Texture2D.tex, _Property_ba2b111da71a464196ee946fc1f1369a_Out_0_Texture2D.samplerstate, _Property_ba2b111da71a464196ee946fc1f1369a_Out_0_Texture2D.GetTransformedUV(_TilingAndOffset_5296f7f66b7e45aeaeaf32fa98788c95_Out_3_Vector2));
				float _SampleTexture2D_3652bcb92343445e9adcecc8465cc5f6_R_4_Float = _SampleTexture2D_3652bcb92343445e9adcecc8465cc5f6_RGBA_0_Vector4.r;
				float _SampleTexture2D_3652bcb92343445e9adcecc8465cc5f6_G_5_Float = _SampleTexture2D_3652bcb92343445e9adcecc8465cc5f6_RGBA_0_Vector4.g;
				float _SampleTexture2D_3652bcb92343445e9adcecc8465cc5f6_B_6_Float = _SampleTexture2D_3652bcb92343445e9adcecc8465cc5f6_RGBA_0_Vector4.b;
				float _SampleTexture2D_3652bcb92343445e9adcecc8465cc5f6_A_7_Float = _SampleTexture2D_3652bcb92343445e9adcecc8465cc5f6_RGBA_0_Vector4.a;
				float _Property_a7e6b70ea9f74808ab7f28a826f7e42f_Out_0_Float = _Noise_Maps_Brightness;
				float _Multiply_badc46295e2e451ab7f03886ef56ec07_Out_2_Float;
				Unity_Multiply_float_float(_SampleTexture2D_3652bcb92343445e9adcecc8465cc5f6_R_4_Float, _Property_a7e6b70ea9f74808ab7f28a826f7e42f_Out_0_Float, _Multiply_badc46295e2e451ab7f03886ef56ec07_Out_2_Float);
				float4 _Property_12931fcea79c4b5391d7332ab0314e2a_Out_0_Vector4 = _Texture_Map_Color_1;
				float4 _Multiply_b262b00a523f447982eec6e9bc025402_Out_2_Vector4;
				Unity_Multiply_float4_float4((_Multiply_badc46295e2e451ab7f03886ef56ec07_Out_2_Float.xxxx), _Property_12931fcea79c4b5391d7332ab0314e2a_Out_0_Vector4, _Multiply_b262b00a523f447982eec6e9bc025402_Out_2_Vector4);
				UnityTexture2D _Property_0bf0c9c960b741698fe8edde5b5e9cfd_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_Noise_Map_1);
				float _Property_c9c1385252984849987288af1b94d6d8_Out_0_Float = _N_Map_1_Tiling;
				float2 _Vector2_31e2ea0f1e2540458b1d26ced0a1aa67_Out_0_Vector2 = float2(0, _Property_c9c1385252984849987288af1b94d6d8_Out_0_Float);
				float _Property_fd0f9888852f43b9b46dd6a302b3f7cf_Out_0_Float = _N_Map_1_Scroll_Speed;
				float _Multiply_c44822ba65894a3fb19a5f3d04bce382_Out_2_Float;
				Unity_Multiply_float_float(_Property_fd0f9888852f43b9b46dd6a302b3f7cf_Out_0_Float, IN.TimeParameters.x, _Multiply_c44822ba65894a3fb19a5f3d04bce382_Out_2_Float);
				float2 _Vector2_b646d6c0be4a45c1817b72eaf690186d_Out_0_Vector2 = float2(0, _Multiply_c44822ba65894a3fb19a5f3d04bce382_Out_2_Float);
				float2 _TilingAndOffset_6fef1c6ae7da4979a08ef8e9f12cef40_Out_3_Vector2;
				Unity_TilingAndOffset_float((_Split_9b2738c5021240b1bc4939d3a1c41ad6_G_2_Float.xx), _Vector2_31e2ea0f1e2540458b1d26ced0a1aa67_Out_0_Vector2, _Vector2_b646d6c0be4a45c1817b72eaf690186d_Out_0_Vector2, _TilingAndOffset_6fef1c6ae7da4979a08ef8e9f12cef40_Out_3_Vector2);
				float4 _SampleTexture2D_fb4aadfcae9d41aeab0eee7cef66d493_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_0bf0c9c960b741698fe8edde5b5e9cfd_Out_0_Texture2D.tex, _Property_0bf0c9c960b741698fe8edde5b5e9cfd_Out_0_Texture2D.samplerstate, _Property_0bf0c9c960b741698fe8edde5b5e9cfd_Out_0_Texture2D.GetTransformedUV(_TilingAndOffset_6fef1c6ae7da4979a08ef8e9f12cef40_Out_3_Vector2));
				float _SampleTexture2D_fb4aadfcae9d41aeab0eee7cef66d493_R_4_Float = _SampleTexture2D_fb4aadfcae9d41aeab0eee7cef66d493_RGBA_0_Vector4.r;
				float _SampleTexture2D_fb4aadfcae9d41aeab0eee7cef66d493_G_5_Float = _SampleTexture2D_fb4aadfcae9d41aeab0eee7cef66d493_RGBA_0_Vector4.g;
				float _SampleTexture2D_fb4aadfcae9d41aeab0eee7cef66d493_B_6_Float = _SampleTexture2D_fb4aadfcae9d41aeab0eee7cef66d493_RGBA_0_Vector4.b;
				float _SampleTexture2D_fb4aadfcae9d41aeab0eee7cef66d493_A_7_Float = _SampleTexture2D_fb4aadfcae9d41aeab0eee7cef66d493_RGBA_0_Vector4.a;
				float _Multiply_387e991d2a374a17a3204007966ed5a5_Out_2_Float;
				Unity_Multiply_float_float(_SampleTexture2D_fb4aadfcae9d41aeab0eee7cef66d493_R_4_Float, _Property_a7e6b70ea9f74808ab7f28a826f7e42f_Out_0_Float, _Multiply_387e991d2a374a17a3204007966ed5a5_Out_2_Float);
				float4 _Multiply_05676679294e4083b75672c764b44dda_Out_2_Vector4;
				Unity_Multiply_float4_float4((_Multiply_387e991d2a374a17a3204007966ed5a5_Out_2_Float.xxxx), _Property_12931fcea79c4b5391d7332ab0314e2a_Out_0_Vector4, _Multiply_05676679294e4083b75672c764b44dda_Out_2_Vector4);
				float _Property_a4d8ec16e7424c64a0d9e78ef3f4dcd9_Out_0_Float = _Flicker_Amount;
				float _Add_6d55d36dea5046c4b027d6302734c700_Out_2_Float;
				Unity_Add_float(IN.TimeParameters.x, _Property_a92e3287f75149d38c13f1507fa9ff78_Out_0_Float, _Add_6d55d36dea5046c4b027d6302734c700_Out_2_Float);
				float _RandomRange_4606508e03fb4784bab814f9740658cc_Out_3_Float;
				Unity_RandomRange_float((_Add_6d55d36dea5046c4b027d6302734c700_Out_2_Float.xx), 0.71, 1, _RandomRange_4606508e03fb4784bab814f9740658cc_Out_3_Float);
				float _Smoothstep_9c4f5d53523943fdbdac30cc6167e869_Out_3_Float;
				Unity_Smoothstep_float(_Property_a4d8ec16e7424c64a0d9e78ef3f4dcd9_Out_0_Float, 0.8, _RandomRange_4606508e03fb4784bab814f9740658cc_Out_3_Float, _Smoothstep_9c4f5d53523943fdbdac30cc6167e869_Out_3_Float);
				UnityTexture2D _Property_7ce7b7d32d4f464e80577f790e73a6e8_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_Texture_Map_1);
				float2 _Property_0164ba548364494693305df68fbd39c6_Out_0_Vector2 = _Texture_Map_1_Tiling;
				float2 _TilingAndOffset_93572b19c45b4c1aaeaeffe038ba7175_Out_3_Vector2;
				Unity_TilingAndOffset_float(IN.uv0.xy, _Property_0164ba548364494693305df68fbd39c6_Out_0_Vector2, float2 (0, 0), _TilingAndOffset_93572b19c45b4c1aaeaeffe038ba7175_Out_3_Vector2);
				float4 _SampleTexture2D_f24de36418984c66bc1d39f86062c44b_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_7ce7b7d32d4f464e80577f790e73a6e8_Out_0_Texture2D.tex, _Property_7ce7b7d32d4f464e80577f790e73a6e8_Out_0_Texture2D.samplerstate, _Property_7ce7b7d32d4f464e80577f790e73a6e8_Out_0_Texture2D.GetTransformedUV(_TilingAndOffset_93572b19c45b4c1aaeaeffe038ba7175_Out_3_Vector2));
				float _SampleTexture2D_f24de36418984c66bc1d39f86062c44b_R_4_Float = _SampleTexture2D_f24de36418984c66bc1d39f86062c44b_RGBA_0_Vector4.r;
				float _SampleTexture2D_f24de36418984c66bc1d39f86062c44b_G_5_Float = _SampleTexture2D_f24de36418984c66bc1d39f86062c44b_RGBA_0_Vector4.g;
				float _SampleTexture2D_f24de36418984c66bc1d39f86062c44b_B_6_Float = _SampleTexture2D_f24de36418984c66bc1d39f86062c44b_RGBA_0_Vector4.b;
				float _SampleTexture2D_f24de36418984c66bc1d39f86062c44b_A_7_Float = _SampleTexture2D_f24de36418984c66bc1d39f86062c44b_RGBA_0_Vector4.a;
				float _Property_6502ab343a0d46ee8a8439f1ee1e79b8_Out_0_Float = _Transparency;
				float4 _Multiply_1ada4d9f31444d55aaca6e371c177d72_Out_2_Vector4;
				Unity_Multiply_float4_float4(_Property_12931fcea79c4b5391d7332ab0314e2a_Out_0_Vector4, (_Property_6502ab343a0d46ee8a8439f1ee1e79b8_Out_0_Float.xxxx), _Multiply_1ada4d9f31444d55aaca6e371c177d72_Out_2_Vector4);
				float4 _Multiply_47bd62e5382346ef98a457e2808188b1_Out_2_Vector4;
				Unity_Multiply_float4_float4(_SampleTexture2D_f24de36418984c66bc1d39f86062c44b_RGBA_0_Vector4, _Multiply_1ada4d9f31444d55aaca6e371c177d72_Out_2_Vector4, _Multiply_47bd62e5382346ef98a457e2808188b1_Out_2_Vector4);
				float _Property_cb2bc69191784322aaca0af4edc3ca3d_Out_0_Float = _Fresnel_Edge_1;
				float _Property_f6d99a52a63c4052b03695a8e05ecaf6_Out_0_Float = _Fresnel_Edge_2;
				float _Property_4d89683eb65541c6829789be488bca21_Out_0_Float = _Fresnel_Power;
				float _FresnelEffect_c4b19c1720de4609a4209f8748eba013_Out_3_Float;
				Unity_FresnelEffect_float(IN.WorldSpaceNormal, IN.WorldSpaceViewDirection, _Property_4d89683eb65541c6829789be488bca21_Out_0_Float, _FresnelEffect_c4b19c1720de4609a4209f8748eba013_Out_3_Float);
				float _Smoothstep_e28c681423324464be1388d6097ec1b9_Out_3_Float;
				Unity_Smoothstep_float(_Property_cb2bc69191784322aaca0af4edc3ca3d_Out_0_Float, _Property_f6d99a52a63c4052b03695a8e05ecaf6_Out_0_Float, _FresnelEffect_c4b19c1720de4609a4209f8748eba013_Out_3_Float, _Smoothstep_e28c681423324464be1388d6097ec1b9_Out_3_Float);
				float _Multiply_ab98096a081142c5b1c533d7ffb47f2c_Out_2_Float;
				Unity_Multiply_float_float(_Smoothstep_e28c681423324464be1388d6097ec1b9_Out_3_Float, _Property_6502ab343a0d46ee8a8439f1ee1e79b8_Out_0_Float, _Multiply_ab98096a081142c5b1c533d7ffb47f2c_Out_2_Float);
				float4 _Multiply_a04bce4dd1dd411bb7d1ee56dc0fd361_Out_2_Vector4;
				Unity_Multiply_float4_float4(_Property_12931fcea79c4b5391d7332ab0314e2a_Out_0_Vector4, (_Multiply_ab98096a081142c5b1c533d7ffb47f2c_Out_2_Float.xxxx), _Multiply_a04bce4dd1dd411bb7d1ee56dc0fd361_Out_2_Vector4);
				float4 _Add_ac570ecb0bbe4163b97db44465dae186_Out_2_Vector4;
				Unity_Add_float4(_Multiply_47bd62e5382346ef98a457e2808188b1_Out_2_Vector4, _Multiply_a04bce4dd1dd411bb7d1ee56dc0fd361_Out_2_Vector4, _Add_ac570ecb0bbe4163b97db44465dae186_Out_2_Vector4);
				float4 _Add_e24f03605ac34ad48ee78cf1e8436a30_Out_2_Vector4;
				Unity_Add_float4(_Add_ac570ecb0bbe4163b97db44465dae186_Out_2_Vector4, _Multiply_47bd62e5382346ef98a457e2808188b1_Out_2_Vector4, _Add_e24f03605ac34ad48ee78cf1e8436a30_Out_2_Vector4);
				float4 _Multiply_b357451bb29f46828557b7b40bffd9fd_Out_2_Vector4;
				Unity_Multiply_float4_float4((_Smoothstep_9c4f5d53523943fdbdac30cc6167e869_Out_3_Float.xxxx), _Add_e24f03605ac34ad48ee78cf1e8436a30_Out_2_Vector4, _Multiply_b357451bb29f46828557b7b40bffd9fd_Out_2_Vector4);
				float4 _Add_fe935ce735fd433d9a033556f6ea32e3_Out_2_Vector4;
				Unity_Add_float4(_Multiply_05676679294e4083b75672c764b44dda_Out_2_Vector4, _Multiply_b357451bb29f46828557b7b40bffd9fd_Out_2_Vector4, _Add_fe935ce735fd433d9a033556f6ea32e3_Out_2_Vector4);
				float4 _Add_daf05d0e205d44899f841b8b39d8ff51_Out_2_Vector4;
				Unity_Add_float4(_Multiply_b262b00a523f447982eec6e9bc025402_Out_2_Vector4, _Add_fe935ce735fd433d9a033556f6ea32e3_Out_2_Vector4, _Add_daf05d0e205d44899f841b8b39d8ff51_Out_2_Vector4);
				float4 _Multiply_a8faeafa564a4f66a4e42c5f60657d81_Out_2_Vector4;
				Unity_Multiply_float4_float4((_Lerp_7f46c6288e1b4440a81a62cbefb195df_Out_3_Float.xxxx), _Add_daf05d0e205d44899f841b8b39d8ff51_Out_2_Vector4, _Multiply_a8faeafa564a4f66a4e42c5f60657d81_Out_2_Vector4);
				float4 _Add_1f97575118404f2cb734c66908e59cb4_Out_2_Vector4;
				Unity_Add_float4(_Multiply_a8faeafa564a4f66a4e42c5f60657d81_Out_2_Vector4, _Add_daf05d0e205d44899f841b8b39d8ff51_Out_2_Vector4, _Add_1f97575118404f2cb734c66908e59cb4_Out_2_Vector4);
				float4 _Property_0933fbcf34e44cfabe5c8e3e275cde17_Out_0_Vector4 = _Texture_Map_2_Color;
				UnityTexture2D _Property_dada35c57c814dc38ba22cafea574d12_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_Texture_Map_2);
				float2 _Property_6548386a005a425f96f34845229024a7_Out_0_Vector2 = _Texture_Map_2_Tiling;
				float2 _TilingAndOffset_7cad89e959864608b541e79d1bfcbd15_Out_3_Vector2;
				Unity_TilingAndOffset_float(IN.uv0.xy, _Property_6548386a005a425f96f34845229024a7_Out_0_Vector2, float2 (0, 0), _TilingAndOffset_7cad89e959864608b541e79d1bfcbd15_Out_3_Vector2);
				float4 _SampleTexture2D_0648209e0cfa463ab8da8c1a167f278a_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_dada35c57c814dc38ba22cafea574d12_Out_0_Texture2D.tex, _Property_dada35c57c814dc38ba22cafea574d12_Out_0_Texture2D.samplerstate, _Property_dada35c57c814dc38ba22cafea574d12_Out_0_Texture2D.GetTransformedUV(_TilingAndOffset_7cad89e959864608b541e79d1bfcbd15_Out_3_Vector2));
				float _SampleTexture2D_0648209e0cfa463ab8da8c1a167f278a_R_4_Float = _SampleTexture2D_0648209e0cfa463ab8da8c1a167f278a_RGBA_0_Vector4.r;
				float _SampleTexture2D_0648209e0cfa463ab8da8c1a167f278a_G_5_Float = _SampleTexture2D_0648209e0cfa463ab8da8c1a167f278a_RGBA_0_Vector4.g;
				float _SampleTexture2D_0648209e0cfa463ab8da8c1a167f278a_B_6_Float = _SampleTexture2D_0648209e0cfa463ab8da8c1a167f278a_RGBA_0_Vector4.b;
				float _SampleTexture2D_0648209e0cfa463ab8da8c1a167f278a_A_7_Float = _SampleTexture2D_0648209e0cfa463ab8da8c1a167f278a_RGBA_0_Vector4.a;
				float4 _Multiply_23f0284a9a0b4000a2493aef83d30e52_Out_2_Vector4;
				Unity_Multiply_float4_float4(_Property_0933fbcf34e44cfabe5c8e3e275cde17_Out_0_Vector4, _SampleTexture2D_0648209e0cfa463ab8da8c1a167f278a_RGBA_0_Vector4, _Multiply_23f0284a9a0b4000a2493aef83d30e52_Out_2_Vector4);
				float4 _Add_787f31fb08be451e859304ca587a9f4f_Out_2_Vector4;
				Unity_Add_float4(_Add_1f97575118404f2cb734c66908e59cb4_Out_2_Vector4, _Multiply_23f0284a9a0b4000a2493aef83d30e52_Out_2_Vector4, _Add_787f31fb08be451e859304ca587a9f4f_Out_2_Vector4);
				float4 _Branch_84b1eb52593c46a9bef18362e8c83444_Out_3_Vector4;
				Unity_Branch_float4(_Property_1fba972cb5a841a0a2d65ae292208962_Out_0_Boolean, (_Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float.xxxx), _Add_787f31fb08be451e859304ca587a9f4f_Out_2_Vector4, _Branch_84b1eb52593c46a9bef18362e8c83444_Out_3_Vector4);
				float _Branch_33d7e3e7df5b4680aab81c644934bea7_Out_3_Float;
				Unity_Branch_float(_Property_1fba972cb5a841a0a2d65ae292208962_Out_0_Boolean, 1, _Property_6502ab343a0d46ee8a8439f1ee1e79b8_Out_0_Float, _Branch_33d7e3e7df5b4680aab81c644934bea7_Out_3_Float);
				float _Add_0a4f84bff1034b539944421a0027ef76_Out_2_Float;
				Unity_Add_float(_Branch_33d7e3e7df5b4680aab81c644934bea7_Out_3_Float, _Multiply_ab98096a081142c5b1c533d7ffb47f2c_Out_2_Float, _Add_0a4f84bff1034b539944421a0027ef76_Out_2_Float);
				float _Multiply_ac915d0f52644d84a1d3c298034576fd_Out_2_Float;
				Unity_Multiply_float_float(_Smoothstep_9c4f5d53523943fdbdac30cc6167e869_Out_3_Float, _Add_0a4f84bff1034b539944421a0027ef76_Out_2_Float, _Multiply_ac915d0f52644d84a1d3c298034576fd_Out_2_Float);
				float _Subtract_99cec9cf5ed84ec993430a0f4c870c5d_Out_2_Float;
				Unity_Subtract_float(_Multiply_ac915d0f52644d84a1d3c298034576fd_Out_2_Float, _Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float, _Subtract_99cec9cf5ed84ec993430a0f4c870c5d_Out_2_Float);
				float _Multiply_d2171dc2e041426995affe91e4ed7cba_Out_2_Float;
				Unity_Multiply_float_float(_Smoothstep_9c4f5d53523943fdbdac30cc6167e869_Out_3_Float, _Subtract_99cec9cf5ed84ec993430a0f4c870c5d_Out_2_Float, _Multiply_d2171dc2e041426995affe91e4ed7cba_Out_2_Float);
				float _Split_5f0123f7df69460cbb4a691f2399f61d_R_1_Float = IN.ObjectSpacePosition[0];
				float _Split_5f0123f7df69460cbb4a691f2399f61d_G_2_Float = IN.ObjectSpacePosition[1];
				float _Split_5f0123f7df69460cbb4a691f2399f61d_B_3_Float = IN.ObjectSpacePosition[2];
				float _Split_5f0123f7df69460cbb4a691f2399f61d_A_4_Float = 0;
				float _Multiply_3d7fb7cc76f24307878dc56a128a9b3c_Out_2_Float;
				Unity_Multiply_float_float(_Split_5f0123f7df69460cbb4a691f2399f61d_G_2_Float, -1.68, _Multiply_3d7fb7cc76f24307878dc56a128a9b3c_Out_2_Float);
				float _Property_904048cbe9364c8c9cb4172db460411f_Out_0_Float = _Wipe_Dissolve;
				float _Add_4d3c22f05a6b496d9018982fd996b8b4_Out_2_Float;
				Unity_Add_float(_Multiply_3d7fb7cc76f24307878dc56a128a9b3c_Out_2_Float, _Property_904048cbe9364c8c9cb4172db460411f_Out_0_Float, _Add_4d3c22f05a6b496d9018982fd996b8b4_Out_2_Float);
				float _Split_68403094e5c949a8b4eca9b1d0b1adbc_R_1_Float = IN.ObjectSpacePosition[0];
				float _Split_68403094e5c949a8b4eca9b1d0b1adbc_G_2_Float = IN.ObjectSpacePosition[1];
				float _Split_68403094e5c949a8b4eca9b1d0b1adbc_B_3_Float = IN.ObjectSpacePosition[2];
				float _Split_68403094e5c949a8b4eca9b1d0b1adbc_A_4_Float = 0;
				float _Multiply_28e9cbb76cf14704bb473c4cdb599636_Out_2_Float;
				Unity_Multiply_float_float(-0.2, IN.TimeParameters.x, _Multiply_28e9cbb76cf14704bb473c4cdb599636_Out_2_Float);
				float2 _Vector2_8a57a32b27ef4c4e96eaa4bbbf313ab3_Out_0_Vector2 = float2(_Multiply_28e9cbb76cf14704bb473c4cdb599636_Out_2_Float, 1);
				float2 _TilingAndOffset_878eebad1f1b4cd6824ddcc4a95d5eb2_Out_3_Vector2;
				Unity_TilingAndOffset_float((_Split_68403094e5c949a8b4eca9b1d0b1adbc_G_2_Float.xx), float2 (1, 3.77), _Vector2_8a57a32b27ef4c4e96eaa4bbbf313ab3_Out_0_Vector2, _TilingAndOffset_878eebad1f1b4cd6824ddcc4a95d5eb2_Out_3_Vector2);
				float _GradientNoise_0a5102d2d563452aa3a035b66dbc6f33_Out_2_Float;
				Unity_GradientNoise_LegacyMod_float(_TilingAndOffset_878eebad1f1b4cd6824ddcc4a95d5eb2_Out_3_Vector2, 10, _GradientNoise_0a5102d2d563452aa3a035b66dbc6f33_Out_2_Float);
				float _Smoothstep_1431e78ded494596a99506c9da8a3ba6_Out_3_Float;
				Unity_Smoothstep_float(0.45, 1.98, _GradientNoise_0a5102d2d563452aa3a035b66dbc6f33_Out_2_Float, _Smoothstep_1431e78ded494596a99506c9da8a3ba6_Out_3_Float);
				float _Add_8e0e6a1fade64970ae7b6834e7eb811c_Out_2_Float;
				Unity_Add_float(_Add_4d3c22f05a6b496d9018982fd996b8b4_Out_2_Float, _Smoothstep_1431e78ded494596a99506c9da8a3ba6_Out_3_Float, _Add_8e0e6a1fade64970ae7b6834e7eb811c_Out_2_Float);
				float _Split_f24a375efe3c4e8fb63f7e4b9bd5a7a3_R_1_Float = IN.ObjectSpacePosition[0];
				float _Split_f24a375efe3c4e8fb63f7e4b9bd5a7a3_G_2_Float = IN.ObjectSpacePosition[1];
				float _Split_f24a375efe3c4e8fb63f7e4b9bd5a7a3_B_3_Float = IN.ObjectSpacePosition[2];
				float _Split_f24a375efe3c4e8fb63f7e4b9bd5a7a3_A_4_Float = 0;
				float2 _TilingAndOffset_a9253d5576d34f679e28049e332224c0_Out_3_Vector2;
				Unity_TilingAndOffset_float((_Split_f24a375efe3c4e8fb63f7e4b9bd5a7a3_G_2_Float.xx), float2 (1, 1), float2 (0, 0), _TilingAndOffset_a9253d5576d34f679e28049e332224c0_Out_3_Vector2);
				float _Voronoi_da891f6a290043468cd3031772496b84_Out_3_Float;
				float _Voronoi_da891f6a290043468cd3031772496b84_Cells_4_Float;
				Unity_Voronoi_LegacySine_float(_TilingAndOffset_a9253d5576d34f679e28049e332224c0_Out_3_Vector2, 0, 5.76, _Voronoi_da891f6a290043468cd3031772496b84_Out_3_Float, _Voronoi_da891f6a290043468cd3031772496b84_Cells_4_Float);
				float _Smoothstep_fb58a928e4104f0ea19400d22b4f3a08_Out_3_Float;
				Unity_Smoothstep_float(0.52, 0.36, _Voronoi_da891f6a290043468cd3031772496b84_Out_3_Float, _Smoothstep_fb58a928e4104f0ea19400d22b4f3a08_Out_3_Float);
				float _OneMinus_ccb8dc10171b4ac6a5e4cbdc06c7b517_Out_1_Float;
				Unity_OneMinus_float(_Smoothstep_fb58a928e4104f0ea19400d22b4f3a08_Out_3_Float, _OneMinus_ccb8dc10171b4ac6a5e4cbdc06c7b517_Out_1_Float);
				float _Add_d8f4bb42acf04ae68066deb8c9db36ec_Out_2_Float;
				Unity_Add_float(1, _Add_4d3c22f05a6b496d9018982fd996b8b4_Out_2_Float, _Add_d8f4bb42acf04ae68066deb8c9db36ec_Out_2_Float);
				float _Lerp_a5193f77eb664676bd232a1d9b9f6fe9_Out_3_Float;
				Unity_Lerp_float(0, _OneMinus_ccb8dc10171b4ac6a5e4cbdc06c7b517_Out_1_Float, _Add_d8f4bb42acf04ae68066deb8c9db36ec_Out_2_Float, _Lerp_a5193f77eb664676bd232a1d9b9f6fe9_Out_3_Float);
				float _Add_f940bd52cebd456899eef75da13a89e3_Out_2_Float;
				Unity_Add_float(_Add_8e0e6a1fade64970ae7b6834e7eb811c_Out_2_Float, _Lerp_a5193f77eb664676bd232a1d9b9f6fe9_Out_3_Float, _Add_f940bd52cebd456899eef75da13a89e3_Out_2_Float);
				float _Multiply_3fe1333e2a70422a8304793e40917a27_Out_2_Float;
				Unity_Multiply_float_float(_Multiply_d2171dc2e041426995affe91e4ed7cba_Out_2_Float, _Add_f940bd52cebd456899eef75da13a89e3_Out_2_Float, _Multiply_3fe1333e2a70422a8304793e40917a27_Out_2_Float);
				float _OneMinus_866ca5b74db04b618ba1c46121485e21_Out_1_Float;
				Unity_OneMinus_float(_Multiply_3fe1333e2a70422a8304793e40917a27_Out_2_Float, _OneMinus_866ca5b74db04b618ba1c46121485e21_Out_1_Float);
				surface.BaseColor = (_Branch_84b1eb52593c46a9bef18362e8c83444_Out_3_Vector4.xyz);
				surface.NormalTS = IN.TangentSpaceNormal;
				surface.Emission = (_Branch_84b1eb52593c46a9bef18362e8c83444_Out_3_Vector4.xyz);
				surface.Metallic = 0;
				surface.Smoothness = 0;
				surface.Occlusion = 1;
				surface.Alpha = _Multiply_d2171dc2e041426995affe91e4ed7cba_Out_2_Float;
				surface.AlphaClipThreshold = _OneMinus_866ca5b74db04b618ba1c46121485e21_Out_1_Float;
				return surface;
			}

			// --------------------------------------------------
			// Build Graph Inputs
			#ifdef HAVE_VFX_MODIFICATION
			#define VFX_SRP_ATTRIBUTES Attributes
			#define VFX_SRP_VARYINGS Varyings
			#define VFX_SRP_SURFACE_INPUTS SurfaceDescriptionInputs
			#endif
			VertexDescriptionInputs BuildVertexDescriptionInputs(Attributes input)
			{
				VertexDescriptionInputs output;
				ZERO_INITIALIZE(VertexDescriptionInputs, output);

				output.ObjectSpaceNormal = input.normalOS;
				output.ObjectSpaceTangent = input.tangentOS.xyz;
				output.ObjectSpacePosition = input.positionOS;
				output.WorldSpacePosition = TransformObjectToWorld(input.positionOS);
				output.TimeParameters = _TimeParameters.xyz;

				return output;
			}
			SurfaceDescriptionInputs BuildSurfaceDescriptionInputs(Varyings input)
			{
				SurfaceDescriptionInputs output;
				ZERO_INITIALIZE(SurfaceDescriptionInputs, output);

			#ifdef HAVE_VFX_MODIFICATION
			#if VFX_USE_GRAPH_VALUES
				uint instanceActiveIndex = asuint(UNITY_ACCESS_INSTANCED_PROP(PerInstance, _InstanceActiveIndex));
				/* WARNING: $splice Could not find named fragment 'VFXLoadGraphValues' */
			#endif
				/* WARNING: $splice Could not find named fragment 'VFXSetFragInputs' */

			#endif



				// must use interpolated tangent, bitangent and normal before they are normalized in the pixel shader.
				float3 unnormalizedNormalWS = input.normalWS;
				const float renormFactor = 1.0 / length(unnormalizedNormalWS);


				output.WorldSpaceNormal = renormFactor * input.normalWS.xyz;      // we want a unit length Normal Vector node in shader graph
				output.TangentSpaceNormal = float3(0.0f, 0.0f, 1.0f);


				output.WorldSpaceViewDirection = GetWorldSpaceNormalizeViewDir(input.positionWS);
				output.WorldSpacePosition = input.positionWS;
				output.ObjectSpacePosition = TransformWorldToObject(input.positionWS);

				#if UNITY_UV_STARTS_AT_TOP
				#else
				#endif


				output.uv0 = input.texCoord0;
				output.TimeParameters = _TimeParameters.xyz; // This is mainly for LW as HD overwrite this value
			#if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
			#define BUILD_SURFACE_DESCRIPTION_INPUTS_OUTPUT_FACESIGN output.FaceSign =                    IS_FRONT_VFACE(input.cullFace, true, false);
			#else
			#define BUILD_SURFACE_DESCRIPTION_INPUTS_OUTPUT_FACESIGN
			#endif
			#undef BUILD_SURFACE_DESCRIPTION_INPUTS_OUTPUT_FACESIGN

					return output;
			}

			// --------------------------------------------------
			// Main

			#include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/Varyings.hlsl"
			#include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/PBRForwardPass.hlsl"

			// --------------------------------------------------
			// Visual Effect Vertex Invocations
			#ifdef HAVE_VFX_MODIFICATION
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/VisualEffectVertex.hlsl"
			#endif

			ENDHLSL
			}
			Pass
			{
				Name "GBuffer"
				Tags
				{
					"LightMode" = "UniversalGBuffer"
				}

				// Render State
				Cull Back
				Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
				ZTest LEqual
				ZWrite Off

				// Debug
				// <None>

				// --------------------------------------------------
				// Pass

				HLSLPROGRAM

				// Pragmas
				#pragma target 4.5
				#pragma exclude_renderers gles gles3 glcore
				#pragma multi_compile_instancing
				#pragma multi_compile_fog
				#pragma instancing_options renderinglayer
				#pragma vertex vert
				#pragma fragment frag

				// Keywords
				#pragma multi_compile _ LIGHTMAP_ON
				#pragma multi_compile _ DYNAMICLIGHTMAP_ON
				#pragma multi_compile _ DIRLIGHTMAP_COMBINED
				#pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
				#pragma multi_compile_fragment _ _REFLECTION_PROBE_BLENDING
				#pragma multi_compile_fragment _ _REFLECTION_PROBE_BOX_PROJECTION
				#pragma multi_compile_fragment _ _SHADOWS_SOFT
				#pragma multi_compile_fragment _ _SHADOWS_SOFT_LOW
				#pragma multi_compile_fragment _ _SHADOWS_SOFT_MEDIUM
				#pragma multi_compile_fragment _ _SHADOWS_SOFT_HIGH
				#pragma multi_compile _ LIGHTMAP_SHADOW_MIXING
				#pragma multi_compile _ SHADOWS_SHADOWMASK
				#pragma multi_compile _ _MIXED_LIGHTING_SUBTRACTIVE
				#pragma multi_compile_fragment _ _DBUFFER_MRT1 _DBUFFER_MRT2 _DBUFFER_MRT3
				#pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT
				#pragma multi_compile_fragment _ _RENDER_PASS_ENABLED
				#pragma multi_compile_fragment _ DEBUG_DISPLAY
				// GraphKeywords: <None>

				// Defines

				#define _NORMALMAP 1
				#define _NORMAL_DROPOFF_TS 1
				#define ATTRIBUTES_NEED_NORMAL
				#define ATTRIBUTES_NEED_TANGENT
				#define ATTRIBUTES_NEED_TEXCOORD0
				#define ATTRIBUTES_NEED_TEXCOORD1
				#define ATTRIBUTES_NEED_TEXCOORD2
				#define VARYINGS_NEED_POSITION_WS
				#define VARYINGS_NEED_NORMAL_WS
				#define VARYINGS_NEED_TANGENT_WS
				#define VARYINGS_NEED_TEXCOORD0
				#define VARYINGS_NEED_FOG_AND_VERTEX_LIGHT
				#define VARYINGS_NEED_SHADOW_COORD
				#define FEATURES_GRAPH_VERTEX
				/* WARNING: $splice Could not find named fragment 'PassInstancing' */
				#define SHADERPASS SHADERPASS_GBUFFER
				#define _FOG_FRAGMENT 1
				#define _SURFACE_TYPE_TRANSPARENT 1
				#define _ALPHATEST_ON 1
				#define _RECEIVE_SHADOWS_OFF 1


				// custom interpolator pre-include
				/* WARNING: $splice Could not find named fragment 'sgci_CustomInterpolatorPreInclude' */

				// Includes
				#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"
				#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RenderingLayers.hlsl"
				#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
				#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Texture.hlsl"
				#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
				#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
				#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Input.hlsl"
				#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/TextureStack.hlsl"
				#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
				#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ShaderGraphFunctions.hlsl"
				#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DBuffer.hlsl"
				#include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/ShaderPass.hlsl"

				// --------------------------------------------------
				// Structs and Packing

				// custom interpolators pre packing
				/* WARNING: $splice Could not find named fragment 'CustomInterpolatorPrePacking' */

				struct Attributes
				{
					 float3 positionOS : POSITION;
					 float3 normalOS : NORMAL;
					 float4 tangentOS : TANGENT;
					 float4 uv0 : TEXCOORD0;
					 float4 uv1 : TEXCOORD1;
					 float4 uv2 : TEXCOORD2;
					#if UNITY_ANY_INSTANCING_ENABLED
					 uint instanceID : INSTANCEID_SEMANTIC;
					#endif
				};
				struct Varyings
				{
					 float4 positionCS : SV_POSITION;
					 float3 positionWS;
					 float3 normalWS;
					 float4 tangentWS;
					 float4 texCoord0;
					#if defined(LIGHTMAP_ON)
					 float2 staticLightmapUV;
					#endif
					#if defined(DYNAMICLIGHTMAP_ON)
					 float2 dynamicLightmapUV;
					#endif
					#if !defined(LIGHTMAP_ON)
					 float3 sh;
					#endif
					 float4 fogFactorAndVertexLight;
					#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
					 float4 shadowCoord;
					#endif
					#if UNITY_ANY_INSTANCING_ENABLED
					 uint instanceID : CUSTOM_INSTANCE_ID;
					#endif
					#if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
					 uint stereoTargetEyeIndexAsBlendIdx0 : BLENDINDICES0;
					#endif
					#if (defined(UNITY_STEREO_INSTANCING_ENABLED))
					 uint stereoTargetEyeIndexAsRTArrayIdx : SV_RenderTargetArrayIndex;
					#endif
					#if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
					 FRONT_FACE_TYPE cullFace : FRONT_FACE_SEMANTIC;
					#endif
				};
				struct SurfaceDescriptionInputs
				{
					 float3 WorldSpaceNormal;
					 float3 TangentSpaceNormal;
					 float3 WorldSpaceViewDirection;
					 float3 ObjectSpacePosition;
					 float3 WorldSpacePosition;
					 float4 uv0;
					 float3 TimeParameters;
				};
				struct VertexDescriptionInputs
				{
					 float3 ObjectSpaceNormal;
					 float3 ObjectSpaceTangent;
					 float3 ObjectSpacePosition;
					 float3 WorldSpacePosition;
					 float3 TimeParameters;
				};
				struct PackedVaryings
				{
					 float4 positionCS : SV_POSITION;
					#if defined(LIGHTMAP_ON)
					 float2 staticLightmapUV : INTERP0;
					#endif
					#if defined(DYNAMICLIGHTMAP_ON)
					 float2 dynamicLightmapUV : INTERP1;
					#endif
					#if !defined(LIGHTMAP_ON)
					 float3 sh : INTERP2;
					#endif
					#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
					 float4 shadowCoord : INTERP3;
					#endif
					 float4 tangentWS : INTERP4;
					 float4 texCoord0 : INTERP5;
					 float4 fogFactorAndVertexLight : INTERP6;
					 float3 positionWS : INTERP7;
					 float3 normalWS : INTERP8;
					#if UNITY_ANY_INSTANCING_ENABLED
					 uint instanceID : CUSTOM_INSTANCE_ID;
					#endif
					#if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
					 uint stereoTargetEyeIndexAsBlendIdx0 : BLENDINDICES0;
					#endif
					#if (defined(UNITY_STEREO_INSTANCING_ENABLED))
					 uint stereoTargetEyeIndexAsRTArrayIdx : SV_RenderTargetArrayIndex;
					#endif
					#if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
					 FRONT_FACE_TYPE cullFace : FRONT_FACE_SEMANTIC;
					#endif
				};

				PackedVaryings PackVaryings(Varyings input)
				{
					PackedVaryings output;
					ZERO_INITIALIZE(PackedVaryings, output);
					output.positionCS = input.positionCS;
					#if defined(LIGHTMAP_ON)
					output.staticLightmapUV = input.staticLightmapUV;
					#endif
					#if defined(DYNAMICLIGHTMAP_ON)
					output.dynamicLightmapUV = input.dynamicLightmapUV;
					#endif
					#if !defined(LIGHTMAP_ON)
					output.sh = input.sh;
					#endif
					#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
					output.shadowCoord = input.shadowCoord;
					#endif
					output.tangentWS.xyzw = input.tangentWS;
					output.texCoord0.xyzw = input.texCoord0;
					output.fogFactorAndVertexLight.xyzw = input.fogFactorAndVertexLight;
					output.positionWS.xyz = input.positionWS;
					output.normalWS.xyz = input.normalWS;
					#if UNITY_ANY_INSTANCING_ENABLED
					output.instanceID = input.instanceID;
					#endif
					#if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
					output.stereoTargetEyeIndexAsBlendIdx0 = input.stereoTargetEyeIndexAsBlendIdx0;
					#endif
					#if (defined(UNITY_STEREO_INSTANCING_ENABLED))
					output.stereoTargetEyeIndexAsRTArrayIdx = input.stereoTargetEyeIndexAsRTArrayIdx;
					#endif
					#if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
					output.cullFace = input.cullFace;
					#endif
					return output;
				}

				Varyings UnpackVaryings(PackedVaryings input)
				{
					Varyings output;
					output.positionCS = input.positionCS;
					#if defined(LIGHTMAP_ON)
					output.staticLightmapUV = input.staticLightmapUV;
					#endif
					#if defined(DYNAMICLIGHTMAP_ON)
					output.dynamicLightmapUV = input.dynamicLightmapUV;
					#endif
					#if !defined(LIGHTMAP_ON)
					output.sh = input.sh;
					#endif
					#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
					output.shadowCoord = input.shadowCoord;
					#endif
					output.tangentWS = input.tangentWS.xyzw;
					output.texCoord0 = input.texCoord0.xyzw;
					output.fogFactorAndVertexLight = input.fogFactorAndVertexLight.xyzw;
					output.positionWS = input.positionWS.xyz;
					output.normalWS = input.normalWS.xyz;
					#if UNITY_ANY_INSTANCING_ENABLED
					output.instanceID = input.instanceID;
					#endif
					#if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
					output.stereoTargetEyeIndexAsBlendIdx0 = input.stereoTargetEyeIndexAsBlendIdx0;
					#endif
					#if (defined(UNITY_STEREO_INSTANCING_ENABLED))
					output.stereoTargetEyeIndexAsRTArrayIdx = input.stereoTargetEyeIndexAsRTArrayIdx;
					#endif
					#if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
					output.cullFace = input.cullFace;
					#endif
					return output;
				}


				// --------------------------------------------------
				// Graph

				// Graph Properties
				CBUFFER_START(UnityPerMaterial)
				float4 _Texture_Map_Color_1;
				float _Fresnel_Power;
				float _Fresnel_Edge_2;
				float _Fresnel_Edge_1;
				float2 _Texture_Map_1_Tiling;
				float _Transparency;
				float _N_Map_2_Scroll_Speed;
				float _N_Map_1_Scroll_Speed;
				float _N_Map_2_Tiling;
				float _N_Map_1_Tiling;
				float _Noise_Maps_Brightness;
				float _Seed;
				float4 _Noise_Map_1_TexelSize;
				float4 _Noise_Map_2_TexelSize;
				float4 _Texture_Map_1_TexelSize;
				float _Grain_Amount;
				float _Grain_On_Off;
				float _Wobble_Amplitude;
				float _Wobble_Frequency;
				float _Wobble_Band_Scale;
				float _Wobble_Scroll_Speed;
				float _Flicker_Amount;
				float _Wobble_Visualize_On_Off;
				float _Wipe_Dissolve;
				float4 _Texture_Map_2_TexelSize;
				float4 _Texture_Map_2_Color;
				float2 _Texture_Map_2_Tiling;
				CBUFFER_END


					// Object and Global properties
					SAMPLER(SamplerState_Linear_Repeat);
					TEXTURE2D(_Noise_Map_1);
					SAMPLER(sampler_Noise_Map_1);
					TEXTURE2D(_Noise_Map_2);
					SAMPLER(sampler_Noise_Map_2);
					TEXTURE2D(_Texture_Map_1);
					SAMPLER(sampler_Texture_Map_1);
					TEXTURE2D(_Texture_Map_2);
					SAMPLER(sampler_Texture_Map_2);

					// Graph Includes
					#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Hashes.hlsl"

					// -- Property used by ScenePickingPass
					#ifdef SCENEPICKINGPASS
					float4 _SelectionID;
					#endif

					// -- Properties used by SceneSelectionPass
					#ifdef SCENESELECTIONPASS
					int _ObjectId;
					int _PassValue;
					#endif

					// Graph Functions

					void Unity_Multiply_float_float(float A, float B, out float Out)
					{
						Out = A * B;
					}

					void Unity_TilingAndOffset_float(float2 UV, float2 Tiling, float2 Offset, out float2 Out)
					{
						Out = UV * Tiling + Offset;
					}

					float Unity_SimpleNoise_ValueNoise_Deterministic_float(float2 uv)
					{
						float2 i = floor(uv);
						float2 f = frac(uv);
						f = f * f * (3.0 - 2.0 * f);
						uv = abs(frac(uv) - 0.5);
						float2 c0 = i + float2(0.0, 0.0);
						float2 c1 = i + float2(1.0, 0.0);
						float2 c2 = i + float2(0.0, 1.0);
						float2 c3 = i + float2(1.0, 1.0);
						float r0; Hash_Tchou_2_1_float(c0, r0);
						float r1; Hash_Tchou_2_1_float(c1, r1);
						float r2; Hash_Tchou_2_1_float(c2, r2);
						float r3; Hash_Tchou_2_1_float(c3, r3);
						float bottomOfGrid = lerp(r0, r1, f.x);
						float topOfGrid = lerp(r2, r3, f.x);
						float t = lerp(bottomOfGrid, topOfGrid, f.y);
						return t;
					}

					void Unity_SimpleNoise_Deterministic_float(float2 UV, float Scale, out float Out)
					{
						float freq, amp;
						Out = 0.0f;
						freq = pow(2.0, float(0));
						amp = pow(0.5, float(3 - 0));
						Out += Unity_SimpleNoise_ValueNoise_Deterministic_float(float2(UV.xy*(Scale / freq)))*amp;
						freq = pow(2.0, float(1));
						amp = pow(0.5, float(3 - 1));
						Out += Unity_SimpleNoise_ValueNoise_Deterministic_float(float2(UV.xy*(Scale / freq)))*amp;
						freq = pow(2.0, float(2));
						amp = pow(0.5, float(3 - 2));
						Out += Unity_SimpleNoise_ValueNoise_Deterministic_float(float2(UV.xy*(Scale / freq)))*amp;
					}

					void Unity_OneMinus_float(float In, out float Out)
					{
						Out = 1 - In;
					}

					void Unity_Round_float(float In, out float Out)
					{
						Out = round(In);
					}

					void Unity_Add_float(float A, float B, out float Out)
					{
						Out = A + B;
					}

					void Unity_RandomRange_float(float2 Seed, float Min, float Max, out float Out)
					{
						 float randomno = frac(sin(dot(Seed, float2(12.9898, 78.233)))*43758.5453);
						 Out = lerp(Min, Max, randomno);
					}

					void Unity_Step_float(float Edge, float In, out float Out)
					{
						Out = step(Edge, In);
					}

					void Unity_Smoothstep_float(float Edge1, float Edge2, float In, out float Out)
					{
						Out = smoothstep(Edge1, Edge2, In);
					}

					void Unity_Add_float3(float3 A, float3 B, out float3 Out)
					{
						Out = A + B;
					}

					void Unity_Divide_float(float A, float B, out float Out)
					{
						Out = A / B;
					}

					float2 Unity_GradientNoise_Deterministic_Dir_float(float2 p)
					{
						float x; Hash_Tchou_2_1_float(p, x);
						return normalize(float2(x - floor(x + 0.5), abs(x) - 0.5));
					}

					void Unity_GradientNoise_Deterministic_float(float2 UV, float3 Scale, out float Out)
					{
						float2 p = UV * Scale.xy;
						float2 ip = floor(p);
						float2 fp = frac(p);
						float d00 = dot(Unity_GradientNoise_Deterministic_Dir_float(ip), fp);
						float d01 = dot(Unity_GradientNoise_Deterministic_Dir_float(ip + float2(0, 1)), fp - float2(0, 1));
						float d10 = dot(Unity_GradientNoise_Deterministic_Dir_float(ip + float2(1, 0)), fp - float2(1, 0));
						float d11 = dot(Unity_GradientNoise_Deterministic_Dir_float(ip + float2(1, 1)), fp - float2(1, 1));
						fp = fp * fp * fp * (fp * (fp * 6 - 15) + 10);
						Out = lerp(lerp(d00, d01, fp.y), lerp(d10, d11, fp.y), fp.x) + 0.5;
					}

					void Unity_Lerp_float(float A, float B, float T, out float Out)
					{
						Out = lerp(A, B, T);
					}

					void Unity_FresnelEffect_float(float3 Normal, float3 ViewDir, float Power, out float Out)
					{
						Out = pow((1.0 - saturate(dot(normalize(Normal), normalize(ViewDir)))), Power);
					}

					void Unity_Multiply_float4_float4(float4 A, float4 B, out float4 Out)
					{
						Out = A * B;
					}

					void Unity_Add_float4(float4 A, float4 B, out float4 Out)
					{
						Out = A + B;
					}

					void Unity_Branch_float4(float Predicate, float4 True, float4 False, out float4 Out)
					{
						Out = Predicate ? True : False;
					}

					void Unity_Branch_float(float Predicate, float True, float False, out float Out)
					{
						Out = Predicate ? True : False;
					}

					void Unity_Subtract_float(float A, float B, out float Out)
					{
						Out = A - B;
					}

					float2 Unity_GradientNoise_LegacyMod_Dir_float(float2 p)
					{
						float x; Hash_LegacyMod_2_1_float(p, x);
						return normalize(float2(x - floor(x + 0.5), abs(x) - 0.5));
					}

					void Unity_GradientNoise_LegacyMod_float(float2 UV, float3 Scale, out float Out)
					{
						float2 p = UV * Scale.xy;
						float2 ip = floor(p);
						float2 fp = frac(p);
						float d00 = dot(Unity_GradientNoise_LegacyMod_Dir_float(ip), fp);
						float d01 = dot(Unity_GradientNoise_LegacyMod_Dir_float(ip + float2(0, 1)), fp - float2(0, 1));
						float d10 = dot(Unity_GradientNoise_LegacyMod_Dir_float(ip + float2(1, 0)), fp - float2(1, 0));
						float d11 = dot(Unity_GradientNoise_LegacyMod_Dir_float(ip + float2(1, 1)), fp - float2(1, 1));
						fp = fp * fp * fp * (fp * (fp * 6 - 15) + 10);
						Out = lerp(lerp(d00, d01, fp.y), lerp(d10, d11, fp.y), fp.x) + 0.5;
					}

					float2 Unity_Voronoi_RandomVector_LegacySine_float(float2 UV, float offset)
					{
						Hash_LegacySine_2_2_float(UV, UV);
						return float2(sin(UV.y * offset), cos(UV.x * offset)) * 0.5 + 0.5;
					}

					void Unity_Voronoi_LegacySine_float(float2 UV, float AngleOffset, float CellDensity, out float Out, out float Cells)
					{
						float2 g = floor(UV * CellDensity);
						float2 f = frac(UV * CellDensity);
						float t = 8.0;
						float3 res = float3(8.0, 0.0, 0.0);
						for (int y = -1; y <= 1; y++)
						{
							for (int x = -1; x <= 1; x++)
							{
								float2 lattice = float2(x, y);
								float2 offset = Unity_Voronoi_RandomVector_LegacySine_float(lattice + g, AngleOffset);
								float d = distance(lattice + offset, f);
								if (d < res.x)
								{
									res = float3(d, offset.x, offset.y);
									Out = res.x;
									Cells = res.y;
								}
							}
						}
					}

					// Custom interpolators pre vertex
					/* WARNING: $splice Could not find named fragment 'CustomInterpolatorPreVertex' */

					// Graph Vertex
					struct VertexDescription
					{
						float3 Position;
						float3 Normal;
						float3 Tangent;
					};

					VertexDescription VertexDescriptionFunction(VertexDescriptionInputs IN)
					{
						VertexDescription description = (VertexDescription)0;
						float3 _Transform_97a7a47d62834f51bce7bb57e4568bcd_Out_1_Vector3;
						_Transform_97a7a47d62834f51bce7bb57e4568bcd_Out_1_Vector3 = TransformObjectToWorld(IN.ObjectSpacePosition.xyz);
						float _Split_ab64d63b462d45ff9ba8e21e2bfed801_R_1_Float = IN.WorldSpacePosition[0];
						float _Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float = IN.WorldSpacePosition[1];
						float _Split_ab64d63b462d45ff9ba8e21e2bfed801_B_3_Float = IN.WorldSpacePosition[2];
						float _Split_ab64d63b462d45ff9ba8e21e2bfed801_A_4_Float = 0;
						float _Property_4196d712f0d84401a2a222fbaf2816be_Out_0_Float = _Wobble_Scroll_Speed;
						float _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float;
						Unity_Multiply_float_float(_Property_4196d712f0d84401a2a222fbaf2816be_Out_0_Float, IN.TimeParameters.x, _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float);
						float2 _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2 = float2(0, _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float);
						float2 _TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2;
						Unity_TilingAndOffset_float((_Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float.xx), float2 (1, 1), _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2, _TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2);
						float _SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float;
						Unity_SimpleNoise_Deterministic_float(_TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2, 20.9, _SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float);
						float _Property_93609b34044b44a39a99f8ef79624113_Out_0_Float = _Wobble_Frequency;
						float _OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float;
						Unity_OneMinus_float(_Property_93609b34044b44a39a99f8ef79624113_Out_0_Float, _OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float);
						float _Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float;
						Unity_Multiply_float_float(IN.TimeParameters.x, 1, _Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float);
						float _Round_8fbf770481d44249b358d82b72722eea_Out_1_Float;
						Unity_Round_float(_Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float, _Round_8fbf770481d44249b358d82b72722eea_Out_1_Float);
						float _Property_a92e3287f75149d38c13f1507fa9ff78_Out_0_Float = _Seed;
						float _Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float;
						Unity_Add_float(_Round_8fbf770481d44249b358d82b72722eea_Out_1_Float, _Property_a92e3287f75149d38c13f1507fa9ff78_Out_0_Float, _Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float);
						float _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float;
						Unity_RandomRange_float((_Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float.xx), 0, 1, _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float);
						float _Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float;
						Unity_Step_float(_OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float, _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float, _Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float);
						float _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float;
						Unity_RandomRange_float((_Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float.xx), 1, 2, _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float);
						float _Property_7e300af1ea7e4f24893ad39051b75a7a_Out_0_Float = _Wobble_Band_Scale;
						float2 _Vector2_1d52929f671a482d92631710dd020ac4_Out_0_Vector2 = float2(0.01, _Property_7e300af1ea7e4f24893ad39051b75a7a_Out_0_Float);
						float2 _TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2;
						Unity_TilingAndOffset_float((_Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float.xx), _Vector2_1d52929f671a482d92631710dd020ac4_Out_0_Vector2, _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2, _TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2);
						float _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float;
						Unity_SimpleNoise_Deterministic_float(_TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2, 50, _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float);
						float _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float;
						Unity_Smoothstep_float(0.5, _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float, _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float, _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float);
						float _Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float;
						Unity_Multiply_float_float(_Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float, _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float, _Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float);
						float _Property_07b525a3b50c454e80e6b9e346b83007_Out_0_Float = _Wobble_Amplitude;
						float _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float;
						Unity_Multiply_float_float(_Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float, _Property_07b525a3b50c454e80e6b9e346b83007_Out_0_Float, _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float);
						float _Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float;
						Unity_Multiply_float_float(_SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float, _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float, _Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float);
						float3 _Vector3_62608343b31842c7a84766a9cd193ee4_Out_0_Vector3 = float3(_Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float, 0, 0);
						float3 _Add_c05962f78b564cbc92db709209da5698_Out_2_Vector3;
						Unity_Add_float3(_Transform_97a7a47d62834f51bce7bb57e4568bcd_Out_1_Vector3, _Vector3_62608343b31842c7a84766a9cd193ee4_Out_0_Vector3, _Add_c05962f78b564cbc92db709209da5698_Out_2_Vector3);
						float3 _Transform_2c4386bf724944b4a6e78d142f57478d_Out_1_Vector3;
						_Transform_2c4386bf724944b4a6e78d142f57478d_Out_1_Vector3 = TransformWorldToObject(_Add_c05962f78b564cbc92db709209da5698_Out_2_Vector3.xyz);
						description.Position = _Transform_2c4386bf724944b4a6e78d142f57478d_Out_1_Vector3;
						description.Normal = IN.ObjectSpaceNormal;
						description.Tangent = IN.ObjectSpaceTangent;
						return description;
					}

					// Custom interpolators, pre surface
					#ifdef FEATURES_GRAPH_VERTEX
					Varyings CustomInterpolatorPassThroughFunc(inout Varyings output, VertexDescription input)
					{
					return output;
					}
					#define CUSTOMINTERPOLATOR_VARYPASSTHROUGH_FUNC
					#endif

					// Graph Pixel
					struct SurfaceDescription
					{
						float3 BaseColor;
						float3 NormalTS;
						float3 Emission;
						float Metallic;
						float Smoothness;
						float Occlusion;
						float Alpha;
						float AlphaClipThreshold;
					};

					SurfaceDescription SurfaceDescriptionFunction(SurfaceDescriptionInputs IN)
					{
						SurfaceDescription surface = (SurfaceDescription)0;
						float _Property_1fba972cb5a841a0a2d65ae292208962_Out_0_Boolean = _Wobble_Visualize_On_Off;
						float _Split_ab64d63b462d45ff9ba8e21e2bfed801_R_1_Float = IN.WorldSpacePosition[0];
						float _Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float = IN.WorldSpacePosition[1];
						float _Split_ab64d63b462d45ff9ba8e21e2bfed801_B_3_Float = IN.WorldSpacePosition[2];
						float _Split_ab64d63b462d45ff9ba8e21e2bfed801_A_4_Float = 0;
						float _Property_4196d712f0d84401a2a222fbaf2816be_Out_0_Float = _Wobble_Scroll_Speed;
						float _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float;
						Unity_Multiply_float_float(_Property_4196d712f0d84401a2a222fbaf2816be_Out_0_Float, IN.TimeParameters.x, _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float);
						float2 _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2 = float2(0, _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float);
						float2 _TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2;
						Unity_TilingAndOffset_float((_Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float.xx), float2 (1, 1), _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2, _TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2);
						float _SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float;
						Unity_SimpleNoise_Deterministic_float(_TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2, 20.9, _SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float);
						float _Property_93609b34044b44a39a99f8ef79624113_Out_0_Float = _Wobble_Frequency;
						float _OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float;
						Unity_OneMinus_float(_Property_93609b34044b44a39a99f8ef79624113_Out_0_Float, _OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float);
						float _Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float;
						Unity_Multiply_float_float(IN.TimeParameters.x, 1, _Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float);
						float _Round_8fbf770481d44249b358d82b72722eea_Out_1_Float;
						Unity_Round_float(_Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float, _Round_8fbf770481d44249b358d82b72722eea_Out_1_Float);
						float _Property_a92e3287f75149d38c13f1507fa9ff78_Out_0_Float = _Seed;
						float _Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float;
						Unity_Add_float(_Round_8fbf770481d44249b358d82b72722eea_Out_1_Float, _Property_a92e3287f75149d38c13f1507fa9ff78_Out_0_Float, _Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float);
						float _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float;
						Unity_RandomRange_float((_Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float.xx), 0, 1, _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float);
						float _Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float;
						Unity_Step_float(_OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float, _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float, _Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float);
						float _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float;
						Unity_RandomRange_float((_Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float.xx), 1, 2, _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float);
						float _Property_7e300af1ea7e4f24893ad39051b75a7a_Out_0_Float = _Wobble_Band_Scale;
						float2 _Vector2_1d52929f671a482d92631710dd020ac4_Out_0_Vector2 = float2(0.01, _Property_7e300af1ea7e4f24893ad39051b75a7a_Out_0_Float);
						float2 _TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2;
						Unity_TilingAndOffset_float((_Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float.xx), _Vector2_1d52929f671a482d92631710dd020ac4_Out_0_Vector2, _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2, _TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2);
						float _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float;
						Unity_SimpleNoise_Deterministic_float(_TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2, 50, _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float);
						float _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float;
						Unity_Smoothstep_float(0.5, _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float, _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float, _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float);
						float _Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float;
						Unity_Multiply_float_float(_Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float, _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float, _Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float);
						float _Property_07b525a3b50c454e80e6b9e346b83007_Out_0_Float = _Wobble_Amplitude;
						float _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float;
						Unity_Multiply_float_float(_Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float, _Property_07b525a3b50c454e80e6b9e346b83007_Out_0_Float, _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float);
						float _Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float;
						Unity_Multiply_float_float(_SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float, _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float, _Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float);
						float _Divide_46754b0f158442d69da1f787c87766eb_Out_2_Float;
						Unity_Divide_float(IN.TimeParameters.x, 20, _Divide_46754b0f158442d69da1f787c87766eb_Out_2_Float);
						float _RandomRange_edc3d7d9b1fc49ea9d96a076eab5db9f_Out_3_Float;
						Unity_RandomRange_float((_Divide_46754b0f158442d69da1f787c87766eb_Out_2_Float.xx), 0, 1, _RandomRange_edc3d7d9b1fc49ea9d96a076eab5db9f_Out_3_Float);
						float2 _TilingAndOffset_995637a3263f49a6af6e8b43c6716e6e_Out_3_Vector2;
						Unity_TilingAndOffset_float(IN.uv0.xy, float2 (1, 1), (_RandomRange_edc3d7d9b1fc49ea9d96a076eab5db9f_Out_3_Float.xx), _TilingAndOffset_995637a3263f49a6af6e8b43c6716e6e_Out_3_Vector2);
						float _Property_bebc2a69cafa4823bfe9d7d64d865043_Out_0_Float = _Grain_Amount;
						float _GradientNoise_84b66d9cb0524d6dae64fb4725dd60a6_Out_2_Float;
						Unity_GradientNoise_Deterministic_float(_TilingAndOffset_995637a3263f49a6af6e8b43c6716e6e_Out_3_Vector2, _Property_bebc2a69cafa4823bfe9d7d64d865043_Out_0_Float, _GradientNoise_84b66d9cb0524d6dae64fb4725dd60a6_Out_2_Float);
						float _Property_c8ad99d0e9874cd69bc8c4f5cab278b7_Out_0_Float = _Grain_On_Off;
						float _Lerp_32d644816434427c93e41fef31af4756_Out_3_Float;
						Unity_Lerp_float(_GradientNoise_84b66d9cb0524d6dae64fb4725dd60a6_Out_2_Float, 1, _Property_c8ad99d0e9874cd69bc8c4f5cab278b7_Out_0_Float, _Lerp_32d644816434427c93e41fef31af4756_Out_3_Float);
						float _FresnelEffect_805b79e06dfc4eb496916ac312fc2981_Out_3_Float;
						Unity_FresnelEffect_float(IN.WorldSpaceNormal, IN.WorldSpaceViewDirection, 0.64, _FresnelEffect_805b79e06dfc4eb496916ac312fc2981_Out_3_Float);
						float _Lerp_7f46c6288e1b4440a81a62cbefb195df_Out_3_Float;
						Unity_Lerp_float(0, _Lerp_32d644816434427c93e41fef31af4756_Out_3_Float, _FresnelEffect_805b79e06dfc4eb496916ac312fc2981_Out_3_Float, _Lerp_7f46c6288e1b4440a81a62cbefb195df_Out_3_Float);
						UnityTexture2D _Property_ba2b111da71a464196ee946fc1f1369a_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_Noise_Map_2);
						float _Split_9b2738c5021240b1bc4939d3a1c41ad6_R_1_Float = IN.WorldSpacePosition[0];
						float _Split_9b2738c5021240b1bc4939d3a1c41ad6_G_2_Float = IN.WorldSpacePosition[1];
						float _Split_9b2738c5021240b1bc4939d3a1c41ad6_B_3_Float = IN.WorldSpacePosition[2];
						float _Split_9b2738c5021240b1bc4939d3a1c41ad6_A_4_Float = 0;
						float _Property_fa403a3b9b764e7aa67cf52873e23808_Out_0_Float = _N_Map_2_Tiling;
						float2 _Vector2_e9b74cc150794387ab839f69a68e955d_Out_0_Vector2 = float2(0, _Property_fa403a3b9b764e7aa67cf52873e23808_Out_0_Float);
						float _Property_27f86a2cfec14c77814eb86a30b18968_Out_0_Float = _N_Map_2_Scroll_Speed;
						float _Multiply_59c5cf5a56584ebe86dc6e7fd88772ea_Out_2_Float;
						Unity_Multiply_float_float(_Property_27f86a2cfec14c77814eb86a30b18968_Out_0_Float, IN.TimeParameters.x, _Multiply_59c5cf5a56584ebe86dc6e7fd88772ea_Out_2_Float);
						float2 _Vector2_7b881a01793f4787a6a3e78254857d4a_Out_0_Vector2 = float2(0, _Multiply_59c5cf5a56584ebe86dc6e7fd88772ea_Out_2_Float);
						float2 _TilingAndOffset_5296f7f66b7e45aeaeaf32fa98788c95_Out_3_Vector2;
						Unity_TilingAndOffset_float((_Split_9b2738c5021240b1bc4939d3a1c41ad6_G_2_Float.xx), _Vector2_e9b74cc150794387ab839f69a68e955d_Out_0_Vector2, _Vector2_7b881a01793f4787a6a3e78254857d4a_Out_0_Vector2, _TilingAndOffset_5296f7f66b7e45aeaeaf32fa98788c95_Out_3_Vector2);
						float4 _SampleTexture2D_3652bcb92343445e9adcecc8465cc5f6_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_ba2b111da71a464196ee946fc1f1369a_Out_0_Texture2D.tex, _Property_ba2b111da71a464196ee946fc1f1369a_Out_0_Texture2D.samplerstate, _Property_ba2b111da71a464196ee946fc1f1369a_Out_0_Texture2D.GetTransformedUV(_TilingAndOffset_5296f7f66b7e45aeaeaf32fa98788c95_Out_3_Vector2));
						float _SampleTexture2D_3652bcb92343445e9adcecc8465cc5f6_R_4_Float = _SampleTexture2D_3652bcb92343445e9adcecc8465cc5f6_RGBA_0_Vector4.r;
						float _SampleTexture2D_3652bcb92343445e9adcecc8465cc5f6_G_5_Float = _SampleTexture2D_3652bcb92343445e9adcecc8465cc5f6_RGBA_0_Vector4.g;
						float _SampleTexture2D_3652bcb92343445e9adcecc8465cc5f6_B_6_Float = _SampleTexture2D_3652bcb92343445e9adcecc8465cc5f6_RGBA_0_Vector4.b;
						float _SampleTexture2D_3652bcb92343445e9adcecc8465cc5f6_A_7_Float = _SampleTexture2D_3652bcb92343445e9adcecc8465cc5f6_RGBA_0_Vector4.a;
						float _Property_a7e6b70ea9f74808ab7f28a826f7e42f_Out_0_Float = _Noise_Maps_Brightness;
						float _Multiply_badc46295e2e451ab7f03886ef56ec07_Out_2_Float;
						Unity_Multiply_float_float(_SampleTexture2D_3652bcb92343445e9adcecc8465cc5f6_R_4_Float, _Property_a7e6b70ea9f74808ab7f28a826f7e42f_Out_0_Float, _Multiply_badc46295e2e451ab7f03886ef56ec07_Out_2_Float);
						float4 _Property_12931fcea79c4b5391d7332ab0314e2a_Out_0_Vector4 = _Texture_Map_Color_1;
						float4 _Multiply_b262b00a523f447982eec6e9bc025402_Out_2_Vector4;
						Unity_Multiply_float4_float4((_Multiply_badc46295e2e451ab7f03886ef56ec07_Out_2_Float.xxxx), _Property_12931fcea79c4b5391d7332ab0314e2a_Out_0_Vector4, _Multiply_b262b00a523f447982eec6e9bc025402_Out_2_Vector4);
						UnityTexture2D _Property_0bf0c9c960b741698fe8edde5b5e9cfd_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_Noise_Map_1);
						float _Property_c9c1385252984849987288af1b94d6d8_Out_0_Float = _N_Map_1_Tiling;
						float2 _Vector2_31e2ea0f1e2540458b1d26ced0a1aa67_Out_0_Vector2 = float2(0, _Property_c9c1385252984849987288af1b94d6d8_Out_0_Float);
						float _Property_fd0f9888852f43b9b46dd6a302b3f7cf_Out_0_Float = _N_Map_1_Scroll_Speed;
						float _Multiply_c44822ba65894a3fb19a5f3d04bce382_Out_2_Float;
						Unity_Multiply_float_float(_Property_fd0f9888852f43b9b46dd6a302b3f7cf_Out_0_Float, IN.TimeParameters.x, _Multiply_c44822ba65894a3fb19a5f3d04bce382_Out_2_Float);
						float2 _Vector2_b646d6c0be4a45c1817b72eaf690186d_Out_0_Vector2 = float2(0, _Multiply_c44822ba65894a3fb19a5f3d04bce382_Out_2_Float);
						float2 _TilingAndOffset_6fef1c6ae7da4979a08ef8e9f12cef40_Out_3_Vector2;
						Unity_TilingAndOffset_float((_Split_9b2738c5021240b1bc4939d3a1c41ad6_G_2_Float.xx), _Vector2_31e2ea0f1e2540458b1d26ced0a1aa67_Out_0_Vector2, _Vector2_b646d6c0be4a45c1817b72eaf690186d_Out_0_Vector2, _TilingAndOffset_6fef1c6ae7da4979a08ef8e9f12cef40_Out_3_Vector2);
						float4 _SampleTexture2D_fb4aadfcae9d41aeab0eee7cef66d493_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_0bf0c9c960b741698fe8edde5b5e9cfd_Out_0_Texture2D.tex, _Property_0bf0c9c960b741698fe8edde5b5e9cfd_Out_0_Texture2D.samplerstate, _Property_0bf0c9c960b741698fe8edde5b5e9cfd_Out_0_Texture2D.GetTransformedUV(_TilingAndOffset_6fef1c6ae7da4979a08ef8e9f12cef40_Out_3_Vector2));
						float _SampleTexture2D_fb4aadfcae9d41aeab0eee7cef66d493_R_4_Float = _SampleTexture2D_fb4aadfcae9d41aeab0eee7cef66d493_RGBA_0_Vector4.r;
						float _SampleTexture2D_fb4aadfcae9d41aeab0eee7cef66d493_G_5_Float = _SampleTexture2D_fb4aadfcae9d41aeab0eee7cef66d493_RGBA_0_Vector4.g;
						float _SampleTexture2D_fb4aadfcae9d41aeab0eee7cef66d493_B_6_Float = _SampleTexture2D_fb4aadfcae9d41aeab0eee7cef66d493_RGBA_0_Vector4.b;
						float _SampleTexture2D_fb4aadfcae9d41aeab0eee7cef66d493_A_7_Float = _SampleTexture2D_fb4aadfcae9d41aeab0eee7cef66d493_RGBA_0_Vector4.a;
						float _Multiply_387e991d2a374a17a3204007966ed5a5_Out_2_Float;
						Unity_Multiply_float_float(_SampleTexture2D_fb4aadfcae9d41aeab0eee7cef66d493_R_4_Float, _Property_a7e6b70ea9f74808ab7f28a826f7e42f_Out_0_Float, _Multiply_387e991d2a374a17a3204007966ed5a5_Out_2_Float);
						float4 _Multiply_05676679294e4083b75672c764b44dda_Out_2_Vector4;
						Unity_Multiply_float4_float4((_Multiply_387e991d2a374a17a3204007966ed5a5_Out_2_Float.xxxx), _Property_12931fcea79c4b5391d7332ab0314e2a_Out_0_Vector4, _Multiply_05676679294e4083b75672c764b44dda_Out_2_Vector4);
						float _Property_a4d8ec16e7424c64a0d9e78ef3f4dcd9_Out_0_Float = _Flicker_Amount;
						float _Add_6d55d36dea5046c4b027d6302734c700_Out_2_Float;
						Unity_Add_float(IN.TimeParameters.x, _Property_a92e3287f75149d38c13f1507fa9ff78_Out_0_Float, _Add_6d55d36dea5046c4b027d6302734c700_Out_2_Float);
						float _RandomRange_4606508e03fb4784bab814f9740658cc_Out_3_Float;
						Unity_RandomRange_float((_Add_6d55d36dea5046c4b027d6302734c700_Out_2_Float.xx), 0.71, 1, _RandomRange_4606508e03fb4784bab814f9740658cc_Out_3_Float);
						float _Smoothstep_9c4f5d53523943fdbdac30cc6167e869_Out_3_Float;
						Unity_Smoothstep_float(_Property_a4d8ec16e7424c64a0d9e78ef3f4dcd9_Out_0_Float, 0.8, _RandomRange_4606508e03fb4784bab814f9740658cc_Out_3_Float, _Smoothstep_9c4f5d53523943fdbdac30cc6167e869_Out_3_Float);
						UnityTexture2D _Property_7ce7b7d32d4f464e80577f790e73a6e8_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_Texture_Map_1);
						float2 _Property_0164ba548364494693305df68fbd39c6_Out_0_Vector2 = _Texture_Map_1_Tiling;
						float2 _TilingAndOffset_93572b19c45b4c1aaeaeffe038ba7175_Out_3_Vector2;
						Unity_TilingAndOffset_float(IN.uv0.xy, _Property_0164ba548364494693305df68fbd39c6_Out_0_Vector2, float2 (0, 0), _TilingAndOffset_93572b19c45b4c1aaeaeffe038ba7175_Out_3_Vector2);
						float4 _SampleTexture2D_f24de36418984c66bc1d39f86062c44b_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_7ce7b7d32d4f464e80577f790e73a6e8_Out_0_Texture2D.tex, _Property_7ce7b7d32d4f464e80577f790e73a6e8_Out_0_Texture2D.samplerstate, _Property_7ce7b7d32d4f464e80577f790e73a6e8_Out_0_Texture2D.GetTransformedUV(_TilingAndOffset_93572b19c45b4c1aaeaeffe038ba7175_Out_3_Vector2));
						float _SampleTexture2D_f24de36418984c66bc1d39f86062c44b_R_4_Float = _SampleTexture2D_f24de36418984c66bc1d39f86062c44b_RGBA_0_Vector4.r;
						float _SampleTexture2D_f24de36418984c66bc1d39f86062c44b_G_5_Float = _SampleTexture2D_f24de36418984c66bc1d39f86062c44b_RGBA_0_Vector4.g;
						float _SampleTexture2D_f24de36418984c66bc1d39f86062c44b_B_6_Float = _SampleTexture2D_f24de36418984c66bc1d39f86062c44b_RGBA_0_Vector4.b;
						float _SampleTexture2D_f24de36418984c66bc1d39f86062c44b_A_7_Float = _SampleTexture2D_f24de36418984c66bc1d39f86062c44b_RGBA_0_Vector4.a;
						float _Property_6502ab343a0d46ee8a8439f1ee1e79b8_Out_0_Float = _Transparency;
						float4 _Multiply_1ada4d9f31444d55aaca6e371c177d72_Out_2_Vector4;
						Unity_Multiply_float4_float4(_Property_12931fcea79c4b5391d7332ab0314e2a_Out_0_Vector4, (_Property_6502ab343a0d46ee8a8439f1ee1e79b8_Out_0_Float.xxxx), _Multiply_1ada4d9f31444d55aaca6e371c177d72_Out_2_Vector4);
						float4 _Multiply_47bd62e5382346ef98a457e2808188b1_Out_2_Vector4;
						Unity_Multiply_float4_float4(_SampleTexture2D_f24de36418984c66bc1d39f86062c44b_RGBA_0_Vector4, _Multiply_1ada4d9f31444d55aaca6e371c177d72_Out_2_Vector4, _Multiply_47bd62e5382346ef98a457e2808188b1_Out_2_Vector4);
						float _Property_cb2bc69191784322aaca0af4edc3ca3d_Out_0_Float = _Fresnel_Edge_1;
						float _Property_f6d99a52a63c4052b03695a8e05ecaf6_Out_0_Float = _Fresnel_Edge_2;
						float _Property_4d89683eb65541c6829789be488bca21_Out_0_Float = _Fresnel_Power;
						float _FresnelEffect_c4b19c1720de4609a4209f8748eba013_Out_3_Float;
						Unity_FresnelEffect_float(IN.WorldSpaceNormal, IN.WorldSpaceViewDirection, _Property_4d89683eb65541c6829789be488bca21_Out_0_Float, _FresnelEffect_c4b19c1720de4609a4209f8748eba013_Out_3_Float);
						float _Smoothstep_e28c681423324464be1388d6097ec1b9_Out_3_Float;
						Unity_Smoothstep_float(_Property_cb2bc69191784322aaca0af4edc3ca3d_Out_0_Float, _Property_f6d99a52a63c4052b03695a8e05ecaf6_Out_0_Float, _FresnelEffect_c4b19c1720de4609a4209f8748eba013_Out_3_Float, _Smoothstep_e28c681423324464be1388d6097ec1b9_Out_3_Float);
						float _Multiply_ab98096a081142c5b1c533d7ffb47f2c_Out_2_Float;
						Unity_Multiply_float_float(_Smoothstep_e28c681423324464be1388d6097ec1b9_Out_3_Float, _Property_6502ab343a0d46ee8a8439f1ee1e79b8_Out_0_Float, _Multiply_ab98096a081142c5b1c533d7ffb47f2c_Out_2_Float);
						float4 _Multiply_a04bce4dd1dd411bb7d1ee56dc0fd361_Out_2_Vector4;
						Unity_Multiply_float4_float4(_Property_12931fcea79c4b5391d7332ab0314e2a_Out_0_Vector4, (_Multiply_ab98096a081142c5b1c533d7ffb47f2c_Out_2_Float.xxxx), _Multiply_a04bce4dd1dd411bb7d1ee56dc0fd361_Out_2_Vector4);
						float4 _Add_ac570ecb0bbe4163b97db44465dae186_Out_2_Vector4;
						Unity_Add_float4(_Multiply_47bd62e5382346ef98a457e2808188b1_Out_2_Vector4, _Multiply_a04bce4dd1dd411bb7d1ee56dc0fd361_Out_2_Vector4, _Add_ac570ecb0bbe4163b97db44465dae186_Out_2_Vector4);
						float4 _Add_e24f03605ac34ad48ee78cf1e8436a30_Out_2_Vector4;
						Unity_Add_float4(_Add_ac570ecb0bbe4163b97db44465dae186_Out_2_Vector4, _Multiply_47bd62e5382346ef98a457e2808188b1_Out_2_Vector4, _Add_e24f03605ac34ad48ee78cf1e8436a30_Out_2_Vector4);
						float4 _Multiply_b357451bb29f46828557b7b40bffd9fd_Out_2_Vector4;
						Unity_Multiply_float4_float4((_Smoothstep_9c4f5d53523943fdbdac30cc6167e869_Out_3_Float.xxxx), _Add_e24f03605ac34ad48ee78cf1e8436a30_Out_2_Vector4, _Multiply_b357451bb29f46828557b7b40bffd9fd_Out_2_Vector4);
						float4 _Add_fe935ce735fd433d9a033556f6ea32e3_Out_2_Vector4;
						Unity_Add_float4(_Multiply_05676679294e4083b75672c764b44dda_Out_2_Vector4, _Multiply_b357451bb29f46828557b7b40bffd9fd_Out_2_Vector4, _Add_fe935ce735fd433d9a033556f6ea32e3_Out_2_Vector4);
						float4 _Add_daf05d0e205d44899f841b8b39d8ff51_Out_2_Vector4;
						Unity_Add_float4(_Multiply_b262b00a523f447982eec6e9bc025402_Out_2_Vector4, _Add_fe935ce735fd433d9a033556f6ea32e3_Out_2_Vector4, _Add_daf05d0e205d44899f841b8b39d8ff51_Out_2_Vector4);
						float4 _Multiply_a8faeafa564a4f66a4e42c5f60657d81_Out_2_Vector4;
						Unity_Multiply_float4_float4((_Lerp_7f46c6288e1b4440a81a62cbefb195df_Out_3_Float.xxxx), _Add_daf05d0e205d44899f841b8b39d8ff51_Out_2_Vector4, _Multiply_a8faeafa564a4f66a4e42c5f60657d81_Out_2_Vector4);
						float4 _Add_1f97575118404f2cb734c66908e59cb4_Out_2_Vector4;
						Unity_Add_float4(_Multiply_a8faeafa564a4f66a4e42c5f60657d81_Out_2_Vector4, _Add_daf05d0e205d44899f841b8b39d8ff51_Out_2_Vector4, _Add_1f97575118404f2cb734c66908e59cb4_Out_2_Vector4);
						float4 _Property_0933fbcf34e44cfabe5c8e3e275cde17_Out_0_Vector4 = _Texture_Map_2_Color;
						UnityTexture2D _Property_dada35c57c814dc38ba22cafea574d12_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_Texture_Map_2);
						float2 _Property_6548386a005a425f96f34845229024a7_Out_0_Vector2 = _Texture_Map_2_Tiling;
						float2 _TilingAndOffset_7cad89e959864608b541e79d1bfcbd15_Out_3_Vector2;
						Unity_TilingAndOffset_float(IN.uv0.xy, _Property_6548386a005a425f96f34845229024a7_Out_0_Vector2, float2 (0, 0), _TilingAndOffset_7cad89e959864608b541e79d1bfcbd15_Out_3_Vector2);
						float4 _SampleTexture2D_0648209e0cfa463ab8da8c1a167f278a_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_dada35c57c814dc38ba22cafea574d12_Out_0_Texture2D.tex, _Property_dada35c57c814dc38ba22cafea574d12_Out_0_Texture2D.samplerstate, _Property_dada35c57c814dc38ba22cafea574d12_Out_0_Texture2D.GetTransformedUV(_TilingAndOffset_7cad89e959864608b541e79d1bfcbd15_Out_3_Vector2));
						float _SampleTexture2D_0648209e0cfa463ab8da8c1a167f278a_R_4_Float = _SampleTexture2D_0648209e0cfa463ab8da8c1a167f278a_RGBA_0_Vector4.r;
						float _SampleTexture2D_0648209e0cfa463ab8da8c1a167f278a_G_5_Float = _SampleTexture2D_0648209e0cfa463ab8da8c1a167f278a_RGBA_0_Vector4.g;
						float _SampleTexture2D_0648209e0cfa463ab8da8c1a167f278a_B_6_Float = _SampleTexture2D_0648209e0cfa463ab8da8c1a167f278a_RGBA_0_Vector4.b;
						float _SampleTexture2D_0648209e0cfa463ab8da8c1a167f278a_A_7_Float = _SampleTexture2D_0648209e0cfa463ab8da8c1a167f278a_RGBA_0_Vector4.a;
						float4 _Multiply_23f0284a9a0b4000a2493aef83d30e52_Out_2_Vector4;
						Unity_Multiply_float4_float4(_Property_0933fbcf34e44cfabe5c8e3e275cde17_Out_0_Vector4, _SampleTexture2D_0648209e0cfa463ab8da8c1a167f278a_RGBA_0_Vector4, _Multiply_23f0284a9a0b4000a2493aef83d30e52_Out_2_Vector4);
						float4 _Add_787f31fb08be451e859304ca587a9f4f_Out_2_Vector4;
						Unity_Add_float4(_Add_1f97575118404f2cb734c66908e59cb4_Out_2_Vector4, _Multiply_23f0284a9a0b4000a2493aef83d30e52_Out_2_Vector4, _Add_787f31fb08be451e859304ca587a9f4f_Out_2_Vector4);
						float4 _Branch_84b1eb52593c46a9bef18362e8c83444_Out_3_Vector4;
						Unity_Branch_float4(_Property_1fba972cb5a841a0a2d65ae292208962_Out_0_Boolean, (_Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float.xxxx), _Add_787f31fb08be451e859304ca587a9f4f_Out_2_Vector4, _Branch_84b1eb52593c46a9bef18362e8c83444_Out_3_Vector4);
						float _Branch_33d7e3e7df5b4680aab81c644934bea7_Out_3_Float;
						Unity_Branch_float(_Property_1fba972cb5a841a0a2d65ae292208962_Out_0_Boolean, 1, _Property_6502ab343a0d46ee8a8439f1ee1e79b8_Out_0_Float, _Branch_33d7e3e7df5b4680aab81c644934bea7_Out_3_Float);
						float _Add_0a4f84bff1034b539944421a0027ef76_Out_2_Float;
						Unity_Add_float(_Branch_33d7e3e7df5b4680aab81c644934bea7_Out_3_Float, _Multiply_ab98096a081142c5b1c533d7ffb47f2c_Out_2_Float, _Add_0a4f84bff1034b539944421a0027ef76_Out_2_Float);
						float _Multiply_ac915d0f52644d84a1d3c298034576fd_Out_2_Float;
						Unity_Multiply_float_float(_Smoothstep_9c4f5d53523943fdbdac30cc6167e869_Out_3_Float, _Add_0a4f84bff1034b539944421a0027ef76_Out_2_Float, _Multiply_ac915d0f52644d84a1d3c298034576fd_Out_2_Float);
						float _Subtract_99cec9cf5ed84ec993430a0f4c870c5d_Out_2_Float;
						Unity_Subtract_float(_Multiply_ac915d0f52644d84a1d3c298034576fd_Out_2_Float, _Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float, _Subtract_99cec9cf5ed84ec993430a0f4c870c5d_Out_2_Float);
						float _Multiply_d2171dc2e041426995affe91e4ed7cba_Out_2_Float;
						Unity_Multiply_float_float(_Smoothstep_9c4f5d53523943fdbdac30cc6167e869_Out_3_Float, _Subtract_99cec9cf5ed84ec993430a0f4c870c5d_Out_2_Float, _Multiply_d2171dc2e041426995affe91e4ed7cba_Out_2_Float);
						float _Split_5f0123f7df69460cbb4a691f2399f61d_R_1_Float = IN.ObjectSpacePosition[0];
						float _Split_5f0123f7df69460cbb4a691f2399f61d_G_2_Float = IN.ObjectSpacePosition[1];
						float _Split_5f0123f7df69460cbb4a691f2399f61d_B_3_Float = IN.ObjectSpacePosition[2];
						float _Split_5f0123f7df69460cbb4a691f2399f61d_A_4_Float = 0;
						float _Multiply_3d7fb7cc76f24307878dc56a128a9b3c_Out_2_Float;
						Unity_Multiply_float_float(_Split_5f0123f7df69460cbb4a691f2399f61d_G_2_Float, -1.68, _Multiply_3d7fb7cc76f24307878dc56a128a9b3c_Out_2_Float);
						float _Property_904048cbe9364c8c9cb4172db460411f_Out_0_Float = _Wipe_Dissolve;
						float _Add_4d3c22f05a6b496d9018982fd996b8b4_Out_2_Float;
						Unity_Add_float(_Multiply_3d7fb7cc76f24307878dc56a128a9b3c_Out_2_Float, _Property_904048cbe9364c8c9cb4172db460411f_Out_0_Float, _Add_4d3c22f05a6b496d9018982fd996b8b4_Out_2_Float);
						float _Split_68403094e5c949a8b4eca9b1d0b1adbc_R_1_Float = IN.ObjectSpacePosition[0];
						float _Split_68403094e5c949a8b4eca9b1d0b1adbc_G_2_Float = IN.ObjectSpacePosition[1];
						float _Split_68403094e5c949a8b4eca9b1d0b1adbc_B_3_Float = IN.ObjectSpacePosition[2];
						float _Split_68403094e5c949a8b4eca9b1d0b1adbc_A_4_Float = 0;
						float _Multiply_28e9cbb76cf14704bb473c4cdb599636_Out_2_Float;
						Unity_Multiply_float_float(-0.2, IN.TimeParameters.x, _Multiply_28e9cbb76cf14704bb473c4cdb599636_Out_2_Float);
						float2 _Vector2_8a57a32b27ef4c4e96eaa4bbbf313ab3_Out_0_Vector2 = float2(_Multiply_28e9cbb76cf14704bb473c4cdb599636_Out_2_Float, 1);
						float2 _TilingAndOffset_878eebad1f1b4cd6824ddcc4a95d5eb2_Out_3_Vector2;
						Unity_TilingAndOffset_float((_Split_68403094e5c949a8b4eca9b1d0b1adbc_G_2_Float.xx), float2 (1, 3.77), _Vector2_8a57a32b27ef4c4e96eaa4bbbf313ab3_Out_0_Vector2, _TilingAndOffset_878eebad1f1b4cd6824ddcc4a95d5eb2_Out_3_Vector2);
						float _GradientNoise_0a5102d2d563452aa3a035b66dbc6f33_Out_2_Float;
						Unity_GradientNoise_LegacyMod_float(_TilingAndOffset_878eebad1f1b4cd6824ddcc4a95d5eb2_Out_3_Vector2, 10, _GradientNoise_0a5102d2d563452aa3a035b66dbc6f33_Out_2_Float);
						float _Smoothstep_1431e78ded494596a99506c9da8a3ba6_Out_3_Float;
						Unity_Smoothstep_float(0.45, 1.98, _GradientNoise_0a5102d2d563452aa3a035b66dbc6f33_Out_2_Float, _Smoothstep_1431e78ded494596a99506c9da8a3ba6_Out_3_Float);
						float _Add_8e0e6a1fade64970ae7b6834e7eb811c_Out_2_Float;
						Unity_Add_float(_Add_4d3c22f05a6b496d9018982fd996b8b4_Out_2_Float, _Smoothstep_1431e78ded494596a99506c9da8a3ba6_Out_3_Float, _Add_8e0e6a1fade64970ae7b6834e7eb811c_Out_2_Float);
						float _Split_f24a375efe3c4e8fb63f7e4b9bd5a7a3_R_1_Float = IN.ObjectSpacePosition[0];
						float _Split_f24a375efe3c4e8fb63f7e4b9bd5a7a3_G_2_Float = IN.ObjectSpacePosition[1];
						float _Split_f24a375efe3c4e8fb63f7e4b9bd5a7a3_B_3_Float = IN.ObjectSpacePosition[2];
						float _Split_f24a375efe3c4e8fb63f7e4b9bd5a7a3_A_4_Float = 0;
						float2 _TilingAndOffset_a9253d5576d34f679e28049e332224c0_Out_3_Vector2;
						Unity_TilingAndOffset_float((_Split_f24a375efe3c4e8fb63f7e4b9bd5a7a3_G_2_Float.xx), float2 (1, 1), float2 (0, 0), _TilingAndOffset_a9253d5576d34f679e28049e332224c0_Out_3_Vector2);
						float _Voronoi_da891f6a290043468cd3031772496b84_Out_3_Float;
						float _Voronoi_da891f6a290043468cd3031772496b84_Cells_4_Float;
						Unity_Voronoi_LegacySine_float(_TilingAndOffset_a9253d5576d34f679e28049e332224c0_Out_3_Vector2, 0, 5.76, _Voronoi_da891f6a290043468cd3031772496b84_Out_3_Float, _Voronoi_da891f6a290043468cd3031772496b84_Cells_4_Float);
						float _Smoothstep_fb58a928e4104f0ea19400d22b4f3a08_Out_3_Float;
						Unity_Smoothstep_float(0.52, 0.36, _Voronoi_da891f6a290043468cd3031772496b84_Out_3_Float, _Smoothstep_fb58a928e4104f0ea19400d22b4f3a08_Out_3_Float);
						float _OneMinus_ccb8dc10171b4ac6a5e4cbdc06c7b517_Out_1_Float;
						Unity_OneMinus_float(_Smoothstep_fb58a928e4104f0ea19400d22b4f3a08_Out_3_Float, _OneMinus_ccb8dc10171b4ac6a5e4cbdc06c7b517_Out_1_Float);
						float _Add_d8f4bb42acf04ae68066deb8c9db36ec_Out_2_Float;
						Unity_Add_float(1, _Add_4d3c22f05a6b496d9018982fd996b8b4_Out_2_Float, _Add_d8f4bb42acf04ae68066deb8c9db36ec_Out_2_Float);
						float _Lerp_a5193f77eb664676bd232a1d9b9f6fe9_Out_3_Float;
						Unity_Lerp_float(0, _OneMinus_ccb8dc10171b4ac6a5e4cbdc06c7b517_Out_1_Float, _Add_d8f4bb42acf04ae68066deb8c9db36ec_Out_2_Float, _Lerp_a5193f77eb664676bd232a1d9b9f6fe9_Out_3_Float);
						float _Add_f940bd52cebd456899eef75da13a89e3_Out_2_Float;
						Unity_Add_float(_Add_8e0e6a1fade64970ae7b6834e7eb811c_Out_2_Float, _Lerp_a5193f77eb664676bd232a1d9b9f6fe9_Out_3_Float, _Add_f940bd52cebd456899eef75da13a89e3_Out_2_Float);
						float _Multiply_3fe1333e2a70422a8304793e40917a27_Out_2_Float;
						Unity_Multiply_float_float(_Multiply_d2171dc2e041426995affe91e4ed7cba_Out_2_Float, _Add_f940bd52cebd456899eef75da13a89e3_Out_2_Float, _Multiply_3fe1333e2a70422a8304793e40917a27_Out_2_Float);
						float _OneMinus_866ca5b74db04b618ba1c46121485e21_Out_1_Float;
						Unity_OneMinus_float(_Multiply_3fe1333e2a70422a8304793e40917a27_Out_2_Float, _OneMinus_866ca5b74db04b618ba1c46121485e21_Out_1_Float);
						surface.BaseColor = (_Branch_84b1eb52593c46a9bef18362e8c83444_Out_3_Vector4.xyz);
						surface.NormalTS = IN.TangentSpaceNormal;
						surface.Emission = (_Branch_84b1eb52593c46a9bef18362e8c83444_Out_3_Vector4.xyz);
						surface.Metallic = 0;
						surface.Smoothness = 0;
						surface.Occlusion = 1;
						surface.Alpha = _Multiply_d2171dc2e041426995affe91e4ed7cba_Out_2_Float;
						surface.AlphaClipThreshold = _OneMinus_866ca5b74db04b618ba1c46121485e21_Out_1_Float;
						return surface;
					}

					// --------------------------------------------------
					// Build Graph Inputs
					#ifdef HAVE_VFX_MODIFICATION
					#define VFX_SRP_ATTRIBUTES Attributes
					#define VFX_SRP_VARYINGS Varyings
					#define VFX_SRP_SURFACE_INPUTS SurfaceDescriptionInputs
					#endif
					VertexDescriptionInputs BuildVertexDescriptionInputs(Attributes input)
					{
						VertexDescriptionInputs output;
						ZERO_INITIALIZE(VertexDescriptionInputs, output);

						output.ObjectSpaceNormal = input.normalOS;
						output.ObjectSpaceTangent = input.tangentOS.xyz;
						output.ObjectSpacePosition = input.positionOS;
						output.WorldSpacePosition = TransformObjectToWorld(input.positionOS);
						output.TimeParameters = _TimeParameters.xyz;

						return output;
					}
					SurfaceDescriptionInputs BuildSurfaceDescriptionInputs(Varyings input)
					{
						SurfaceDescriptionInputs output;
						ZERO_INITIALIZE(SurfaceDescriptionInputs, output);

					#ifdef HAVE_VFX_MODIFICATION
					#if VFX_USE_GRAPH_VALUES
						uint instanceActiveIndex = asuint(UNITY_ACCESS_INSTANCED_PROP(PerInstance, _InstanceActiveIndex));
						/* WARNING: $splice Could not find named fragment 'VFXLoadGraphValues' */
					#endif
						/* WARNING: $splice Could not find named fragment 'VFXSetFragInputs' */

					#endif



						// must use interpolated tangent, bitangent and normal before they are normalized in the pixel shader.
						float3 unnormalizedNormalWS = input.normalWS;
						const float renormFactor = 1.0 / length(unnormalizedNormalWS);


						output.WorldSpaceNormal = renormFactor * input.normalWS.xyz;      // we want a unit length Normal Vector node in shader graph
						output.TangentSpaceNormal = float3(0.0f, 0.0f, 1.0f);


						output.WorldSpaceViewDirection = GetWorldSpaceNormalizeViewDir(input.positionWS);
						output.WorldSpacePosition = input.positionWS;
						output.ObjectSpacePosition = TransformWorldToObject(input.positionWS);

						#if UNITY_UV_STARTS_AT_TOP
						#else
						#endif


						output.uv0 = input.texCoord0;
						output.TimeParameters = _TimeParameters.xyz; // This is mainly for LW as HD overwrite this value
					#if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
					#define BUILD_SURFACE_DESCRIPTION_INPUTS_OUTPUT_FACESIGN output.FaceSign =                    IS_FRONT_VFACE(input.cullFace, true, false);
					#else
					#define BUILD_SURFACE_DESCRIPTION_INPUTS_OUTPUT_FACESIGN
					#endif
					#undef BUILD_SURFACE_DESCRIPTION_INPUTS_OUTPUT_FACESIGN

							return output;
					}

					// --------------------------------------------------
					// Main

					#include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/Varyings.hlsl"
					#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/UnityGBuffer.hlsl"
					#include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/PBRGBufferPass.hlsl"

					// --------------------------------------------------
					// Visual Effect Vertex Invocations
					#ifdef HAVE_VFX_MODIFICATION
					#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/VisualEffectVertex.hlsl"
					#endif

					ENDHLSL
					}
					Pass
					{
						Name "DepthNormals"
						Tags
						{
							"LightMode" = "DepthNormals"
						}

						// Render State
						Cull Back
						ZTest LEqual
						ZWrite On

						// Debug
						// <None>

						// --------------------------------------------------
						// Pass

						HLSLPROGRAM

						// Pragmas
						#pragma target 2.0
						#pragma multi_compile_instancing
						#pragma vertex vert
						#pragma fragment frag

						// Keywords
						// PassKeywords: <None>
						// GraphKeywords: <None>

						// Defines

						#define _NORMALMAP 1
						#define _NORMAL_DROPOFF_TS 1
						#define ATTRIBUTES_NEED_NORMAL
						#define ATTRIBUTES_NEED_TANGENT
						#define ATTRIBUTES_NEED_TEXCOORD1
						#define VARYINGS_NEED_POSITION_WS
						#define VARYINGS_NEED_NORMAL_WS
						#define VARYINGS_NEED_TANGENT_WS
						#define FEATURES_GRAPH_VERTEX
						/* WARNING: $splice Could not find named fragment 'PassInstancing' */
						#define SHADERPASS SHADERPASS_DEPTHNORMALS
						#define _ALPHATEST_ON 1


						// custom interpolator pre-include
						/* WARNING: $splice Could not find named fragment 'sgci_CustomInterpolatorPreInclude' */

						// Includes
						#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"
						#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RenderingLayers.hlsl"
						#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
						#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Texture.hlsl"
						#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
						#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
						#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Input.hlsl"
						#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/TextureStack.hlsl"
						#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ShaderGraphFunctions.hlsl"
						#include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/ShaderPass.hlsl"

						// --------------------------------------------------
						// Structs and Packing

						// custom interpolators pre packing
						/* WARNING: $splice Could not find named fragment 'CustomInterpolatorPrePacking' */

						struct Attributes
						{
							 float3 positionOS : POSITION;
							 float3 normalOS : NORMAL;
							 float4 tangentOS : TANGENT;
							 float4 uv1 : TEXCOORD1;
							#if UNITY_ANY_INSTANCING_ENABLED
							 uint instanceID : INSTANCEID_SEMANTIC;
							#endif
						};
						struct Varyings
						{
							 float4 positionCS : SV_POSITION;
							 float3 positionWS;
							 float3 normalWS;
							 float4 tangentWS;
							#if UNITY_ANY_INSTANCING_ENABLED
							 uint instanceID : CUSTOM_INSTANCE_ID;
							#endif
							#if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
							 uint stereoTargetEyeIndexAsBlendIdx0 : BLENDINDICES0;
							#endif
							#if (defined(UNITY_STEREO_INSTANCING_ENABLED))
							 uint stereoTargetEyeIndexAsRTArrayIdx : SV_RenderTargetArrayIndex;
							#endif
							#if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
							 FRONT_FACE_TYPE cullFace : FRONT_FACE_SEMANTIC;
							#endif
						};
						struct SurfaceDescriptionInputs
						{
							 float3 WorldSpaceNormal;
							 float3 TangentSpaceNormal;
							 float3 WorldSpaceViewDirection;
							 float3 ObjectSpacePosition;
							 float3 WorldSpacePosition;
							 float3 TimeParameters;
						};
						struct VertexDescriptionInputs
						{
							 float3 ObjectSpaceNormal;
							 float3 ObjectSpaceTangent;
							 float3 ObjectSpacePosition;
							 float3 WorldSpacePosition;
							 float3 TimeParameters;
						};
						struct PackedVaryings
						{
							 float4 positionCS : SV_POSITION;
							 float4 tangentWS : INTERP0;
							 float3 positionWS : INTERP1;
							 float3 normalWS : INTERP2;
							#if UNITY_ANY_INSTANCING_ENABLED
							 uint instanceID : CUSTOM_INSTANCE_ID;
							#endif
							#if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
							 uint stereoTargetEyeIndexAsBlendIdx0 : BLENDINDICES0;
							#endif
							#if (defined(UNITY_STEREO_INSTANCING_ENABLED))
							 uint stereoTargetEyeIndexAsRTArrayIdx : SV_RenderTargetArrayIndex;
							#endif
							#if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
							 FRONT_FACE_TYPE cullFace : FRONT_FACE_SEMANTIC;
							#endif
						};

						PackedVaryings PackVaryings(Varyings input)
						{
							PackedVaryings output;
							ZERO_INITIALIZE(PackedVaryings, output);
							output.positionCS = input.positionCS;
							output.tangentWS.xyzw = input.tangentWS;
							output.positionWS.xyz = input.positionWS;
							output.normalWS.xyz = input.normalWS;
							#if UNITY_ANY_INSTANCING_ENABLED
							output.instanceID = input.instanceID;
							#endif
							#if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
							output.stereoTargetEyeIndexAsBlendIdx0 = input.stereoTargetEyeIndexAsBlendIdx0;
							#endif
							#if (defined(UNITY_STEREO_INSTANCING_ENABLED))
							output.stereoTargetEyeIndexAsRTArrayIdx = input.stereoTargetEyeIndexAsRTArrayIdx;
							#endif
							#if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
							output.cullFace = input.cullFace;
							#endif
							return output;
						}

						Varyings UnpackVaryings(PackedVaryings input)
						{
							Varyings output;
							output.positionCS = input.positionCS;
							output.tangentWS = input.tangentWS.xyzw;
							output.positionWS = input.positionWS.xyz;
							output.normalWS = input.normalWS.xyz;
							#if UNITY_ANY_INSTANCING_ENABLED
							output.instanceID = input.instanceID;
							#endif
							#if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
							output.stereoTargetEyeIndexAsBlendIdx0 = input.stereoTargetEyeIndexAsBlendIdx0;
							#endif
							#if (defined(UNITY_STEREO_INSTANCING_ENABLED))
							output.stereoTargetEyeIndexAsRTArrayIdx = input.stereoTargetEyeIndexAsRTArrayIdx;
							#endif
							#if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
							output.cullFace = input.cullFace;
							#endif
							return output;
						}


						// --------------------------------------------------
						// Graph

						// Graph Properties
						CBUFFER_START(UnityPerMaterial)
						float4 _Texture_Map_Color_1;
						float _Fresnel_Power;
						float _Fresnel_Edge_2;
						float _Fresnel_Edge_1;
						float2 _Texture_Map_1_Tiling;
						float _Transparency;
						float _N_Map_2_Scroll_Speed;
						float _N_Map_1_Scroll_Speed;
						float _N_Map_2_Tiling;
						float _N_Map_1_Tiling;
						float _Noise_Maps_Brightness;
						float _Seed;
						float4 _Noise_Map_1_TexelSize;
						float4 _Noise_Map_2_TexelSize;
						float4 _Texture_Map_1_TexelSize;
						float _Grain_Amount;
						float _Grain_On_Off;
						float _Wobble_Amplitude;
						float _Wobble_Frequency;
						float _Wobble_Band_Scale;
						float _Wobble_Scroll_Speed;
						float _Flicker_Amount;
						float _Wobble_Visualize_On_Off;
						float _Wipe_Dissolve;
						float4 _Texture_Map_2_TexelSize;
						float4 _Texture_Map_2_Color;
						float2 _Texture_Map_2_Tiling;
						CBUFFER_END


							// Object and Global properties
							SAMPLER(SamplerState_Linear_Repeat);
							TEXTURE2D(_Noise_Map_1);
							SAMPLER(sampler_Noise_Map_1);
							TEXTURE2D(_Noise_Map_2);
							SAMPLER(sampler_Noise_Map_2);
							TEXTURE2D(_Texture_Map_1);
							SAMPLER(sampler_Texture_Map_1);
							TEXTURE2D(_Texture_Map_2);
							SAMPLER(sampler_Texture_Map_2);

							// Graph Includes
							#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Hashes.hlsl"

							// -- Property used by ScenePickingPass
							#ifdef SCENEPICKINGPASS
							float4 _SelectionID;
							#endif

							// -- Properties used by SceneSelectionPass
							#ifdef SCENESELECTIONPASS
							int _ObjectId;
							int _PassValue;
							#endif

							// Graph Functions

							void Unity_Multiply_float_float(float A, float B, out float Out)
							{
								Out = A * B;
							}

							void Unity_TilingAndOffset_float(float2 UV, float2 Tiling, float2 Offset, out float2 Out)
							{
								Out = UV * Tiling + Offset;
							}

							float Unity_SimpleNoise_ValueNoise_Deterministic_float(float2 uv)
							{
								float2 i = floor(uv);
								float2 f = frac(uv);
								f = f * f * (3.0 - 2.0 * f);
								uv = abs(frac(uv) - 0.5);
								float2 c0 = i + float2(0.0, 0.0);
								float2 c1 = i + float2(1.0, 0.0);
								float2 c2 = i + float2(0.0, 1.0);
								float2 c3 = i + float2(1.0, 1.0);
								float r0; Hash_Tchou_2_1_float(c0, r0);
								float r1; Hash_Tchou_2_1_float(c1, r1);
								float r2; Hash_Tchou_2_1_float(c2, r2);
								float r3; Hash_Tchou_2_1_float(c3, r3);
								float bottomOfGrid = lerp(r0, r1, f.x);
								float topOfGrid = lerp(r2, r3, f.x);
								float t = lerp(bottomOfGrid, topOfGrid, f.y);
								return t;
							}

							void Unity_SimpleNoise_Deterministic_float(float2 UV, float Scale, out float Out)
							{
								float freq, amp;
								Out = 0.0f;
								freq = pow(2.0, float(0));
								amp = pow(0.5, float(3 - 0));
								Out += Unity_SimpleNoise_ValueNoise_Deterministic_float(float2(UV.xy*(Scale / freq)))*amp;
								freq = pow(2.0, float(1));
								amp = pow(0.5, float(3 - 1));
								Out += Unity_SimpleNoise_ValueNoise_Deterministic_float(float2(UV.xy*(Scale / freq)))*amp;
								freq = pow(2.0, float(2));
								amp = pow(0.5, float(3 - 2));
								Out += Unity_SimpleNoise_ValueNoise_Deterministic_float(float2(UV.xy*(Scale / freq)))*amp;
							}

							void Unity_OneMinus_float(float In, out float Out)
							{
								Out = 1 - In;
							}

							void Unity_Round_float(float In, out float Out)
							{
								Out = round(In);
							}

							void Unity_Add_float(float A, float B, out float Out)
							{
								Out = A + B;
							}

							void Unity_RandomRange_float(float2 Seed, float Min, float Max, out float Out)
							{
								 float randomno = frac(sin(dot(Seed, float2(12.9898, 78.233)))*43758.5453);
								 Out = lerp(Min, Max, randomno);
							}

							void Unity_Step_float(float Edge, float In, out float Out)
							{
								Out = step(Edge, In);
							}

							void Unity_Smoothstep_float(float Edge1, float Edge2, float In, out float Out)
							{
								Out = smoothstep(Edge1, Edge2, In);
							}

							void Unity_Add_float3(float3 A, float3 B, out float3 Out)
							{
								Out = A + B;
							}

							void Unity_Branch_float(float Predicate, float True, float False, out float Out)
							{
								Out = Predicate ? True : False;
							}

							void Unity_FresnelEffect_float(float3 Normal, float3 ViewDir, float Power, out float Out)
							{
								Out = pow((1.0 - saturate(dot(normalize(Normal), normalize(ViewDir)))), Power);
							}

							void Unity_Subtract_float(float A, float B, out float Out)
							{
								Out = A - B;
							}

							float2 Unity_GradientNoise_LegacyMod_Dir_float(float2 p)
							{
								float x; Hash_LegacyMod_2_1_float(p, x);
								return normalize(float2(x - floor(x + 0.5), abs(x) - 0.5));
							}

							void Unity_GradientNoise_LegacyMod_float(float2 UV, float3 Scale, out float Out)
							{
								float2 p = UV * Scale.xy;
								float2 ip = floor(p);
								float2 fp = frac(p);
								float d00 = dot(Unity_GradientNoise_LegacyMod_Dir_float(ip), fp);
								float d01 = dot(Unity_GradientNoise_LegacyMod_Dir_float(ip + float2(0, 1)), fp - float2(0, 1));
								float d10 = dot(Unity_GradientNoise_LegacyMod_Dir_float(ip + float2(1, 0)), fp - float2(1, 0));
								float d11 = dot(Unity_GradientNoise_LegacyMod_Dir_float(ip + float2(1, 1)), fp - float2(1, 1));
								fp = fp * fp * fp * (fp * (fp * 6 - 15) + 10);
								Out = lerp(lerp(d00, d01, fp.y), lerp(d10, d11, fp.y), fp.x) + 0.5;
							}

							float2 Unity_Voronoi_RandomVector_LegacySine_float(float2 UV, float offset)
							{
								Hash_LegacySine_2_2_float(UV, UV);
								return float2(sin(UV.y * offset), cos(UV.x * offset)) * 0.5 + 0.5;
							}

							void Unity_Voronoi_LegacySine_float(float2 UV, float AngleOffset, float CellDensity, out float Out, out float Cells)
							{
								float2 g = floor(UV * CellDensity);
								float2 f = frac(UV * CellDensity);
								float t = 8.0;
								float3 res = float3(8.0, 0.0, 0.0);
								for (int y = -1; y <= 1; y++)
								{
									for (int x = -1; x <= 1; x++)
									{
										float2 lattice = float2(x, y);
										float2 offset = Unity_Voronoi_RandomVector_LegacySine_float(lattice + g, AngleOffset);
										float d = distance(lattice + offset, f);
										if (d < res.x)
										{
											res = float3(d, offset.x, offset.y);
											Out = res.x;
											Cells = res.y;
										}
									}
								}
							}

							void Unity_Lerp_float(float A, float B, float T, out float Out)
							{
								Out = lerp(A, B, T);
							}

							// Custom interpolators pre vertex
							/* WARNING: $splice Could not find named fragment 'CustomInterpolatorPreVertex' */

							// Graph Vertex
							struct VertexDescription
							{
								float3 Position;
								float3 Normal;
								float3 Tangent;
							};

							VertexDescription VertexDescriptionFunction(VertexDescriptionInputs IN)
							{
								VertexDescription description = (VertexDescription)0;
								float3 _Transform_97a7a47d62834f51bce7bb57e4568bcd_Out_1_Vector3;
								_Transform_97a7a47d62834f51bce7bb57e4568bcd_Out_1_Vector3 = TransformObjectToWorld(IN.ObjectSpacePosition.xyz);
								float _Split_ab64d63b462d45ff9ba8e21e2bfed801_R_1_Float = IN.WorldSpacePosition[0];
								float _Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float = IN.WorldSpacePosition[1];
								float _Split_ab64d63b462d45ff9ba8e21e2bfed801_B_3_Float = IN.WorldSpacePosition[2];
								float _Split_ab64d63b462d45ff9ba8e21e2bfed801_A_4_Float = 0;
								float _Property_4196d712f0d84401a2a222fbaf2816be_Out_0_Float = _Wobble_Scroll_Speed;
								float _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float;
								Unity_Multiply_float_float(_Property_4196d712f0d84401a2a222fbaf2816be_Out_0_Float, IN.TimeParameters.x, _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float);
								float2 _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2 = float2(0, _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float);
								float2 _TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2;
								Unity_TilingAndOffset_float((_Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float.xx), float2 (1, 1), _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2, _TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2);
								float _SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float;
								Unity_SimpleNoise_Deterministic_float(_TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2, 20.9, _SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float);
								float _Property_93609b34044b44a39a99f8ef79624113_Out_0_Float = _Wobble_Frequency;
								float _OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float;
								Unity_OneMinus_float(_Property_93609b34044b44a39a99f8ef79624113_Out_0_Float, _OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float);
								float _Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float;
								Unity_Multiply_float_float(IN.TimeParameters.x, 1, _Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float);
								float _Round_8fbf770481d44249b358d82b72722eea_Out_1_Float;
								Unity_Round_float(_Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float, _Round_8fbf770481d44249b358d82b72722eea_Out_1_Float);
								float _Property_a92e3287f75149d38c13f1507fa9ff78_Out_0_Float = _Seed;
								float _Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float;
								Unity_Add_float(_Round_8fbf770481d44249b358d82b72722eea_Out_1_Float, _Property_a92e3287f75149d38c13f1507fa9ff78_Out_0_Float, _Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float);
								float _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float;
								Unity_RandomRange_float((_Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float.xx), 0, 1, _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float);
								float _Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float;
								Unity_Step_float(_OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float, _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float, _Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float);
								float _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float;
								Unity_RandomRange_float((_Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float.xx), 1, 2, _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float);
								float _Property_7e300af1ea7e4f24893ad39051b75a7a_Out_0_Float = _Wobble_Band_Scale;
								float2 _Vector2_1d52929f671a482d92631710dd020ac4_Out_0_Vector2 = float2(0.01, _Property_7e300af1ea7e4f24893ad39051b75a7a_Out_0_Float);
								float2 _TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2;
								Unity_TilingAndOffset_float((_Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float.xx), _Vector2_1d52929f671a482d92631710dd020ac4_Out_0_Vector2, _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2, _TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2);
								float _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float;
								Unity_SimpleNoise_Deterministic_float(_TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2, 50, _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float);
								float _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float;
								Unity_Smoothstep_float(0.5, _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float, _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float, _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float);
								float _Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float;
								Unity_Multiply_float_float(_Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float, _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float, _Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float);
								float _Property_07b525a3b50c454e80e6b9e346b83007_Out_0_Float = _Wobble_Amplitude;
								float _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float;
								Unity_Multiply_float_float(_Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float, _Property_07b525a3b50c454e80e6b9e346b83007_Out_0_Float, _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float);
								float _Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float;
								Unity_Multiply_float_float(_SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float, _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float, _Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float);
								float3 _Vector3_62608343b31842c7a84766a9cd193ee4_Out_0_Vector3 = float3(_Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float, 0, 0);
								float3 _Add_c05962f78b564cbc92db709209da5698_Out_2_Vector3;
								Unity_Add_float3(_Transform_97a7a47d62834f51bce7bb57e4568bcd_Out_1_Vector3, _Vector3_62608343b31842c7a84766a9cd193ee4_Out_0_Vector3, _Add_c05962f78b564cbc92db709209da5698_Out_2_Vector3);
								float3 _Transform_2c4386bf724944b4a6e78d142f57478d_Out_1_Vector3;
								_Transform_2c4386bf724944b4a6e78d142f57478d_Out_1_Vector3 = TransformWorldToObject(_Add_c05962f78b564cbc92db709209da5698_Out_2_Vector3.xyz);
								description.Position = _Transform_2c4386bf724944b4a6e78d142f57478d_Out_1_Vector3;
								description.Normal = IN.ObjectSpaceNormal;
								description.Tangent = IN.ObjectSpaceTangent;
								return description;
							}

							// Custom interpolators, pre surface
							#ifdef FEATURES_GRAPH_VERTEX
							Varyings CustomInterpolatorPassThroughFunc(inout Varyings output, VertexDescription input)
							{
							return output;
							}
							#define CUSTOMINTERPOLATOR_VARYPASSTHROUGH_FUNC
							#endif

							// Graph Pixel
							struct SurfaceDescription
							{
								float3 NormalTS;
								float Alpha;
								float AlphaClipThreshold;
							};

							SurfaceDescription SurfaceDescriptionFunction(SurfaceDescriptionInputs IN)
							{
								SurfaceDescription surface = (SurfaceDescription)0;
								float _Property_a4d8ec16e7424c64a0d9e78ef3f4dcd9_Out_0_Float = _Flicker_Amount;
								float _Property_a92e3287f75149d38c13f1507fa9ff78_Out_0_Float = _Seed;
								float _Add_6d55d36dea5046c4b027d6302734c700_Out_2_Float;
								Unity_Add_float(IN.TimeParameters.x, _Property_a92e3287f75149d38c13f1507fa9ff78_Out_0_Float, _Add_6d55d36dea5046c4b027d6302734c700_Out_2_Float);
								float _RandomRange_4606508e03fb4784bab814f9740658cc_Out_3_Float;
								Unity_RandomRange_float((_Add_6d55d36dea5046c4b027d6302734c700_Out_2_Float.xx), 0.71, 1, _RandomRange_4606508e03fb4784bab814f9740658cc_Out_3_Float);
								float _Smoothstep_9c4f5d53523943fdbdac30cc6167e869_Out_3_Float;
								Unity_Smoothstep_float(_Property_a4d8ec16e7424c64a0d9e78ef3f4dcd9_Out_0_Float, 0.8, _RandomRange_4606508e03fb4784bab814f9740658cc_Out_3_Float, _Smoothstep_9c4f5d53523943fdbdac30cc6167e869_Out_3_Float);
								float _Property_1fba972cb5a841a0a2d65ae292208962_Out_0_Boolean = _Wobble_Visualize_On_Off;
								float _Property_6502ab343a0d46ee8a8439f1ee1e79b8_Out_0_Float = _Transparency;
								float _Branch_33d7e3e7df5b4680aab81c644934bea7_Out_3_Float;
								Unity_Branch_float(_Property_1fba972cb5a841a0a2d65ae292208962_Out_0_Boolean, 1, _Property_6502ab343a0d46ee8a8439f1ee1e79b8_Out_0_Float, _Branch_33d7e3e7df5b4680aab81c644934bea7_Out_3_Float);
								float _Property_cb2bc69191784322aaca0af4edc3ca3d_Out_0_Float = _Fresnel_Edge_1;
								float _Property_f6d99a52a63c4052b03695a8e05ecaf6_Out_0_Float = _Fresnel_Edge_2;
								float _Property_4d89683eb65541c6829789be488bca21_Out_0_Float = _Fresnel_Power;
								float _FresnelEffect_c4b19c1720de4609a4209f8748eba013_Out_3_Float;
								Unity_FresnelEffect_float(IN.WorldSpaceNormal, IN.WorldSpaceViewDirection, _Property_4d89683eb65541c6829789be488bca21_Out_0_Float, _FresnelEffect_c4b19c1720de4609a4209f8748eba013_Out_3_Float);
								float _Smoothstep_e28c681423324464be1388d6097ec1b9_Out_3_Float;
								Unity_Smoothstep_float(_Property_cb2bc69191784322aaca0af4edc3ca3d_Out_0_Float, _Property_f6d99a52a63c4052b03695a8e05ecaf6_Out_0_Float, _FresnelEffect_c4b19c1720de4609a4209f8748eba013_Out_3_Float, _Smoothstep_e28c681423324464be1388d6097ec1b9_Out_3_Float);
								float _Multiply_ab98096a081142c5b1c533d7ffb47f2c_Out_2_Float;
								Unity_Multiply_float_float(_Smoothstep_e28c681423324464be1388d6097ec1b9_Out_3_Float, _Property_6502ab343a0d46ee8a8439f1ee1e79b8_Out_0_Float, _Multiply_ab98096a081142c5b1c533d7ffb47f2c_Out_2_Float);
								float _Add_0a4f84bff1034b539944421a0027ef76_Out_2_Float;
								Unity_Add_float(_Branch_33d7e3e7df5b4680aab81c644934bea7_Out_3_Float, _Multiply_ab98096a081142c5b1c533d7ffb47f2c_Out_2_Float, _Add_0a4f84bff1034b539944421a0027ef76_Out_2_Float);
								float _Multiply_ac915d0f52644d84a1d3c298034576fd_Out_2_Float;
								Unity_Multiply_float_float(_Smoothstep_9c4f5d53523943fdbdac30cc6167e869_Out_3_Float, _Add_0a4f84bff1034b539944421a0027ef76_Out_2_Float, _Multiply_ac915d0f52644d84a1d3c298034576fd_Out_2_Float);
								float _Split_ab64d63b462d45ff9ba8e21e2bfed801_R_1_Float = IN.WorldSpacePosition[0];
								float _Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float = IN.WorldSpacePosition[1];
								float _Split_ab64d63b462d45ff9ba8e21e2bfed801_B_3_Float = IN.WorldSpacePosition[2];
								float _Split_ab64d63b462d45ff9ba8e21e2bfed801_A_4_Float = 0;
								float _Property_4196d712f0d84401a2a222fbaf2816be_Out_0_Float = _Wobble_Scroll_Speed;
								float _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float;
								Unity_Multiply_float_float(_Property_4196d712f0d84401a2a222fbaf2816be_Out_0_Float, IN.TimeParameters.x, _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float);
								float2 _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2 = float2(0, _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float);
								float2 _TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2;
								Unity_TilingAndOffset_float((_Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float.xx), float2 (1, 1), _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2, _TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2);
								float _SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float;
								Unity_SimpleNoise_Deterministic_float(_TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2, 20.9, _SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float);
								float _Property_93609b34044b44a39a99f8ef79624113_Out_0_Float = _Wobble_Frequency;
								float _OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float;
								Unity_OneMinus_float(_Property_93609b34044b44a39a99f8ef79624113_Out_0_Float, _OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float);
								float _Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float;
								Unity_Multiply_float_float(IN.TimeParameters.x, 1, _Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float);
								float _Round_8fbf770481d44249b358d82b72722eea_Out_1_Float;
								Unity_Round_float(_Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float, _Round_8fbf770481d44249b358d82b72722eea_Out_1_Float);
								float _Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float;
								Unity_Add_float(_Round_8fbf770481d44249b358d82b72722eea_Out_1_Float, _Property_a92e3287f75149d38c13f1507fa9ff78_Out_0_Float, _Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float);
								float _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float;
								Unity_RandomRange_float((_Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float.xx), 0, 1, _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float);
								float _Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float;
								Unity_Step_float(_OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float, _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float, _Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float);
								float _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float;
								Unity_RandomRange_float((_Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float.xx), 1, 2, _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float);
								float _Property_7e300af1ea7e4f24893ad39051b75a7a_Out_0_Float = _Wobble_Band_Scale;
								float2 _Vector2_1d52929f671a482d92631710dd020ac4_Out_0_Vector2 = float2(0.01, _Property_7e300af1ea7e4f24893ad39051b75a7a_Out_0_Float);
								float2 _TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2;
								Unity_TilingAndOffset_float((_Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float.xx), _Vector2_1d52929f671a482d92631710dd020ac4_Out_0_Vector2, _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2, _TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2);
								float _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float;
								Unity_SimpleNoise_Deterministic_float(_TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2, 50, _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float);
								float _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float;
								Unity_Smoothstep_float(0.5, _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float, _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float, _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float);
								float _Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float;
								Unity_Multiply_float_float(_Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float, _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float, _Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float);
								float _Property_07b525a3b50c454e80e6b9e346b83007_Out_0_Float = _Wobble_Amplitude;
								float _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float;
								Unity_Multiply_float_float(_Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float, _Property_07b525a3b50c454e80e6b9e346b83007_Out_0_Float, _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float);
								float _Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float;
								Unity_Multiply_float_float(_SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float, _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float, _Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float);
								float _Subtract_99cec9cf5ed84ec993430a0f4c870c5d_Out_2_Float;
								Unity_Subtract_float(_Multiply_ac915d0f52644d84a1d3c298034576fd_Out_2_Float, _Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float, _Subtract_99cec9cf5ed84ec993430a0f4c870c5d_Out_2_Float);
								float _Multiply_d2171dc2e041426995affe91e4ed7cba_Out_2_Float;
								Unity_Multiply_float_float(_Smoothstep_9c4f5d53523943fdbdac30cc6167e869_Out_3_Float, _Subtract_99cec9cf5ed84ec993430a0f4c870c5d_Out_2_Float, _Multiply_d2171dc2e041426995affe91e4ed7cba_Out_2_Float);
								float _Split_5f0123f7df69460cbb4a691f2399f61d_R_1_Float = IN.ObjectSpacePosition[0];
								float _Split_5f0123f7df69460cbb4a691f2399f61d_G_2_Float = IN.ObjectSpacePosition[1];
								float _Split_5f0123f7df69460cbb4a691f2399f61d_B_3_Float = IN.ObjectSpacePosition[2];
								float _Split_5f0123f7df69460cbb4a691f2399f61d_A_4_Float = 0;
								float _Multiply_3d7fb7cc76f24307878dc56a128a9b3c_Out_2_Float;
								Unity_Multiply_float_float(_Split_5f0123f7df69460cbb4a691f2399f61d_G_2_Float, -1.68, _Multiply_3d7fb7cc76f24307878dc56a128a9b3c_Out_2_Float);
								float _Property_904048cbe9364c8c9cb4172db460411f_Out_0_Float = _Wipe_Dissolve;
								float _Add_4d3c22f05a6b496d9018982fd996b8b4_Out_2_Float;
								Unity_Add_float(_Multiply_3d7fb7cc76f24307878dc56a128a9b3c_Out_2_Float, _Property_904048cbe9364c8c9cb4172db460411f_Out_0_Float, _Add_4d3c22f05a6b496d9018982fd996b8b4_Out_2_Float);
								float _Split_68403094e5c949a8b4eca9b1d0b1adbc_R_1_Float = IN.ObjectSpacePosition[0];
								float _Split_68403094e5c949a8b4eca9b1d0b1adbc_G_2_Float = IN.ObjectSpacePosition[1];
								float _Split_68403094e5c949a8b4eca9b1d0b1adbc_B_3_Float = IN.ObjectSpacePosition[2];
								float _Split_68403094e5c949a8b4eca9b1d0b1adbc_A_4_Float = 0;
								float _Multiply_28e9cbb76cf14704bb473c4cdb599636_Out_2_Float;
								Unity_Multiply_float_float(-0.2, IN.TimeParameters.x, _Multiply_28e9cbb76cf14704bb473c4cdb599636_Out_2_Float);
								float2 _Vector2_8a57a32b27ef4c4e96eaa4bbbf313ab3_Out_0_Vector2 = float2(_Multiply_28e9cbb76cf14704bb473c4cdb599636_Out_2_Float, 1);
								float2 _TilingAndOffset_878eebad1f1b4cd6824ddcc4a95d5eb2_Out_3_Vector2;
								Unity_TilingAndOffset_float((_Split_68403094e5c949a8b4eca9b1d0b1adbc_G_2_Float.xx), float2 (1, 3.77), _Vector2_8a57a32b27ef4c4e96eaa4bbbf313ab3_Out_0_Vector2, _TilingAndOffset_878eebad1f1b4cd6824ddcc4a95d5eb2_Out_3_Vector2);
								float _GradientNoise_0a5102d2d563452aa3a035b66dbc6f33_Out_2_Float;
								Unity_GradientNoise_LegacyMod_float(_TilingAndOffset_878eebad1f1b4cd6824ddcc4a95d5eb2_Out_3_Vector2, 10, _GradientNoise_0a5102d2d563452aa3a035b66dbc6f33_Out_2_Float);
								float _Smoothstep_1431e78ded494596a99506c9da8a3ba6_Out_3_Float;
								Unity_Smoothstep_float(0.45, 1.98, _GradientNoise_0a5102d2d563452aa3a035b66dbc6f33_Out_2_Float, _Smoothstep_1431e78ded494596a99506c9da8a3ba6_Out_3_Float);
								float _Add_8e0e6a1fade64970ae7b6834e7eb811c_Out_2_Float;
								Unity_Add_float(_Add_4d3c22f05a6b496d9018982fd996b8b4_Out_2_Float, _Smoothstep_1431e78ded494596a99506c9da8a3ba6_Out_3_Float, _Add_8e0e6a1fade64970ae7b6834e7eb811c_Out_2_Float);
								float _Split_f24a375efe3c4e8fb63f7e4b9bd5a7a3_R_1_Float = IN.ObjectSpacePosition[0];
								float _Split_f24a375efe3c4e8fb63f7e4b9bd5a7a3_G_2_Float = IN.ObjectSpacePosition[1];
								float _Split_f24a375efe3c4e8fb63f7e4b9bd5a7a3_B_3_Float = IN.ObjectSpacePosition[2];
								float _Split_f24a375efe3c4e8fb63f7e4b9bd5a7a3_A_4_Float = 0;
								float2 _TilingAndOffset_a9253d5576d34f679e28049e332224c0_Out_3_Vector2;
								Unity_TilingAndOffset_float((_Split_f24a375efe3c4e8fb63f7e4b9bd5a7a3_G_2_Float.xx), float2 (1, 1), float2 (0, 0), _TilingAndOffset_a9253d5576d34f679e28049e332224c0_Out_3_Vector2);
								float _Voronoi_da891f6a290043468cd3031772496b84_Out_3_Float;
								float _Voronoi_da891f6a290043468cd3031772496b84_Cells_4_Float;
								Unity_Voronoi_LegacySine_float(_TilingAndOffset_a9253d5576d34f679e28049e332224c0_Out_3_Vector2, 0, 5.76, _Voronoi_da891f6a290043468cd3031772496b84_Out_3_Float, _Voronoi_da891f6a290043468cd3031772496b84_Cells_4_Float);
								float _Smoothstep_fb58a928e4104f0ea19400d22b4f3a08_Out_3_Float;
								Unity_Smoothstep_float(0.52, 0.36, _Voronoi_da891f6a290043468cd3031772496b84_Out_3_Float, _Smoothstep_fb58a928e4104f0ea19400d22b4f3a08_Out_3_Float);
								float _OneMinus_ccb8dc10171b4ac6a5e4cbdc06c7b517_Out_1_Float;
								Unity_OneMinus_float(_Smoothstep_fb58a928e4104f0ea19400d22b4f3a08_Out_3_Float, _OneMinus_ccb8dc10171b4ac6a5e4cbdc06c7b517_Out_1_Float);
								float _Add_d8f4bb42acf04ae68066deb8c9db36ec_Out_2_Float;
								Unity_Add_float(1, _Add_4d3c22f05a6b496d9018982fd996b8b4_Out_2_Float, _Add_d8f4bb42acf04ae68066deb8c9db36ec_Out_2_Float);
								float _Lerp_a5193f77eb664676bd232a1d9b9f6fe9_Out_3_Float;
								Unity_Lerp_float(0, _OneMinus_ccb8dc10171b4ac6a5e4cbdc06c7b517_Out_1_Float, _Add_d8f4bb42acf04ae68066deb8c9db36ec_Out_2_Float, _Lerp_a5193f77eb664676bd232a1d9b9f6fe9_Out_3_Float);
								float _Add_f940bd52cebd456899eef75da13a89e3_Out_2_Float;
								Unity_Add_float(_Add_8e0e6a1fade64970ae7b6834e7eb811c_Out_2_Float, _Lerp_a5193f77eb664676bd232a1d9b9f6fe9_Out_3_Float, _Add_f940bd52cebd456899eef75da13a89e3_Out_2_Float);
								float _Multiply_3fe1333e2a70422a8304793e40917a27_Out_2_Float;
								Unity_Multiply_float_float(_Multiply_d2171dc2e041426995affe91e4ed7cba_Out_2_Float, _Add_f940bd52cebd456899eef75da13a89e3_Out_2_Float, _Multiply_3fe1333e2a70422a8304793e40917a27_Out_2_Float);
								float _OneMinus_866ca5b74db04b618ba1c46121485e21_Out_1_Float;
								Unity_OneMinus_float(_Multiply_3fe1333e2a70422a8304793e40917a27_Out_2_Float, _OneMinus_866ca5b74db04b618ba1c46121485e21_Out_1_Float);
								surface.NormalTS = IN.TangentSpaceNormal;
								surface.Alpha = _Multiply_d2171dc2e041426995affe91e4ed7cba_Out_2_Float;
								surface.AlphaClipThreshold = _OneMinus_866ca5b74db04b618ba1c46121485e21_Out_1_Float;
								return surface;
							}

							// --------------------------------------------------
							// Build Graph Inputs
							#ifdef HAVE_VFX_MODIFICATION
							#define VFX_SRP_ATTRIBUTES Attributes
							#define VFX_SRP_VARYINGS Varyings
							#define VFX_SRP_SURFACE_INPUTS SurfaceDescriptionInputs
							#endif
							VertexDescriptionInputs BuildVertexDescriptionInputs(Attributes input)
							{
								VertexDescriptionInputs output;
								ZERO_INITIALIZE(VertexDescriptionInputs, output);

								output.ObjectSpaceNormal = input.normalOS;
								output.ObjectSpaceTangent = input.tangentOS.xyz;
								output.ObjectSpacePosition = input.positionOS;
								output.WorldSpacePosition = TransformObjectToWorld(input.positionOS);
								output.TimeParameters = _TimeParameters.xyz;

								return output;
							}
							SurfaceDescriptionInputs BuildSurfaceDescriptionInputs(Varyings input)
							{
								SurfaceDescriptionInputs output;
								ZERO_INITIALIZE(SurfaceDescriptionInputs, output);

							#ifdef HAVE_VFX_MODIFICATION
							#if VFX_USE_GRAPH_VALUES
								uint instanceActiveIndex = asuint(UNITY_ACCESS_INSTANCED_PROP(PerInstance, _InstanceActiveIndex));
								/* WARNING: $splice Could not find named fragment 'VFXLoadGraphValues' */
							#endif
								/* WARNING: $splice Could not find named fragment 'VFXSetFragInputs' */

							#endif



								// must use interpolated tangent, bitangent and normal before they are normalized in the pixel shader.
								float3 unnormalizedNormalWS = input.normalWS;
								const float renormFactor = 1.0 / length(unnormalizedNormalWS);


								output.WorldSpaceNormal = renormFactor * input.normalWS.xyz;      // we want a unit length Normal Vector node in shader graph
								output.TangentSpaceNormal = float3(0.0f, 0.0f, 1.0f);


								output.WorldSpaceViewDirection = GetWorldSpaceNormalizeViewDir(input.positionWS);
								output.WorldSpacePosition = input.positionWS;
								output.ObjectSpacePosition = TransformWorldToObject(input.positionWS);

								#if UNITY_UV_STARTS_AT_TOP
								#else
								#endif


								output.TimeParameters = _TimeParameters.xyz; // This is mainly for LW as HD overwrite this value
							#if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
							#define BUILD_SURFACE_DESCRIPTION_INPUTS_OUTPUT_FACESIGN output.FaceSign =                    IS_FRONT_VFACE(input.cullFace, true, false);
							#else
							#define BUILD_SURFACE_DESCRIPTION_INPUTS_OUTPUT_FACESIGN
							#endif
							#undef BUILD_SURFACE_DESCRIPTION_INPUTS_OUTPUT_FACESIGN

									return output;
							}

							// --------------------------------------------------
							// Main

							#include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/Varyings.hlsl"
							#include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/DepthNormalsOnlyPass.hlsl"

							// --------------------------------------------------
							// Visual Effect Vertex Invocations
							#ifdef HAVE_VFX_MODIFICATION
							#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/VisualEffectVertex.hlsl"
							#endif

							ENDHLSL
							}
							Pass
							{
								Name "Meta"
								Tags
								{
									"LightMode" = "Meta"
								}

								// Render State
								Cull Off

								// Debug
								// <None>

								// --------------------------------------------------
								// Pass

								HLSLPROGRAM

								// Pragmas
								#pragma target 2.0
								#pragma vertex vert
								#pragma fragment frag

								// Keywords
								#pragma shader_feature _ EDITOR_VISUALIZATION
								// GraphKeywords: <None>

								// Defines

								#define _NORMALMAP 1
								#define _NORMAL_DROPOFF_TS 1
								#define ATTRIBUTES_NEED_NORMAL
								#define ATTRIBUTES_NEED_TANGENT
								#define ATTRIBUTES_NEED_TEXCOORD0
								#define ATTRIBUTES_NEED_TEXCOORD1
								#define ATTRIBUTES_NEED_TEXCOORD2
								#define VARYINGS_NEED_POSITION_WS
								#define VARYINGS_NEED_NORMAL_WS
								#define VARYINGS_NEED_TEXCOORD0
								#define VARYINGS_NEED_TEXCOORD1
								#define VARYINGS_NEED_TEXCOORD2
								#define FEATURES_GRAPH_VERTEX
								/* WARNING: $splice Could not find named fragment 'PassInstancing' */
								#define SHADERPASS SHADERPASS_META
								#define _FOG_FRAGMENT 1
								#define _ALPHATEST_ON 1


								// custom interpolator pre-include
								/* WARNING: $splice Could not find named fragment 'sgci_CustomInterpolatorPreInclude' */

								// Includes
								#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
								#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Texture.hlsl"
								#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
								#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
								#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Input.hlsl"
								#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/TextureStack.hlsl"
								#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ShaderGraphFunctions.hlsl"
								#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/MetaInput.hlsl"
								#include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/ShaderPass.hlsl"

								// --------------------------------------------------
								// Structs and Packing

								// custom interpolators pre packing
								/* WARNING: $splice Could not find named fragment 'CustomInterpolatorPrePacking' */

								struct Attributes
								{
									 float3 positionOS : POSITION;
									 float3 normalOS : NORMAL;
									 float4 tangentOS : TANGENT;
									 float4 uv0 : TEXCOORD0;
									 float4 uv1 : TEXCOORD1;
									 float4 uv2 : TEXCOORD2;
									#if UNITY_ANY_INSTANCING_ENABLED
									 uint instanceID : INSTANCEID_SEMANTIC;
									#endif
								};
								struct Varyings
								{
									 float4 positionCS : SV_POSITION;
									 float3 positionWS;
									 float3 normalWS;
									 float4 texCoord0;
									 float4 texCoord1;
									 float4 texCoord2;
									#if UNITY_ANY_INSTANCING_ENABLED
									 uint instanceID : CUSTOM_INSTANCE_ID;
									#endif
									#if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
									 uint stereoTargetEyeIndexAsBlendIdx0 : BLENDINDICES0;
									#endif
									#if (defined(UNITY_STEREO_INSTANCING_ENABLED))
									 uint stereoTargetEyeIndexAsRTArrayIdx : SV_RenderTargetArrayIndex;
									#endif
									#if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
									 FRONT_FACE_TYPE cullFace : FRONT_FACE_SEMANTIC;
									#endif
								};
								struct SurfaceDescriptionInputs
								{
									 float3 WorldSpaceNormal;
									 float3 WorldSpaceViewDirection;
									 float3 ObjectSpacePosition;
									 float3 WorldSpacePosition;
									 float4 uv0;
									 float3 TimeParameters;
								};
								struct VertexDescriptionInputs
								{
									 float3 ObjectSpaceNormal;
									 float3 ObjectSpaceTangent;
									 float3 ObjectSpacePosition;
									 float3 WorldSpacePosition;
									 float3 TimeParameters;
								};
								struct PackedVaryings
								{
									 float4 positionCS : SV_POSITION;
									 float4 texCoord0 : INTERP0;
									 float4 texCoord1 : INTERP1;
									 float4 texCoord2 : INTERP2;
									 float3 positionWS : INTERP3;
									 float3 normalWS : INTERP4;
									#if UNITY_ANY_INSTANCING_ENABLED
									 uint instanceID : CUSTOM_INSTANCE_ID;
									#endif
									#if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
									 uint stereoTargetEyeIndexAsBlendIdx0 : BLENDINDICES0;
									#endif
									#if (defined(UNITY_STEREO_INSTANCING_ENABLED))
									 uint stereoTargetEyeIndexAsRTArrayIdx : SV_RenderTargetArrayIndex;
									#endif
									#if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
									 FRONT_FACE_TYPE cullFace : FRONT_FACE_SEMANTIC;
									#endif
								};

								PackedVaryings PackVaryings(Varyings input)
								{
									PackedVaryings output;
									ZERO_INITIALIZE(PackedVaryings, output);
									output.positionCS = input.positionCS;
									output.texCoord0.xyzw = input.texCoord0;
									output.texCoord1.xyzw = input.texCoord1;
									output.texCoord2.xyzw = input.texCoord2;
									output.positionWS.xyz = input.positionWS;
									output.normalWS.xyz = input.normalWS;
									#if UNITY_ANY_INSTANCING_ENABLED
									output.instanceID = input.instanceID;
									#endif
									#if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
									output.stereoTargetEyeIndexAsBlendIdx0 = input.stereoTargetEyeIndexAsBlendIdx0;
									#endif
									#if (defined(UNITY_STEREO_INSTANCING_ENABLED))
									output.stereoTargetEyeIndexAsRTArrayIdx = input.stereoTargetEyeIndexAsRTArrayIdx;
									#endif
									#if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
									output.cullFace = input.cullFace;
									#endif
									return output;
								}

								Varyings UnpackVaryings(PackedVaryings input)
								{
									Varyings output;
									output.positionCS = input.positionCS;
									output.texCoord0 = input.texCoord0.xyzw;
									output.texCoord1 = input.texCoord1.xyzw;
									output.texCoord2 = input.texCoord2.xyzw;
									output.positionWS = input.positionWS.xyz;
									output.normalWS = input.normalWS.xyz;
									#if UNITY_ANY_INSTANCING_ENABLED
									output.instanceID = input.instanceID;
									#endif
									#if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
									output.stereoTargetEyeIndexAsBlendIdx0 = input.stereoTargetEyeIndexAsBlendIdx0;
									#endif
									#if (defined(UNITY_STEREO_INSTANCING_ENABLED))
									output.stereoTargetEyeIndexAsRTArrayIdx = input.stereoTargetEyeIndexAsRTArrayIdx;
									#endif
									#if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
									output.cullFace = input.cullFace;
									#endif
									return output;
								}


								// --------------------------------------------------
								// Graph

								// Graph Properties
								CBUFFER_START(UnityPerMaterial)
								float4 _Texture_Map_Color_1;
								float _Fresnel_Power;
								float _Fresnel_Edge_2;
								float _Fresnel_Edge_1;
								float2 _Texture_Map_1_Tiling;
								float _Transparency;
								float _N_Map_2_Scroll_Speed;
								float _N_Map_1_Scroll_Speed;
								float _N_Map_2_Tiling;
								float _N_Map_1_Tiling;
								float _Noise_Maps_Brightness;
								float _Seed;
								float4 _Noise_Map_1_TexelSize;
								float4 _Noise_Map_2_TexelSize;
								float4 _Texture_Map_1_TexelSize;
								float _Grain_Amount;
								float _Grain_On_Off;
								float _Wobble_Amplitude;
								float _Wobble_Frequency;
								float _Wobble_Band_Scale;
								float _Wobble_Scroll_Speed;
								float _Flicker_Amount;
								float _Wobble_Visualize_On_Off;
								float _Wipe_Dissolve;
								float4 _Texture_Map_2_TexelSize;
								float4 _Texture_Map_2_Color;
								float2 _Texture_Map_2_Tiling;
								CBUFFER_END


									// Object and Global properties
									SAMPLER(SamplerState_Linear_Repeat);
									TEXTURE2D(_Noise_Map_1);
									SAMPLER(sampler_Noise_Map_1);
									TEXTURE2D(_Noise_Map_2);
									SAMPLER(sampler_Noise_Map_2);
									TEXTURE2D(_Texture_Map_1);
									SAMPLER(sampler_Texture_Map_1);
									TEXTURE2D(_Texture_Map_2);
									SAMPLER(sampler_Texture_Map_2);

									// Graph Includes
									#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Hashes.hlsl"

									// -- Property used by ScenePickingPass
									#ifdef SCENEPICKINGPASS
									float4 _SelectionID;
									#endif

									// -- Properties used by SceneSelectionPass
									#ifdef SCENESELECTIONPASS
									int _ObjectId;
									int _PassValue;
									#endif

									// Graph Functions

									void Unity_Multiply_float_float(float A, float B, out float Out)
									{
										Out = A * B;
									}

									void Unity_TilingAndOffset_float(float2 UV, float2 Tiling, float2 Offset, out float2 Out)
									{
										Out = UV * Tiling + Offset;
									}

									float Unity_SimpleNoise_ValueNoise_Deterministic_float(float2 uv)
									{
										float2 i = floor(uv);
										float2 f = frac(uv);
										f = f * f * (3.0 - 2.0 * f);
										uv = abs(frac(uv) - 0.5);
										float2 c0 = i + float2(0.0, 0.0);
										float2 c1 = i + float2(1.0, 0.0);
										float2 c2 = i + float2(0.0, 1.0);
										float2 c3 = i + float2(1.0, 1.0);
										float r0; Hash_Tchou_2_1_float(c0, r0);
										float r1; Hash_Tchou_2_1_float(c1, r1);
										float r2; Hash_Tchou_2_1_float(c2, r2);
										float r3; Hash_Tchou_2_1_float(c3, r3);
										float bottomOfGrid = lerp(r0, r1, f.x);
										float topOfGrid = lerp(r2, r3, f.x);
										float t = lerp(bottomOfGrid, topOfGrid, f.y);
										return t;
									}

									void Unity_SimpleNoise_Deterministic_float(float2 UV, float Scale, out float Out)
									{
										float freq, amp;
										Out = 0.0f;
										freq = pow(2.0, float(0));
										amp = pow(0.5, float(3 - 0));
										Out += Unity_SimpleNoise_ValueNoise_Deterministic_float(float2(UV.xy*(Scale / freq)))*amp;
										freq = pow(2.0, float(1));
										amp = pow(0.5, float(3 - 1));
										Out += Unity_SimpleNoise_ValueNoise_Deterministic_float(float2(UV.xy*(Scale / freq)))*amp;
										freq = pow(2.0, float(2));
										amp = pow(0.5, float(3 - 2));
										Out += Unity_SimpleNoise_ValueNoise_Deterministic_float(float2(UV.xy*(Scale / freq)))*amp;
									}

									void Unity_OneMinus_float(float In, out float Out)
									{
										Out = 1 - In;
									}

									void Unity_Round_float(float In, out float Out)
									{
										Out = round(In);
									}

									void Unity_Add_float(float A, float B, out float Out)
									{
										Out = A + B;
									}

									void Unity_RandomRange_float(float2 Seed, float Min, float Max, out float Out)
									{
										 float randomno = frac(sin(dot(Seed, float2(12.9898, 78.233)))*43758.5453);
										 Out = lerp(Min, Max, randomno);
									}

									void Unity_Step_float(float Edge, float In, out float Out)
									{
										Out = step(Edge, In);
									}

									void Unity_Smoothstep_float(float Edge1, float Edge2, float In, out float Out)
									{
										Out = smoothstep(Edge1, Edge2, In);
									}

									void Unity_Add_float3(float3 A, float3 B, out float3 Out)
									{
										Out = A + B;
									}

									void Unity_Divide_float(float A, float B, out float Out)
									{
										Out = A / B;
									}

									float2 Unity_GradientNoise_Deterministic_Dir_float(float2 p)
									{
										float x; Hash_Tchou_2_1_float(p, x);
										return normalize(float2(x - floor(x + 0.5), abs(x) - 0.5));
									}

									void Unity_GradientNoise_Deterministic_float(float2 UV, float3 Scale, out float Out)
									{
										float2 p = UV * Scale.xy;
										float2 ip = floor(p);
										float2 fp = frac(p);
										float d00 = dot(Unity_GradientNoise_Deterministic_Dir_float(ip), fp);
										float d01 = dot(Unity_GradientNoise_Deterministic_Dir_float(ip + float2(0, 1)), fp - float2(0, 1));
										float d10 = dot(Unity_GradientNoise_Deterministic_Dir_float(ip + float2(1, 0)), fp - float2(1, 0));
										float d11 = dot(Unity_GradientNoise_Deterministic_Dir_float(ip + float2(1, 1)), fp - float2(1, 1));
										fp = fp * fp * fp * (fp * (fp * 6 - 15) + 10);
										Out = lerp(lerp(d00, d01, fp.y), lerp(d10, d11, fp.y), fp.x) + 0.5;
									}

									void Unity_Lerp_float(float A, float B, float T, out float Out)
									{
										Out = lerp(A, B, T);
									}

									void Unity_FresnelEffect_float(float3 Normal, float3 ViewDir, float Power, out float Out)
									{
										Out = pow((1.0 - saturate(dot(normalize(Normal), normalize(ViewDir)))), Power);
									}

									void Unity_Multiply_float4_float4(float4 A, float4 B, out float4 Out)
									{
										Out = A * B;
									}

									void Unity_Add_float4(float4 A, float4 B, out float4 Out)
									{
										Out = A + B;
									}

									void Unity_Branch_float4(float Predicate, float4 True, float4 False, out float4 Out)
									{
										Out = Predicate ? True : False;
									}

									void Unity_Branch_float(float Predicate, float True, float False, out float Out)
									{
										Out = Predicate ? True : False;
									}

									void Unity_Subtract_float(float A, float B, out float Out)
									{
										Out = A - B;
									}

									float2 Unity_GradientNoise_LegacyMod_Dir_float(float2 p)
									{
										float x; Hash_LegacyMod_2_1_float(p, x);
										return normalize(float2(x - floor(x + 0.5), abs(x) - 0.5));
									}

									void Unity_GradientNoise_LegacyMod_float(float2 UV, float3 Scale, out float Out)
									{
										float2 p = UV * Scale.xy;
										float2 ip = floor(p);
										float2 fp = frac(p);
										float d00 = dot(Unity_GradientNoise_LegacyMod_Dir_float(ip), fp);
										float d01 = dot(Unity_GradientNoise_LegacyMod_Dir_float(ip + float2(0, 1)), fp - float2(0, 1));
										float d10 = dot(Unity_GradientNoise_LegacyMod_Dir_float(ip + float2(1, 0)), fp - float2(1, 0));
										float d11 = dot(Unity_GradientNoise_LegacyMod_Dir_float(ip + float2(1, 1)), fp - float2(1, 1));
										fp = fp * fp * fp * (fp * (fp * 6 - 15) + 10);
										Out = lerp(lerp(d00, d01, fp.y), lerp(d10, d11, fp.y), fp.x) + 0.5;
									}

									float2 Unity_Voronoi_RandomVector_LegacySine_float(float2 UV, float offset)
									{
										Hash_LegacySine_2_2_float(UV, UV);
										return float2(sin(UV.y * offset), cos(UV.x * offset)) * 0.5 + 0.5;
									}

									void Unity_Voronoi_LegacySine_float(float2 UV, float AngleOffset, float CellDensity, out float Out, out float Cells)
									{
										float2 g = floor(UV * CellDensity);
										float2 f = frac(UV * CellDensity);
										float t = 8.0;
										float3 res = float3(8.0, 0.0, 0.0);
										for (int y = -1; y <= 1; y++)
										{
											for (int x = -1; x <= 1; x++)
											{
												float2 lattice = float2(x, y);
												float2 offset = Unity_Voronoi_RandomVector_LegacySine_float(lattice + g, AngleOffset);
												float d = distance(lattice + offset, f);
												if (d < res.x)
												{
													res = float3(d, offset.x, offset.y);
													Out = res.x;
													Cells = res.y;
												}
											}
										}
									}

									// Custom interpolators pre vertex
									/* WARNING: $splice Could not find named fragment 'CustomInterpolatorPreVertex' */

									// Graph Vertex
									struct VertexDescription
									{
										float3 Position;
										float3 Normal;
										float3 Tangent;
									};

									VertexDescription VertexDescriptionFunction(VertexDescriptionInputs IN)
									{
										VertexDescription description = (VertexDescription)0;
										float3 _Transform_97a7a47d62834f51bce7bb57e4568bcd_Out_1_Vector3;
										_Transform_97a7a47d62834f51bce7bb57e4568bcd_Out_1_Vector3 = TransformObjectToWorld(IN.ObjectSpacePosition.xyz);
										float _Split_ab64d63b462d45ff9ba8e21e2bfed801_R_1_Float = IN.WorldSpacePosition[0];
										float _Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float = IN.WorldSpacePosition[1];
										float _Split_ab64d63b462d45ff9ba8e21e2bfed801_B_3_Float = IN.WorldSpacePosition[2];
										float _Split_ab64d63b462d45ff9ba8e21e2bfed801_A_4_Float = 0;
										float _Property_4196d712f0d84401a2a222fbaf2816be_Out_0_Float = _Wobble_Scroll_Speed;
										float _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float;
										Unity_Multiply_float_float(_Property_4196d712f0d84401a2a222fbaf2816be_Out_0_Float, IN.TimeParameters.x, _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float);
										float2 _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2 = float2(0, _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float);
										float2 _TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2;
										Unity_TilingAndOffset_float((_Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float.xx), float2 (1, 1), _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2, _TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2);
										float _SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float;
										Unity_SimpleNoise_Deterministic_float(_TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2, 20.9, _SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float);
										float _Property_93609b34044b44a39a99f8ef79624113_Out_0_Float = _Wobble_Frequency;
										float _OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float;
										Unity_OneMinus_float(_Property_93609b34044b44a39a99f8ef79624113_Out_0_Float, _OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float);
										float _Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float;
										Unity_Multiply_float_float(IN.TimeParameters.x, 1, _Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float);
										float _Round_8fbf770481d44249b358d82b72722eea_Out_1_Float;
										Unity_Round_float(_Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float, _Round_8fbf770481d44249b358d82b72722eea_Out_1_Float);
										float _Property_a92e3287f75149d38c13f1507fa9ff78_Out_0_Float = _Seed;
										float _Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float;
										Unity_Add_float(_Round_8fbf770481d44249b358d82b72722eea_Out_1_Float, _Property_a92e3287f75149d38c13f1507fa9ff78_Out_0_Float, _Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float);
										float _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float;
										Unity_RandomRange_float((_Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float.xx), 0, 1, _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float);
										float _Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float;
										Unity_Step_float(_OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float, _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float, _Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float);
										float _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float;
										Unity_RandomRange_float((_Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float.xx), 1, 2, _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float);
										float _Property_7e300af1ea7e4f24893ad39051b75a7a_Out_0_Float = _Wobble_Band_Scale;
										float2 _Vector2_1d52929f671a482d92631710dd020ac4_Out_0_Vector2 = float2(0.01, _Property_7e300af1ea7e4f24893ad39051b75a7a_Out_0_Float);
										float2 _TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2;
										Unity_TilingAndOffset_float((_Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float.xx), _Vector2_1d52929f671a482d92631710dd020ac4_Out_0_Vector2, _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2, _TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2);
										float _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float;
										Unity_SimpleNoise_Deterministic_float(_TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2, 50, _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float);
										float _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float;
										Unity_Smoothstep_float(0.5, _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float, _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float, _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float);
										float _Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float;
										Unity_Multiply_float_float(_Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float, _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float, _Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float);
										float _Property_07b525a3b50c454e80e6b9e346b83007_Out_0_Float = _Wobble_Amplitude;
										float _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float;
										Unity_Multiply_float_float(_Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float, _Property_07b525a3b50c454e80e6b9e346b83007_Out_0_Float, _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float);
										float _Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float;
										Unity_Multiply_float_float(_SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float, _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float, _Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float);
										float3 _Vector3_62608343b31842c7a84766a9cd193ee4_Out_0_Vector3 = float3(_Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float, 0, 0);
										float3 _Add_c05962f78b564cbc92db709209da5698_Out_2_Vector3;
										Unity_Add_float3(_Transform_97a7a47d62834f51bce7bb57e4568bcd_Out_1_Vector3, _Vector3_62608343b31842c7a84766a9cd193ee4_Out_0_Vector3, _Add_c05962f78b564cbc92db709209da5698_Out_2_Vector3);
										float3 _Transform_2c4386bf724944b4a6e78d142f57478d_Out_1_Vector3;
										_Transform_2c4386bf724944b4a6e78d142f57478d_Out_1_Vector3 = TransformWorldToObject(_Add_c05962f78b564cbc92db709209da5698_Out_2_Vector3.xyz);
										description.Position = _Transform_2c4386bf724944b4a6e78d142f57478d_Out_1_Vector3;
										description.Normal = IN.ObjectSpaceNormal;
										description.Tangent = IN.ObjectSpaceTangent;
										return description;
									}

									// Custom interpolators, pre surface
									#ifdef FEATURES_GRAPH_VERTEX
									Varyings CustomInterpolatorPassThroughFunc(inout Varyings output, VertexDescription input)
									{
									return output;
									}
									#define CUSTOMINTERPOLATOR_VARYPASSTHROUGH_FUNC
									#endif

									// Graph Pixel
									struct SurfaceDescription
									{
										float3 BaseColor;
										float3 Emission;
										float Alpha;
										float AlphaClipThreshold;
									};

									SurfaceDescription SurfaceDescriptionFunction(SurfaceDescriptionInputs IN)
									{
										SurfaceDescription surface = (SurfaceDescription)0;
										float _Property_1fba972cb5a841a0a2d65ae292208962_Out_0_Boolean = _Wobble_Visualize_On_Off;
										float _Split_ab64d63b462d45ff9ba8e21e2bfed801_R_1_Float = IN.WorldSpacePosition[0];
										float _Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float = IN.WorldSpacePosition[1];
										float _Split_ab64d63b462d45ff9ba8e21e2bfed801_B_3_Float = IN.WorldSpacePosition[2];
										float _Split_ab64d63b462d45ff9ba8e21e2bfed801_A_4_Float = 0;
										float _Property_4196d712f0d84401a2a222fbaf2816be_Out_0_Float = _Wobble_Scroll_Speed;
										float _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float;
										Unity_Multiply_float_float(_Property_4196d712f0d84401a2a222fbaf2816be_Out_0_Float, IN.TimeParameters.x, _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float);
										float2 _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2 = float2(0, _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float);
										float2 _TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2;
										Unity_TilingAndOffset_float((_Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float.xx), float2 (1, 1), _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2, _TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2);
										float _SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float;
										Unity_SimpleNoise_Deterministic_float(_TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2, 20.9, _SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float);
										float _Property_93609b34044b44a39a99f8ef79624113_Out_0_Float = _Wobble_Frequency;
										float _OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float;
										Unity_OneMinus_float(_Property_93609b34044b44a39a99f8ef79624113_Out_0_Float, _OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float);
										float _Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float;
										Unity_Multiply_float_float(IN.TimeParameters.x, 1, _Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float);
										float _Round_8fbf770481d44249b358d82b72722eea_Out_1_Float;
										Unity_Round_float(_Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float, _Round_8fbf770481d44249b358d82b72722eea_Out_1_Float);
										float _Property_a92e3287f75149d38c13f1507fa9ff78_Out_0_Float = _Seed;
										float _Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float;
										Unity_Add_float(_Round_8fbf770481d44249b358d82b72722eea_Out_1_Float, _Property_a92e3287f75149d38c13f1507fa9ff78_Out_0_Float, _Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float);
										float _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float;
										Unity_RandomRange_float((_Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float.xx), 0, 1, _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float);
										float _Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float;
										Unity_Step_float(_OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float, _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float, _Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float);
										float _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float;
										Unity_RandomRange_float((_Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float.xx), 1, 2, _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float);
										float _Property_7e300af1ea7e4f24893ad39051b75a7a_Out_0_Float = _Wobble_Band_Scale;
										float2 _Vector2_1d52929f671a482d92631710dd020ac4_Out_0_Vector2 = float2(0.01, _Property_7e300af1ea7e4f24893ad39051b75a7a_Out_0_Float);
										float2 _TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2;
										Unity_TilingAndOffset_float((_Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float.xx), _Vector2_1d52929f671a482d92631710dd020ac4_Out_0_Vector2, _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2, _TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2);
										float _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float;
										Unity_SimpleNoise_Deterministic_float(_TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2, 50, _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float);
										float _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float;
										Unity_Smoothstep_float(0.5, _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float, _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float, _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float);
										float _Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float;
										Unity_Multiply_float_float(_Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float, _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float, _Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float);
										float _Property_07b525a3b50c454e80e6b9e346b83007_Out_0_Float = _Wobble_Amplitude;
										float _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float;
										Unity_Multiply_float_float(_Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float, _Property_07b525a3b50c454e80e6b9e346b83007_Out_0_Float, _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float);
										float _Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float;
										Unity_Multiply_float_float(_SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float, _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float, _Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float);
										float _Divide_46754b0f158442d69da1f787c87766eb_Out_2_Float;
										Unity_Divide_float(IN.TimeParameters.x, 20, _Divide_46754b0f158442d69da1f787c87766eb_Out_2_Float);
										float _RandomRange_edc3d7d9b1fc49ea9d96a076eab5db9f_Out_3_Float;
										Unity_RandomRange_float((_Divide_46754b0f158442d69da1f787c87766eb_Out_2_Float.xx), 0, 1, _RandomRange_edc3d7d9b1fc49ea9d96a076eab5db9f_Out_3_Float);
										float2 _TilingAndOffset_995637a3263f49a6af6e8b43c6716e6e_Out_3_Vector2;
										Unity_TilingAndOffset_float(IN.uv0.xy, float2 (1, 1), (_RandomRange_edc3d7d9b1fc49ea9d96a076eab5db9f_Out_3_Float.xx), _TilingAndOffset_995637a3263f49a6af6e8b43c6716e6e_Out_3_Vector2);
										float _Property_bebc2a69cafa4823bfe9d7d64d865043_Out_0_Float = _Grain_Amount;
										float _GradientNoise_84b66d9cb0524d6dae64fb4725dd60a6_Out_2_Float;
										Unity_GradientNoise_Deterministic_float(_TilingAndOffset_995637a3263f49a6af6e8b43c6716e6e_Out_3_Vector2, _Property_bebc2a69cafa4823bfe9d7d64d865043_Out_0_Float, _GradientNoise_84b66d9cb0524d6dae64fb4725dd60a6_Out_2_Float);
										float _Property_c8ad99d0e9874cd69bc8c4f5cab278b7_Out_0_Float = _Grain_On_Off;
										float _Lerp_32d644816434427c93e41fef31af4756_Out_3_Float;
										Unity_Lerp_float(_GradientNoise_84b66d9cb0524d6dae64fb4725dd60a6_Out_2_Float, 1, _Property_c8ad99d0e9874cd69bc8c4f5cab278b7_Out_0_Float, _Lerp_32d644816434427c93e41fef31af4756_Out_3_Float);
										float _FresnelEffect_805b79e06dfc4eb496916ac312fc2981_Out_3_Float;
										Unity_FresnelEffect_float(IN.WorldSpaceNormal, IN.WorldSpaceViewDirection, 0.64, _FresnelEffect_805b79e06dfc4eb496916ac312fc2981_Out_3_Float);
										float _Lerp_7f46c6288e1b4440a81a62cbefb195df_Out_3_Float;
										Unity_Lerp_float(0, _Lerp_32d644816434427c93e41fef31af4756_Out_3_Float, _FresnelEffect_805b79e06dfc4eb496916ac312fc2981_Out_3_Float, _Lerp_7f46c6288e1b4440a81a62cbefb195df_Out_3_Float);
										UnityTexture2D _Property_ba2b111da71a464196ee946fc1f1369a_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_Noise_Map_2);
										float _Split_9b2738c5021240b1bc4939d3a1c41ad6_R_1_Float = IN.WorldSpacePosition[0];
										float _Split_9b2738c5021240b1bc4939d3a1c41ad6_G_2_Float = IN.WorldSpacePosition[1];
										float _Split_9b2738c5021240b1bc4939d3a1c41ad6_B_3_Float = IN.WorldSpacePosition[2];
										float _Split_9b2738c5021240b1bc4939d3a1c41ad6_A_4_Float = 0;
										float _Property_fa403a3b9b764e7aa67cf52873e23808_Out_0_Float = _N_Map_2_Tiling;
										float2 _Vector2_e9b74cc150794387ab839f69a68e955d_Out_0_Vector2 = float2(0, _Property_fa403a3b9b764e7aa67cf52873e23808_Out_0_Float);
										float _Property_27f86a2cfec14c77814eb86a30b18968_Out_0_Float = _N_Map_2_Scroll_Speed;
										float _Multiply_59c5cf5a56584ebe86dc6e7fd88772ea_Out_2_Float;
										Unity_Multiply_float_float(_Property_27f86a2cfec14c77814eb86a30b18968_Out_0_Float, IN.TimeParameters.x, _Multiply_59c5cf5a56584ebe86dc6e7fd88772ea_Out_2_Float);
										float2 _Vector2_7b881a01793f4787a6a3e78254857d4a_Out_0_Vector2 = float2(0, _Multiply_59c5cf5a56584ebe86dc6e7fd88772ea_Out_2_Float);
										float2 _TilingAndOffset_5296f7f66b7e45aeaeaf32fa98788c95_Out_3_Vector2;
										Unity_TilingAndOffset_float((_Split_9b2738c5021240b1bc4939d3a1c41ad6_G_2_Float.xx), _Vector2_e9b74cc150794387ab839f69a68e955d_Out_0_Vector2, _Vector2_7b881a01793f4787a6a3e78254857d4a_Out_0_Vector2, _TilingAndOffset_5296f7f66b7e45aeaeaf32fa98788c95_Out_3_Vector2);
										float4 _SampleTexture2D_3652bcb92343445e9adcecc8465cc5f6_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_ba2b111da71a464196ee946fc1f1369a_Out_0_Texture2D.tex, _Property_ba2b111da71a464196ee946fc1f1369a_Out_0_Texture2D.samplerstate, _Property_ba2b111da71a464196ee946fc1f1369a_Out_0_Texture2D.GetTransformedUV(_TilingAndOffset_5296f7f66b7e45aeaeaf32fa98788c95_Out_3_Vector2));
										float _SampleTexture2D_3652bcb92343445e9adcecc8465cc5f6_R_4_Float = _SampleTexture2D_3652bcb92343445e9adcecc8465cc5f6_RGBA_0_Vector4.r;
										float _SampleTexture2D_3652bcb92343445e9adcecc8465cc5f6_G_5_Float = _SampleTexture2D_3652bcb92343445e9adcecc8465cc5f6_RGBA_0_Vector4.g;
										float _SampleTexture2D_3652bcb92343445e9adcecc8465cc5f6_B_6_Float = _SampleTexture2D_3652bcb92343445e9adcecc8465cc5f6_RGBA_0_Vector4.b;
										float _SampleTexture2D_3652bcb92343445e9adcecc8465cc5f6_A_7_Float = _SampleTexture2D_3652bcb92343445e9adcecc8465cc5f6_RGBA_0_Vector4.a;
										float _Property_a7e6b70ea9f74808ab7f28a826f7e42f_Out_0_Float = _Noise_Maps_Brightness;
										float _Multiply_badc46295e2e451ab7f03886ef56ec07_Out_2_Float;
										Unity_Multiply_float_float(_SampleTexture2D_3652bcb92343445e9adcecc8465cc5f6_R_4_Float, _Property_a7e6b70ea9f74808ab7f28a826f7e42f_Out_0_Float, _Multiply_badc46295e2e451ab7f03886ef56ec07_Out_2_Float);
										float4 _Property_12931fcea79c4b5391d7332ab0314e2a_Out_0_Vector4 = _Texture_Map_Color_1;
										float4 _Multiply_b262b00a523f447982eec6e9bc025402_Out_2_Vector4;
										Unity_Multiply_float4_float4((_Multiply_badc46295e2e451ab7f03886ef56ec07_Out_2_Float.xxxx), _Property_12931fcea79c4b5391d7332ab0314e2a_Out_0_Vector4, _Multiply_b262b00a523f447982eec6e9bc025402_Out_2_Vector4);
										UnityTexture2D _Property_0bf0c9c960b741698fe8edde5b5e9cfd_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_Noise_Map_1);
										float _Property_c9c1385252984849987288af1b94d6d8_Out_0_Float = _N_Map_1_Tiling;
										float2 _Vector2_31e2ea0f1e2540458b1d26ced0a1aa67_Out_0_Vector2 = float2(0, _Property_c9c1385252984849987288af1b94d6d8_Out_0_Float);
										float _Property_fd0f9888852f43b9b46dd6a302b3f7cf_Out_0_Float = _N_Map_1_Scroll_Speed;
										float _Multiply_c44822ba65894a3fb19a5f3d04bce382_Out_2_Float;
										Unity_Multiply_float_float(_Property_fd0f9888852f43b9b46dd6a302b3f7cf_Out_0_Float, IN.TimeParameters.x, _Multiply_c44822ba65894a3fb19a5f3d04bce382_Out_2_Float);
										float2 _Vector2_b646d6c0be4a45c1817b72eaf690186d_Out_0_Vector2 = float2(0, _Multiply_c44822ba65894a3fb19a5f3d04bce382_Out_2_Float);
										float2 _TilingAndOffset_6fef1c6ae7da4979a08ef8e9f12cef40_Out_3_Vector2;
										Unity_TilingAndOffset_float((_Split_9b2738c5021240b1bc4939d3a1c41ad6_G_2_Float.xx), _Vector2_31e2ea0f1e2540458b1d26ced0a1aa67_Out_0_Vector2, _Vector2_b646d6c0be4a45c1817b72eaf690186d_Out_0_Vector2, _TilingAndOffset_6fef1c6ae7da4979a08ef8e9f12cef40_Out_3_Vector2);
										float4 _SampleTexture2D_fb4aadfcae9d41aeab0eee7cef66d493_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_0bf0c9c960b741698fe8edde5b5e9cfd_Out_0_Texture2D.tex, _Property_0bf0c9c960b741698fe8edde5b5e9cfd_Out_0_Texture2D.samplerstate, _Property_0bf0c9c960b741698fe8edde5b5e9cfd_Out_0_Texture2D.GetTransformedUV(_TilingAndOffset_6fef1c6ae7da4979a08ef8e9f12cef40_Out_3_Vector2));
										float _SampleTexture2D_fb4aadfcae9d41aeab0eee7cef66d493_R_4_Float = _SampleTexture2D_fb4aadfcae9d41aeab0eee7cef66d493_RGBA_0_Vector4.r;
										float _SampleTexture2D_fb4aadfcae9d41aeab0eee7cef66d493_G_5_Float = _SampleTexture2D_fb4aadfcae9d41aeab0eee7cef66d493_RGBA_0_Vector4.g;
										float _SampleTexture2D_fb4aadfcae9d41aeab0eee7cef66d493_B_6_Float = _SampleTexture2D_fb4aadfcae9d41aeab0eee7cef66d493_RGBA_0_Vector4.b;
										float _SampleTexture2D_fb4aadfcae9d41aeab0eee7cef66d493_A_7_Float = _SampleTexture2D_fb4aadfcae9d41aeab0eee7cef66d493_RGBA_0_Vector4.a;
										float _Multiply_387e991d2a374a17a3204007966ed5a5_Out_2_Float;
										Unity_Multiply_float_float(_SampleTexture2D_fb4aadfcae9d41aeab0eee7cef66d493_R_4_Float, _Property_a7e6b70ea9f74808ab7f28a826f7e42f_Out_0_Float, _Multiply_387e991d2a374a17a3204007966ed5a5_Out_2_Float);
										float4 _Multiply_05676679294e4083b75672c764b44dda_Out_2_Vector4;
										Unity_Multiply_float4_float4((_Multiply_387e991d2a374a17a3204007966ed5a5_Out_2_Float.xxxx), _Property_12931fcea79c4b5391d7332ab0314e2a_Out_0_Vector4, _Multiply_05676679294e4083b75672c764b44dda_Out_2_Vector4);
										float _Property_a4d8ec16e7424c64a0d9e78ef3f4dcd9_Out_0_Float = _Flicker_Amount;
										float _Add_6d55d36dea5046c4b027d6302734c700_Out_2_Float;
										Unity_Add_float(IN.TimeParameters.x, _Property_a92e3287f75149d38c13f1507fa9ff78_Out_0_Float, _Add_6d55d36dea5046c4b027d6302734c700_Out_2_Float);
										float _RandomRange_4606508e03fb4784bab814f9740658cc_Out_3_Float;
										Unity_RandomRange_float((_Add_6d55d36dea5046c4b027d6302734c700_Out_2_Float.xx), 0.71, 1, _RandomRange_4606508e03fb4784bab814f9740658cc_Out_3_Float);
										float _Smoothstep_9c4f5d53523943fdbdac30cc6167e869_Out_3_Float;
										Unity_Smoothstep_float(_Property_a4d8ec16e7424c64a0d9e78ef3f4dcd9_Out_0_Float, 0.8, _RandomRange_4606508e03fb4784bab814f9740658cc_Out_3_Float, _Smoothstep_9c4f5d53523943fdbdac30cc6167e869_Out_3_Float);
										UnityTexture2D _Property_7ce7b7d32d4f464e80577f790e73a6e8_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_Texture_Map_1);
										float2 _Property_0164ba548364494693305df68fbd39c6_Out_0_Vector2 = _Texture_Map_1_Tiling;
										float2 _TilingAndOffset_93572b19c45b4c1aaeaeffe038ba7175_Out_3_Vector2;
										Unity_TilingAndOffset_float(IN.uv0.xy, _Property_0164ba548364494693305df68fbd39c6_Out_0_Vector2, float2 (0, 0), _TilingAndOffset_93572b19c45b4c1aaeaeffe038ba7175_Out_3_Vector2);
										float4 _SampleTexture2D_f24de36418984c66bc1d39f86062c44b_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_7ce7b7d32d4f464e80577f790e73a6e8_Out_0_Texture2D.tex, _Property_7ce7b7d32d4f464e80577f790e73a6e8_Out_0_Texture2D.samplerstate, _Property_7ce7b7d32d4f464e80577f790e73a6e8_Out_0_Texture2D.GetTransformedUV(_TilingAndOffset_93572b19c45b4c1aaeaeffe038ba7175_Out_3_Vector2));
										float _SampleTexture2D_f24de36418984c66bc1d39f86062c44b_R_4_Float = _SampleTexture2D_f24de36418984c66bc1d39f86062c44b_RGBA_0_Vector4.r;
										float _SampleTexture2D_f24de36418984c66bc1d39f86062c44b_G_5_Float = _SampleTexture2D_f24de36418984c66bc1d39f86062c44b_RGBA_0_Vector4.g;
										float _SampleTexture2D_f24de36418984c66bc1d39f86062c44b_B_6_Float = _SampleTexture2D_f24de36418984c66bc1d39f86062c44b_RGBA_0_Vector4.b;
										float _SampleTexture2D_f24de36418984c66bc1d39f86062c44b_A_7_Float = _SampleTexture2D_f24de36418984c66bc1d39f86062c44b_RGBA_0_Vector4.a;
										float _Property_6502ab343a0d46ee8a8439f1ee1e79b8_Out_0_Float = _Transparency;
										float4 _Multiply_1ada4d9f31444d55aaca6e371c177d72_Out_2_Vector4;
										Unity_Multiply_float4_float4(_Property_12931fcea79c4b5391d7332ab0314e2a_Out_0_Vector4, (_Property_6502ab343a0d46ee8a8439f1ee1e79b8_Out_0_Float.xxxx), _Multiply_1ada4d9f31444d55aaca6e371c177d72_Out_2_Vector4);
										float4 _Multiply_47bd62e5382346ef98a457e2808188b1_Out_2_Vector4;
										Unity_Multiply_float4_float4(_SampleTexture2D_f24de36418984c66bc1d39f86062c44b_RGBA_0_Vector4, _Multiply_1ada4d9f31444d55aaca6e371c177d72_Out_2_Vector4, _Multiply_47bd62e5382346ef98a457e2808188b1_Out_2_Vector4);
										float _Property_cb2bc69191784322aaca0af4edc3ca3d_Out_0_Float = _Fresnel_Edge_1;
										float _Property_f6d99a52a63c4052b03695a8e05ecaf6_Out_0_Float = _Fresnel_Edge_2;
										float _Property_4d89683eb65541c6829789be488bca21_Out_0_Float = _Fresnel_Power;
										float _FresnelEffect_c4b19c1720de4609a4209f8748eba013_Out_3_Float;
										Unity_FresnelEffect_float(IN.WorldSpaceNormal, IN.WorldSpaceViewDirection, _Property_4d89683eb65541c6829789be488bca21_Out_0_Float, _FresnelEffect_c4b19c1720de4609a4209f8748eba013_Out_3_Float);
										float _Smoothstep_e28c681423324464be1388d6097ec1b9_Out_3_Float;
										Unity_Smoothstep_float(_Property_cb2bc69191784322aaca0af4edc3ca3d_Out_0_Float, _Property_f6d99a52a63c4052b03695a8e05ecaf6_Out_0_Float, _FresnelEffect_c4b19c1720de4609a4209f8748eba013_Out_3_Float, _Smoothstep_e28c681423324464be1388d6097ec1b9_Out_3_Float);
										float _Multiply_ab98096a081142c5b1c533d7ffb47f2c_Out_2_Float;
										Unity_Multiply_float_float(_Smoothstep_e28c681423324464be1388d6097ec1b9_Out_3_Float, _Property_6502ab343a0d46ee8a8439f1ee1e79b8_Out_0_Float, _Multiply_ab98096a081142c5b1c533d7ffb47f2c_Out_2_Float);
										float4 _Multiply_a04bce4dd1dd411bb7d1ee56dc0fd361_Out_2_Vector4;
										Unity_Multiply_float4_float4(_Property_12931fcea79c4b5391d7332ab0314e2a_Out_0_Vector4, (_Multiply_ab98096a081142c5b1c533d7ffb47f2c_Out_2_Float.xxxx), _Multiply_a04bce4dd1dd411bb7d1ee56dc0fd361_Out_2_Vector4);
										float4 _Add_ac570ecb0bbe4163b97db44465dae186_Out_2_Vector4;
										Unity_Add_float4(_Multiply_47bd62e5382346ef98a457e2808188b1_Out_2_Vector4, _Multiply_a04bce4dd1dd411bb7d1ee56dc0fd361_Out_2_Vector4, _Add_ac570ecb0bbe4163b97db44465dae186_Out_2_Vector4);
										float4 _Add_e24f03605ac34ad48ee78cf1e8436a30_Out_2_Vector4;
										Unity_Add_float4(_Add_ac570ecb0bbe4163b97db44465dae186_Out_2_Vector4, _Multiply_47bd62e5382346ef98a457e2808188b1_Out_2_Vector4, _Add_e24f03605ac34ad48ee78cf1e8436a30_Out_2_Vector4);
										float4 _Multiply_b357451bb29f46828557b7b40bffd9fd_Out_2_Vector4;
										Unity_Multiply_float4_float4((_Smoothstep_9c4f5d53523943fdbdac30cc6167e869_Out_3_Float.xxxx), _Add_e24f03605ac34ad48ee78cf1e8436a30_Out_2_Vector4, _Multiply_b357451bb29f46828557b7b40bffd9fd_Out_2_Vector4);
										float4 _Add_fe935ce735fd433d9a033556f6ea32e3_Out_2_Vector4;
										Unity_Add_float4(_Multiply_05676679294e4083b75672c764b44dda_Out_2_Vector4, _Multiply_b357451bb29f46828557b7b40bffd9fd_Out_2_Vector4, _Add_fe935ce735fd433d9a033556f6ea32e3_Out_2_Vector4);
										float4 _Add_daf05d0e205d44899f841b8b39d8ff51_Out_2_Vector4;
										Unity_Add_float4(_Multiply_b262b00a523f447982eec6e9bc025402_Out_2_Vector4, _Add_fe935ce735fd433d9a033556f6ea32e3_Out_2_Vector4, _Add_daf05d0e205d44899f841b8b39d8ff51_Out_2_Vector4);
										float4 _Multiply_a8faeafa564a4f66a4e42c5f60657d81_Out_2_Vector4;
										Unity_Multiply_float4_float4((_Lerp_7f46c6288e1b4440a81a62cbefb195df_Out_3_Float.xxxx), _Add_daf05d0e205d44899f841b8b39d8ff51_Out_2_Vector4, _Multiply_a8faeafa564a4f66a4e42c5f60657d81_Out_2_Vector4);
										float4 _Add_1f97575118404f2cb734c66908e59cb4_Out_2_Vector4;
										Unity_Add_float4(_Multiply_a8faeafa564a4f66a4e42c5f60657d81_Out_2_Vector4, _Add_daf05d0e205d44899f841b8b39d8ff51_Out_2_Vector4, _Add_1f97575118404f2cb734c66908e59cb4_Out_2_Vector4);
										float4 _Property_0933fbcf34e44cfabe5c8e3e275cde17_Out_0_Vector4 = _Texture_Map_2_Color;
										UnityTexture2D _Property_dada35c57c814dc38ba22cafea574d12_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_Texture_Map_2);
										float2 _Property_6548386a005a425f96f34845229024a7_Out_0_Vector2 = _Texture_Map_2_Tiling;
										float2 _TilingAndOffset_7cad89e959864608b541e79d1bfcbd15_Out_3_Vector2;
										Unity_TilingAndOffset_float(IN.uv0.xy, _Property_6548386a005a425f96f34845229024a7_Out_0_Vector2, float2 (0, 0), _TilingAndOffset_7cad89e959864608b541e79d1bfcbd15_Out_3_Vector2);
										float4 _SampleTexture2D_0648209e0cfa463ab8da8c1a167f278a_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_dada35c57c814dc38ba22cafea574d12_Out_0_Texture2D.tex, _Property_dada35c57c814dc38ba22cafea574d12_Out_0_Texture2D.samplerstate, _Property_dada35c57c814dc38ba22cafea574d12_Out_0_Texture2D.GetTransformedUV(_TilingAndOffset_7cad89e959864608b541e79d1bfcbd15_Out_3_Vector2));
										float _SampleTexture2D_0648209e0cfa463ab8da8c1a167f278a_R_4_Float = _SampleTexture2D_0648209e0cfa463ab8da8c1a167f278a_RGBA_0_Vector4.r;
										float _SampleTexture2D_0648209e0cfa463ab8da8c1a167f278a_G_5_Float = _SampleTexture2D_0648209e0cfa463ab8da8c1a167f278a_RGBA_0_Vector4.g;
										float _SampleTexture2D_0648209e0cfa463ab8da8c1a167f278a_B_6_Float = _SampleTexture2D_0648209e0cfa463ab8da8c1a167f278a_RGBA_0_Vector4.b;
										float _SampleTexture2D_0648209e0cfa463ab8da8c1a167f278a_A_7_Float = _SampleTexture2D_0648209e0cfa463ab8da8c1a167f278a_RGBA_0_Vector4.a;
										float4 _Multiply_23f0284a9a0b4000a2493aef83d30e52_Out_2_Vector4;
										Unity_Multiply_float4_float4(_Property_0933fbcf34e44cfabe5c8e3e275cde17_Out_0_Vector4, _SampleTexture2D_0648209e0cfa463ab8da8c1a167f278a_RGBA_0_Vector4, _Multiply_23f0284a9a0b4000a2493aef83d30e52_Out_2_Vector4);
										float4 _Add_787f31fb08be451e859304ca587a9f4f_Out_2_Vector4;
										Unity_Add_float4(_Add_1f97575118404f2cb734c66908e59cb4_Out_2_Vector4, _Multiply_23f0284a9a0b4000a2493aef83d30e52_Out_2_Vector4, _Add_787f31fb08be451e859304ca587a9f4f_Out_2_Vector4);
										float4 _Branch_84b1eb52593c46a9bef18362e8c83444_Out_3_Vector4;
										Unity_Branch_float4(_Property_1fba972cb5a841a0a2d65ae292208962_Out_0_Boolean, (_Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float.xxxx), _Add_787f31fb08be451e859304ca587a9f4f_Out_2_Vector4, _Branch_84b1eb52593c46a9bef18362e8c83444_Out_3_Vector4);
										float _Branch_33d7e3e7df5b4680aab81c644934bea7_Out_3_Float;
										Unity_Branch_float(_Property_1fba972cb5a841a0a2d65ae292208962_Out_0_Boolean, 1, _Property_6502ab343a0d46ee8a8439f1ee1e79b8_Out_0_Float, _Branch_33d7e3e7df5b4680aab81c644934bea7_Out_3_Float);
										float _Add_0a4f84bff1034b539944421a0027ef76_Out_2_Float;
										Unity_Add_float(_Branch_33d7e3e7df5b4680aab81c644934bea7_Out_3_Float, _Multiply_ab98096a081142c5b1c533d7ffb47f2c_Out_2_Float, _Add_0a4f84bff1034b539944421a0027ef76_Out_2_Float);
										float _Multiply_ac915d0f52644d84a1d3c298034576fd_Out_2_Float;
										Unity_Multiply_float_float(_Smoothstep_9c4f5d53523943fdbdac30cc6167e869_Out_3_Float, _Add_0a4f84bff1034b539944421a0027ef76_Out_2_Float, _Multiply_ac915d0f52644d84a1d3c298034576fd_Out_2_Float);
										float _Subtract_99cec9cf5ed84ec993430a0f4c870c5d_Out_2_Float;
										Unity_Subtract_float(_Multiply_ac915d0f52644d84a1d3c298034576fd_Out_2_Float, _Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float, _Subtract_99cec9cf5ed84ec993430a0f4c870c5d_Out_2_Float);
										float _Multiply_d2171dc2e041426995affe91e4ed7cba_Out_2_Float;
										Unity_Multiply_float_float(_Smoothstep_9c4f5d53523943fdbdac30cc6167e869_Out_3_Float, _Subtract_99cec9cf5ed84ec993430a0f4c870c5d_Out_2_Float, _Multiply_d2171dc2e041426995affe91e4ed7cba_Out_2_Float);
										float _Split_5f0123f7df69460cbb4a691f2399f61d_R_1_Float = IN.ObjectSpacePosition[0];
										float _Split_5f0123f7df69460cbb4a691f2399f61d_G_2_Float = IN.ObjectSpacePosition[1];
										float _Split_5f0123f7df69460cbb4a691f2399f61d_B_3_Float = IN.ObjectSpacePosition[2];
										float _Split_5f0123f7df69460cbb4a691f2399f61d_A_4_Float = 0;
										float _Multiply_3d7fb7cc76f24307878dc56a128a9b3c_Out_2_Float;
										Unity_Multiply_float_float(_Split_5f0123f7df69460cbb4a691f2399f61d_G_2_Float, -1.68, _Multiply_3d7fb7cc76f24307878dc56a128a9b3c_Out_2_Float);
										float _Property_904048cbe9364c8c9cb4172db460411f_Out_0_Float = _Wipe_Dissolve;
										float _Add_4d3c22f05a6b496d9018982fd996b8b4_Out_2_Float;
										Unity_Add_float(_Multiply_3d7fb7cc76f24307878dc56a128a9b3c_Out_2_Float, _Property_904048cbe9364c8c9cb4172db460411f_Out_0_Float, _Add_4d3c22f05a6b496d9018982fd996b8b4_Out_2_Float);
										float _Split_68403094e5c949a8b4eca9b1d0b1adbc_R_1_Float = IN.ObjectSpacePosition[0];
										float _Split_68403094e5c949a8b4eca9b1d0b1adbc_G_2_Float = IN.ObjectSpacePosition[1];
										float _Split_68403094e5c949a8b4eca9b1d0b1adbc_B_3_Float = IN.ObjectSpacePosition[2];
										float _Split_68403094e5c949a8b4eca9b1d0b1adbc_A_4_Float = 0;
										float _Multiply_28e9cbb76cf14704bb473c4cdb599636_Out_2_Float;
										Unity_Multiply_float_float(-0.2, IN.TimeParameters.x, _Multiply_28e9cbb76cf14704bb473c4cdb599636_Out_2_Float);
										float2 _Vector2_8a57a32b27ef4c4e96eaa4bbbf313ab3_Out_0_Vector2 = float2(_Multiply_28e9cbb76cf14704bb473c4cdb599636_Out_2_Float, 1);
										float2 _TilingAndOffset_878eebad1f1b4cd6824ddcc4a95d5eb2_Out_3_Vector2;
										Unity_TilingAndOffset_float((_Split_68403094e5c949a8b4eca9b1d0b1adbc_G_2_Float.xx), float2 (1, 3.77), _Vector2_8a57a32b27ef4c4e96eaa4bbbf313ab3_Out_0_Vector2, _TilingAndOffset_878eebad1f1b4cd6824ddcc4a95d5eb2_Out_3_Vector2);
										float _GradientNoise_0a5102d2d563452aa3a035b66dbc6f33_Out_2_Float;
										Unity_GradientNoise_LegacyMod_float(_TilingAndOffset_878eebad1f1b4cd6824ddcc4a95d5eb2_Out_3_Vector2, 10, _GradientNoise_0a5102d2d563452aa3a035b66dbc6f33_Out_2_Float);
										float _Smoothstep_1431e78ded494596a99506c9da8a3ba6_Out_3_Float;
										Unity_Smoothstep_float(0.45, 1.98, _GradientNoise_0a5102d2d563452aa3a035b66dbc6f33_Out_2_Float, _Smoothstep_1431e78ded494596a99506c9da8a3ba6_Out_3_Float);
										float _Add_8e0e6a1fade64970ae7b6834e7eb811c_Out_2_Float;
										Unity_Add_float(_Add_4d3c22f05a6b496d9018982fd996b8b4_Out_2_Float, _Smoothstep_1431e78ded494596a99506c9da8a3ba6_Out_3_Float, _Add_8e0e6a1fade64970ae7b6834e7eb811c_Out_2_Float);
										float _Split_f24a375efe3c4e8fb63f7e4b9bd5a7a3_R_1_Float = IN.ObjectSpacePosition[0];
										float _Split_f24a375efe3c4e8fb63f7e4b9bd5a7a3_G_2_Float = IN.ObjectSpacePosition[1];
										float _Split_f24a375efe3c4e8fb63f7e4b9bd5a7a3_B_3_Float = IN.ObjectSpacePosition[2];
										float _Split_f24a375efe3c4e8fb63f7e4b9bd5a7a3_A_4_Float = 0;
										float2 _TilingAndOffset_a9253d5576d34f679e28049e332224c0_Out_3_Vector2;
										Unity_TilingAndOffset_float((_Split_f24a375efe3c4e8fb63f7e4b9bd5a7a3_G_2_Float.xx), float2 (1, 1), float2 (0, 0), _TilingAndOffset_a9253d5576d34f679e28049e332224c0_Out_3_Vector2);
										float _Voronoi_da891f6a290043468cd3031772496b84_Out_3_Float;
										float _Voronoi_da891f6a290043468cd3031772496b84_Cells_4_Float;
										Unity_Voronoi_LegacySine_float(_TilingAndOffset_a9253d5576d34f679e28049e332224c0_Out_3_Vector2, 0, 5.76, _Voronoi_da891f6a290043468cd3031772496b84_Out_3_Float, _Voronoi_da891f6a290043468cd3031772496b84_Cells_4_Float);
										float _Smoothstep_fb58a928e4104f0ea19400d22b4f3a08_Out_3_Float;
										Unity_Smoothstep_float(0.52, 0.36, _Voronoi_da891f6a290043468cd3031772496b84_Out_3_Float, _Smoothstep_fb58a928e4104f0ea19400d22b4f3a08_Out_3_Float);
										float _OneMinus_ccb8dc10171b4ac6a5e4cbdc06c7b517_Out_1_Float;
										Unity_OneMinus_float(_Smoothstep_fb58a928e4104f0ea19400d22b4f3a08_Out_3_Float, _OneMinus_ccb8dc10171b4ac6a5e4cbdc06c7b517_Out_1_Float);
										float _Add_d8f4bb42acf04ae68066deb8c9db36ec_Out_2_Float;
										Unity_Add_float(1, _Add_4d3c22f05a6b496d9018982fd996b8b4_Out_2_Float, _Add_d8f4bb42acf04ae68066deb8c9db36ec_Out_2_Float);
										float _Lerp_a5193f77eb664676bd232a1d9b9f6fe9_Out_3_Float;
										Unity_Lerp_float(0, _OneMinus_ccb8dc10171b4ac6a5e4cbdc06c7b517_Out_1_Float, _Add_d8f4bb42acf04ae68066deb8c9db36ec_Out_2_Float, _Lerp_a5193f77eb664676bd232a1d9b9f6fe9_Out_3_Float);
										float _Add_f940bd52cebd456899eef75da13a89e3_Out_2_Float;
										Unity_Add_float(_Add_8e0e6a1fade64970ae7b6834e7eb811c_Out_2_Float, _Lerp_a5193f77eb664676bd232a1d9b9f6fe9_Out_3_Float, _Add_f940bd52cebd456899eef75da13a89e3_Out_2_Float);
										float _Multiply_3fe1333e2a70422a8304793e40917a27_Out_2_Float;
										Unity_Multiply_float_float(_Multiply_d2171dc2e041426995affe91e4ed7cba_Out_2_Float, _Add_f940bd52cebd456899eef75da13a89e3_Out_2_Float, _Multiply_3fe1333e2a70422a8304793e40917a27_Out_2_Float);
										float _OneMinus_866ca5b74db04b618ba1c46121485e21_Out_1_Float;
										Unity_OneMinus_float(_Multiply_3fe1333e2a70422a8304793e40917a27_Out_2_Float, _OneMinus_866ca5b74db04b618ba1c46121485e21_Out_1_Float);
										surface.BaseColor = (_Branch_84b1eb52593c46a9bef18362e8c83444_Out_3_Vector4.xyz);
										surface.Emission = (_Branch_84b1eb52593c46a9bef18362e8c83444_Out_3_Vector4.xyz);
										surface.Alpha = _Multiply_d2171dc2e041426995affe91e4ed7cba_Out_2_Float;
										surface.AlphaClipThreshold = _OneMinus_866ca5b74db04b618ba1c46121485e21_Out_1_Float;
										return surface;
									}

									// --------------------------------------------------
									// Build Graph Inputs
									#ifdef HAVE_VFX_MODIFICATION
									#define VFX_SRP_ATTRIBUTES Attributes
									#define VFX_SRP_VARYINGS Varyings
									#define VFX_SRP_SURFACE_INPUTS SurfaceDescriptionInputs
									#endif
									VertexDescriptionInputs BuildVertexDescriptionInputs(Attributes input)
									{
										VertexDescriptionInputs output;
										ZERO_INITIALIZE(VertexDescriptionInputs, output);

										output.ObjectSpaceNormal = input.normalOS;
										output.ObjectSpaceTangent = input.tangentOS.xyz;
										output.ObjectSpacePosition = input.positionOS;
										output.WorldSpacePosition = TransformObjectToWorld(input.positionOS);
										output.TimeParameters = _TimeParameters.xyz;

										return output;
									}
									SurfaceDescriptionInputs BuildSurfaceDescriptionInputs(Varyings input)
									{
										SurfaceDescriptionInputs output;
										ZERO_INITIALIZE(SurfaceDescriptionInputs, output);

									#ifdef HAVE_VFX_MODIFICATION
									#if VFX_USE_GRAPH_VALUES
										uint instanceActiveIndex = asuint(UNITY_ACCESS_INSTANCED_PROP(PerInstance, _InstanceActiveIndex));
										/* WARNING: $splice Could not find named fragment 'VFXLoadGraphValues' */
									#endif
										/* WARNING: $splice Could not find named fragment 'VFXSetFragInputs' */

									#endif



										// must use interpolated tangent, bitangent and normal before they are normalized in the pixel shader.
										float3 unnormalizedNormalWS = input.normalWS;
										const float renormFactor = 1.0 / length(unnormalizedNormalWS);


										output.WorldSpaceNormal = renormFactor * input.normalWS.xyz;      // we want a unit length Normal Vector node in shader graph


										output.WorldSpaceViewDirection = GetWorldSpaceNormalizeViewDir(input.positionWS);
										output.WorldSpacePosition = input.positionWS;
										output.ObjectSpacePosition = TransformWorldToObject(input.positionWS);

										#if UNITY_UV_STARTS_AT_TOP
										#else
										#endif


										output.uv0 = input.texCoord0;
										output.TimeParameters = _TimeParameters.xyz; // This is mainly for LW as HD overwrite this value
									#if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
									#define BUILD_SURFACE_DESCRIPTION_INPUTS_OUTPUT_FACESIGN output.FaceSign =                    IS_FRONT_VFACE(input.cullFace, true, false);
									#else
									#define BUILD_SURFACE_DESCRIPTION_INPUTS_OUTPUT_FACESIGN
									#endif
									#undef BUILD_SURFACE_DESCRIPTION_INPUTS_OUTPUT_FACESIGN

											return output;
									}

									// --------------------------------------------------
									// Main

									#include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/Varyings.hlsl"
									#include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/LightingMetaPass.hlsl"

									// --------------------------------------------------
									// Visual Effect Vertex Invocations
									#ifdef HAVE_VFX_MODIFICATION
									#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/VisualEffectVertex.hlsl"
									#endif

									ENDHLSL
									}
									Pass
									{
										Name "SceneSelectionPass"
										Tags
										{
											"LightMode" = "SceneSelectionPass"
										}

										// Render State
										Cull Off

										// Debug
										// <None>

										// --------------------------------------------------
										// Pass

										HLSLPROGRAM

										// Pragmas
										#pragma target 2.0
										#pragma vertex vert
										#pragma fragment frag

										// Keywords
										// PassKeywords: <None>
										// GraphKeywords: <None>

										// Defines

										#define _NORMALMAP 1
										#define _NORMAL_DROPOFF_TS 1
										#define ATTRIBUTES_NEED_NORMAL
										#define ATTRIBUTES_NEED_TANGENT
										#define VARYINGS_NEED_POSITION_WS
										#define VARYINGS_NEED_NORMAL_WS
										#define FEATURES_GRAPH_VERTEX
										/* WARNING: $splice Could not find named fragment 'PassInstancing' */
										#define SHADERPASS SHADERPASS_DEPTHONLY
										#define SCENESELECTIONPASS 1
										#define ALPHA_CLIP_THRESHOLD 1
										#define _ALPHATEST_ON 1


										// custom interpolator pre-include
										/* WARNING: $splice Could not find named fragment 'sgci_CustomInterpolatorPreInclude' */

										// Includes
										#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
										#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Texture.hlsl"
										#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
										#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
										#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Input.hlsl"
										#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/TextureStack.hlsl"
										#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ShaderGraphFunctions.hlsl"
										#include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/ShaderPass.hlsl"

										// --------------------------------------------------
										// Structs and Packing

										// custom interpolators pre packing
										/* WARNING: $splice Could not find named fragment 'CustomInterpolatorPrePacking' */

										struct Attributes
										{
											 float3 positionOS : POSITION;
											 float3 normalOS : NORMAL;
											 float4 tangentOS : TANGENT;
											#if UNITY_ANY_INSTANCING_ENABLED
											 uint instanceID : INSTANCEID_SEMANTIC;
											#endif
										};
										struct Varyings
										{
											 float4 positionCS : SV_POSITION;
											 float3 positionWS;
											 float3 normalWS;
											#if UNITY_ANY_INSTANCING_ENABLED
											 uint instanceID : CUSTOM_INSTANCE_ID;
											#endif
											#if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
											 uint stereoTargetEyeIndexAsBlendIdx0 : BLENDINDICES0;
											#endif
											#if (defined(UNITY_STEREO_INSTANCING_ENABLED))
											 uint stereoTargetEyeIndexAsRTArrayIdx : SV_RenderTargetArrayIndex;
											#endif
											#if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
											 FRONT_FACE_TYPE cullFace : FRONT_FACE_SEMANTIC;
											#endif
										};
										struct SurfaceDescriptionInputs
										{
											 float3 WorldSpaceNormal;
											 float3 WorldSpaceViewDirection;
											 float3 ObjectSpacePosition;
											 float3 WorldSpacePosition;
											 float3 TimeParameters;
										};
										struct VertexDescriptionInputs
										{
											 float3 ObjectSpaceNormal;
											 float3 ObjectSpaceTangent;
											 float3 ObjectSpacePosition;
											 float3 WorldSpacePosition;
											 float3 TimeParameters;
										};
										struct PackedVaryings
										{
											 float4 positionCS : SV_POSITION;
											 float3 positionWS : INTERP0;
											 float3 normalWS : INTERP1;
											#if UNITY_ANY_INSTANCING_ENABLED
											 uint instanceID : CUSTOM_INSTANCE_ID;
											#endif
											#if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
											 uint stereoTargetEyeIndexAsBlendIdx0 : BLENDINDICES0;
											#endif
											#if (defined(UNITY_STEREO_INSTANCING_ENABLED))
											 uint stereoTargetEyeIndexAsRTArrayIdx : SV_RenderTargetArrayIndex;
											#endif
											#if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
											 FRONT_FACE_TYPE cullFace : FRONT_FACE_SEMANTIC;
											#endif
										};

										PackedVaryings PackVaryings(Varyings input)
										{
											PackedVaryings output;
											ZERO_INITIALIZE(PackedVaryings, output);
											output.positionCS = input.positionCS;
											output.positionWS.xyz = input.positionWS;
											output.normalWS.xyz = input.normalWS;
											#if UNITY_ANY_INSTANCING_ENABLED
											output.instanceID = input.instanceID;
											#endif
											#if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
											output.stereoTargetEyeIndexAsBlendIdx0 = input.stereoTargetEyeIndexAsBlendIdx0;
											#endif
											#if (defined(UNITY_STEREO_INSTANCING_ENABLED))
											output.stereoTargetEyeIndexAsRTArrayIdx = input.stereoTargetEyeIndexAsRTArrayIdx;
											#endif
											#if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
											output.cullFace = input.cullFace;
											#endif
											return output;
										}

										Varyings UnpackVaryings(PackedVaryings input)
										{
											Varyings output;
											output.positionCS = input.positionCS;
											output.positionWS = input.positionWS.xyz;
											output.normalWS = input.normalWS.xyz;
											#if UNITY_ANY_INSTANCING_ENABLED
											output.instanceID = input.instanceID;
											#endif
											#if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
											output.stereoTargetEyeIndexAsBlendIdx0 = input.stereoTargetEyeIndexAsBlendIdx0;
											#endif
											#if (defined(UNITY_STEREO_INSTANCING_ENABLED))
											output.stereoTargetEyeIndexAsRTArrayIdx = input.stereoTargetEyeIndexAsRTArrayIdx;
											#endif
											#if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
											output.cullFace = input.cullFace;
											#endif
											return output;
										}


										// --------------------------------------------------
										// Graph

										// Graph Properties
										CBUFFER_START(UnityPerMaterial)
										float4 _Texture_Map_Color_1;
										float _Fresnel_Power;
										float _Fresnel_Edge_2;
										float _Fresnel_Edge_1;
										float2 _Texture_Map_1_Tiling;
										float _Transparency;
										float _N_Map_2_Scroll_Speed;
										float _N_Map_1_Scroll_Speed;
										float _N_Map_2_Tiling;
										float _N_Map_1_Tiling;
										float _Noise_Maps_Brightness;
										float _Seed;
										float4 _Noise_Map_1_TexelSize;
										float4 _Noise_Map_2_TexelSize;
										float4 _Texture_Map_1_TexelSize;
										float _Grain_Amount;
										float _Grain_On_Off;
										float _Wobble_Amplitude;
										float _Wobble_Frequency;
										float _Wobble_Band_Scale;
										float _Wobble_Scroll_Speed;
										float _Flicker_Amount;
										float _Wobble_Visualize_On_Off;
										float _Wipe_Dissolve;
										float4 _Texture_Map_2_TexelSize;
										float4 _Texture_Map_2_Color;
										float2 _Texture_Map_2_Tiling;
										CBUFFER_END


											// Object and Global properties
											SAMPLER(SamplerState_Linear_Repeat);
											TEXTURE2D(_Noise_Map_1);
											SAMPLER(sampler_Noise_Map_1);
											TEXTURE2D(_Noise_Map_2);
											SAMPLER(sampler_Noise_Map_2);
											TEXTURE2D(_Texture_Map_1);
											SAMPLER(sampler_Texture_Map_1);
											TEXTURE2D(_Texture_Map_2);
											SAMPLER(sampler_Texture_Map_2);

											// Graph Includes
											#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Hashes.hlsl"

											// -- Property used by ScenePickingPass
											#ifdef SCENEPICKINGPASS
											float4 _SelectionID;
											#endif

											// -- Properties used by SceneSelectionPass
											#ifdef SCENESELECTIONPASS
											int _ObjectId;
											int _PassValue;
											#endif

											// Graph Functions

											void Unity_Multiply_float_float(float A, float B, out float Out)
											{
												Out = A * B;
											}

											void Unity_TilingAndOffset_float(float2 UV, float2 Tiling, float2 Offset, out float2 Out)
											{
												Out = UV * Tiling + Offset;
											}

											float Unity_SimpleNoise_ValueNoise_Deterministic_float(float2 uv)
											{
												float2 i = floor(uv);
												float2 f = frac(uv);
												f = f * f * (3.0 - 2.0 * f);
												uv = abs(frac(uv) - 0.5);
												float2 c0 = i + float2(0.0, 0.0);
												float2 c1 = i + float2(1.0, 0.0);
												float2 c2 = i + float2(0.0, 1.0);
												float2 c3 = i + float2(1.0, 1.0);
												float r0; Hash_Tchou_2_1_float(c0, r0);
												float r1; Hash_Tchou_2_1_float(c1, r1);
												float r2; Hash_Tchou_2_1_float(c2, r2);
												float r3; Hash_Tchou_2_1_float(c3, r3);
												float bottomOfGrid = lerp(r0, r1, f.x);
												float topOfGrid = lerp(r2, r3, f.x);
												float t = lerp(bottomOfGrid, topOfGrid, f.y);
												return t;
											}

											void Unity_SimpleNoise_Deterministic_float(float2 UV, float Scale, out float Out)
											{
												float freq, amp;
												Out = 0.0f;
												freq = pow(2.0, float(0));
												amp = pow(0.5, float(3 - 0));
												Out += Unity_SimpleNoise_ValueNoise_Deterministic_float(float2(UV.xy*(Scale / freq)))*amp;
												freq = pow(2.0, float(1));
												amp = pow(0.5, float(3 - 1));
												Out += Unity_SimpleNoise_ValueNoise_Deterministic_float(float2(UV.xy*(Scale / freq)))*amp;
												freq = pow(2.0, float(2));
												amp = pow(0.5, float(3 - 2));
												Out += Unity_SimpleNoise_ValueNoise_Deterministic_float(float2(UV.xy*(Scale / freq)))*amp;
											}

											void Unity_OneMinus_float(float In, out float Out)
											{
												Out = 1 - In;
											}

											void Unity_Round_float(float In, out float Out)
											{
												Out = round(In);
											}

											void Unity_Add_float(float A, float B, out float Out)
											{
												Out = A + B;
											}

											void Unity_RandomRange_float(float2 Seed, float Min, float Max, out float Out)
											{
												 float randomno = frac(sin(dot(Seed, float2(12.9898, 78.233)))*43758.5453);
												 Out = lerp(Min, Max, randomno);
											}

											void Unity_Step_float(float Edge, float In, out float Out)
											{
												Out = step(Edge, In);
											}

											void Unity_Smoothstep_float(float Edge1, float Edge2, float In, out float Out)
											{
												Out = smoothstep(Edge1, Edge2, In);
											}

											void Unity_Add_float3(float3 A, float3 B, out float3 Out)
											{
												Out = A + B;
											}

											void Unity_Branch_float(float Predicate, float True, float False, out float Out)
											{
												Out = Predicate ? True : False;
											}

											void Unity_FresnelEffect_float(float3 Normal, float3 ViewDir, float Power, out float Out)
											{
												Out = pow((1.0 - saturate(dot(normalize(Normal), normalize(ViewDir)))), Power);
											}

											void Unity_Subtract_float(float A, float B, out float Out)
											{
												Out = A - B;
											}

											float2 Unity_GradientNoise_LegacyMod_Dir_float(float2 p)
											{
												float x; Hash_LegacyMod_2_1_float(p, x);
												return normalize(float2(x - floor(x + 0.5), abs(x) - 0.5));
											}

											void Unity_GradientNoise_LegacyMod_float(float2 UV, float3 Scale, out float Out)
											{
												float2 p = UV * Scale.xy;
												float2 ip = floor(p);
												float2 fp = frac(p);
												float d00 = dot(Unity_GradientNoise_LegacyMod_Dir_float(ip), fp);
												float d01 = dot(Unity_GradientNoise_LegacyMod_Dir_float(ip + float2(0, 1)), fp - float2(0, 1));
												float d10 = dot(Unity_GradientNoise_LegacyMod_Dir_float(ip + float2(1, 0)), fp - float2(1, 0));
												float d11 = dot(Unity_GradientNoise_LegacyMod_Dir_float(ip + float2(1, 1)), fp - float2(1, 1));
												fp = fp * fp * fp * (fp * (fp * 6 - 15) + 10);
												Out = lerp(lerp(d00, d01, fp.y), lerp(d10, d11, fp.y), fp.x) + 0.5;
											}

											float2 Unity_Voronoi_RandomVector_LegacySine_float(float2 UV, float offset)
											{
												Hash_LegacySine_2_2_float(UV, UV);
												return float2(sin(UV.y * offset), cos(UV.x * offset)) * 0.5 + 0.5;
											}

											void Unity_Voronoi_LegacySine_float(float2 UV, float AngleOffset, float CellDensity, out float Out, out float Cells)
											{
												float2 g = floor(UV * CellDensity);
												float2 f = frac(UV * CellDensity);
												float t = 8.0;
												float3 res = float3(8.0, 0.0, 0.0);
												for (int y = -1; y <= 1; y++)
												{
													for (int x = -1; x <= 1; x++)
													{
														float2 lattice = float2(x, y);
														float2 offset = Unity_Voronoi_RandomVector_LegacySine_float(lattice + g, AngleOffset);
														float d = distance(lattice + offset, f);
														if (d < res.x)
														{
															res = float3(d, offset.x, offset.y);
															Out = res.x;
															Cells = res.y;
														}
													}
												}
											}

											void Unity_Lerp_float(float A, float B, float T, out float Out)
											{
												Out = lerp(A, B, T);
											}

											// Custom interpolators pre vertex
											/* WARNING: $splice Could not find named fragment 'CustomInterpolatorPreVertex' */

											// Graph Vertex
											struct VertexDescription
											{
												float3 Position;
												float3 Normal;
												float3 Tangent;
											};

											VertexDescription VertexDescriptionFunction(VertexDescriptionInputs IN)
											{
												VertexDescription description = (VertexDescription)0;
												float3 _Transform_97a7a47d62834f51bce7bb57e4568bcd_Out_1_Vector3;
												_Transform_97a7a47d62834f51bce7bb57e4568bcd_Out_1_Vector3 = TransformObjectToWorld(IN.ObjectSpacePosition.xyz);
												float _Split_ab64d63b462d45ff9ba8e21e2bfed801_R_1_Float = IN.WorldSpacePosition[0];
												float _Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float = IN.WorldSpacePosition[1];
												float _Split_ab64d63b462d45ff9ba8e21e2bfed801_B_3_Float = IN.WorldSpacePosition[2];
												float _Split_ab64d63b462d45ff9ba8e21e2bfed801_A_4_Float = 0;
												float _Property_4196d712f0d84401a2a222fbaf2816be_Out_0_Float = _Wobble_Scroll_Speed;
												float _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float;
												Unity_Multiply_float_float(_Property_4196d712f0d84401a2a222fbaf2816be_Out_0_Float, IN.TimeParameters.x, _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float);
												float2 _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2 = float2(0, _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float);
												float2 _TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2;
												Unity_TilingAndOffset_float((_Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float.xx), float2 (1, 1), _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2, _TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2);
												float _SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float;
												Unity_SimpleNoise_Deterministic_float(_TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2, 20.9, _SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float);
												float _Property_93609b34044b44a39a99f8ef79624113_Out_0_Float = _Wobble_Frequency;
												float _OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float;
												Unity_OneMinus_float(_Property_93609b34044b44a39a99f8ef79624113_Out_0_Float, _OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float);
												float _Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float;
												Unity_Multiply_float_float(IN.TimeParameters.x, 1, _Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float);
												float _Round_8fbf770481d44249b358d82b72722eea_Out_1_Float;
												Unity_Round_float(_Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float, _Round_8fbf770481d44249b358d82b72722eea_Out_1_Float);
												float _Property_a92e3287f75149d38c13f1507fa9ff78_Out_0_Float = _Seed;
												float _Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float;
												Unity_Add_float(_Round_8fbf770481d44249b358d82b72722eea_Out_1_Float, _Property_a92e3287f75149d38c13f1507fa9ff78_Out_0_Float, _Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float);
												float _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float;
												Unity_RandomRange_float((_Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float.xx), 0, 1, _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float);
												float _Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float;
												Unity_Step_float(_OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float, _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float, _Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float);
												float _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float;
												Unity_RandomRange_float((_Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float.xx), 1, 2, _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float);
												float _Property_7e300af1ea7e4f24893ad39051b75a7a_Out_0_Float = _Wobble_Band_Scale;
												float2 _Vector2_1d52929f671a482d92631710dd020ac4_Out_0_Vector2 = float2(0.01, _Property_7e300af1ea7e4f24893ad39051b75a7a_Out_0_Float);
												float2 _TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2;
												Unity_TilingAndOffset_float((_Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float.xx), _Vector2_1d52929f671a482d92631710dd020ac4_Out_0_Vector2, _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2, _TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2);
												float _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float;
												Unity_SimpleNoise_Deterministic_float(_TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2, 50, _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float);
												float _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float;
												Unity_Smoothstep_float(0.5, _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float, _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float, _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float);
												float _Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float;
												Unity_Multiply_float_float(_Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float, _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float, _Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float);
												float _Property_07b525a3b50c454e80e6b9e346b83007_Out_0_Float = _Wobble_Amplitude;
												float _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float;
												Unity_Multiply_float_float(_Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float, _Property_07b525a3b50c454e80e6b9e346b83007_Out_0_Float, _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float);
												float _Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float;
												Unity_Multiply_float_float(_SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float, _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float, _Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float);
												float3 _Vector3_62608343b31842c7a84766a9cd193ee4_Out_0_Vector3 = float3(_Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float, 0, 0);
												float3 _Add_c05962f78b564cbc92db709209da5698_Out_2_Vector3;
												Unity_Add_float3(_Transform_97a7a47d62834f51bce7bb57e4568bcd_Out_1_Vector3, _Vector3_62608343b31842c7a84766a9cd193ee4_Out_0_Vector3, _Add_c05962f78b564cbc92db709209da5698_Out_2_Vector3);
												float3 _Transform_2c4386bf724944b4a6e78d142f57478d_Out_1_Vector3;
												_Transform_2c4386bf724944b4a6e78d142f57478d_Out_1_Vector3 = TransformWorldToObject(_Add_c05962f78b564cbc92db709209da5698_Out_2_Vector3.xyz);
												description.Position = _Transform_2c4386bf724944b4a6e78d142f57478d_Out_1_Vector3;
												description.Normal = IN.ObjectSpaceNormal;
												description.Tangent = IN.ObjectSpaceTangent;
												return description;
											}

											// Custom interpolators, pre surface
											#ifdef FEATURES_GRAPH_VERTEX
											Varyings CustomInterpolatorPassThroughFunc(inout Varyings output, VertexDescription input)
											{
											return output;
											}
											#define CUSTOMINTERPOLATOR_VARYPASSTHROUGH_FUNC
											#endif

											// Graph Pixel
											struct SurfaceDescription
											{
												float Alpha;
												float AlphaClipThreshold;
											};

											SurfaceDescription SurfaceDescriptionFunction(SurfaceDescriptionInputs IN)
											{
												SurfaceDescription surface = (SurfaceDescription)0;
												float _Property_a4d8ec16e7424c64a0d9e78ef3f4dcd9_Out_0_Float = _Flicker_Amount;
												float _Property_a92e3287f75149d38c13f1507fa9ff78_Out_0_Float = _Seed;
												float _Add_6d55d36dea5046c4b027d6302734c700_Out_2_Float;
												Unity_Add_float(IN.TimeParameters.x, _Property_a92e3287f75149d38c13f1507fa9ff78_Out_0_Float, _Add_6d55d36dea5046c4b027d6302734c700_Out_2_Float);
												float _RandomRange_4606508e03fb4784bab814f9740658cc_Out_3_Float;
												Unity_RandomRange_float((_Add_6d55d36dea5046c4b027d6302734c700_Out_2_Float.xx), 0.71, 1, _RandomRange_4606508e03fb4784bab814f9740658cc_Out_3_Float);
												float _Smoothstep_9c4f5d53523943fdbdac30cc6167e869_Out_3_Float;
												Unity_Smoothstep_float(_Property_a4d8ec16e7424c64a0d9e78ef3f4dcd9_Out_0_Float, 0.8, _RandomRange_4606508e03fb4784bab814f9740658cc_Out_3_Float, _Smoothstep_9c4f5d53523943fdbdac30cc6167e869_Out_3_Float);
												float _Property_1fba972cb5a841a0a2d65ae292208962_Out_0_Boolean = _Wobble_Visualize_On_Off;
												float _Property_6502ab343a0d46ee8a8439f1ee1e79b8_Out_0_Float = _Transparency;
												float _Branch_33d7e3e7df5b4680aab81c644934bea7_Out_3_Float;
												Unity_Branch_float(_Property_1fba972cb5a841a0a2d65ae292208962_Out_0_Boolean, 1, _Property_6502ab343a0d46ee8a8439f1ee1e79b8_Out_0_Float, _Branch_33d7e3e7df5b4680aab81c644934bea7_Out_3_Float);
												float _Property_cb2bc69191784322aaca0af4edc3ca3d_Out_0_Float = _Fresnel_Edge_1;
												float _Property_f6d99a52a63c4052b03695a8e05ecaf6_Out_0_Float = _Fresnel_Edge_2;
												float _Property_4d89683eb65541c6829789be488bca21_Out_0_Float = _Fresnel_Power;
												float _FresnelEffect_c4b19c1720de4609a4209f8748eba013_Out_3_Float;
												Unity_FresnelEffect_float(IN.WorldSpaceNormal, IN.WorldSpaceViewDirection, _Property_4d89683eb65541c6829789be488bca21_Out_0_Float, _FresnelEffect_c4b19c1720de4609a4209f8748eba013_Out_3_Float);
												float _Smoothstep_e28c681423324464be1388d6097ec1b9_Out_3_Float;
												Unity_Smoothstep_float(_Property_cb2bc69191784322aaca0af4edc3ca3d_Out_0_Float, _Property_f6d99a52a63c4052b03695a8e05ecaf6_Out_0_Float, _FresnelEffect_c4b19c1720de4609a4209f8748eba013_Out_3_Float, _Smoothstep_e28c681423324464be1388d6097ec1b9_Out_3_Float);
												float _Multiply_ab98096a081142c5b1c533d7ffb47f2c_Out_2_Float;
												Unity_Multiply_float_float(_Smoothstep_e28c681423324464be1388d6097ec1b9_Out_3_Float, _Property_6502ab343a0d46ee8a8439f1ee1e79b8_Out_0_Float, _Multiply_ab98096a081142c5b1c533d7ffb47f2c_Out_2_Float);
												float _Add_0a4f84bff1034b539944421a0027ef76_Out_2_Float;
												Unity_Add_float(_Branch_33d7e3e7df5b4680aab81c644934bea7_Out_3_Float, _Multiply_ab98096a081142c5b1c533d7ffb47f2c_Out_2_Float, _Add_0a4f84bff1034b539944421a0027ef76_Out_2_Float);
												float _Multiply_ac915d0f52644d84a1d3c298034576fd_Out_2_Float;
												Unity_Multiply_float_float(_Smoothstep_9c4f5d53523943fdbdac30cc6167e869_Out_3_Float, _Add_0a4f84bff1034b539944421a0027ef76_Out_2_Float, _Multiply_ac915d0f52644d84a1d3c298034576fd_Out_2_Float);
												float _Split_ab64d63b462d45ff9ba8e21e2bfed801_R_1_Float = IN.WorldSpacePosition[0];
												float _Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float = IN.WorldSpacePosition[1];
												float _Split_ab64d63b462d45ff9ba8e21e2bfed801_B_3_Float = IN.WorldSpacePosition[2];
												float _Split_ab64d63b462d45ff9ba8e21e2bfed801_A_4_Float = 0;
												float _Property_4196d712f0d84401a2a222fbaf2816be_Out_0_Float = _Wobble_Scroll_Speed;
												float _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float;
												Unity_Multiply_float_float(_Property_4196d712f0d84401a2a222fbaf2816be_Out_0_Float, IN.TimeParameters.x, _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float);
												float2 _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2 = float2(0, _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float);
												float2 _TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2;
												Unity_TilingAndOffset_float((_Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float.xx), float2 (1, 1), _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2, _TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2);
												float _SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float;
												Unity_SimpleNoise_Deterministic_float(_TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2, 20.9, _SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float);
												float _Property_93609b34044b44a39a99f8ef79624113_Out_0_Float = _Wobble_Frequency;
												float _OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float;
												Unity_OneMinus_float(_Property_93609b34044b44a39a99f8ef79624113_Out_0_Float, _OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float);
												float _Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float;
												Unity_Multiply_float_float(IN.TimeParameters.x, 1, _Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float);
												float _Round_8fbf770481d44249b358d82b72722eea_Out_1_Float;
												Unity_Round_float(_Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float, _Round_8fbf770481d44249b358d82b72722eea_Out_1_Float);
												float _Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float;
												Unity_Add_float(_Round_8fbf770481d44249b358d82b72722eea_Out_1_Float, _Property_a92e3287f75149d38c13f1507fa9ff78_Out_0_Float, _Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float);
												float _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float;
												Unity_RandomRange_float((_Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float.xx), 0, 1, _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float);
												float _Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float;
												Unity_Step_float(_OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float, _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float, _Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float);
												float _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float;
												Unity_RandomRange_float((_Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float.xx), 1, 2, _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float);
												float _Property_7e300af1ea7e4f24893ad39051b75a7a_Out_0_Float = _Wobble_Band_Scale;
												float2 _Vector2_1d52929f671a482d92631710dd020ac4_Out_0_Vector2 = float2(0.01, _Property_7e300af1ea7e4f24893ad39051b75a7a_Out_0_Float);
												float2 _TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2;
												Unity_TilingAndOffset_float((_Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float.xx), _Vector2_1d52929f671a482d92631710dd020ac4_Out_0_Vector2, _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2, _TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2);
												float _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float;
												Unity_SimpleNoise_Deterministic_float(_TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2, 50, _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float);
												float _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float;
												Unity_Smoothstep_float(0.5, _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float, _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float, _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float);
												float _Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float;
												Unity_Multiply_float_float(_Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float, _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float, _Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float);
												float _Property_07b525a3b50c454e80e6b9e346b83007_Out_0_Float = _Wobble_Amplitude;
												float _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float;
												Unity_Multiply_float_float(_Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float, _Property_07b525a3b50c454e80e6b9e346b83007_Out_0_Float, _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float);
												float _Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float;
												Unity_Multiply_float_float(_SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float, _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float, _Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float);
												float _Subtract_99cec9cf5ed84ec993430a0f4c870c5d_Out_2_Float;
												Unity_Subtract_float(_Multiply_ac915d0f52644d84a1d3c298034576fd_Out_2_Float, _Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float, _Subtract_99cec9cf5ed84ec993430a0f4c870c5d_Out_2_Float);
												float _Multiply_d2171dc2e041426995affe91e4ed7cba_Out_2_Float;
												Unity_Multiply_float_float(_Smoothstep_9c4f5d53523943fdbdac30cc6167e869_Out_3_Float, _Subtract_99cec9cf5ed84ec993430a0f4c870c5d_Out_2_Float, _Multiply_d2171dc2e041426995affe91e4ed7cba_Out_2_Float);
												float _Split_5f0123f7df69460cbb4a691f2399f61d_R_1_Float = IN.ObjectSpacePosition[0];
												float _Split_5f0123f7df69460cbb4a691f2399f61d_G_2_Float = IN.ObjectSpacePosition[1];
												float _Split_5f0123f7df69460cbb4a691f2399f61d_B_3_Float = IN.ObjectSpacePosition[2];
												float _Split_5f0123f7df69460cbb4a691f2399f61d_A_4_Float = 0;
												float _Multiply_3d7fb7cc76f24307878dc56a128a9b3c_Out_2_Float;
												Unity_Multiply_float_float(_Split_5f0123f7df69460cbb4a691f2399f61d_G_2_Float, -1.68, _Multiply_3d7fb7cc76f24307878dc56a128a9b3c_Out_2_Float);
												float _Property_904048cbe9364c8c9cb4172db460411f_Out_0_Float = _Wipe_Dissolve;
												float _Add_4d3c22f05a6b496d9018982fd996b8b4_Out_2_Float;
												Unity_Add_float(_Multiply_3d7fb7cc76f24307878dc56a128a9b3c_Out_2_Float, _Property_904048cbe9364c8c9cb4172db460411f_Out_0_Float, _Add_4d3c22f05a6b496d9018982fd996b8b4_Out_2_Float);
												float _Split_68403094e5c949a8b4eca9b1d0b1adbc_R_1_Float = IN.ObjectSpacePosition[0];
												float _Split_68403094e5c949a8b4eca9b1d0b1adbc_G_2_Float = IN.ObjectSpacePosition[1];
												float _Split_68403094e5c949a8b4eca9b1d0b1adbc_B_3_Float = IN.ObjectSpacePosition[2];
												float _Split_68403094e5c949a8b4eca9b1d0b1adbc_A_4_Float = 0;
												float _Multiply_28e9cbb76cf14704bb473c4cdb599636_Out_2_Float;
												Unity_Multiply_float_float(-0.2, IN.TimeParameters.x, _Multiply_28e9cbb76cf14704bb473c4cdb599636_Out_2_Float);
												float2 _Vector2_8a57a32b27ef4c4e96eaa4bbbf313ab3_Out_0_Vector2 = float2(_Multiply_28e9cbb76cf14704bb473c4cdb599636_Out_2_Float, 1);
												float2 _TilingAndOffset_878eebad1f1b4cd6824ddcc4a95d5eb2_Out_3_Vector2;
												Unity_TilingAndOffset_float((_Split_68403094e5c949a8b4eca9b1d0b1adbc_G_2_Float.xx), float2 (1, 3.77), _Vector2_8a57a32b27ef4c4e96eaa4bbbf313ab3_Out_0_Vector2, _TilingAndOffset_878eebad1f1b4cd6824ddcc4a95d5eb2_Out_3_Vector2);
												float _GradientNoise_0a5102d2d563452aa3a035b66dbc6f33_Out_2_Float;
												Unity_GradientNoise_LegacyMod_float(_TilingAndOffset_878eebad1f1b4cd6824ddcc4a95d5eb2_Out_3_Vector2, 10, _GradientNoise_0a5102d2d563452aa3a035b66dbc6f33_Out_2_Float);
												float _Smoothstep_1431e78ded494596a99506c9da8a3ba6_Out_3_Float;
												Unity_Smoothstep_float(0.45, 1.98, _GradientNoise_0a5102d2d563452aa3a035b66dbc6f33_Out_2_Float, _Smoothstep_1431e78ded494596a99506c9da8a3ba6_Out_3_Float);
												float _Add_8e0e6a1fade64970ae7b6834e7eb811c_Out_2_Float;
												Unity_Add_float(_Add_4d3c22f05a6b496d9018982fd996b8b4_Out_2_Float, _Smoothstep_1431e78ded494596a99506c9da8a3ba6_Out_3_Float, _Add_8e0e6a1fade64970ae7b6834e7eb811c_Out_2_Float);
												float _Split_f24a375efe3c4e8fb63f7e4b9bd5a7a3_R_1_Float = IN.ObjectSpacePosition[0];
												float _Split_f24a375efe3c4e8fb63f7e4b9bd5a7a3_G_2_Float = IN.ObjectSpacePosition[1];
												float _Split_f24a375efe3c4e8fb63f7e4b9bd5a7a3_B_3_Float = IN.ObjectSpacePosition[2];
												float _Split_f24a375efe3c4e8fb63f7e4b9bd5a7a3_A_4_Float = 0;
												float2 _TilingAndOffset_a9253d5576d34f679e28049e332224c0_Out_3_Vector2;
												Unity_TilingAndOffset_float((_Split_f24a375efe3c4e8fb63f7e4b9bd5a7a3_G_2_Float.xx), float2 (1, 1), float2 (0, 0), _TilingAndOffset_a9253d5576d34f679e28049e332224c0_Out_3_Vector2);
												float _Voronoi_da891f6a290043468cd3031772496b84_Out_3_Float;
												float _Voronoi_da891f6a290043468cd3031772496b84_Cells_4_Float;
												Unity_Voronoi_LegacySine_float(_TilingAndOffset_a9253d5576d34f679e28049e332224c0_Out_3_Vector2, 0, 5.76, _Voronoi_da891f6a290043468cd3031772496b84_Out_3_Float, _Voronoi_da891f6a290043468cd3031772496b84_Cells_4_Float);
												float _Smoothstep_fb58a928e4104f0ea19400d22b4f3a08_Out_3_Float;
												Unity_Smoothstep_float(0.52, 0.36, _Voronoi_da891f6a290043468cd3031772496b84_Out_3_Float, _Smoothstep_fb58a928e4104f0ea19400d22b4f3a08_Out_3_Float);
												float _OneMinus_ccb8dc10171b4ac6a5e4cbdc06c7b517_Out_1_Float;
												Unity_OneMinus_float(_Smoothstep_fb58a928e4104f0ea19400d22b4f3a08_Out_3_Float, _OneMinus_ccb8dc10171b4ac6a5e4cbdc06c7b517_Out_1_Float);
												float _Add_d8f4bb42acf04ae68066deb8c9db36ec_Out_2_Float;
												Unity_Add_float(1, _Add_4d3c22f05a6b496d9018982fd996b8b4_Out_2_Float, _Add_d8f4bb42acf04ae68066deb8c9db36ec_Out_2_Float);
												float _Lerp_a5193f77eb664676bd232a1d9b9f6fe9_Out_3_Float;
												Unity_Lerp_float(0, _OneMinus_ccb8dc10171b4ac6a5e4cbdc06c7b517_Out_1_Float, _Add_d8f4bb42acf04ae68066deb8c9db36ec_Out_2_Float, _Lerp_a5193f77eb664676bd232a1d9b9f6fe9_Out_3_Float);
												float _Add_f940bd52cebd456899eef75da13a89e3_Out_2_Float;
												Unity_Add_float(_Add_8e0e6a1fade64970ae7b6834e7eb811c_Out_2_Float, _Lerp_a5193f77eb664676bd232a1d9b9f6fe9_Out_3_Float, _Add_f940bd52cebd456899eef75da13a89e3_Out_2_Float);
												float _Multiply_3fe1333e2a70422a8304793e40917a27_Out_2_Float;
												Unity_Multiply_float_float(_Multiply_d2171dc2e041426995affe91e4ed7cba_Out_2_Float, _Add_f940bd52cebd456899eef75da13a89e3_Out_2_Float, _Multiply_3fe1333e2a70422a8304793e40917a27_Out_2_Float);
												float _OneMinus_866ca5b74db04b618ba1c46121485e21_Out_1_Float;
												Unity_OneMinus_float(_Multiply_3fe1333e2a70422a8304793e40917a27_Out_2_Float, _OneMinus_866ca5b74db04b618ba1c46121485e21_Out_1_Float);
												surface.Alpha = _Multiply_d2171dc2e041426995affe91e4ed7cba_Out_2_Float;
												surface.AlphaClipThreshold = _OneMinus_866ca5b74db04b618ba1c46121485e21_Out_1_Float;
												return surface;
											}

											// --------------------------------------------------
											// Build Graph Inputs
											#ifdef HAVE_VFX_MODIFICATION
											#define VFX_SRP_ATTRIBUTES Attributes
											#define VFX_SRP_VARYINGS Varyings
											#define VFX_SRP_SURFACE_INPUTS SurfaceDescriptionInputs
											#endif
											VertexDescriptionInputs BuildVertexDescriptionInputs(Attributes input)
											{
												VertexDescriptionInputs output;
												ZERO_INITIALIZE(VertexDescriptionInputs, output);

												output.ObjectSpaceNormal = input.normalOS;
												output.ObjectSpaceTangent = input.tangentOS.xyz;
												output.ObjectSpacePosition = input.positionOS;
												output.WorldSpacePosition = TransformObjectToWorld(input.positionOS);
												output.TimeParameters = _TimeParameters.xyz;

												return output;
											}
											SurfaceDescriptionInputs BuildSurfaceDescriptionInputs(Varyings input)
											{
												SurfaceDescriptionInputs output;
												ZERO_INITIALIZE(SurfaceDescriptionInputs, output);

											#ifdef HAVE_VFX_MODIFICATION
											#if VFX_USE_GRAPH_VALUES
												uint instanceActiveIndex = asuint(UNITY_ACCESS_INSTANCED_PROP(PerInstance, _InstanceActiveIndex));
												/* WARNING: $splice Could not find named fragment 'VFXLoadGraphValues' */
											#endif
												/* WARNING: $splice Could not find named fragment 'VFXSetFragInputs' */

											#endif



												// must use interpolated tangent, bitangent and normal before they are normalized in the pixel shader.
												float3 unnormalizedNormalWS = input.normalWS;
												const float renormFactor = 1.0 / length(unnormalizedNormalWS);


												output.WorldSpaceNormal = renormFactor * input.normalWS.xyz;      // we want a unit length Normal Vector node in shader graph


												output.WorldSpaceViewDirection = GetWorldSpaceNormalizeViewDir(input.positionWS);
												output.WorldSpacePosition = input.positionWS;
												output.ObjectSpacePosition = TransformWorldToObject(input.positionWS);

												#if UNITY_UV_STARTS_AT_TOP
												#else
												#endif


												output.TimeParameters = _TimeParameters.xyz; // This is mainly for LW as HD overwrite this value
											#if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
											#define BUILD_SURFACE_DESCRIPTION_INPUTS_OUTPUT_FACESIGN output.FaceSign =                    IS_FRONT_VFACE(input.cullFace, true, false);
											#else
											#define BUILD_SURFACE_DESCRIPTION_INPUTS_OUTPUT_FACESIGN
											#endif
											#undef BUILD_SURFACE_DESCRIPTION_INPUTS_OUTPUT_FACESIGN

													return output;
											}

											// --------------------------------------------------
											// Main

											#include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/Varyings.hlsl"
											#include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/SelectionPickingPass.hlsl"

											// --------------------------------------------------
											// Visual Effect Vertex Invocations
											#ifdef HAVE_VFX_MODIFICATION
											#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/VisualEffectVertex.hlsl"
											#endif

											ENDHLSL
											}
											Pass
											{
												Name "ScenePickingPass"
												Tags
												{
													"LightMode" = "Picking"
												}

												// Render State
												Cull Back

												// Debug
												// <None>

												// --------------------------------------------------
												// Pass

												HLSLPROGRAM

												// Pragmas
												#pragma target 2.0
												#pragma vertex vert
												#pragma fragment frag

												// Keywords
												// PassKeywords: <None>
												// GraphKeywords: <None>

												// Defines

												#define _NORMALMAP 1
												#define _NORMAL_DROPOFF_TS 1
												#define ATTRIBUTES_NEED_NORMAL
												#define ATTRIBUTES_NEED_TANGENT
												#define VARYINGS_NEED_POSITION_WS
												#define VARYINGS_NEED_NORMAL_WS
												#define FEATURES_GRAPH_VERTEX
												/* WARNING: $splice Could not find named fragment 'PassInstancing' */
												#define SHADERPASS SHADERPASS_DEPTHONLY
												#define SCENEPICKINGPASS 1
												#define ALPHA_CLIP_THRESHOLD 1
												#define _ALPHATEST_ON 1


												// custom interpolator pre-include
												/* WARNING: $splice Could not find named fragment 'sgci_CustomInterpolatorPreInclude' */

												// Includes
												#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
												#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Texture.hlsl"
												#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
												#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
												#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Input.hlsl"
												#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/TextureStack.hlsl"
												#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ShaderGraphFunctions.hlsl"
												#include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/ShaderPass.hlsl"

												// --------------------------------------------------
												// Structs and Packing

												// custom interpolators pre packing
												/* WARNING: $splice Could not find named fragment 'CustomInterpolatorPrePacking' */

												struct Attributes
												{
													 float3 positionOS : POSITION;
													 float3 normalOS : NORMAL;
													 float4 tangentOS : TANGENT;
													#if UNITY_ANY_INSTANCING_ENABLED
													 uint instanceID : INSTANCEID_SEMANTIC;
													#endif
												};
												struct Varyings
												{
													 float4 positionCS : SV_POSITION;
													 float3 positionWS;
													 float3 normalWS;
													#if UNITY_ANY_INSTANCING_ENABLED
													 uint instanceID : CUSTOM_INSTANCE_ID;
													#endif
													#if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
													 uint stereoTargetEyeIndexAsBlendIdx0 : BLENDINDICES0;
													#endif
													#if (defined(UNITY_STEREO_INSTANCING_ENABLED))
													 uint stereoTargetEyeIndexAsRTArrayIdx : SV_RenderTargetArrayIndex;
													#endif
													#if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
													 FRONT_FACE_TYPE cullFace : FRONT_FACE_SEMANTIC;
													#endif
												};
												struct SurfaceDescriptionInputs
												{
													 float3 WorldSpaceNormal;
													 float3 WorldSpaceViewDirection;
													 float3 ObjectSpacePosition;
													 float3 WorldSpacePosition;
													 float3 TimeParameters;
												};
												struct VertexDescriptionInputs
												{
													 float3 ObjectSpaceNormal;
													 float3 ObjectSpaceTangent;
													 float3 ObjectSpacePosition;
													 float3 WorldSpacePosition;
													 float3 TimeParameters;
												};
												struct PackedVaryings
												{
													 float4 positionCS : SV_POSITION;
													 float3 positionWS : INTERP0;
													 float3 normalWS : INTERP1;
													#if UNITY_ANY_INSTANCING_ENABLED
													 uint instanceID : CUSTOM_INSTANCE_ID;
													#endif
													#if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
													 uint stereoTargetEyeIndexAsBlendIdx0 : BLENDINDICES0;
													#endif
													#if (defined(UNITY_STEREO_INSTANCING_ENABLED))
													 uint stereoTargetEyeIndexAsRTArrayIdx : SV_RenderTargetArrayIndex;
													#endif
													#if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
													 FRONT_FACE_TYPE cullFace : FRONT_FACE_SEMANTIC;
													#endif
												};

												PackedVaryings PackVaryings(Varyings input)
												{
													PackedVaryings output;
													ZERO_INITIALIZE(PackedVaryings, output);
													output.positionCS = input.positionCS;
													output.positionWS.xyz = input.positionWS;
													output.normalWS.xyz = input.normalWS;
													#if UNITY_ANY_INSTANCING_ENABLED
													output.instanceID = input.instanceID;
													#endif
													#if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
													output.stereoTargetEyeIndexAsBlendIdx0 = input.stereoTargetEyeIndexAsBlendIdx0;
													#endif
													#if (defined(UNITY_STEREO_INSTANCING_ENABLED))
													output.stereoTargetEyeIndexAsRTArrayIdx = input.stereoTargetEyeIndexAsRTArrayIdx;
													#endif
													#if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
													output.cullFace = input.cullFace;
													#endif
													return output;
												}

												Varyings UnpackVaryings(PackedVaryings input)
												{
													Varyings output;
													output.positionCS = input.positionCS;
													output.positionWS = input.positionWS.xyz;
													output.normalWS = input.normalWS.xyz;
													#if UNITY_ANY_INSTANCING_ENABLED
													output.instanceID = input.instanceID;
													#endif
													#if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
													output.stereoTargetEyeIndexAsBlendIdx0 = input.stereoTargetEyeIndexAsBlendIdx0;
													#endif
													#if (defined(UNITY_STEREO_INSTANCING_ENABLED))
													output.stereoTargetEyeIndexAsRTArrayIdx = input.stereoTargetEyeIndexAsRTArrayIdx;
													#endif
													#if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
													output.cullFace = input.cullFace;
													#endif
													return output;
												}


												// --------------------------------------------------
												// Graph

												// Graph Properties
												CBUFFER_START(UnityPerMaterial)
												float4 _Texture_Map_Color_1;
												float _Fresnel_Power;
												float _Fresnel_Edge_2;
												float _Fresnel_Edge_1;
												float2 _Texture_Map_1_Tiling;
												float _Transparency;
												float _N_Map_2_Scroll_Speed;
												float _N_Map_1_Scroll_Speed;
												float _N_Map_2_Tiling;
												float _N_Map_1_Tiling;
												float _Noise_Maps_Brightness;
												float _Seed;
												float4 _Noise_Map_1_TexelSize;
												float4 _Noise_Map_2_TexelSize;
												float4 _Texture_Map_1_TexelSize;
												float _Grain_Amount;
												float _Grain_On_Off;
												float _Wobble_Amplitude;
												float _Wobble_Frequency;
												float _Wobble_Band_Scale;
												float _Wobble_Scroll_Speed;
												float _Flicker_Amount;
												float _Wobble_Visualize_On_Off;
												float _Wipe_Dissolve;
												float4 _Texture_Map_2_TexelSize;
												float4 _Texture_Map_2_Color;
												float2 _Texture_Map_2_Tiling;
												CBUFFER_END


													// Object and Global properties
													SAMPLER(SamplerState_Linear_Repeat);
													TEXTURE2D(_Noise_Map_1);
													SAMPLER(sampler_Noise_Map_1);
													TEXTURE2D(_Noise_Map_2);
													SAMPLER(sampler_Noise_Map_2);
													TEXTURE2D(_Texture_Map_1);
													SAMPLER(sampler_Texture_Map_1);
													TEXTURE2D(_Texture_Map_2);
													SAMPLER(sampler_Texture_Map_2);

													// Graph Includes
													#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Hashes.hlsl"

													// -- Property used by ScenePickingPass
													#ifdef SCENEPICKINGPASS
													float4 _SelectionID;
													#endif

													// -- Properties used by SceneSelectionPass
													#ifdef SCENESELECTIONPASS
													int _ObjectId;
													int _PassValue;
													#endif

													// Graph Functions

													void Unity_Multiply_float_float(float A, float B, out float Out)
													{
														Out = A * B;
													}

													void Unity_TilingAndOffset_float(float2 UV, float2 Tiling, float2 Offset, out float2 Out)
													{
														Out = UV * Tiling + Offset;
													}

													float Unity_SimpleNoise_ValueNoise_Deterministic_float(float2 uv)
													{
														float2 i = floor(uv);
														float2 f = frac(uv);
														f = f * f * (3.0 - 2.0 * f);
														uv = abs(frac(uv) - 0.5);
														float2 c0 = i + float2(0.0, 0.0);
														float2 c1 = i + float2(1.0, 0.0);
														float2 c2 = i + float2(0.0, 1.0);
														float2 c3 = i + float2(1.0, 1.0);
														float r0; Hash_Tchou_2_1_float(c0, r0);
														float r1; Hash_Tchou_2_1_float(c1, r1);
														float r2; Hash_Tchou_2_1_float(c2, r2);
														float r3; Hash_Tchou_2_1_float(c3, r3);
														float bottomOfGrid = lerp(r0, r1, f.x);
														float topOfGrid = lerp(r2, r3, f.x);
														float t = lerp(bottomOfGrid, topOfGrid, f.y);
														return t;
													}

													void Unity_SimpleNoise_Deterministic_float(float2 UV, float Scale, out float Out)
													{
														float freq, amp;
														Out = 0.0f;
														freq = pow(2.0, float(0));
														amp = pow(0.5, float(3 - 0));
														Out += Unity_SimpleNoise_ValueNoise_Deterministic_float(float2(UV.xy*(Scale / freq)))*amp;
														freq = pow(2.0, float(1));
														amp = pow(0.5, float(3 - 1));
														Out += Unity_SimpleNoise_ValueNoise_Deterministic_float(float2(UV.xy*(Scale / freq)))*amp;
														freq = pow(2.0, float(2));
														amp = pow(0.5, float(3 - 2));
														Out += Unity_SimpleNoise_ValueNoise_Deterministic_float(float2(UV.xy*(Scale / freq)))*amp;
													}

													void Unity_OneMinus_float(float In, out float Out)
													{
														Out = 1 - In;
													}

													void Unity_Round_float(float In, out float Out)
													{
														Out = round(In);
													}

													void Unity_Add_float(float A, float B, out float Out)
													{
														Out = A + B;
													}

													void Unity_RandomRange_float(float2 Seed, float Min, float Max, out float Out)
													{
														 float randomno = frac(sin(dot(Seed, float2(12.9898, 78.233)))*43758.5453);
														 Out = lerp(Min, Max, randomno);
													}

													void Unity_Step_float(float Edge, float In, out float Out)
													{
														Out = step(Edge, In);
													}

													void Unity_Smoothstep_float(float Edge1, float Edge2, float In, out float Out)
													{
														Out = smoothstep(Edge1, Edge2, In);
													}

													void Unity_Add_float3(float3 A, float3 B, out float3 Out)
													{
														Out = A + B;
													}

													void Unity_Branch_float(float Predicate, float True, float False, out float Out)
													{
														Out = Predicate ? True : False;
													}

													void Unity_FresnelEffect_float(float3 Normal, float3 ViewDir, float Power, out float Out)
													{
														Out = pow((1.0 - saturate(dot(normalize(Normal), normalize(ViewDir)))), Power);
													}

													void Unity_Subtract_float(float A, float B, out float Out)
													{
														Out = A - B;
													}

													float2 Unity_GradientNoise_LegacyMod_Dir_float(float2 p)
													{
														float x; Hash_LegacyMod_2_1_float(p, x);
														return normalize(float2(x - floor(x + 0.5), abs(x) - 0.5));
													}

													void Unity_GradientNoise_LegacyMod_float(float2 UV, float3 Scale, out float Out)
													{
														float2 p = UV * Scale.xy;
														float2 ip = floor(p);
														float2 fp = frac(p);
														float d00 = dot(Unity_GradientNoise_LegacyMod_Dir_float(ip), fp);
														float d01 = dot(Unity_GradientNoise_LegacyMod_Dir_float(ip + float2(0, 1)), fp - float2(0, 1));
														float d10 = dot(Unity_GradientNoise_LegacyMod_Dir_float(ip + float2(1, 0)), fp - float2(1, 0));
														float d11 = dot(Unity_GradientNoise_LegacyMod_Dir_float(ip + float2(1, 1)), fp - float2(1, 1));
														fp = fp * fp * fp * (fp * (fp * 6 - 15) + 10);
														Out = lerp(lerp(d00, d01, fp.y), lerp(d10, d11, fp.y), fp.x) + 0.5;
													}

													float2 Unity_Voronoi_RandomVector_LegacySine_float(float2 UV, float offset)
													{
														Hash_LegacySine_2_2_float(UV, UV);
														return float2(sin(UV.y * offset), cos(UV.x * offset)) * 0.5 + 0.5;
													}

													void Unity_Voronoi_LegacySine_float(float2 UV, float AngleOffset, float CellDensity, out float Out, out float Cells)
													{
														float2 g = floor(UV * CellDensity);
														float2 f = frac(UV * CellDensity);
														float t = 8.0;
														float3 res = float3(8.0, 0.0, 0.0);
														for (int y = -1; y <= 1; y++)
														{
															for (int x = -1; x <= 1; x++)
															{
																float2 lattice = float2(x, y);
																float2 offset = Unity_Voronoi_RandomVector_LegacySine_float(lattice + g, AngleOffset);
																float d = distance(lattice + offset, f);
																if (d < res.x)
																{
																	res = float3(d, offset.x, offset.y);
																	Out = res.x;
																	Cells = res.y;
																}
															}
														}
													}

													void Unity_Lerp_float(float A, float B, float T, out float Out)
													{
														Out = lerp(A, B, T);
													}

													// Custom interpolators pre vertex
													/* WARNING: $splice Could not find named fragment 'CustomInterpolatorPreVertex' */

													// Graph Vertex
													struct VertexDescription
													{
														float3 Position;
														float3 Normal;
														float3 Tangent;
													};

													VertexDescription VertexDescriptionFunction(VertexDescriptionInputs IN)
													{
														VertexDescription description = (VertexDescription)0;
														float3 _Transform_97a7a47d62834f51bce7bb57e4568bcd_Out_1_Vector3;
														_Transform_97a7a47d62834f51bce7bb57e4568bcd_Out_1_Vector3 = TransformObjectToWorld(IN.ObjectSpacePosition.xyz);
														float _Split_ab64d63b462d45ff9ba8e21e2bfed801_R_1_Float = IN.WorldSpacePosition[0];
														float _Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float = IN.WorldSpacePosition[1];
														float _Split_ab64d63b462d45ff9ba8e21e2bfed801_B_3_Float = IN.WorldSpacePosition[2];
														float _Split_ab64d63b462d45ff9ba8e21e2bfed801_A_4_Float = 0;
														float _Property_4196d712f0d84401a2a222fbaf2816be_Out_0_Float = _Wobble_Scroll_Speed;
														float _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float;
														Unity_Multiply_float_float(_Property_4196d712f0d84401a2a222fbaf2816be_Out_0_Float, IN.TimeParameters.x, _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float);
														float2 _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2 = float2(0, _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float);
														float2 _TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2;
														Unity_TilingAndOffset_float((_Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float.xx), float2 (1, 1), _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2, _TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2);
														float _SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float;
														Unity_SimpleNoise_Deterministic_float(_TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2, 20.9, _SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float);
														float _Property_93609b34044b44a39a99f8ef79624113_Out_0_Float = _Wobble_Frequency;
														float _OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float;
														Unity_OneMinus_float(_Property_93609b34044b44a39a99f8ef79624113_Out_0_Float, _OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float);
														float _Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float;
														Unity_Multiply_float_float(IN.TimeParameters.x, 1, _Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float);
														float _Round_8fbf770481d44249b358d82b72722eea_Out_1_Float;
														Unity_Round_float(_Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float, _Round_8fbf770481d44249b358d82b72722eea_Out_1_Float);
														float _Property_a92e3287f75149d38c13f1507fa9ff78_Out_0_Float = _Seed;
														float _Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float;
														Unity_Add_float(_Round_8fbf770481d44249b358d82b72722eea_Out_1_Float, _Property_a92e3287f75149d38c13f1507fa9ff78_Out_0_Float, _Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float);
														float _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float;
														Unity_RandomRange_float((_Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float.xx), 0, 1, _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float);
														float _Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float;
														Unity_Step_float(_OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float, _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float, _Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float);
														float _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float;
														Unity_RandomRange_float((_Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float.xx), 1, 2, _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float);
														float _Property_7e300af1ea7e4f24893ad39051b75a7a_Out_0_Float = _Wobble_Band_Scale;
														float2 _Vector2_1d52929f671a482d92631710dd020ac4_Out_0_Vector2 = float2(0.01, _Property_7e300af1ea7e4f24893ad39051b75a7a_Out_0_Float);
														float2 _TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2;
														Unity_TilingAndOffset_float((_Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float.xx), _Vector2_1d52929f671a482d92631710dd020ac4_Out_0_Vector2, _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2, _TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2);
														float _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float;
														Unity_SimpleNoise_Deterministic_float(_TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2, 50, _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float);
														float _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float;
														Unity_Smoothstep_float(0.5, _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float, _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float, _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float);
														float _Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float;
														Unity_Multiply_float_float(_Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float, _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float, _Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float);
														float _Property_07b525a3b50c454e80e6b9e346b83007_Out_0_Float = _Wobble_Amplitude;
														float _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float;
														Unity_Multiply_float_float(_Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float, _Property_07b525a3b50c454e80e6b9e346b83007_Out_0_Float, _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float);
														float _Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float;
														Unity_Multiply_float_float(_SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float, _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float, _Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float);
														float3 _Vector3_62608343b31842c7a84766a9cd193ee4_Out_0_Vector3 = float3(_Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float, 0, 0);
														float3 _Add_c05962f78b564cbc92db709209da5698_Out_2_Vector3;
														Unity_Add_float3(_Transform_97a7a47d62834f51bce7bb57e4568bcd_Out_1_Vector3, _Vector3_62608343b31842c7a84766a9cd193ee4_Out_0_Vector3, _Add_c05962f78b564cbc92db709209da5698_Out_2_Vector3);
														float3 _Transform_2c4386bf724944b4a6e78d142f57478d_Out_1_Vector3;
														_Transform_2c4386bf724944b4a6e78d142f57478d_Out_1_Vector3 = TransformWorldToObject(_Add_c05962f78b564cbc92db709209da5698_Out_2_Vector3.xyz);
														description.Position = _Transform_2c4386bf724944b4a6e78d142f57478d_Out_1_Vector3;
														description.Normal = IN.ObjectSpaceNormal;
														description.Tangent = IN.ObjectSpaceTangent;
														return description;
													}

													// Custom interpolators, pre surface
													#ifdef FEATURES_GRAPH_VERTEX
													Varyings CustomInterpolatorPassThroughFunc(inout Varyings output, VertexDescription input)
													{
													return output;
													}
													#define CUSTOMINTERPOLATOR_VARYPASSTHROUGH_FUNC
													#endif

													// Graph Pixel
													struct SurfaceDescription
													{
														float Alpha;
														float AlphaClipThreshold;
													};

													SurfaceDescription SurfaceDescriptionFunction(SurfaceDescriptionInputs IN)
													{
														SurfaceDescription surface = (SurfaceDescription)0;
														float _Property_a4d8ec16e7424c64a0d9e78ef3f4dcd9_Out_0_Float = _Flicker_Amount;
														float _Property_a92e3287f75149d38c13f1507fa9ff78_Out_0_Float = _Seed;
														float _Add_6d55d36dea5046c4b027d6302734c700_Out_2_Float;
														Unity_Add_float(IN.TimeParameters.x, _Property_a92e3287f75149d38c13f1507fa9ff78_Out_0_Float, _Add_6d55d36dea5046c4b027d6302734c700_Out_2_Float);
														float _RandomRange_4606508e03fb4784bab814f9740658cc_Out_3_Float;
														Unity_RandomRange_float((_Add_6d55d36dea5046c4b027d6302734c700_Out_2_Float.xx), 0.71, 1, _RandomRange_4606508e03fb4784bab814f9740658cc_Out_3_Float);
														float _Smoothstep_9c4f5d53523943fdbdac30cc6167e869_Out_3_Float;
														Unity_Smoothstep_float(_Property_a4d8ec16e7424c64a0d9e78ef3f4dcd9_Out_0_Float, 0.8, _RandomRange_4606508e03fb4784bab814f9740658cc_Out_3_Float, _Smoothstep_9c4f5d53523943fdbdac30cc6167e869_Out_3_Float);
														float _Property_1fba972cb5a841a0a2d65ae292208962_Out_0_Boolean = _Wobble_Visualize_On_Off;
														float _Property_6502ab343a0d46ee8a8439f1ee1e79b8_Out_0_Float = _Transparency;
														float _Branch_33d7e3e7df5b4680aab81c644934bea7_Out_3_Float;
														Unity_Branch_float(_Property_1fba972cb5a841a0a2d65ae292208962_Out_0_Boolean, 1, _Property_6502ab343a0d46ee8a8439f1ee1e79b8_Out_0_Float, _Branch_33d7e3e7df5b4680aab81c644934bea7_Out_3_Float);
														float _Property_cb2bc69191784322aaca0af4edc3ca3d_Out_0_Float = _Fresnel_Edge_1;
														float _Property_f6d99a52a63c4052b03695a8e05ecaf6_Out_0_Float = _Fresnel_Edge_2;
														float _Property_4d89683eb65541c6829789be488bca21_Out_0_Float = _Fresnel_Power;
														float _FresnelEffect_c4b19c1720de4609a4209f8748eba013_Out_3_Float;
														Unity_FresnelEffect_float(IN.WorldSpaceNormal, IN.WorldSpaceViewDirection, _Property_4d89683eb65541c6829789be488bca21_Out_0_Float, _FresnelEffect_c4b19c1720de4609a4209f8748eba013_Out_3_Float);
														float _Smoothstep_e28c681423324464be1388d6097ec1b9_Out_3_Float;
														Unity_Smoothstep_float(_Property_cb2bc69191784322aaca0af4edc3ca3d_Out_0_Float, _Property_f6d99a52a63c4052b03695a8e05ecaf6_Out_0_Float, _FresnelEffect_c4b19c1720de4609a4209f8748eba013_Out_3_Float, _Smoothstep_e28c681423324464be1388d6097ec1b9_Out_3_Float);
														float _Multiply_ab98096a081142c5b1c533d7ffb47f2c_Out_2_Float;
														Unity_Multiply_float_float(_Smoothstep_e28c681423324464be1388d6097ec1b9_Out_3_Float, _Property_6502ab343a0d46ee8a8439f1ee1e79b8_Out_0_Float, _Multiply_ab98096a081142c5b1c533d7ffb47f2c_Out_2_Float);
														float _Add_0a4f84bff1034b539944421a0027ef76_Out_2_Float;
														Unity_Add_float(_Branch_33d7e3e7df5b4680aab81c644934bea7_Out_3_Float, _Multiply_ab98096a081142c5b1c533d7ffb47f2c_Out_2_Float, _Add_0a4f84bff1034b539944421a0027ef76_Out_2_Float);
														float _Multiply_ac915d0f52644d84a1d3c298034576fd_Out_2_Float;
														Unity_Multiply_float_float(_Smoothstep_9c4f5d53523943fdbdac30cc6167e869_Out_3_Float, _Add_0a4f84bff1034b539944421a0027ef76_Out_2_Float, _Multiply_ac915d0f52644d84a1d3c298034576fd_Out_2_Float);
														float _Split_ab64d63b462d45ff9ba8e21e2bfed801_R_1_Float = IN.WorldSpacePosition[0];
														float _Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float = IN.WorldSpacePosition[1];
														float _Split_ab64d63b462d45ff9ba8e21e2bfed801_B_3_Float = IN.WorldSpacePosition[2];
														float _Split_ab64d63b462d45ff9ba8e21e2bfed801_A_4_Float = 0;
														float _Property_4196d712f0d84401a2a222fbaf2816be_Out_0_Float = _Wobble_Scroll_Speed;
														float _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float;
														Unity_Multiply_float_float(_Property_4196d712f0d84401a2a222fbaf2816be_Out_0_Float, IN.TimeParameters.x, _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float);
														float2 _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2 = float2(0, _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float);
														float2 _TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2;
														Unity_TilingAndOffset_float((_Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float.xx), float2 (1, 1), _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2, _TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2);
														float _SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float;
														Unity_SimpleNoise_Deterministic_float(_TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2, 20.9, _SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float);
														float _Property_93609b34044b44a39a99f8ef79624113_Out_0_Float = _Wobble_Frequency;
														float _OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float;
														Unity_OneMinus_float(_Property_93609b34044b44a39a99f8ef79624113_Out_0_Float, _OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float);
														float _Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float;
														Unity_Multiply_float_float(IN.TimeParameters.x, 1, _Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float);
														float _Round_8fbf770481d44249b358d82b72722eea_Out_1_Float;
														Unity_Round_float(_Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float, _Round_8fbf770481d44249b358d82b72722eea_Out_1_Float);
														float _Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float;
														Unity_Add_float(_Round_8fbf770481d44249b358d82b72722eea_Out_1_Float, _Property_a92e3287f75149d38c13f1507fa9ff78_Out_0_Float, _Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float);
														float _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float;
														Unity_RandomRange_float((_Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float.xx), 0, 1, _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float);
														float _Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float;
														Unity_Step_float(_OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float, _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float, _Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float);
														float _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float;
														Unity_RandomRange_float((_Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float.xx), 1, 2, _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float);
														float _Property_7e300af1ea7e4f24893ad39051b75a7a_Out_0_Float = _Wobble_Band_Scale;
														float2 _Vector2_1d52929f671a482d92631710dd020ac4_Out_0_Vector2 = float2(0.01, _Property_7e300af1ea7e4f24893ad39051b75a7a_Out_0_Float);
														float2 _TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2;
														Unity_TilingAndOffset_float((_Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float.xx), _Vector2_1d52929f671a482d92631710dd020ac4_Out_0_Vector2, _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2, _TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2);
														float _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float;
														Unity_SimpleNoise_Deterministic_float(_TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2, 50, _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float);
														float _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float;
														Unity_Smoothstep_float(0.5, _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float, _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float, _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float);
														float _Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float;
														Unity_Multiply_float_float(_Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float, _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float, _Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float);
														float _Property_07b525a3b50c454e80e6b9e346b83007_Out_0_Float = _Wobble_Amplitude;
														float _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float;
														Unity_Multiply_float_float(_Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float, _Property_07b525a3b50c454e80e6b9e346b83007_Out_0_Float, _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float);
														float _Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float;
														Unity_Multiply_float_float(_SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float, _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float, _Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float);
														float _Subtract_99cec9cf5ed84ec993430a0f4c870c5d_Out_2_Float;
														Unity_Subtract_float(_Multiply_ac915d0f52644d84a1d3c298034576fd_Out_2_Float, _Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float, _Subtract_99cec9cf5ed84ec993430a0f4c870c5d_Out_2_Float);
														float _Multiply_d2171dc2e041426995affe91e4ed7cba_Out_2_Float;
														Unity_Multiply_float_float(_Smoothstep_9c4f5d53523943fdbdac30cc6167e869_Out_3_Float, _Subtract_99cec9cf5ed84ec993430a0f4c870c5d_Out_2_Float, _Multiply_d2171dc2e041426995affe91e4ed7cba_Out_2_Float);
														float _Split_5f0123f7df69460cbb4a691f2399f61d_R_1_Float = IN.ObjectSpacePosition[0];
														float _Split_5f0123f7df69460cbb4a691f2399f61d_G_2_Float = IN.ObjectSpacePosition[1];
														float _Split_5f0123f7df69460cbb4a691f2399f61d_B_3_Float = IN.ObjectSpacePosition[2];
														float _Split_5f0123f7df69460cbb4a691f2399f61d_A_4_Float = 0;
														float _Multiply_3d7fb7cc76f24307878dc56a128a9b3c_Out_2_Float;
														Unity_Multiply_float_float(_Split_5f0123f7df69460cbb4a691f2399f61d_G_2_Float, -1.68, _Multiply_3d7fb7cc76f24307878dc56a128a9b3c_Out_2_Float);
														float _Property_904048cbe9364c8c9cb4172db460411f_Out_0_Float = _Wipe_Dissolve;
														float _Add_4d3c22f05a6b496d9018982fd996b8b4_Out_2_Float;
														Unity_Add_float(_Multiply_3d7fb7cc76f24307878dc56a128a9b3c_Out_2_Float, _Property_904048cbe9364c8c9cb4172db460411f_Out_0_Float, _Add_4d3c22f05a6b496d9018982fd996b8b4_Out_2_Float);
														float _Split_68403094e5c949a8b4eca9b1d0b1adbc_R_1_Float = IN.ObjectSpacePosition[0];
														float _Split_68403094e5c949a8b4eca9b1d0b1adbc_G_2_Float = IN.ObjectSpacePosition[1];
														float _Split_68403094e5c949a8b4eca9b1d0b1adbc_B_3_Float = IN.ObjectSpacePosition[2];
														float _Split_68403094e5c949a8b4eca9b1d0b1adbc_A_4_Float = 0;
														float _Multiply_28e9cbb76cf14704bb473c4cdb599636_Out_2_Float;
														Unity_Multiply_float_float(-0.2, IN.TimeParameters.x, _Multiply_28e9cbb76cf14704bb473c4cdb599636_Out_2_Float);
														float2 _Vector2_8a57a32b27ef4c4e96eaa4bbbf313ab3_Out_0_Vector2 = float2(_Multiply_28e9cbb76cf14704bb473c4cdb599636_Out_2_Float, 1);
														float2 _TilingAndOffset_878eebad1f1b4cd6824ddcc4a95d5eb2_Out_3_Vector2;
														Unity_TilingAndOffset_float((_Split_68403094e5c949a8b4eca9b1d0b1adbc_G_2_Float.xx), float2 (1, 3.77), _Vector2_8a57a32b27ef4c4e96eaa4bbbf313ab3_Out_0_Vector2, _TilingAndOffset_878eebad1f1b4cd6824ddcc4a95d5eb2_Out_3_Vector2);
														float _GradientNoise_0a5102d2d563452aa3a035b66dbc6f33_Out_2_Float;
														Unity_GradientNoise_LegacyMod_float(_TilingAndOffset_878eebad1f1b4cd6824ddcc4a95d5eb2_Out_3_Vector2, 10, _GradientNoise_0a5102d2d563452aa3a035b66dbc6f33_Out_2_Float);
														float _Smoothstep_1431e78ded494596a99506c9da8a3ba6_Out_3_Float;
														Unity_Smoothstep_float(0.45, 1.98, _GradientNoise_0a5102d2d563452aa3a035b66dbc6f33_Out_2_Float, _Smoothstep_1431e78ded494596a99506c9da8a3ba6_Out_3_Float);
														float _Add_8e0e6a1fade64970ae7b6834e7eb811c_Out_2_Float;
														Unity_Add_float(_Add_4d3c22f05a6b496d9018982fd996b8b4_Out_2_Float, _Smoothstep_1431e78ded494596a99506c9da8a3ba6_Out_3_Float, _Add_8e0e6a1fade64970ae7b6834e7eb811c_Out_2_Float);
														float _Split_f24a375efe3c4e8fb63f7e4b9bd5a7a3_R_1_Float = IN.ObjectSpacePosition[0];
														float _Split_f24a375efe3c4e8fb63f7e4b9bd5a7a3_G_2_Float = IN.ObjectSpacePosition[1];
														float _Split_f24a375efe3c4e8fb63f7e4b9bd5a7a3_B_3_Float = IN.ObjectSpacePosition[2];
														float _Split_f24a375efe3c4e8fb63f7e4b9bd5a7a3_A_4_Float = 0;
														float2 _TilingAndOffset_a9253d5576d34f679e28049e332224c0_Out_3_Vector2;
														Unity_TilingAndOffset_float((_Split_f24a375efe3c4e8fb63f7e4b9bd5a7a3_G_2_Float.xx), float2 (1, 1), float2 (0, 0), _TilingAndOffset_a9253d5576d34f679e28049e332224c0_Out_3_Vector2);
														float _Voronoi_da891f6a290043468cd3031772496b84_Out_3_Float;
														float _Voronoi_da891f6a290043468cd3031772496b84_Cells_4_Float;
														Unity_Voronoi_LegacySine_float(_TilingAndOffset_a9253d5576d34f679e28049e332224c0_Out_3_Vector2, 0, 5.76, _Voronoi_da891f6a290043468cd3031772496b84_Out_3_Float, _Voronoi_da891f6a290043468cd3031772496b84_Cells_4_Float);
														float _Smoothstep_fb58a928e4104f0ea19400d22b4f3a08_Out_3_Float;
														Unity_Smoothstep_float(0.52, 0.36, _Voronoi_da891f6a290043468cd3031772496b84_Out_3_Float, _Smoothstep_fb58a928e4104f0ea19400d22b4f3a08_Out_3_Float);
														float _OneMinus_ccb8dc10171b4ac6a5e4cbdc06c7b517_Out_1_Float;
														Unity_OneMinus_float(_Smoothstep_fb58a928e4104f0ea19400d22b4f3a08_Out_3_Float, _OneMinus_ccb8dc10171b4ac6a5e4cbdc06c7b517_Out_1_Float);
														float _Add_d8f4bb42acf04ae68066deb8c9db36ec_Out_2_Float;
														Unity_Add_float(1, _Add_4d3c22f05a6b496d9018982fd996b8b4_Out_2_Float, _Add_d8f4bb42acf04ae68066deb8c9db36ec_Out_2_Float);
														float _Lerp_a5193f77eb664676bd232a1d9b9f6fe9_Out_3_Float;
														Unity_Lerp_float(0, _OneMinus_ccb8dc10171b4ac6a5e4cbdc06c7b517_Out_1_Float, _Add_d8f4bb42acf04ae68066deb8c9db36ec_Out_2_Float, _Lerp_a5193f77eb664676bd232a1d9b9f6fe9_Out_3_Float);
														float _Add_f940bd52cebd456899eef75da13a89e3_Out_2_Float;
														Unity_Add_float(_Add_8e0e6a1fade64970ae7b6834e7eb811c_Out_2_Float, _Lerp_a5193f77eb664676bd232a1d9b9f6fe9_Out_3_Float, _Add_f940bd52cebd456899eef75da13a89e3_Out_2_Float);
														float _Multiply_3fe1333e2a70422a8304793e40917a27_Out_2_Float;
														Unity_Multiply_float_float(_Multiply_d2171dc2e041426995affe91e4ed7cba_Out_2_Float, _Add_f940bd52cebd456899eef75da13a89e3_Out_2_Float, _Multiply_3fe1333e2a70422a8304793e40917a27_Out_2_Float);
														float _OneMinus_866ca5b74db04b618ba1c46121485e21_Out_1_Float;
														Unity_OneMinus_float(_Multiply_3fe1333e2a70422a8304793e40917a27_Out_2_Float, _OneMinus_866ca5b74db04b618ba1c46121485e21_Out_1_Float);
														surface.Alpha = _Multiply_d2171dc2e041426995affe91e4ed7cba_Out_2_Float;
														surface.AlphaClipThreshold = _OneMinus_866ca5b74db04b618ba1c46121485e21_Out_1_Float;
														return surface;
													}

													// --------------------------------------------------
													// Build Graph Inputs
													#ifdef HAVE_VFX_MODIFICATION
													#define VFX_SRP_ATTRIBUTES Attributes
													#define VFX_SRP_VARYINGS Varyings
													#define VFX_SRP_SURFACE_INPUTS SurfaceDescriptionInputs
													#endif
													VertexDescriptionInputs BuildVertexDescriptionInputs(Attributes input)
													{
														VertexDescriptionInputs output;
														ZERO_INITIALIZE(VertexDescriptionInputs, output);

														output.ObjectSpaceNormal = input.normalOS;
														output.ObjectSpaceTangent = input.tangentOS.xyz;
														output.ObjectSpacePosition = input.positionOS;
														output.WorldSpacePosition = TransformObjectToWorld(input.positionOS);
														output.TimeParameters = _TimeParameters.xyz;

														return output;
													}
													SurfaceDescriptionInputs BuildSurfaceDescriptionInputs(Varyings input)
													{
														SurfaceDescriptionInputs output;
														ZERO_INITIALIZE(SurfaceDescriptionInputs, output);

													#ifdef HAVE_VFX_MODIFICATION
													#if VFX_USE_GRAPH_VALUES
														uint instanceActiveIndex = asuint(UNITY_ACCESS_INSTANCED_PROP(PerInstance, _InstanceActiveIndex));
														/* WARNING: $splice Could not find named fragment 'VFXLoadGraphValues' */
													#endif
														/* WARNING: $splice Could not find named fragment 'VFXSetFragInputs' */

													#endif



														// must use interpolated tangent, bitangent and normal before they are normalized in the pixel shader.
														float3 unnormalizedNormalWS = input.normalWS;
														const float renormFactor = 1.0 / length(unnormalizedNormalWS);


														output.WorldSpaceNormal = renormFactor * input.normalWS.xyz;      // we want a unit length Normal Vector node in shader graph


														output.WorldSpaceViewDirection = GetWorldSpaceNormalizeViewDir(input.positionWS);
														output.WorldSpacePosition = input.positionWS;
														output.ObjectSpacePosition = TransformWorldToObject(input.positionWS);

														#if UNITY_UV_STARTS_AT_TOP
														#else
														#endif


														output.TimeParameters = _TimeParameters.xyz; // This is mainly for LW as HD overwrite this value
													#if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
													#define BUILD_SURFACE_DESCRIPTION_INPUTS_OUTPUT_FACESIGN output.FaceSign =                    IS_FRONT_VFACE(input.cullFace, true, false);
													#else
													#define BUILD_SURFACE_DESCRIPTION_INPUTS_OUTPUT_FACESIGN
													#endif
													#undef BUILD_SURFACE_DESCRIPTION_INPUTS_OUTPUT_FACESIGN

															return output;
													}

													// --------------------------------------------------
													// Main

													#include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/Varyings.hlsl"
													#include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/SelectionPickingPass.hlsl"

													// --------------------------------------------------
													// Visual Effect Vertex Invocations
													#ifdef HAVE_VFX_MODIFICATION
													#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/VisualEffectVertex.hlsl"
													#endif

													ENDHLSL
													}
													Pass
													{
														// Name: <None>
														Tags
														{
															"LightMode" = "Universal2D"
														}

														// Render State
														Cull Back
														Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
														ZTest LEqual
														ZWrite Off

														// Debug
														// <None>

														// --------------------------------------------------
														// Pass

														HLSLPROGRAM

														// Pragmas
														#pragma target 2.0
														#pragma vertex vert
														#pragma fragment frag

														// Keywords
														// PassKeywords: <None>
														// GraphKeywords: <None>

														// Defines

														#define _NORMALMAP 1
														#define _NORMAL_DROPOFF_TS 1
														#define ATTRIBUTES_NEED_NORMAL
														#define ATTRIBUTES_NEED_TANGENT
														#define ATTRIBUTES_NEED_TEXCOORD0
														#define VARYINGS_NEED_POSITION_WS
														#define VARYINGS_NEED_NORMAL_WS
														#define VARYINGS_NEED_TEXCOORD0
														#define FEATURES_GRAPH_VERTEX
														/* WARNING: $splice Could not find named fragment 'PassInstancing' */
														#define SHADERPASS SHADERPASS_2D
														#define _ALPHATEST_ON 1


														// custom interpolator pre-include
														/* WARNING: $splice Could not find named fragment 'sgci_CustomInterpolatorPreInclude' */

														// Includes
														#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
														#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Texture.hlsl"
														#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
														#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
														#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Input.hlsl"
														#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/TextureStack.hlsl"
														#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ShaderGraphFunctions.hlsl"
														#include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/ShaderPass.hlsl"

														// --------------------------------------------------
														// Structs and Packing

														// custom interpolators pre packing
														/* WARNING: $splice Could not find named fragment 'CustomInterpolatorPrePacking' */

														struct Attributes
														{
															 float3 positionOS : POSITION;
															 float3 normalOS : NORMAL;
															 float4 tangentOS : TANGENT;
															 float4 uv0 : TEXCOORD0;
															#if UNITY_ANY_INSTANCING_ENABLED
															 uint instanceID : INSTANCEID_SEMANTIC;
															#endif
														};
														struct Varyings
														{
															 float4 positionCS : SV_POSITION;
															 float3 positionWS;
															 float3 normalWS;
															 float4 texCoord0;
															#if UNITY_ANY_INSTANCING_ENABLED
															 uint instanceID : CUSTOM_INSTANCE_ID;
															#endif
															#if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
															 uint stereoTargetEyeIndexAsBlendIdx0 : BLENDINDICES0;
															#endif
															#if (defined(UNITY_STEREO_INSTANCING_ENABLED))
															 uint stereoTargetEyeIndexAsRTArrayIdx : SV_RenderTargetArrayIndex;
															#endif
															#if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
															 FRONT_FACE_TYPE cullFace : FRONT_FACE_SEMANTIC;
															#endif
														};
														struct SurfaceDescriptionInputs
														{
															 float3 WorldSpaceNormal;
															 float3 WorldSpaceViewDirection;
															 float3 ObjectSpacePosition;
															 float3 WorldSpacePosition;
															 float4 uv0;
															 float3 TimeParameters;
														};
														struct VertexDescriptionInputs
														{
															 float3 ObjectSpaceNormal;
															 float3 ObjectSpaceTangent;
															 float3 ObjectSpacePosition;
															 float3 WorldSpacePosition;
															 float3 TimeParameters;
														};
														struct PackedVaryings
														{
															 float4 positionCS : SV_POSITION;
															 float4 texCoord0 : INTERP0;
															 float3 positionWS : INTERP1;
															 float3 normalWS : INTERP2;
															#if UNITY_ANY_INSTANCING_ENABLED
															 uint instanceID : CUSTOM_INSTANCE_ID;
															#endif
															#if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
															 uint stereoTargetEyeIndexAsBlendIdx0 : BLENDINDICES0;
															#endif
															#if (defined(UNITY_STEREO_INSTANCING_ENABLED))
															 uint stereoTargetEyeIndexAsRTArrayIdx : SV_RenderTargetArrayIndex;
															#endif
															#if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
															 FRONT_FACE_TYPE cullFace : FRONT_FACE_SEMANTIC;
															#endif
														};

														PackedVaryings PackVaryings(Varyings input)
														{
															PackedVaryings output;
															ZERO_INITIALIZE(PackedVaryings, output);
															output.positionCS = input.positionCS;
															output.texCoord0.xyzw = input.texCoord0;
															output.positionWS.xyz = input.positionWS;
															output.normalWS.xyz = input.normalWS;
															#if UNITY_ANY_INSTANCING_ENABLED
															output.instanceID = input.instanceID;
															#endif
															#if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
															output.stereoTargetEyeIndexAsBlendIdx0 = input.stereoTargetEyeIndexAsBlendIdx0;
															#endif
															#if (defined(UNITY_STEREO_INSTANCING_ENABLED))
															output.stereoTargetEyeIndexAsRTArrayIdx = input.stereoTargetEyeIndexAsRTArrayIdx;
															#endif
															#if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
															output.cullFace = input.cullFace;
															#endif
															return output;
														}

														Varyings UnpackVaryings(PackedVaryings input)
														{
															Varyings output;
															output.positionCS = input.positionCS;
															output.texCoord0 = input.texCoord0.xyzw;
															output.positionWS = input.positionWS.xyz;
															output.normalWS = input.normalWS.xyz;
															#if UNITY_ANY_INSTANCING_ENABLED
															output.instanceID = input.instanceID;
															#endif
															#if (defined(UNITY_STEREO_MULTIVIEW_ENABLED)) || (defined(UNITY_STEREO_INSTANCING_ENABLED) && (defined(SHADER_API_GLES3) || defined(SHADER_API_GLCORE)))
															output.stereoTargetEyeIndexAsBlendIdx0 = input.stereoTargetEyeIndexAsBlendIdx0;
															#endif
															#if (defined(UNITY_STEREO_INSTANCING_ENABLED))
															output.stereoTargetEyeIndexAsRTArrayIdx = input.stereoTargetEyeIndexAsRTArrayIdx;
															#endif
															#if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
															output.cullFace = input.cullFace;
															#endif
															return output;
														}


														// --------------------------------------------------
														// Graph

														// Graph Properties
														CBUFFER_START(UnityPerMaterial)
														float4 _Texture_Map_Color_1;
														float _Fresnel_Power;
														float _Fresnel_Edge_2;
														float _Fresnel_Edge_1;
														float2 _Texture_Map_1_Tiling;
														float _Transparency;
														float _N_Map_2_Scroll_Speed;
														float _N_Map_1_Scroll_Speed;
														float _N_Map_2_Tiling;
														float _N_Map_1_Tiling;
														float _Noise_Maps_Brightness;
														float _Seed;
														float4 _Noise_Map_1_TexelSize;
														float4 _Noise_Map_2_TexelSize;
														float4 _Texture_Map_1_TexelSize;
														float _Grain_Amount;
														float _Grain_On_Off;
														float _Wobble_Amplitude;
														float _Wobble_Frequency;
														float _Wobble_Band_Scale;
														float _Wobble_Scroll_Speed;
														float _Flicker_Amount;
														float _Wobble_Visualize_On_Off;
														float _Wipe_Dissolve;
														float4 _Texture_Map_2_TexelSize;
														float4 _Texture_Map_2_Color;
														float2 _Texture_Map_2_Tiling;
														CBUFFER_END


															// Object and Global properties
															SAMPLER(SamplerState_Linear_Repeat);
															TEXTURE2D(_Noise_Map_1);
															SAMPLER(sampler_Noise_Map_1);
															TEXTURE2D(_Noise_Map_2);
															SAMPLER(sampler_Noise_Map_2);
															TEXTURE2D(_Texture_Map_1);
															SAMPLER(sampler_Texture_Map_1);
															TEXTURE2D(_Texture_Map_2);
															SAMPLER(sampler_Texture_Map_2);

															// Graph Includes
															#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Hashes.hlsl"

															// -- Property used by ScenePickingPass
															#ifdef SCENEPICKINGPASS
															float4 _SelectionID;
															#endif

															// -- Properties used by SceneSelectionPass
															#ifdef SCENESELECTIONPASS
															int _ObjectId;
															int _PassValue;
															#endif

															// Graph Functions

															void Unity_Multiply_float_float(float A, float B, out float Out)
															{
																Out = A * B;
															}

															void Unity_TilingAndOffset_float(float2 UV, float2 Tiling, float2 Offset, out float2 Out)
															{
																Out = UV * Tiling + Offset;
															}

															float Unity_SimpleNoise_ValueNoise_Deterministic_float(float2 uv)
															{
																float2 i = floor(uv);
																float2 f = frac(uv);
																f = f * f * (3.0 - 2.0 * f);
																uv = abs(frac(uv) - 0.5);
																float2 c0 = i + float2(0.0, 0.0);
																float2 c1 = i + float2(1.0, 0.0);
																float2 c2 = i + float2(0.0, 1.0);
																float2 c3 = i + float2(1.0, 1.0);
																float r0; Hash_Tchou_2_1_float(c0, r0);
																float r1; Hash_Tchou_2_1_float(c1, r1);
																float r2; Hash_Tchou_2_1_float(c2, r2);
																float r3; Hash_Tchou_2_1_float(c3, r3);
																float bottomOfGrid = lerp(r0, r1, f.x);
																float topOfGrid = lerp(r2, r3, f.x);
																float t = lerp(bottomOfGrid, topOfGrid, f.y);
																return t;
															}

															void Unity_SimpleNoise_Deterministic_float(float2 UV, float Scale, out float Out)
															{
																float freq, amp;
																Out = 0.0f;
																freq = pow(2.0, float(0));
																amp = pow(0.5, float(3 - 0));
																Out += Unity_SimpleNoise_ValueNoise_Deterministic_float(float2(UV.xy*(Scale / freq)))*amp;
																freq = pow(2.0, float(1));
																amp = pow(0.5, float(3 - 1));
																Out += Unity_SimpleNoise_ValueNoise_Deterministic_float(float2(UV.xy*(Scale / freq)))*amp;
																freq = pow(2.0, float(2));
																amp = pow(0.5, float(3 - 2));
																Out += Unity_SimpleNoise_ValueNoise_Deterministic_float(float2(UV.xy*(Scale / freq)))*amp;
															}

															void Unity_OneMinus_float(float In, out float Out)
															{
																Out = 1 - In;
															}

															void Unity_Round_float(float In, out float Out)
															{
																Out = round(In);
															}

															void Unity_Add_float(float A, float B, out float Out)
															{
																Out = A + B;
															}

															void Unity_RandomRange_float(float2 Seed, float Min, float Max, out float Out)
															{
																 float randomno = frac(sin(dot(Seed, float2(12.9898, 78.233)))*43758.5453);
																 Out = lerp(Min, Max, randomno);
															}

															void Unity_Step_float(float Edge, float In, out float Out)
															{
																Out = step(Edge, In);
															}

															void Unity_Smoothstep_float(float Edge1, float Edge2, float In, out float Out)
															{
																Out = smoothstep(Edge1, Edge2, In);
															}

															void Unity_Add_float3(float3 A, float3 B, out float3 Out)
															{
																Out = A + B;
															}

															void Unity_Divide_float(float A, float B, out float Out)
															{
																Out = A / B;
															}

															float2 Unity_GradientNoise_Deterministic_Dir_float(float2 p)
															{
																float x; Hash_Tchou_2_1_float(p, x);
																return normalize(float2(x - floor(x + 0.5), abs(x) - 0.5));
															}

															void Unity_GradientNoise_Deterministic_float(float2 UV, float3 Scale, out float Out)
															{
																float2 p = UV * Scale.xy;
																float2 ip = floor(p);
																float2 fp = frac(p);
																float d00 = dot(Unity_GradientNoise_Deterministic_Dir_float(ip), fp);
																float d01 = dot(Unity_GradientNoise_Deterministic_Dir_float(ip + float2(0, 1)), fp - float2(0, 1));
																float d10 = dot(Unity_GradientNoise_Deterministic_Dir_float(ip + float2(1, 0)), fp - float2(1, 0));
																float d11 = dot(Unity_GradientNoise_Deterministic_Dir_float(ip + float2(1, 1)), fp - float2(1, 1));
																fp = fp * fp * fp * (fp * (fp * 6 - 15) + 10);
																Out = lerp(lerp(d00, d01, fp.y), lerp(d10, d11, fp.y), fp.x) + 0.5;
															}

															void Unity_Lerp_float(float A, float B, float T, out float Out)
															{
																Out = lerp(A, B, T);
															}

															void Unity_FresnelEffect_float(float3 Normal, float3 ViewDir, float Power, out float Out)
															{
																Out = pow((1.0 - saturate(dot(normalize(Normal), normalize(ViewDir)))), Power);
															}

															void Unity_Multiply_float4_float4(float4 A, float4 B, out float4 Out)
															{
																Out = A * B;
															}

															void Unity_Add_float4(float4 A, float4 B, out float4 Out)
															{
																Out = A + B;
															}

															void Unity_Branch_float4(float Predicate, float4 True, float4 False, out float4 Out)
															{
																Out = Predicate ? True : False;
															}

															void Unity_Branch_float(float Predicate, float True, float False, out float Out)
															{
																Out = Predicate ? True : False;
															}

															void Unity_Subtract_float(float A, float B, out float Out)
															{
																Out = A - B;
															}

															float2 Unity_GradientNoise_LegacyMod_Dir_float(float2 p)
															{
																float x; Hash_LegacyMod_2_1_float(p, x);
																return normalize(float2(x - floor(x + 0.5), abs(x) - 0.5));
															}

															void Unity_GradientNoise_LegacyMod_float(float2 UV, float3 Scale, out float Out)
															{
																float2 p = UV * Scale.xy;
																float2 ip = floor(p);
																float2 fp = frac(p);
																float d00 = dot(Unity_GradientNoise_LegacyMod_Dir_float(ip), fp);
																float d01 = dot(Unity_GradientNoise_LegacyMod_Dir_float(ip + float2(0, 1)), fp - float2(0, 1));
																float d10 = dot(Unity_GradientNoise_LegacyMod_Dir_float(ip + float2(1, 0)), fp - float2(1, 0));
																float d11 = dot(Unity_GradientNoise_LegacyMod_Dir_float(ip + float2(1, 1)), fp - float2(1, 1));
																fp = fp * fp * fp * (fp * (fp * 6 - 15) + 10);
																Out = lerp(lerp(d00, d01, fp.y), lerp(d10, d11, fp.y), fp.x) + 0.5;
															}

															float2 Unity_Voronoi_RandomVector_LegacySine_float(float2 UV, float offset)
															{
																Hash_LegacySine_2_2_float(UV, UV);
																return float2(sin(UV.y * offset), cos(UV.x * offset)) * 0.5 + 0.5;
															}

															void Unity_Voronoi_LegacySine_float(float2 UV, float AngleOffset, float CellDensity, out float Out, out float Cells)
															{
																float2 g = floor(UV * CellDensity);
																float2 f = frac(UV * CellDensity);
																float t = 8.0;
																float3 res = float3(8.0, 0.0, 0.0);
																for (int y = -1; y <= 1; y++)
																{
																	for (int x = -1; x <= 1; x++)
																	{
																		float2 lattice = float2(x, y);
																		float2 offset = Unity_Voronoi_RandomVector_LegacySine_float(lattice + g, AngleOffset);
																		float d = distance(lattice + offset, f);
																		if (d < res.x)
																		{
																			res = float3(d, offset.x, offset.y);
																			Out = res.x;
																			Cells = res.y;
																		}
																	}
																}
															}

															// Custom interpolators pre vertex
															/* WARNING: $splice Could not find named fragment 'CustomInterpolatorPreVertex' */

															// Graph Vertex
															struct VertexDescription
															{
																float3 Position;
																float3 Normal;
																float3 Tangent;
															};

															VertexDescription VertexDescriptionFunction(VertexDescriptionInputs IN)
															{
																VertexDescription description = (VertexDescription)0;
																float3 _Transform_97a7a47d62834f51bce7bb57e4568bcd_Out_1_Vector3;
																_Transform_97a7a47d62834f51bce7bb57e4568bcd_Out_1_Vector3 = TransformObjectToWorld(IN.ObjectSpacePosition.xyz);
																float _Split_ab64d63b462d45ff9ba8e21e2bfed801_R_1_Float = IN.WorldSpacePosition[0];
																float _Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float = IN.WorldSpacePosition[1];
																float _Split_ab64d63b462d45ff9ba8e21e2bfed801_B_3_Float = IN.WorldSpacePosition[2];
																float _Split_ab64d63b462d45ff9ba8e21e2bfed801_A_4_Float = 0;
																float _Property_4196d712f0d84401a2a222fbaf2816be_Out_0_Float = _Wobble_Scroll_Speed;
																float _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float;
																Unity_Multiply_float_float(_Property_4196d712f0d84401a2a222fbaf2816be_Out_0_Float, IN.TimeParameters.x, _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float);
																float2 _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2 = float2(0, _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float);
																float2 _TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2;
																Unity_TilingAndOffset_float((_Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float.xx), float2 (1, 1), _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2, _TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2);
																float _SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float;
																Unity_SimpleNoise_Deterministic_float(_TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2, 20.9, _SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float);
																float _Property_93609b34044b44a39a99f8ef79624113_Out_0_Float = _Wobble_Frequency;
																float _OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float;
																Unity_OneMinus_float(_Property_93609b34044b44a39a99f8ef79624113_Out_0_Float, _OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float);
																float _Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float;
																Unity_Multiply_float_float(IN.TimeParameters.x, 1, _Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float);
																float _Round_8fbf770481d44249b358d82b72722eea_Out_1_Float;
																Unity_Round_float(_Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float, _Round_8fbf770481d44249b358d82b72722eea_Out_1_Float);
																float _Property_a92e3287f75149d38c13f1507fa9ff78_Out_0_Float = _Seed;
																float _Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float;
																Unity_Add_float(_Round_8fbf770481d44249b358d82b72722eea_Out_1_Float, _Property_a92e3287f75149d38c13f1507fa9ff78_Out_0_Float, _Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float);
																float _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float;
																Unity_RandomRange_float((_Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float.xx), 0, 1, _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float);
																float _Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float;
																Unity_Step_float(_OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float, _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float, _Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float);
																float _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float;
																Unity_RandomRange_float((_Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float.xx), 1, 2, _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float);
																float _Property_7e300af1ea7e4f24893ad39051b75a7a_Out_0_Float = _Wobble_Band_Scale;
																float2 _Vector2_1d52929f671a482d92631710dd020ac4_Out_0_Vector2 = float2(0.01, _Property_7e300af1ea7e4f24893ad39051b75a7a_Out_0_Float);
																float2 _TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2;
																Unity_TilingAndOffset_float((_Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float.xx), _Vector2_1d52929f671a482d92631710dd020ac4_Out_0_Vector2, _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2, _TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2);
																float _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float;
																Unity_SimpleNoise_Deterministic_float(_TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2, 50, _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float);
																float _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float;
																Unity_Smoothstep_float(0.5, _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float, _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float, _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float);
																float _Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float;
																Unity_Multiply_float_float(_Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float, _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float, _Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float);
																float _Property_07b525a3b50c454e80e6b9e346b83007_Out_0_Float = _Wobble_Amplitude;
																float _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float;
																Unity_Multiply_float_float(_Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float, _Property_07b525a3b50c454e80e6b9e346b83007_Out_0_Float, _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float);
																float _Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float;
																Unity_Multiply_float_float(_SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float, _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float, _Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float);
																float3 _Vector3_62608343b31842c7a84766a9cd193ee4_Out_0_Vector3 = float3(_Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float, 0, 0);
																float3 _Add_c05962f78b564cbc92db709209da5698_Out_2_Vector3;
																Unity_Add_float3(_Transform_97a7a47d62834f51bce7bb57e4568bcd_Out_1_Vector3, _Vector3_62608343b31842c7a84766a9cd193ee4_Out_0_Vector3, _Add_c05962f78b564cbc92db709209da5698_Out_2_Vector3);
																float3 _Transform_2c4386bf724944b4a6e78d142f57478d_Out_1_Vector3;
																_Transform_2c4386bf724944b4a6e78d142f57478d_Out_1_Vector3 = TransformWorldToObject(_Add_c05962f78b564cbc92db709209da5698_Out_2_Vector3.xyz);
																description.Position = _Transform_2c4386bf724944b4a6e78d142f57478d_Out_1_Vector3;
																description.Normal = IN.ObjectSpaceNormal;
																description.Tangent = IN.ObjectSpaceTangent;
																return description;
															}

															// Custom interpolators, pre surface
															#ifdef FEATURES_GRAPH_VERTEX
															Varyings CustomInterpolatorPassThroughFunc(inout Varyings output, VertexDescription input)
															{
															return output;
															}
															#define CUSTOMINTERPOLATOR_VARYPASSTHROUGH_FUNC
															#endif

															// Graph Pixel
															struct SurfaceDescription
															{
																float3 BaseColor;
																float Alpha;
																float AlphaClipThreshold;
															};

															SurfaceDescription SurfaceDescriptionFunction(SurfaceDescriptionInputs IN)
															{
																SurfaceDescription surface = (SurfaceDescription)0;
																float _Property_1fba972cb5a841a0a2d65ae292208962_Out_0_Boolean = _Wobble_Visualize_On_Off;
																float _Split_ab64d63b462d45ff9ba8e21e2bfed801_R_1_Float = IN.WorldSpacePosition[0];
																float _Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float = IN.WorldSpacePosition[1];
																float _Split_ab64d63b462d45ff9ba8e21e2bfed801_B_3_Float = IN.WorldSpacePosition[2];
																float _Split_ab64d63b462d45ff9ba8e21e2bfed801_A_4_Float = 0;
																float _Property_4196d712f0d84401a2a222fbaf2816be_Out_0_Float = _Wobble_Scroll_Speed;
																float _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float;
																Unity_Multiply_float_float(_Property_4196d712f0d84401a2a222fbaf2816be_Out_0_Float, IN.TimeParameters.x, _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float);
																float2 _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2 = float2(0, _Multiply_4586244c2b98438f86954c0955583bdf_Out_2_Float);
																float2 _TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2;
																Unity_TilingAndOffset_float((_Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float.xx), float2 (1, 1), _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2, _TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2);
																float _SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float;
																Unity_SimpleNoise_Deterministic_float(_TilingAndOffset_6da922b7d25c44f5b650bb5b6836756b_Out_3_Vector2, 20.9, _SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float);
																float _Property_93609b34044b44a39a99f8ef79624113_Out_0_Float = _Wobble_Frequency;
																float _OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float;
																Unity_OneMinus_float(_Property_93609b34044b44a39a99f8ef79624113_Out_0_Float, _OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float);
																float _Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float;
																Unity_Multiply_float_float(IN.TimeParameters.x, 1, _Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float);
																float _Round_8fbf770481d44249b358d82b72722eea_Out_1_Float;
																Unity_Round_float(_Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float, _Round_8fbf770481d44249b358d82b72722eea_Out_1_Float);
																float _Property_a92e3287f75149d38c13f1507fa9ff78_Out_0_Float = _Seed;
																float _Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float;
																Unity_Add_float(_Round_8fbf770481d44249b358d82b72722eea_Out_1_Float, _Property_a92e3287f75149d38c13f1507fa9ff78_Out_0_Float, _Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float);
																float _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float;
																Unity_RandomRange_float((_Add_866cb1844b524f42969a267d3b2703f6_Out_2_Float.xx), 0, 1, _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float);
																float _Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float;
																Unity_Step_float(_OneMinus_03e4972e36574c5095d0bec29640c9cc_Out_1_Float, _RandomRange_3d79adc94cd5490798bd92fa02c8d3b0_Out_3_Float, _Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float);
																float _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float;
																Unity_RandomRange_float((_Multiply_f75d5ad5d56341d6b75901e692cb8d3c_Out_2_Float.xx), 1, 2, _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float);
																float _Property_7e300af1ea7e4f24893ad39051b75a7a_Out_0_Float = _Wobble_Band_Scale;
																float2 _Vector2_1d52929f671a482d92631710dd020ac4_Out_0_Vector2 = float2(0.01, _Property_7e300af1ea7e4f24893ad39051b75a7a_Out_0_Float);
																float2 _TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2;
																Unity_TilingAndOffset_float((_Split_ab64d63b462d45ff9ba8e21e2bfed801_G_2_Float.xx), _Vector2_1d52929f671a482d92631710dd020ac4_Out_0_Vector2, _Vector2_cfb65b6dc64547729d5e9c7c508d1a2e_Out_0_Vector2, _TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2);
																float _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float;
																Unity_SimpleNoise_Deterministic_float(_TilingAndOffset_b70ac3a68bac4112aec901ab12b864e7_Out_3_Vector2, 50, _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float);
																float _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float;
																Unity_Smoothstep_float(0.5, _RandomRange_503568e198374b9d9591fb242c6466f3_Out_3_Float, _SimpleNoise_0a702c23c47f4ca384f27b5f5d262f69_Out_2_Float, _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float);
																float _Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float;
																Unity_Multiply_float_float(_Step_48c673ba0058445895c17f0457c0c1f8_Out_2_Float, _Smoothstep_b7c243042c104e55a9567a0db6e1bacf_Out_3_Float, _Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float);
																float _Property_07b525a3b50c454e80e6b9e346b83007_Out_0_Float = _Wobble_Amplitude;
																float _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float;
																Unity_Multiply_float_float(_Multiply_1654019d836e4152ad91952e088b730e_Out_2_Float, _Property_07b525a3b50c454e80e6b9e346b83007_Out_0_Float, _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float);
																float _Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float;
																Unity_Multiply_float_float(_SimpleNoise_fe28ad4e94074a98b41b6d74815a79a2_Out_2_Float, _Multiply_d25ddb4fc74944588d6bdf707341467a_Out_2_Float, _Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float);
																float _Divide_46754b0f158442d69da1f787c87766eb_Out_2_Float;
																Unity_Divide_float(IN.TimeParameters.x, 20, _Divide_46754b0f158442d69da1f787c87766eb_Out_2_Float);
																float _RandomRange_edc3d7d9b1fc49ea9d96a076eab5db9f_Out_3_Float;
																Unity_RandomRange_float((_Divide_46754b0f158442d69da1f787c87766eb_Out_2_Float.xx), 0, 1, _RandomRange_edc3d7d9b1fc49ea9d96a076eab5db9f_Out_3_Float);
																float2 _TilingAndOffset_995637a3263f49a6af6e8b43c6716e6e_Out_3_Vector2;
																Unity_TilingAndOffset_float(IN.uv0.xy, float2 (1, 1), (_RandomRange_edc3d7d9b1fc49ea9d96a076eab5db9f_Out_3_Float.xx), _TilingAndOffset_995637a3263f49a6af6e8b43c6716e6e_Out_3_Vector2);
																float _Property_bebc2a69cafa4823bfe9d7d64d865043_Out_0_Float = _Grain_Amount;
																float _GradientNoise_84b66d9cb0524d6dae64fb4725dd60a6_Out_2_Float;
																Unity_GradientNoise_Deterministic_float(_TilingAndOffset_995637a3263f49a6af6e8b43c6716e6e_Out_3_Vector2, _Property_bebc2a69cafa4823bfe9d7d64d865043_Out_0_Float, _GradientNoise_84b66d9cb0524d6dae64fb4725dd60a6_Out_2_Float);
																float _Property_c8ad99d0e9874cd69bc8c4f5cab278b7_Out_0_Float = _Grain_On_Off;
																float _Lerp_32d644816434427c93e41fef31af4756_Out_3_Float;
																Unity_Lerp_float(_GradientNoise_84b66d9cb0524d6dae64fb4725dd60a6_Out_2_Float, 1, _Property_c8ad99d0e9874cd69bc8c4f5cab278b7_Out_0_Float, _Lerp_32d644816434427c93e41fef31af4756_Out_3_Float);
																float _FresnelEffect_805b79e06dfc4eb496916ac312fc2981_Out_3_Float;
																Unity_FresnelEffect_float(IN.WorldSpaceNormal, IN.WorldSpaceViewDirection, 0.64, _FresnelEffect_805b79e06dfc4eb496916ac312fc2981_Out_3_Float);
																float _Lerp_7f46c6288e1b4440a81a62cbefb195df_Out_3_Float;
																Unity_Lerp_float(0, _Lerp_32d644816434427c93e41fef31af4756_Out_3_Float, _FresnelEffect_805b79e06dfc4eb496916ac312fc2981_Out_3_Float, _Lerp_7f46c6288e1b4440a81a62cbefb195df_Out_3_Float);
																UnityTexture2D _Property_ba2b111da71a464196ee946fc1f1369a_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_Noise_Map_2);
																float _Split_9b2738c5021240b1bc4939d3a1c41ad6_R_1_Float = IN.WorldSpacePosition[0];
																float _Split_9b2738c5021240b1bc4939d3a1c41ad6_G_2_Float = IN.WorldSpacePosition[1];
																float _Split_9b2738c5021240b1bc4939d3a1c41ad6_B_3_Float = IN.WorldSpacePosition[2];
																float _Split_9b2738c5021240b1bc4939d3a1c41ad6_A_4_Float = 0;
																float _Property_fa403a3b9b764e7aa67cf52873e23808_Out_0_Float = _N_Map_2_Tiling;
																float2 _Vector2_e9b74cc150794387ab839f69a68e955d_Out_0_Vector2 = float2(0, _Property_fa403a3b9b764e7aa67cf52873e23808_Out_0_Float);
																float _Property_27f86a2cfec14c77814eb86a30b18968_Out_0_Float = _N_Map_2_Scroll_Speed;
																float _Multiply_59c5cf5a56584ebe86dc6e7fd88772ea_Out_2_Float;
																Unity_Multiply_float_float(_Property_27f86a2cfec14c77814eb86a30b18968_Out_0_Float, IN.TimeParameters.x, _Multiply_59c5cf5a56584ebe86dc6e7fd88772ea_Out_2_Float);
																float2 _Vector2_7b881a01793f4787a6a3e78254857d4a_Out_0_Vector2 = float2(0, _Multiply_59c5cf5a56584ebe86dc6e7fd88772ea_Out_2_Float);
																float2 _TilingAndOffset_5296f7f66b7e45aeaeaf32fa98788c95_Out_3_Vector2;
																Unity_TilingAndOffset_float((_Split_9b2738c5021240b1bc4939d3a1c41ad6_G_2_Float.xx), _Vector2_e9b74cc150794387ab839f69a68e955d_Out_0_Vector2, _Vector2_7b881a01793f4787a6a3e78254857d4a_Out_0_Vector2, _TilingAndOffset_5296f7f66b7e45aeaeaf32fa98788c95_Out_3_Vector2);
																float4 _SampleTexture2D_3652bcb92343445e9adcecc8465cc5f6_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_ba2b111da71a464196ee946fc1f1369a_Out_0_Texture2D.tex, _Property_ba2b111da71a464196ee946fc1f1369a_Out_0_Texture2D.samplerstate, _Property_ba2b111da71a464196ee946fc1f1369a_Out_0_Texture2D.GetTransformedUV(_TilingAndOffset_5296f7f66b7e45aeaeaf32fa98788c95_Out_3_Vector2));
																float _SampleTexture2D_3652bcb92343445e9adcecc8465cc5f6_R_4_Float = _SampleTexture2D_3652bcb92343445e9adcecc8465cc5f6_RGBA_0_Vector4.r;
																float _SampleTexture2D_3652bcb92343445e9adcecc8465cc5f6_G_5_Float = _SampleTexture2D_3652bcb92343445e9adcecc8465cc5f6_RGBA_0_Vector4.g;
																float _SampleTexture2D_3652bcb92343445e9adcecc8465cc5f6_B_6_Float = _SampleTexture2D_3652bcb92343445e9adcecc8465cc5f6_RGBA_0_Vector4.b;
																float _SampleTexture2D_3652bcb92343445e9adcecc8465cc5f6_A_7_Float = _SampleTexture2D_3652bcb92343445e9adcecc8465cc5f6_RGBA_0_Vector4.a;
																float _Property_a7e6b70ea9f74808ab7f28a826f7e42f_Out_0_Float = _Noise_Maps_Brightness;
																float _Multiply_badc46295e2e451ab7f03886ef56ec07_Out_2_Float;
																Unity_Multiply_float_float(_SampleTexture2D_3652bcb92343445e9adcecc8465cc5f6_R_4_Float, _Property_a7e6b70ea9f74808ab7f28a826f7e42f_Out_0_Float, _Multiply_badc46295e2e451ab7f03886ef56ec07_Out_2_Float);
																float4 _Property_12931fcea79c4b5391d7332ab0314e2a_Out_0_Vector4 = _Texture_Map_Color_1;
																float4 _Multiply_b262b00a523f447982eec6e9bc025402_Out_2_Vector4;
																Unity_Multiply_float4_float4((_Multiply_badc46295e2e451ab7f03886ef56ec07_Out_2_Float.xxxx), _Property_12931fcea79c4b5391d7332ab0314e2a_Out_0_Vector4, _Multiply_b262b00a523f447982eec6e9bc025402_Out_2_Vector4);
																UnityTexture2D _Property_0bf0c9c960b741698fe8edde5b5e9cfd_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_Noise_Map_1);
																float _Property_c9c1385252984849987288af1b94d6d8_Out_0_Float = _N_Map_1_Tiling;
																float2 _Vector2_31e2ea0f1e2540458b1d26ced0a1aa67_Out_0_Vector2 = float2(0, _Property_c9c1385252984849987288af1b94d6d8_Out_0_Float);
																float _Property_fd0f9888852f43b9b46dd6a302b3f7cf_Out_0_Float = _N_Map_1_Scroll_Speed;
																float _Multiply_c44822ba65894a3fb19a5f3d04bce382_Out_2_Float;
																Unity_Multiply_float_float(_Property_fd0f9888852f43b9b46dd6a302b3f7cf_Out_0_Float, IN.TimeParameters.x, _Multiply_c44822ba65894a3fb19a5f3d04bce382_Out_2_Float);
																float2 _Vector2_b646d6c0be4a45c1817b72eaf690186d_Out_0_Vector2 = float2(0, _Multiply_c44822ba65894a3fb19a5f3d04bce382_Out_2_Float);
																float2 _TilingAndOffset_6fef1c6ae7da4979a08ef8e9f12cef40_Out_3_Vector2;
																Unity_TilingAndOffset_float((_Split_9b2738c5021240b1bc4939d3a1c41ad6_G_2_Float.xx), _Vector2_31e2ea0f1e2540458b1d26ced0a1aa67_Out_0_Vector2, _Vector2_b646d6c0be4a45c1817b72eaf690186d_Out_0_Vector2, _TilingAndOffset_6fef1c6ae7da4979a08ef8e9f12cef40_Out_3_Vector2);
																float4 _SampleTexture2D_fb4aadfcae9d41aeab0eee7cef66d493_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_0bf0c9c960b741698fe8edde5b5e9cfd_Out_0_Texture2D.tex, _Property_0bf0c9c960b741698fe8edde5b5e9cfd_Out_0_Texture2D.samplerstate, _Property_0bf0c9c960b741698fe8edde5b5e9cfd_Out_0_Texture2D.GetTransformedUV(_TilingAndOffset_6fef1c6ae7da4979a08ef8e9f12cef40_Out_3_Vector2));
																float _SampleTexture2D_fb4aadfcae9d41aeab0eee7cef66d493_R_4_Float = _SampleTexture2D_fb4aadfcae9d41aeab0eee7cef66d493_RGBA_0_Vector4.r;
																float _SampleTexture2D_fb4aadfcae9d41aeab0eee7cef66d493_G_5_Float = _SampleTexture2D_fb4aadfcae9d41aeab0eee7cef66d493_RGBA_0_Vector4.g;
																float _SampleTexture2D_fb4aadfcae9d41aeab0eee7cef66d493_B_6_Float = _SampleTexture2D_fb4aadfcae9d41aeab0eee7cef66d493_RGBA_0_Vector4.b;
																float _SampleTexture2D_fb4aadfcae9d41aeab0eee7cef66d493_A_7_Float = _SampleTexture2D_fb4aadfcae9d41aeab0eee7cef66d493_RGBA_0_Vector4.a;
																float _Multiply_387e991d2a374a17a3204007966ed5a5_Out_2_Float;
																Unity_Multiply_float_float(_SampleTexture2D_fb4aadfcae9d41aeab0eee7cef66d493_R_4_Float, _Property_a7e6b70ea9f74808ab7f28a826f7e42f_Out_0_Float, _Multiply_387e991d2a374a17a3204007966ed5a5_Out_2_Float);
																float4 _Multiply_05676679294e4083b75672c764b44dda_Out_2_Vector4;
																Unity_Multiply_float4_float4((_Multiply_387e991d2a374a17a3204007966ed5a5_Out_2_Float.xxxx), _Property_12931fcea79c4b5391d7332ab0314e2a_Out_0_Vector4, _Multiply_05676679294e4083b75672c764b44dda_Out_2_Vector4);
																float _Property_a4d8ec16e7424c64a0d9e78ef3f4dcd9_Out_0_Float = _Flicker_Amount;
																float _Add_6d55d36dea5046c4b027d6302734c700_Out_2_Float;
																Unity_Add_float(IN.TimeParameters.x, _Property_a92e3287f75149d38c13f1507fa9ff78_Out_0_Float, _Add_6d55d36dea5046c4b027d6302734c700_Out_2_Float);
																float _RandomRange_4606508e03fb4784bab814f9740658cc_Out_3_Float;
																Unity_RandomRange_float((_Add_6d55d36dea5046c4b027d6302734c700_Out_2_Float.xx), 0.71, 1, _RandomRange_4606508e03fb4784bab814f9740658cc_Out_3_Float);
																float _Smoothstep_9c4f5d53523943fdbdac30cc6167e869_Out_3_Float;
																Unity_Smoothstep_float(_Property_a4d8ec16e7424c64a0d9e78ef3f4dcd9_Out_0_Float, 0.8, _RandomRange_4606508e03fb4784bab814f9740658cc_Out_3_Float, _Smoothstep_9c4f5d53523943fdbdac30cc6167e869_Out_3_Float);
																UnityTexture2D _Property_7ce7b7d32d4f464e80577f790e73a6e8_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_Texture_Map_1);
																float2 _Property_0164ba548364494693305df68fbd39c6_Out_0_Vector2 = _Texture_Map_1_Tiling;
																float2 _TilingAndOffset_93572b19c45b4c1aaeaeffe038ba7175_Out_3_Vector2;
																Unity_TilingAndOffset_float(IN.uv0.xy, _Property_0164ba548364494693305df68fbd39c6_Out_0_Vector2, float2 (0, 0), _TilingAndOffset_93572b19c45b4c1aaeaeffe038ba7175_Out_3_Vector2);
																float4 _SampleTexture2D_f24de36418984c66bc1d39f86062c44b_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_7ce7b7d32d4f464e80577f790e73a6e8_Out_0_Texture2D.tex, _Property_7ce7b7d32d4f464e80577f790e73a6e8_Out_0_Texture2D.samplerstate, _Property_7ce7b7d32d4f464e80577f790e73a6e8_Out_0_Texture2D.GetTransformedUV(_TilingAndOffset_93572b19c45b4c1aaeaeffe038ba7175_Out_3_Vector2));
																float _SampleTexture2D_f24de36418984c66bc1d39f86062c44b_R_4_Float = _SampleTexture2D_f24de36418984c66bc1d39f86062c44b_RGBA_0_Vector4.r;
																float _SampleTexture2D_f24de36418984c66bc1d39f86062c44b_G_5_Float = _SampleTexture2D_f24de36418984c66bc1d39f86062c44b_RGBA_0_Vector4.g;
																float _SampleTexture2D_f24de36418984c66bc1d39f86062c44b_B_6_Float = _SampleTexture2D_f24de36418984c66bc1d39f86062c44b_RGBA_0_Vector4.b;
																float _SampleTexture2D_f24de36418984c66bc1d39f86062c44b_A_7_Float = _SampleTexture2D_f24de36418984c66bc1d39f86062c44b_RGBA_0_Vector4.a;
																float _Property_6502ab343a0d46ee8a8439f1ee1e79b8_Out_0_Float = _Transparency;
																float4 _Multiply_1ada4d9f31444d55aaca6e371c177d72_Out_2_Vector4;
																Unity_Multiply_float4_float4(_Property_12931fcea79c4b5391d7332ab0314e2a_Out_0_Vector4, (_Property_6502ab343a0d46ee8a8439f1ee1e79b8_Out_0_Float.xxxx), _Multiply_1ada4d9f31444d55aaca6e371c177d72_Out_2_Vector4);
																float4 _Multiply_47bd62e5382346ef98a457e2808188b1_Out_2_Vector4;
																Unity_Multiply_float4_float4(_SampleTexture2D_f24de36418984c66bc1d39f86062c44b_RGBA_0_Vector4, _Multiply_1ada4d9f31444d55aaca6e371c177d72_Out_2_Vector4, _Multiply_47bd62e5382346ef98a457e2808188b1_Out_2_Vector4);
																float _Property_cb2bc69191784322aaca0af4edc3ca3d_Out_0_Float = _Fresnel_Edge_1;
																float _Property_f6d99a52a63c4052b03695a8e05ecaf6_Out_0_Float = _Fresnel_Edge_2;
																float _Property_4d89683eb65541c6829789be488bca21_Out_0_Float = _Fresnel_Power;
																float _FresnelEffect_c4b19c1720de4609a4209f8748eba013_Out_3_Float;
																Unity_FresnelEffect_float(IN.WorldSpaceNormal, IN.WorldSpaceViewDirection, _Property_4d89683eb65541c6829789be488bca21_Out_0_Float, _FresnelEffect_c4b19c1720de4609a4209f8748eba013_Out_3_Float);
																float _Smoothstep_e28c681423324464be1388d6097ec1b9_Out_3_Float;
																Unity_Smoothstep_float(_Property_cb2bc69191784322aaca0af4edc3ca3d_Out_0_Float, _Property_f6d99a52a63c4052b03695a8e05ecaf6_Out_0_Float, _FresnelEffect_c4b19c1720de4609a4209f8748eba013_Out_3_Float, _Smoothstep_e28c681423324464be1388d6097ec1b9_Out_3_Float);
																float _Multiply_ab98096a081142c5b1c533d7ffb47f2c_Out_2_Float;
																Unity_Multiply_float_float(_Smoothstep_e28c681423324464be1388d6097ec1b9_Out_3_Float, _Property_6502ab343a0d46ee8a8439f1ee1e79b8_Out_0_Float, _Multiply_ab98096a081142c5b1c533d7ffb47f2c_Out_2_Float);
																float4 _Multiply_a04bce4dd1dd411bb7d1ee56dc0fd361_Out_2_Vector4;
																Unity_Multiply_float4_float4(_Property_12931fcea79c4b5391d7332ab0314e2a_Out_0_Vector4, (_Multiply_ab98096a081142c5b1c533d7ffb47f2c_Out_2_Float.xxxx), _Multiply_a04bce4dd1dd411bb7d1ee56dc0fd361_Out_2_Vector4);
																float4 _Add_ac570ecb0bbe4163b97db44465dae186_Out_2_Vector4;
																Unity_Add_float4(_Multiply_47bd62e5382346ef98a457e2808188b1_Out_2_Vector4, _Multiply_a04bce4dd1dd411bb7d1ee56dc0fd361_Out_2_Vector4, _Add_ac570ecb0bbe4163b97db44465dae186_Out_2_Vector4);
																float4 _Add_e24f03605ac34ad48ee78cf1e8436a30_Out_2_Vector4;
																Unity_Add_float4(_Add_ac570ecb0bbe4163b97db44465dae186_Out_2_Vector4, _Multiply_47bd62e5382346ef98a457e2808188b1_Out_2_Vector4, _Add_e24f03605ac34ad48ee78cf1e8436a30_Out_2_Vector4);
																float4 _Multiply_b357451bb29f46828557b7b40bffd9fd_Out_2_Vector4;
																Unity_Multiply_float4_float4((_Smoothstep_9c4f5d53523943fdbdac30cc6167e869_Out_3_Float.xxxx), _Add_e24f03605ac34ad48ee78cf1e8436a30_Out_2_Vector4, _Multiply_b357451bb29f46828557b7b40bffd9fd_Out_2_Vector4);
																float4 _Add_fe935ce735fd433d9a033556f6ea32e3_Out_2_Vector4;
																Unity_Add_float4(_Multiply_05676679294e4083b75672c764b44dda_Out_2_Vector4, _Multiply_b357451bb29f46828557b7b40bffd9fd_Out_2_Vector4, _Add_fe935ce735fd433d9a033556f6ea32e3_Out_2_Vector4);
																float4 _Add_daf05d0e205d44899f841b8b39d8ff51_Out_2_Vector4;
																Unity_Add_float4(_Multiply_b262b00a523f447982eec6e9bc025402_Out_2_Vector4, _Add_fe935ce735fd433d9a033556f6ea32e3_Out_2_Vector4, _Add_daf05d0e205d44899f841b8b39d8ff51_Out_2_Vector4);
																float4 _Multiply_a8faeafa564a4f66a4e42c5f60657d81_Out_2_Vector4;
																Unity_Multiply_float4_float4((_Lerp_7f46c6288e1b4440a81a62cbefb195df_Out_3_Float.xxxx), _Add_daf05d0e205d44899f841b8b39d8ff51_Out_2_Vector4, _Multiply_a8faeafa564a4f66a4e42c5f60657d81_Out_2_Vector4);
																float4 _Add_1f97575118404f2cb734c66908e59cb4_Out_2_Vector4;
																Unity_Add_float4(_Multiply_a8faeafa564a4f66a4e42c5f60657d81_Out_2_Vector4, _Add_daf05d0e205d44899f841b8b39d8ff51_Out_2_Vector4, _Add_1f97575118404f2cb734c66908e59cb4_Out_2_Vector4);
																float4 _Property_0933fbcf34e44cfabe5c8e3e275cde17_Out_0_Vector4 = _Texture_Map_2_Color;
																UnityTexture2D _Property_dada35c57c814dc38ba22cafea574d12_Out_0_Texture2D = UnityBuildTexture2DStructNoScale(_Texture_Map_2);
																float2 _Property_6548386a005a425f96f34845229024a7_Out_0_Vector2 = _Texture_Map_2_Tiling;
																float2 _TilingAndOffset_7cad89e959864608b541e79d1bfcbd15_Out_3_Vector2;
																Unity_TilingAndOffset_float(IN.uv0.xy, _Property_6548386a005a425f96f34845229024a7_Out_0_Vector2, float2 (0, 0), _TilingAndOffset_7cad89e959864608b541e79d1bfcbd15_Out_3_Vector2);
																float4 _SampleTexture2D_0648209e0cfa463ab8da8c1a167f278a_RGBA_0_Vector4 = SAMPLE_TEXTURE2D(_Property_dada35c57c814dc38ba22cafea574d12_Out_0_Texture2D.tex, _Property_dada35c57c814dc38ba22cafea574d12_Out_0_Texture2D.samplerstate, _Property_dada35c57c814dc38ba22cafea574d12_Out_0_Texture2D.GetTransformedUV(_TilingAndOffset_7cad89e959864608b541e79d1bfcbd15_Out_3_Vector2));
																float _SampleTexture2D_0648209e0cfa463ab8da8c1a167f278a_R_4_Float = _SampleTexture2D_0648209e0cfa463ab8da8c1a167f278a_RGBA_0_Vector4.r;
																float _SampleTexture2D_0648209e0cfa463ab8da8c1a167f278a_G_5_Float = _SampleTexture2D_0648209e0cfa463ab8da8c1a167f278a_RGBA_0_Vector4.g;
																float _SampleTexture2D_0648209e0cfa463ab8da8c1a167f278a_B_6_Float = _SampleTexture2D_0648209e0cfa463ab8da8c1a167f278a_RGBA_0_Vector4.b;
																float _SampleTexture2D_0648209e0cfa463ab8da8c1a167f278a_A_7_Float = _SampleTexture2D_0648209e0cfa463ab8da8c1a167f278a_RGBA_0_Vector4.a;
																float4 _Multiply_23f0284a9a0b4000a2493aef83d30e52_Out_2_Vector4;
																Unity_Multiply_float4_float4(_Property_0933fbcf34e44cfabe5c8e3e275cde17_Out_0_Vector4, _SampleTexture2D_0648209e0cfa463ab8da8c1a167f278a_RGBA_0_Vector4, _Multiply_23f0284a9a0b4000a2493aef83d30e52_Out_2_Vector4);
																float4 _Add_787f31fb08be451e859304ca587a9f4f_Out_2_Vector4;
																Unity_Add_float4(_Add_1f97575118404f2cb734c66908e59cb4_Out_2_Vector4, _Multiply_23f0284a9a0b4000a2493aef83d30e52_Out_2_Vector4, _Add_787f31fb08be451e859304ca587a9f4f_Out_2_Vector4);
																float4 _Branch_84b1eb52593c46a9bef18362e8c83444_Out_3_Vector4;
																Unity_Branch_float4(_Property_1fba972cb5a841a0a2d65ae292208962_Out_0_Boolean, (_Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float.xxxx), _Add_787f31fb08be451e859304ca587a9f4f_Out_2_Vector4, _Branch_84b1eb52593c46a9bef18362e8c83444_Out_3_Vector4);
																float _Branch_33d7e3e7df5b4680aab81c644934bea7_Out_3_Float;
																Unity_Branch_float(_Property_1fba972cb5a841a0a2d65ae292208962_Out_0_Boolean, 1, _Property_6502ab343a0d46ee8a8439f1ee1e79b8_Out_0_Float, _Branch_33d7e3e7df5b4680aab81c644934bea7_Out_3_Float);
																float _Add_0a4f84bff1034b539944421a0027ef76_Out_2_Float;
																Unity_Add_float(_Branch_33d7e3e7df5b4680aab81c644934bea7_Out_3_Float, _Multiply_ab98096a081142c5b1c533d7ffb47f2c_Out_2_Float, _Add_0a4f84bff1034b539944421a0027ef76_Out_2_Float);
																float _Multiply_ac915d0f52644d84a1d3c298034576fd_Out_2_Float;
																Unity_Multiply_float_float(_Smoothstep_9c4f5d53523943fdbdac30cc6167e869_Out_3_Float, _Add_0a4f84bff1034b539944421a0027ef76_Out_2_Float, _Multiply_ac915d0f52644d84a1d3c298034576fd_Out_2_Float);
																float _Subtract_99cec9cf5ed84ec993430a0f4c870c5d_Out_2_Float;
																Unity_Subtract_float(_Multiply_ac915d0f52644d84a1d3c298034576fd_Out_2_Float, _Multiply_f8e75f6992c941179dc6f0feed87eb41_Out_2_Float, _Subtract_99cec9cf5ed84ec993430a0f4c870c5d_Out_2_Float);
																float _Multiply_d2171dc2e041426995affe91e4ed7cba_Out_2_Float;
																Unity_Multiply_float_float(_Smoothstep_9c4f5d53523943fdbdac30cc6167e869_Out_3_Float, _Subtract_99cec9cf5ed84ec993430a0f4c870c5d_Out_2_Float, _Multiply_d2171dc2e041426995affe91e4ed7cba_Out_2_Float);
																float _Split_5f0123f7df69460cbb4a691f2399f61d_R_1_Float = IN.ObjectSpacePosition[0];
																float _Split_5f0123f7df69460cbb4a691f2399f61d_G_2_Float = IN.ObjectSpacePosition[1];
																float _Split_5f0123f7df69460cbb4a691f2399f61d_B_3_Float = IN.ObjectSpacePosition[2];
																float _Split_5f0123f7df69460cbb4a691f2399f61d_A_4_Float = 0;
																float _Multiply_3d7fb7cc76f24307878dc56a128a9b3c_Out_2_Float;
																Unity_Multiply_float_float(_Split_5f0123f7df69460cbb4a691f2399f61d_G_2_Float, -1.68, _Multiply_3d7fb7cc76f24307878dc56a128a9b3c_Out_2_Float);
																float _Property_904048cbe9364c8c9cb4172db460411f_Out_0_Float = _Wipe_Dissolve;
																float _Add_4d3c22f05a6b496d9018982fd996b8b4_Out_2_Float;
																Unity_Add_float(_Multiply_3d7fb7cc76f24307878dc56a128a9b3c_Out_2_Float, _Property_904048cbe9364c8c9cb4172db460411f_Out_0_Float, _Add_4d3c22f05a6b496d9018982fd996b8b4_Out_2_Float);
																float _Split_68403094e5c949a8b4eca9b1d0b1adbc_R_1_Float = IN.ObjectSpacePosition[0];
																float _Split_68403094e5c949a8b4eca9b1d0b1adbc_G_2_Float = IN.ObjectSpacePosition[1];
																float _Split_68403094e5c949a8b4eca9b1d0b1adbc_B_3_Float = IN.ObjectSpacePosition[2];
																float _Split_68403094e5c949a8b4eca9b1d0b1adbc_A_4_Float = 0;
																float _Multiply_28e9cbb76cf14704bb473c4cdb599636_Out_2_Float;
																Unity_Multiply_float_float(-0.2, IN.TimeParameters.x, _Multiply_28e9cbb76cf14704bb473c4cdb599636_Out_2_Float);
																float2 _Vector2_8a57a32b27ef4c4e96eaa4bbbf313ab3_Out_0_Vector2 = float2(_Multiply_28e9cbb76cf14704bb473c4cdb599636_Out_2_Float, 1);
																float2 _TilingAndOffset_878eebad1f1b4cd6824ddcc4a95d5eb2_Out_3_Vector2;
																Unity_TilingAndOffset_float((_Split_68403094e5c949a8b4eca9b1d0b1adbc_G_2_Float.xx), float2 (1, 3.77), _Vector2_8a57a32b27ef4c4e96eaa4bbbf313ab3_Out_0_Vector2, _TilingAndOffset_878eebad1f1b4cd6824ddcc4a95d5eb2_Out_3_Vector2);
																float _GradientNoise_0a5102d2d563452aa3a035b66dbc6f33_Out_2_Float;
																Unity_GradientNoise_LegacyMod_float(_TilingAndOffset_878eebad1f1b4cd6824ddcc4a95d5eb2_Out_3_Vector2, 10, _GradientNoise_0a5102d2d563452aa3a035b66dbc6f33_Out_2_Float);
																float _Smoothstep_1431e78ded494596a99506c9da8a3ba6_Out_3_Float;
																Unity_Smoothstep_float(0.45, 1.98, _GradientNoise_0a5102d2d563452aa3a035b66dbc6f33_Out_2_Float, _Smoothstep_1431e78ded494596a99506c9da8a3ba6_Out_3_Float);
																float _Add_8e0e6a1fade64970ae7b6834e7eb811c_Out_2_Float;
																Unity_Add_float(_Add_4d3c22f05a6b496d9018982fd996b8b4_Out_2_Float, _Smoothstep_1431e78ded494596a99506c9da8a3ba6_Out_3_Float, _Add_8e0e6a1fade64970ae7b6834e7eb811c_Out_2_Float);
																float _Split_f24a375efe3c4e8fb63f7e4b9bd5a7a3_R_1_Float = IN.ObjectSpacePosition[0];
																float _Split_f24a375efe3c4e8fb63f7e4b9bd5a7a3_G_2_Float = IN.ObjectSpacePosition[1];
																float _Split_f24a375efe3c4e8fb63f7e4b9bd5a7a3_B_3_Float = IN.ObjectSpacePosition[2];
																float _Split_f24a375efe3c4e8fb63f7e4b9bd5a7a3_A_4_Float = 0;
																float2 _TilingAndOffset_a9253d5576d34f679e28049e332224c0_Out_3_Vector2;
																Unity_TilingAndOffset_float((_Split_f24a375efe3c4e8fb63f7e4b9bd5a7a3_G_2_Float.xx), float2 (1, 1), float2 (0, 0), _TilingAndOffset_a9253d5576d34f679e28049e332224c0_Out_3_Vector2);
																float _Voronoi_da891f6a290043468cd3031772496b84_Out_3_Float;
																float _Voronoi_da891f6a290043468cd3031772496b84_Cells_4_Float;
																Unity_Voronoi_LegacySine_float(_TilingAndOffset_a9253d5576d34f679e28049e332224c0_Out_3_Vector2, 0, 5.76, _Voronoi_da891f6a290043468cd3031772496b84_Out_3_Float, _Voronoi_da891f6a290043468cd3031772496b84_Cells_4_Float);
																float _Smoothstep_fb58a928e4104f0ea19400d22b4f3a08_Out_3_Float;
																Unity_Smoothstep_float(0.52, 0.36, _Voronoi_da891f6a290043468cd3031772496b84_Out_3_Float, _Smoothstep_fb58a928e4104f0ea19400d22b4f3a08_Out_3_Float);
																float _OneMinus_ccb8dc10171b4ac6a5e4cbdc06c7b517_Out_1_Float;
																Unity_OneMinus_float(_Smoothstep_fb58a928e4104f0ea19400d22b4f3a08_Out_3_Float, _OneMinus_ccb8dc10171b4ac6a5e4cbdc06c7b517_Out_1_Float);
																float _Add_d8f4bb42acf04ae68066deb8c9db36ec_Out_2_Float;
																Unity_Add_float(1, _Add_4d3c22f05a6b496d9018982fd996b8b4_Out_2_Float, _Add_d8f4bb42acf04ae68066deb8c9db36ec_Out_2_Float);
																float _Lerp_a5193f77eb664676bd232a1d9b9f6fe9_Out_3_Float;
																Unity_Lerp_float(0, _OneMinus_ccb8dc10171b4ac6a5e4cbdc06c7b517_Out_1_Float, _Add_d8f4bb42acf04ae68066deb8c9db36ec_Out_2_Float, _Lerp_a5193f77eb664676bd232a1d9b9f6fe9_Out_3_Float);
																float _Add_f940bd52cebd456899eef75da13a89e3_Out_2_Float;
																Unity_Add_float(_Add_8e0e6a1fade64970ae7b6834e7eb811c_Out_2_Float, _Lerp_a5193f77eb664676bd232a1d9b9f6fe9_Out_3_Float, _Add_f940bd52cebd456899eef75da13a89e3_Out_2_Float);
																float _Multiply_3fe1333e2a70422a8304793e40917a27_Out_2_Float;
																Unity_Multiply_float_float(_Multiply_d2171dc2e041426995affe91e4ed7cba_Out_2_Float, _Add_f940bd52cebd456899eef75da13a89e3_Out_2_Float, _Multiply_3fe1333e2a70422a8304793e40917a27_Out_2_Float);
																float _OneMinus_866ca5b74db04b618ba1c46121485e21_Out_1_Float;
																Unity_OneMinus_float(_Multiply_3fe1333e2a70422a8304793e40917a27_Out_2_Float, _OneMinus_866ca5b74db04b618ba1c46121485e21_Out_1_Float);
																surface.BaseColor = (_Branch_84b1eb52593c46a9bef18362e8c83444_Out_3_Vector4.xyz);
																surface.Alpha = _Multiply_d2171dc2e041426995affe91e4ed7cba_Out_2_Float;
																surface.AlphaClipThreshold = _OneMinus_866ca5b74db04b618ba1c46121485e21_Out_1_Float;
																return surface;
															}

															// --------------------------------------------------
															// Build Graph Inputs
															#ifdef HAVE_VFX_MODIFICATION
															#define VFX_SRP_ATTRIBUTES Attributes
															#define VFX_SRP_VARYINGS Varyings
															#define VFX_SRP_SURFACE_INPUTS SurfaceDescriptionInputs
															#endif
															VertexDescriptionInputs BuildVertexDescriptionInputs(Attributes input)
															{
																VertexDescriptionInputs output;
																ZERO_INITIALIZE(VertexDescriptionInputs, output);

																output.ObjectSpaceNormal = input.normalOS;
																output.ObjectSpaceTangent = input.tangentOS.xyz;
																output.ObjectSpacePosition = input.positionOS;
																output.WorldSpacePosition = TransformObjectToWorld(input.positionOS);
																output.TimeParameters = _TimeParameters.xyz;

																return output;
															}
															SurfaceDescriptionInputs BuildSurfaceDescriptionInputs(Varyings input)
															{
																SurfaceDescriptionInputs output;
																ZERO_INITIALIZE(SurfaceDescriptionInputs, output);

															#ifdef HAVE_VFX_MODIFICATION
															#if VFX_USE_GRAPH_VALUES
																uint instanceActiveIndex = asuint(UNITY_ACCESS_INSTANCED_PROP(PerInstance, _InstanceActiveIndex));
																/* WARNING: $splice Could not find named fragment 'VFXLoadGraphValues' */
															#endif
																/* WARNING: $splice Could not find named fragment 'VFXSetFragInputs' */

															#endif



																// must use interpolated tangent, bitangent and normal before they are normalized in the pixel shader.
																float3 unnormalizedNormalWS = input.normalWS;
																const float renormFactor = 1.0 / length(unnormalizedNormalWS);


																output.WorldSpaceNormal = renormFactor * input.normalWS.xyz;      // we want a unit length Normal Vector node in shader graph


																output.WorldSpaceViewDirection = GetWorldSpaceNormalizeViewDir(input.positionWS);
																output.WorldSpacePosition = input.positionWS;
																output.ObjectSpacePosition = TransformWorldToObject(input.positionWS);

																#if UNITY_UV_STARTS_AT_TOP
																#else
																#endif


																output.uv0 = input.texCoord0;
																output.TimeParameters = _TimeParameters.xyz; // This is mainly for LW as HD overwrite this value
															#if defined(SHADER_STAGE_FRAGMENT) && defined(VARYINGS_NEED_CULLFACE)
															#define BUILD_SURFACE_DESCRIPTION_INPUTS_OUTPUT_FACESIGN output.FaceSign =                    IS_FRONT_VFACE(input.cullFace, true, false);
															#else
															#define BUILD_SURFACE_DESCRIPTION_INPUTS_OUTPUT_FACESIGN
															#endif
															#undef BUILD_SURFACE_DESCRIPTION_INPUTS_OUTPUT_FACESIGN

																	return output;
															}

															// --------------------------------------------------
															// Main

															#include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/Varyings.hlsl"
															#include "Packages/com.unity.render-pipelines.universal/Editor/ShaderGraph/Includes/PBR2DPass.hlsl"

															// --------------------------------------------------
															// Visual Effect Vertex Invocations
															#ifdef HAVE_VFX_MODIFICATION
															#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/VisualEffectVertex.hlsl"
															#endif

															ENDHLSL
															}
	}
		CustomEditor "UnityEditor.ShaderGraph.GenericShaderGraphMaterialGUI"
																CustomEditorForRenderPipeline "UnityEditor.ShaderGraphLitGUI" "UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset"
																FallBack "Hidden/Shader Graph/FallbackError"
}