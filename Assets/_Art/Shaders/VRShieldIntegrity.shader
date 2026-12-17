Shader "VirtualRunner/VR Shield Integrity"
{
    Properties
    {
        [HDR] _BaseColor("Shield Color", Color) = (0.06, 0.65, 1.4, 1)
        [HDR] _DamagedColor("Damaged Color", Color) = (1.3, 0.35, 0.05, 1)
        [HDR] _CrackColor("Crack Color", Color) = (1.5, 0.65, 0.15, 1)
        [HDR] _ImpactColor("Impact Color", Color) = (0.7, 1.2, 1.5, 1)
        _Opacity("Surface Opacity", Range(0, 1)) = 0.12
        _RimPower("Rim Power", Range(0.5, 8)) = 3
        _RimStrength("Rim Opacity", Range(0, 1)) = 0.65
        _CrackScale("Crack Density", Range(2, 40)) = 12
        _RotationSpeed("Pattern Rotation Speed (deg/s)", Float) = 15
        _IntactPatternStrength("Intact Pattern Opacity", Range(0, 1)) = 0.08
        _CrackWidth("Crack Width", Range(0.005, 0.2)) = 0.055
        _CrackSpread("Crack Spread", Range(0.1, 3)) = 1.4
        _CrackStrength("Crack Opacity", Range(0, 1)) = 0.8
        _HoleStrength("Broken Surface", Range(0, 1)) = 0.75
        _ImpactStrength("Impact Strength", Range(0, 2)) = 0.65
        _ImpactOpacity("Impact Opacity", Range(0, 1)) = 0.4
        [HDR] _ContactColor("Contact Color", Color) = (0.25, 1.8, 2.5, 1)
        _ContactWidth("Contact Width (m)", Range(0.001, 0.3)) = 0.06
        _ContactSoftness("Contact Softness", Range(0.01, 1)) = 0.6
        _ContactStrength("Contact Opacity", Range(0, 1)) = 0.85
        [Toggle] _UseCrackColorForContact("Use Crack Color For Contact", Float) = 0
        _FadeThreshold("Destruction Fade Threshold", Range(0.001, 1)) = 0.2
        _Integrity("Integrity", Range(0, 1)) = 1
        _Impact("Impact", Range(0, 1)) = 0
        [Enum(UnityEngine.Rendering.CullMode)] _Cull("Render Face", Float) = 0
        [Enum(UnityEngine.Rendering.CompareFunction)] _ZTest("Depth Test", Float) = 4
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent" }

        Pass
        {
            Name "Shield"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest [_ZTest]
            Cull [_Cull]

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _DamagedColor;
                float4 _CrackColor;
                float4 _ImpactColor;
                float4 _ContactColor;
                float _Opacity;
                float _RimPower;
                float _RimStrength;
                float _CrackScale;
                float _RotationSpeed;
                float _IntactPatternStrength;
                float _CrackWidth;
                float _CrackSpread;
                float _CrackStrength;
                float _HoleStrength;
                float _ImpactStrength;
                float _ImpactOpacity;
                float _ContactWidth;
                float _ContactSoftness;
                float _ContactStrength;
                float _UseCrackColorForContact;
                float _FadeThreshold;
                float _Integrity;
                float _Impact;
                float _Cull;
                float _ZTest;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
                half fogFactor : TEXCOORD3;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings Vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                float rotationAngle = radians(fmod(_Time.y * _RotationSpeed, 360.0));
                float sine, cosine;
                sincos(rotationAngle, sine, cosine);
                float2 centeredUV = input.uv - 0.5;
                output.uv = float2(cosine * centeredUV.x + sine * centeredUV.y,
                    -sine * centeredUV.x + cosine * centeredUV.y) + 0.5;
                output.fogFactor = ComputeFogFactor(output.positionCS.z);
                return output;
            }

            float2 HashCell(float2 cell)
            {
                float3 p = frac(cell.xyx * float3(0.1031, 0.1030, 0.0973));
                p += dot(p, p.yzx + 33.33);
                return frac((p.xx + p.yz) * p.zy);
            }

            float2 CellPattern(float2 uv)
            {
                float2 cell = floor(uv);
                float2 cellUV = frac(uv);
                float nearest = 10.0;
                float second = 10.0;
                float seed = 0.0;

                [unroll]
                for (int y = -1; y <= 1; y++)
                {
                    [unroll]
                    for (int x = -1; x <= 1; x++)
                    {
                        float2 neighbor = float2(x, y);
                        float2 random = HashCell(cell + neighbor);
                        float2 delta = neighbor + 0.15 + random * 0.7 - cellUV;
                        float distanceSquared = dot(delta, delta);
                        if (distanceSquared < nearest)
                        {
                            second = nearest;
                            nearest = distanceSquared;
                            seed = frac(random.x * 17.0 + random.y * 13.0);
                        }
                        else
                            second = min(second, distanceSquared);
                    }
                }
                return float2(sqrt(second) - sqrt(nearest), seed);
            }

            float GetContact(Varyings input)
            {
                if (_ContactStrength <= 0.0)
                    return 0.0;

                float2 screenUV = GetNormalizedScreenSpaceUV(input.positionCS);
                float rawDepth = SampleSceneDepth(screenUV);
                float orthographicDepth;
                #if UNITY_REVERSED_Z
                    if (rawDepth <= 0.0)
                        return 0.0;
                    orthographicDepth = lerp(_ProjectionParams.z, _ProjectionParams.y, rawDepth);
                #else
                    if (rawDepth >= 1.0)
                        return 0.0;
                    orthographicDepth = lerp(_ProjectionParams.y, _ProjectionParams.z, rawDepth);
                #endif

                float sceneDepth = unity_OrthoParams.w > 0.5
                    ? orthographicDepth
                    : LinearEyeDepth(rawDepth, _ZBufferParams);
                float shieldDepth = -TransformWorldToView(input.positionWS).z;
                float depthGap = sceneDepth - shieldDepth;
                float contactWidth = max(_ContactWidth, 0.001);
                float fadeStart = contactWidth * (1.0 - clamp(_ContactSoftness, 0.01, 1.0));
                float contact = 1.0 - smoothstep(fadeStart, contactWidth, max(depthGap, 0.0));
                return contact * step(0.0, depthGap) * _ContactStrength;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float integrity = saturate(_Integrity);
                float damage = 1.0 - integrity;
                float2 pattern = CellPattern(input.uv * _CrackScale);
                float edgeAA = max(fwidth(pattern.x), 0.002);
                float width = _CrackWidth * lerp(0.6, 1.5, damage);
                float crackLine = 1.0 - smoothstep(width, width + edgeAA, pattern.x);
                float reveal = smoothstep(0.0, 0.18, damage * _CrackSpread - pattern.y);
                float cracks = crackLine * reveal;
                float holes = smoothstep(0.45, 0.95, damage - pattern.y * 0.35);
                float3 normalWS = normalize(input.normalWS);
                float3 viewWS = GetWorldSpaceNormalizeViewDir(input.positionWS);
                float rim = pow(1.0 - saturate(abs(dot(normalWS, viewWS))), _RimPower);
                float impact = saturate(_Impact) * _ImpactStrength;
                float visibility = smoothstep(0.0, max(_FadeThreshold, 0.001), integrity);
                float3 color = lerp(_BaseColor.rgb, _DamagedColor.rgb, damage);
                color = lerp(color, _CrackColor.rgb, cracks);
                color += _ImpactColor.rgb * impact;
                float intactPattern = crackLine * (1.0 - reveal) * integrity * _IntactPatternStrength;
                float surface = (_Opacity + rim * _RimStrength + intactPattern) * (1.0 - holes * _HoleStrength);
                float contact = GetContact(input);
                float3 contactColor = lerp(_ContactColor.rgb, _CrackColor.rgb, saturate(_UseCrackColorForContact));
                color = lerp(color, contactColor, contact);
                float alpha = saturate(surface + cracks * _CrackStrength + impact * _ImpactOpacity + contact) * visibility;
                return half4(MixFog(color, input.fogFactor), alpha);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
