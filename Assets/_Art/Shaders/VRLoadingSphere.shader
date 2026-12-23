Shader "VirtualRunner/VR Loading Sphere"
{
    Properties
    {
        _Coverage ("Coverage", Range(0, 1)) = 1
        _RimColor ("Rim Color", Color) = (0.08, 0.62, 1, 1)
        _Softness ("Softness", Range(0.05, 0.5)) = 0.23
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Overlay+1000" "RenderType"="Transparent" }
        Pass
        {
            Cull Front
            ZWrite Off
            ZTest Always
            Blend One OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _RimColor;
                float _Coverage;
                float _Softness;
            CBUFFER_END

            struct Attributes
            {
                float3 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 directionVS : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.directionVS = input.positionOS * float3(2, 2, -2);
                output.positionCS = mul(UNITY_MATRIX_P, float4(output.directionVS, 1));
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float3 ray = normalize(input.directionVS);
                float radius = length(ray.xy);
                float front = lerp(1 + _Softness, -_Softness, _Coverage);
                float distanceToEdge = (radius - front) / _Softness;
                half opacity = smoothstep(-1, 1, distanceToEdge);
                half rim = saturate(1 - abs(distanceToEdge));
                rim *= rim * (1 - smoothstep(0.65, 1, _Coverage));
                return half4(_RimColor.rgb * rim * opacity, opacity);
            }
            ENDHLSL
        }
    }
}
