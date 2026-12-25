// Shows a pre-rendered 360 view by direction from the camera. Boxes using it with depth writes on
// become invisible occluders, so real-time characters can stand behind painted furniture.
Shader "Intruder/Panorama"
{
    Properties
    {
        _MainTex ("View", 2D) = "black" {}
        _Brightness ("Brightness", Range(0, 1)) = 1
        _FireDirection ("Fire direction (xyz) and flicker (w)", Vector) = (0, 0, 1, 0)
        [Enum(Off, 0, On, 1)] _ZWrite ("Depth write", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Background" }
        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            Cull Off
            ZWrite [_ZWrite]
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                float4 _FireDirection;
                float _Brightness;
                float _ZWrite;
            CBUFFER_END

            struct Varyings
            {
                float4 position : SV_POSITION;
                float3 world : TEXCOORD0;
            };

            Varyings Vert(float4 vertex : POSITION)
            {
                Varyings output;
                output.world = TransformObjectToWorld(vertex.xyz);
                output.position = TransformWorldToHClip(output.world);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float3 direction = normalize(input.world - _WorldSpaceCameraPos);
                float2 uv = float2(0.5 + atan2(direction.x, direction.z) / TWO_PI, 0.5 + asin(clamp(direction.y, -1, 1)) / PI);
                half3 colour = SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_MainTex, uv, 0).rgb;
                float glow = saturate(dot(direction, normalize(_FireDirection.xyz)));
                colour *= 1 + _FireDirection.w * pow(glow, 5) * half3(1, 0.72, 0.45);
                // Flames and bulbs stay bright while a room dims, and go out only in full darkness.
                float ember = smoothstep(0.86, 0.98, min(colour.r, colour.g)) * saturate(_Brightness * 5);
                return half4(colour * lerp(_Brightness, 1, ember), 1);
            }
            ENDHLSL
        }
    }
}
