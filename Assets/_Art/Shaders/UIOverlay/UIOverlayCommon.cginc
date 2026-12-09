#ifndef UI_OVERLAY_COMMON_INCLUDED
#define UI_OVERLAY_COMMON_INCLUDED

#include "UnityCG.cginc"

sampler2D _MainTex;
float4 _MainTex_ST;
fixed4 _Color;
fixed4 _TextureSampleAdd;
float4 _ClipRect;
float _UIMaskSoftnessX;
float _UIMaskSoftnessY;

#if defined(UI_OVERLAY_ADDITIVE2)
half _Intensity;
#endif

#if defined(UI_OVERLAY_VERTEX_LIT)
half4 _EmisColor;
half4 _AmbientColor;
half4 _LightColor;
float4 _LightDirection;
half _UseSceneLighting;

#if defined(UI_OVERLAY_URP_LIGHT)
float4 _MainLightPosition;
half4 _MainLightColor;
#endif
#endif

struct Attributes
{
    float4 position : POSITION;
    fixed4 color : COLOR;
    float2 uv : TEXCOORD0;
#if defined(UI_OVERLAY_VERTEX_LIT)
    float3 normal : NORMAL;
#endif
    UNITY_VERTEX_INPUT_INSTANCE_ID
};

struct Varyings
{
    float4 position : SV_POSITION;
    fixed4 color : COLOR;
    float2 uv : TEXCOORD0;
#if defined(UNITY_UI_CLIP_RECT)
    float4 mask : TEXCOORD1;
#endif
#if defined(UI_OVERLAY_VERTEX_LIT)
    half3 lighting : TEXCOORD2;
#endif
    UNITY_VERTEX_OUTPUT_STEREO
};

#if defined(UI_OVERLAY_VERTEX_LIT)
half3 GetVertexLighting(Attributes input)
{
    float3 normal = input.normal;
    if (dot(normal, normal) < 0.0001)
        normal = float3(0, 0, -1);

    float3 worldNormal = UnityObjectToWorldNormal(normal);
    float3 lightDirection = _LightDirection.xyz;
    lightDirection *= rsqrt(max(dot(lightDirection, lightDirection), 0.0001));
    half3 illumination = _AmbientColor.rgb + _LightColor.rgb * saturate(dot(worldNormal, lightDirection));

    if (_UseSceneLighting > 0.5)
    {
#if defined(UI_OVERLAY_URP_LIGHT)
        illumination = max(ShadeSH9(half4(worldNormal, 1)), 0);
        illumination += _MainLightColor.rgb * saturate(dot(worldNormal, _MainLightPosition.xyz));
#else
        illumination = ShadeVertexLightsFull(input.position, normal, 4, false);
#endif
    }

    return max(illumination + _EmisColor.rgb, 0);
}
#endif

Varyings Vert(Attributes input)
{
    Varyings output;
    UNITY_SETUP_INSTANCE_ID(input);
    UNITY_INITIALIZE_OUTPUT(Varyings, output);
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

    output.position = UnityObjectToClipPos(input.position);
    output.uv = TRANSFORM_TEX(input.uv, _MainTex);
    output.color = input.color * _Color;

#if defined(UNITY_UI_CLIP_RECT)
    float4 rect = clamp(_ClipRect, -2e10, 2e10);
    float2 projection = abs(mul((float2x2)UNITY_MATRIX_P, _ScreenParams.xy));
    float2 pixelSize = abs(output.position.w) / max(projection, float2(0.000001, 0.000001));
    output.mask = float4(input.position.xy * 2 - rect.xy - rect.zw,
        0.25 / max(0.25 * float2(_UIMaskSoftnessX, _UIMaskSoftnessY) + pixelSize, 0.000001));
#endif

#if defined(UI_OVERLAY_VERTEX_LIT)
    output.lighting = GetVertexLighting(input);
#endif

    return output;
}

half4 Frag(Varyings input) : SV_Target
{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

    half4 color = (tex2D(_MainTex, input.uv) + _TextureSampleAdd) * input.color;

#if defined(UNITY_UI_CLIP_RECT)
    float2 size = clamp(_ClipRect.zw, -2e10, 2e10) - clamp(_ClipRect.xy, -2e10, 2e10);
    float2 coverage = saturate((size - abs(input.mask.xy)) * input.mask.zw);
    color.a *= coverage.x * coverage.y;
#endif

    color.a = saturate(color.a);

#if defined(UNITY_UI_ALPHACLIP)
    clip(color.a - 0.001);
#endif

#if defined(UI_OVERLAY_PREMULTIPLIED)
    color.rgb *= color.a;
#elif defined(UI_OVERLAY_ADDITIVE2)
    color.rgb *= _Intensity;
#elif defined(UI_OVERLAY_MULTIPLY)
    color.rgb = lerp(half3(1, 1, 1), color.rgb, color.a);
#elif defined(UI_OVERLAY_VERTEX_LIT)
    color.rgb *= input.lighting;
#endif

    return color;
}

#endif
