// A soft round shadow under a standing character.
Shader "Intruder/Shade"
{
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "AlphaTest-10" }
        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            Cull Off
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings Vert(float4 vertex : POSITION, float2 uv : TEXCOORD0)
            {
                Varyings output;
                output.position = TransformObjectToHClip(vertex.xyz);
                output.uv = uv * 2 - 1;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float fade = saturate(1 - length(input.uv));
                return half4(0, 0, 0, fade * fade * 0.85);
            }
            ENDHLSL
        }
    }
}
