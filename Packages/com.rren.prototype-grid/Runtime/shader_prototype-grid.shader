// Draws a world-space prototype grid with URP diffuse lighting.
Shader "RRen/PrototypeGrid"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (0.62, 0.62, 0.62, 1)
        _CellSize ("Large Cell Size (m)", Float) = 1
        _Subdivisions ("Subdivisions Per Cell", Float) = 4
        _LineWidth ("Line Width (m)", Range(0.001, 0.1)) = 0.02
        _LineColor ("Line Color", Color) = (0.22, 0.22, 0.22, 1)
        _CheckerContrast ("Checker Contrast", Range(0, 0.5)) = 0.12
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _LIGHT_FALLOFF_QUADRATIC
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _LIGHT_COOKIES
            #pragma multi_compile _ _LIGHT_LAYERS

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _LineColor;
                float _CellSize;
                float _Subdivisions;
                float _LineWidth;
                half _CheckerContrast;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                return output;
            }

            // 1 on a grid line, 0 away from it; uv is in meters, spacing is meters between lines.
            float LineMask(float2 uv, float spacing, float width)
            {
                float2 f = frac(uv / spacing);
                float2 distToLine = min(f, 1.0 - f) * spacing;
                float2 aa = max(fwidth(uv), 1e-5);
                float2 mask = 1.0 - smoothstep(width * 0.5, width * 0.5 + aa, distToLine);
                return max(mask.x, mask.y);
            }

            half3 EvaluateLight(Light light, half3 normalWS, uint renderingLayers)
            {
                if (!IsMatchingLightLayer(light, renderingLayers)) return 0.0h;

                half3 color = light.color * (light.distanceAttenuation * light.shadowAttenuation);
                return LightingLambert(color, light.direction, normalWS);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float3 normalWS = normalize(input.normalWS);
                float3 absN = abs(normalWS);
                // Project along the dominant axis so every face gets an undistorted grid.
                float2 uv = absN.y >= absN.x && absN.y >= absN.z ? input.positionWS.xz
                          : absN.x >= absN.z ? input.positionWS.zy : input.positionWS.xy;

                float2 cell = floor(uv / _CellSize);
                float checker = fmod(abs(cell.x + cell.y), 2.0);
                half3 albedo = _BaseColor.rgb * (1.0 - _CheckerContrast * checker);

                float major = LineMask(uv, _CellSize, _LineWidth);
                float minor = LineMask(uv, _CellSize / max(_Subdivisions, 1.0), _LineWidth * 0.5) * 0.5;
                albedo = lerp(albedo, _LineColor.rgb, saturate(max(major, minor)));

                uint renderingLayers = GetMeshRenderingLayer();
                half4 shadowMask = unity_ProbesOcclusion;
                float4 shadowCoord = TransformWorldToShadowCoord(input.positionWS, false);
                Light mainLight = GetMainLight(shadowCoord, input.positionWS, shadowMask, true, false);
                half3 lighting = SampleSH(normalWS) + EvaluateLight(mainLight, normalWS, renderingLayers);

                #if defined(_ADDITIONAL_LIGHTS)
                    // The clustered light-loop macro reads these fields from inputData.
                    InputData inputData = (InputData)0;
                    inputData.positionWS = input.positionWS;
                    inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);
                    uint pixelLightCount = GetAdditionalLightsCount();

                    #if USE_CLUSTER_LIGHT_LOOP
                        [loop] for (uint lightIndex = 0; lightIndex < min(URP_FP_DIRECTIONAL_LIGHTS_COUNT, MAX_VISIBLE_LIGHTS); lightIndex++)
                        {
                            CLUSTER_LIGHT_LOOP_SUBTRACTIVE_LIGHT_CHECK
                            Light light = GetAdditionalLight(lightIndex, inputData.positionWS, shadowMask, true);
                            lighting += EvaluateLight(light, normalWS, renderingLayers);
                        }
                    #endif

                    LIGHT_LOOP_BEGIN(pixelLightCount)
                        Light light = GetAdditionalLight(lightIndex, inputData.positionWS, shadowMask, true);
                        lighting += EvaluateLight(light, normalWS, renderingLayers);
                    LIGHT_LOOP_END
                #endif

                return half4(albedo * lighting, 1.0);
            }
            ENDHLSL
        }

        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
}
